using UnityEngine;

public class Obstacle : MonoBehaviour
{
    public float minSize = 0.5f;
    public float maxSize = 2f;
    Rigidbody2D rb;
    public float minSpeed = 50f;
    public float maxSpeed = 150f;
    public float maxSpidSpeed = 10f;
    public GameObject bounceEffectPrefab; // Bu, oyuncunun çarpıştığında görünecek olan bir görsel efekti temsil eden bir GameObject'tir. Explosion effect, genellikle bir nesnenin yok olması veya büyük bir etki yaratması durumunda kullanılan bir görsel efekt türüdür.


    /* AŞAĞIDAKİ DEĞİŞKENLER: Cisimlerin ekranın ortasında kalmasını ve doğal bir şekilde süzülmesini sağlayan ayarlardır. */

    /* [Range] niteliği (attribute), Unity Inspector (Denetçi) penceresinde bu değişkeni elle yazmak yerine 
       bir kaydırma çubuğu (slider) ile 0.3 ile 1.0 arasında ayarlamanı sağlar. 
       0.9f değeri, cisimlerin ekranın %90'lık orta kısmında kalacağı, kenarlara çok yaklaşmayacağı anlamına gelir. */
    [Range(0.3f, 1f)] public float middleAreaRatio = 0.9f;

    /* baseMoveSpeed: Engellerin başlangıçtaki ve genel olarak etrafta dolaşırken sahip olacakları standart hızdır. */
    public float baseMoveSpeed = 1.8f;

    /* returnToCenterSpeed: Cisim ekran sınırlarının dışına çıktığında, merkeze geri dönerken kullanacağı hızdır. */
    public float returnToCenterSpeed = 1.6f;

    /* centerArrivalDistance: Cismin merkeze "vardığını" kabul etmemiz için merkeze olan maksimum uzaklıktır. 
       Hedef noktaya 0.45 birim yaklaştığında "tamam, geri döndüm" diyecektir. */
    public float centerArrivalDistance = 0.45f;

    /* maxLinearSpeed: Fiziksel çarpışmalar veya eklenen kuvvetler sonucu cismin kontrolden çıkıp 
       ışınlanıyormuş gibi aşırı hızlanmasını engellemek için koyduğumuz maksimum hız sınırıdır. */
    public float maxLinearSpeed = 2.4f;

    /* wanderDirectionChangeMin ve wanderDirectionChangeMax: Cisim orta alanda süzülürken hep aynı yöne gitmesin, 
       arada bir rastgele yön değiştirsin diye belirlediğimiz sürenin minimum ve maksimum saniye değerleridir. */
    public float wanderDirectionChangeMin = 0.8f;
    public float wanderDirectionChangeMax = 1.6f;

    /* isReturningToCenter: Bir "bayrak" (flag) değişkenidir. Doğru (true) ise cismin şu an sınır dışına çıktığını 
       ve merkeze doğru dönmeye çalıştığını, yanlış (false) ise normal süzülme modunda olduğunu belirtir. */
    bool isReturningToCenter = false;

    /* returnTarget: Cisim sınır dışına çıkıp merkeze dönmek istediğinde, merkezin tam ortasına gitmek yerine 
       merkez etrafında seçeceği rastgele noktanın X ve Y koordinatlarını tutar (hepsi üst üste binmesin diye). */
    Vector2 returnTarget;

    /* nextWanderChangeTime: Oyunun başından itibaren geçen zamana bakarak, cismin bir sonraki yön değiştirme 
       hareketini tam olarak hangi saniyede yapacağını tutan zamanlayıcıdır. */
    float nextWanderChangeTime = 0f;

    /* Komut dosyasının en üstünde, `using` ifadelerini göreceksiniz; bunlar komut dosyasına hangi kod kütüphanelerine başvurabileceğini söyler.
       Aşağıda, komut dosyanızın adıyla eşleşen bir sınıf tanımı göreceksiniz : public class Obstacle : MonoBehaviour.
       Start() fonksiyonu, GameObject sahnede ilk kez oluşturulduğunda bir kez çalışır.
       Update() fonksiyonu her karede bir kez çalışır ve girdi veya hareket gibi şeyleri kontrol etmek için kullanılır. */

    void Start()
    {
        /* İlk gerçek kod satırınızı yazalım. Oyun başladığında engelin ölçeğini değiştirmek için Start() yöntemini kullanacaksınız. 
           Engelin boyutunu, X, Y ve Z olmak üzere üç değer içeren Vector3 adı verilen bir veri parçası kullanarak ayarlayacaksınız.
           Ölçeği, Unity'nin bir nesnenin konumunu, dönüşünü ve ölçeğini saklamak için kullandığı bileşen olan 
           GameObject'in Transform bileşenine erişerek ayarlayacaksınız.
           Kodunuzda, transform.localScale'i ayarlamak, nesnenin sahnede ne kadar büyük veya küçük görüneceğini etkiler. */

        /* "Float", "ondalıklı sayı" anlamına gelen " floating point " kelimesinin kısaltmasıdır ve değişkenin ondalık basamaklı bir sayı saklayabileceği anlamına gelir.
           Random.Range(min, max) verdiğiniz iki sayı arasında (minimum dahil, maksimum hariç) bir değer seçer.
           Değişkeninize istediğiniz adı verebilirsiniz, ancak randomSize açık ve açıklayıcıdır.
           0.5f ve 2.0f, nesnenin varsayılan boyutunun yarısından (0.5) iki katına (2.0) kadar herhangi bir boyutta ölçeklenebileceği anlamına gelir. */
        float randomSize = Random.Range(minSize, maxSize); // 0.5 ile 2.0 arasında rastgele bir boyut oluşturur.

        transform.localScale = new Vector3(randomSize, randomSize, 1);
        /* X ve Y değerleri genişliği ve yüksekliği kontrol eder.
           Z değeri, 2D görselleri etkilemese de gereklidir.
           Buradaki "=" işareti matematikteki gibi "eşittir" anlamına gelmez; sağdaki değeri alıp soldaki değişkenin içine kopyaladığınız (atadığınız) anlamına gelir. */

        // Rigidbody2D componentini (bileşenini) alıp rb değişkenine atıyoruz ki fiziksel özellikleri kontrol edebilelim.
        rb = GetComponent<Rigidbody2D>();

        // Random.insideUnitCircle, yarıçapı 1 olan bir dairenin içinden rastgele bir X ve Y yönü seçer.
        Vector2 randomDirection = Random.insideUnitCircle;

        /* ÖNEMLİ DEĞİŞİKLİK: Engellerin oyuna başlar başlamaz aşırı hızlanıp ekrandan fırlamalarını engellemek için, 
           AddForce (kuvvet uygulama) yerine direkt olarak "linearVelocity" (doğrusal hız) özelliğini ayarlıyoruz.
           randomDirection.normalized ifadesi, seçilen rastgele yönün büyüklüğünü (uzunluğunu) 1'e eşitler ki hız sabit kalsın. 
           Sonra bunu belirlediğimiz baseMoveSpeed ile çarpıp standart bir ilk hız veriyoruz. */
        rb.linearVelocity = randomDirection.normalized * baseMoveSpeed;

        float randomTorqu = Random.Range(-maxSpidSpeed, maxSpidSpeed);
        rb.AddTorque(randomTorqu); // Cisme kendi ekseni etrafında rastgele bir dönme (tork) kuvveti uygular.
    }

    // Update fonksiyonu grafiklerin ve ekranın her bir karesinde (frame) çalışır.
    void Update()
    {
        // Şu an fiziksel hesaplamaları FixedUpdate içinde yaptığımız için burası boş bırakıldı.
    }

    /* FixedUpdate fonksiyonu, Update'in aksine saniyede sabit bir sayıda (genellikle saniyede 50 kez) çalışır.
       Bu özellik, Unity'de Rigidbody (Fizik motoru) ile ilgili hareket, hız ve çarpışma işlemlerini 
       buraya yazmamızı gerektirir. Çünkü oyunun kare hızı (FPS) düşse bile fizik hesaplamaları pürüzsüz kalmalıdır. */
    void FixedUpdate()
    {
        KeepObstacleInMiddleArea(); // Her sabit karede cismin orta alanda kalıp kalmadığını kontrol eden fonksiyonu çağırıyoruz.
    }

    void KeepObstacleInMiddleArea()
    {
        /* GÜVENLİK KONTROLÜ: Eğer sahnede bir kamera yoksa veya bu cisimde Rigidbody2D bileşeni bulunamadıysa, 
           kodun hata verip oyunu çökertmemesi için "return" diyerek fonksiyonu burada sonlandırıyoruz. */
        if (rb == null || Camera.main == null)
        {
            return;
        }

        /* EKRAN KOORDİNATLARINI DÜNYA KOORDİNATLARINA ÇEVİRME:
           Viewport, kameranın gördüğü ekranı sol alt köşe (0,0) ve sağ üst köşe (1,1) olacak şekilde oransal hesaplar.
           Biz burada ekranın sol altını (0,0) ve sağ üstünü (1,1) alıp, ViewportToWorldPoint ile bu oranları 
           Unity'nin dünyasındaki gerçek X ve Y pozisyonlarına dönüştürüyoruz. */
        Vector3 minWorld = Camera.main.ViewportToWorldPoint(new Vector3(0f, 0f, 0f));
        Vector3 maxWorld = Camera.main.ViewportToWorldPoint(new Vector3(1f, 1f, 0f));

        // Ekranın en sağ/sol ve en alt/üst koordinatlarını toplayıp ikiye bölersek, kameranın tam orta noktasını (center) buluruz.
        Vector2 center = (minWorld + maxWorld) * 0.5f;

        /* GÜVENLİ OYUN ALANININ SINIRLARINI HESAPLAMA:
           Ekranın toplam genişliğinin (ve yüksekliğinin) yarısını alıp, belirlediğimiz oranla (middleAreaRatio - %90) çarpıyoruz.
           Böylece ekranın kenarlarından biraz içeride, görünmez bir "kutunun" yarı genişlik ve yarı yükseklik değerlerini buluyoruz. */
        float halfWidth = (maxWorld.x - minWorld.x) * 0.5f * middleAreaRatio;
        float halfHeight = (maxWorld.y - minWorld.y) * 0.5f * middleAreaRatio;

        // Güvenli kutunun en sol (minX), en sağ (maxX), en alt (minY) ve en üst (maxY) noktalarını belirliyoruz.
        float minX = center.x - halfWidth;
        float maxX = center.x + halfWidth;
        float minY = center.y - halfHeight;
        float maxY = center.y + halfHeight;

        // Cismin o anki gerçek pozisyonunu ve hızını geçici değişkenlere alıyoruz ki üzerlerinde işlem yapabilelim.
        Vector2 currentPos = rb.position;
        Vector2 currentVelocity = rb.linearVelocity;

        // Cismin bu karede güvenli alanın dışına çıkıp çıkmadığını takip edecek bir kontrol değişkeni.
        bool wasOutside = false;

        /* SINIR KONTROLLERİ VE HIZ TERSİNE ÇEVİRME (SEKME MANTIĞI): */

        // Eğer cismin X pozisyonu, güvenli alanın en solundan (minX) daha küçüğe gittiyse (soldan çıktıysa)...
        if (currentPos.x < minX)
        {
            currentPos.x = minX; // Cismi zorla tekrar sol sınır çizgisinin üzerine çek.

            /* Mathf.Abs (Mutlak Değer) her sayıyı pozitife çevirir. 
               Cisim soldan çıktıysa hızı negatiftir. Mutlak değerini alıp pozitif yaparak hızını sağa doğru (içeri) çeviriyoruz. */
            if (currentVelocity.x < 0f) currentVelocity.x = Mathf.Abs(currentVelocity.x);
            wasOutside = true; // Sınır dışına çıkıldığını not et.
        }
        // Eğer cismin X pozisyonu, güvenli alanın en sağından (maxX) daha büyüğe gittiyse (sağdan çıktıysa)...
        else if (currentPos.x > maxX)
        {
            currentPos.x = maxX; // Cismi zorla sağ sınır çizgisinin üzerine çek.

            /* Cisim sağdan çıktıysa X yönündeki hızı pozitiftir. Mutlak değerini alıp eksi (-) ile çarparak 
               hızını negatif (sola doğru, yani içeriye) çeviriyoruz. */
            if (currentVelocity.x > 0f) currentVelocity.x = -Mathf.Abs(currentVelocity.x);
            wasOutside = true;
        }

        // Aynı mantığı alt sınır (minY) için yapıyoruz. Y hızını pozitif (yukarı) yap.
        if (currentPos.y < minY)
        {
            currentPos.y = minY;
            if (currentVelocity.y < 0f) currentVelocity.y = Mathf.Abs(currentVelocity.y);
            wasOutside = true;
        }
        // Üst sınır (maxY) için yapıyoruz. Y hızını eksi (-) yani negatif (aşağı) yap.
        else if (currentPos.y > maxY)
        {
            currentPos.y = maxY;
            if (currentVelocity.y > 0f) currentVelocity.y = -Mathf.Abs(currentVelocity.y);
            wasOutside = true;
        }

        /* EĞER CİSİM SINIR DIŞINA ÇIKMIŞSA (wasOutside == true): */
        if (wasOutside)
        {
            // Yukarıda düzenlediğimiz, içeri çekilmiş yeni pozisyonu ve tersine çevrilmiş hızı cisme geri veriyoruz.
            rb.position = currentPos;
            rb.linearVelocity = currentVelocity;

            /* Cisimler kenara çarpınca hep ekranın tam ortasına (0,0) dönmeye çalışırsa üst üste binerler.
               Bunu önlemek için merkezin çevresinde, yarıçapı güvenli alanın %45'i kadar olan bir dairenin içinden 
               rastgele bir 'hedef nokta' (returnTarget) belirliyoruz. Cisimler artık bu rastgele hedefe dönecek. */
            float targetRadius = Mathf.Min(halfWidth, halfHeight) * 0.45f;
            returnTarget = center + Random.insideUnitCircle * targetRadius;
            isReturningToCenter = true; // "Ben merkeze dönüyorum" modunu aktifleştir.
        }

        /* MERKEZE DÖNÜŞ VE SÜZÜLME (WANDER) YÖNETİMİ: */

        if (isReturningToCenter) // Eğer cisim kenara çarpmış ve merkeze dönmeye çalışıyorsa...
        {
            // Cismin şu anki konumu ile seçtiğimiz hedef hedef arasındaki mesafe vektörünü buluyoruz.
            Vector2 toTarget = returnTarget - rb.position;

            // toTarget.magnitude, bu mesafe vektörünün uzunluğunu (uzaklığı) verir. Eğer hedefimize yeterince yaklaştıysak...
            if (toTarget.magnitude <= centerArrivalDistance)
            {
                isReturningToCenter = false; // Dönüş modunu kapat, artık normal süzülme moduna geçebiliriz.

                /* Cismin hedefe ulaştıktan sonra olduğu yerde durmaması için ona yeni bir yön (outward) vermeliyiz.
                   Mevcut konumundan, ekran merkezine olan yönü çıkartıp normalleştirerek (dışa doğru bir yön) buluyoruz. */
                Vector2 outward = (rb.position - center).normalized;

                // Eğer cisim tam merkezin üstündeyse ve yön oluşmadıysa (0,0), tamamen rastgele bir yön ata.
                if (outward == Vector2.zero)
                {
                    outward = Random.insideUnitCircle.normalized;
                }

                // Dışa doğru yönü, hafif rastgele bir yön ile birleştirerek daha doğal ve kavisli bir yayılma (spread) sağlıyoruz.
                Vector2 spreadDirection = (outward + Random.insideUnitCircle * 0.6f).normalized;
                rb.linearVelocity = spreadDirection * baseMoveSpeed; // Bu yeni yönü temel hızımızla çarpıp cisme veriyoruz.

                // Bir sonraki rastgele yön değiştirme eyleminin ne zaman yapılacağını (şu anki zamana ekleyerek) hesaplıyoruz.
                nextWanderChangeTime = Time.time + Random.Range(wanderDirectionChangeMin, wanderDirectionChangeMax);
            }
            else // Eğer hedefe henüz ulaşamadıysa (yolculuk devam ediyorsa)...
            {
                // Hedefe doğru gitmesi gereken ideal hızı hesaplıyoruz.
                Vector2 targetVelocity = toTarget.normalized * returnToCenterSpeed;

                /* Vector2.Lerp (Lineer İnterpolasyon): Cismin şu anki hızını, hedef hızına aniden değil de,
                   0.18f oranında yumuşak bir şekilde (kavis çizerek) çevirmesini sağlar. Araba direksiyonunu kırmak gibidir. */
                rb.linearVelocity = Vector2.Lerp(rb.linearVelocity, targetVelocity, 0.18f);
            }
        }
        else if (Time.time >= nextWanderChangeTime) // Cisim merkezdeyse ve rastgele yön değiştirme zamanı (sayacı) dolduysa...
        {
            // Cismin şu anki gidiş yönünü alıyoruz. Eğer hızı çok düşükse (neredeyse duruyorsa) yeni rastgele bir yön seçiyoruz.
            Vector2 currentDirection = rb.linearVelocity.sqrMagnitude > 0.01f ? rb.linearVelocity.normalized : Random.insideUnitCircle.normalized;

            // Mevcut gidiş yönüne %45 oranında rastgele bir yön (titreme/sapma) ekliyoruz ki uzayda süzülüyormuş gibi davransın.
            Vector2 jitteredDirection = (currentDirection + Random.insideUnitCircle * 0.45f).normalized;
            rb.linearVelocity = jitteredDirection * baseMoveSpeed; // Yeni sapmalı yönü uygula.

            // Yön değiştirdik, bir sonraki yön değiştirme zamanı için sayacı baştan kuruyoruz.
            nextWanderChangeTime = Time.time + Random.Range(wanderDirectionChangeMin, wanderDirectionChangeMax);
        }

        /* MAKSİMUM HIZ KİLİDİ:
           Oyun motorlarındaki fiziksel çarpışmalar bazen iki nesneyi birbirine iter ve hızlarını sonsuza doğru katlayabilir.
           Eğer cismin o anki hızı (magnitude), belirlediğimiz maksimum sınırdan (maxLinearSpeed) büyükse... */
        if (rb.linearVelocity.magnitude > maxLinearSpeed)
        {
            // Hızın sadece "yönünü" koruyarak (.normalized), şiddetini bizim belirlediğimiz maksimum değere eşitliyoruz.
            rb.linearVelocity = rb.linearVelocity.normalized * maxLinearSpeed;
        }
    }
    void OnCollisionEnter2D(Collision2D collision)
    {
        /* Bu fonksiyon, engelin (Obstacle) üzerindeki çarpışma kutusu (Collider) 
           başka bir nesneye değdiği anda Unity tarafından otomatik olarak bir kez çalıştırılır. */

        /* OPTİMİZASYON (İPUCU 2): Eğer iki engel birbirine çarparsa, ikisinin de kodu aynı anda çalışır 
           ve üst üste iki efekt oluşur. Bunu önlemek için, çarptığımız nesnenin de bir 'Obstacle' olup olmadığına bakıyoruz. */
        Obstacle otherObstacle = collision.gameObject.GetComponent<Obstacle>();

        if (otherObstacle != null) // Eğer çarptığımız şey gerçekten başka bir engelse...
        {
            /* İkisinden sadece biri efekti üretsin diye bir kural koyuyoruz: "Kim daha hızlıysa efekti o üretsin!"
               Karşıdaki engelin hızı (magnitude), bizim hızımızdan büyükse... */
            if (otherObstacle.GetComponent<Rigidbody2D>().linearVelocity.magnitude > rb.linearVelocity.magnitude)
            {
                // "return" komutu, fonksiyonu burada anında sonlandırır. Aşağıdaki kodlar okunmaz.
                // Yani "Ben yavaşım, efekti üretme işini karşıdaki hızlı engele bırakıyorum" deyip çıkıyoruz.
                return;
            }
        }

        /* Çarpışmanın tam olarak hangi pikselde (noktada) gerçekleştiğini bulmamız lazım.
           collision.GetContact(0).point ifadesi, iki nesnenin birbirine temas ettiği İLK noktayı (X ve Y koordinatı olarak) bize verir. */
        Vector2 contactPoint = collision.GetContact(0).point;

        /* Instantiate fonksiyonu ile 'bounceEffectPrefab' isimli görsel efektimizi,
           tam temas noktasında (contactPoint) ve varsayılan/dümdüz bir açıyla (Quaternion.identity) sahneye yaratıyoruz.
           Oluşan bu yeni efekte 'bounceEffect' adını veriyoruz ki aşağıda ona müdahale edebilelim. */
        GameObject bounceEffect = Instantiate(bounceEffectPrefab, contactPoint, Quaternion.identity);

        /* DİNAMİK BOYUTLANDIRMA (İPUCU 1): Çarpışma ne kadar şiddetliyse efekt de o kadar büyük olsun istiyoruz.
           Bunun için engelin o anki doğrusal hızının büyüklüğünü (magnitude) bir değişkene alıyoruz. */
        float impactSpeed = rb.linearVelocity.magnitude;

        /* Hızı doğrudan boyut olarak kullanırsak çok devasa olabilir. Bu yüzden hızı 0.3f gibi bir oranla çarpıp küçültüyoruz.
           Mathf.Clamp ise çıkan sonucun çok küçük (0.5f'den az) veya çok büyük (2.5f'den fazla) olmasını engeller, sınır koyar. */
        float effectScale = Mathf.Clamp(impactSpeed * 0.3f, 0.5f, 2.5f);

        // Oluşturduğumuz efektin Transform ölçeğini (localScale), hesapladığımız bu 'effectScale' değerine göre ayarlıyoruz.
        bounceEffect.transform.localScale = new Vector3(effectScale, effectScale, 1f);

        /* Çıkan kıvılcım efektinin oyun sahnesini çöpe çevirmemesi ve bilgisayarı yormaması için,
           oluşturduktan tam 1 saniye (1f) sonra onu sahneden tamamen siliyoruz (Destroy). */
        Destroy(bounceEffect, 1f);
    }
    // Bu fonksiyon, Lazer scripti tarafından çağrıldığında engele "patla ve yok ol" emrini verir.
    public void DieByLaser()
    {
        /* Hatırlarsan bu kodda 'bounceEffectPrefab' isminde küçük bir kıvılcım efekti vardı. 
           Engel lazerle vurulduğunda da, tam olduğu pozisyonda ('transform.position') ve 
           varsayılan açıyla ('Quaternion.identity') bu efekti oluşturuyoruz.
           Bu, engele "patlama hissi" katacaktır. */
        GameObject explosionEffect = Instantiate(bounceEffectPrefab, transform.position, Quaternion.identity);

        // Oluşan kıvılcım efektini, oyun sahnesini yormaması için 1 saniye sonra siliyoruz.
        Destroy(explosionEffect, 1f);

        /* Görevini tamamlayan ve lazerle vurulan engel objesinin kendisini 
           anında sahneden yok ediyoruz (siliyoruz). */
        Destroy(gameObject);
    }
}