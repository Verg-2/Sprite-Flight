using UnityEngine;
/*Bu kod, Unity oyun motorunda bir oyuncu kontrolcüsü oluşturmak için kullanılan bir C# scriptidir.
  Bu script, oyuncunun fare girişlerini kontrol eder ve sol fare düğmesine basıldığında bir mesajı Unity Konsoluna yazdırır.*/
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class PlayerController : MonoBehaviour
{
    public float thrustForce = 1f; // Bu, oyuncunun hareket hızını kontrol eden bir değişkendir. Thrust, genellikle bir nesnenin hareketini artırmak için kullanılan bir kuvveti ifade eder.
    public float maxSpeed = 5f; // Bu, oyuncunun maksimum hareket hızını belirleyen bir değişkendir. Bu değeri aşan hızlarda hareket etmeye çalıştığında, oyuncunun hızı bu değere sınırlandırılır.
    private float elapsedTime = 0f; // Bu, oyuncunun hareket süresini takip etmek için kullanılan bir değişkendir. Elapsed time, genellikle bir olayın ne kadar süre boyunca gerçekleştiğini ölçmek için kullanılır.
    private float score = 0f; // Bu, oyuncunun skorunu takip etmek için kullanılan bir değişkendir. Skor, genellikle bir oyuncunun oyun içindeki başarılarını veya performansını ölçmek için kullanılan bir değerdir.
    public float scoreMultiplier = 1f; // Bu, oyuncunun skorunu artırmak için kullanılan bir çarpan değişkenidir. Skor çarpanı, oyuncunun kazandığı puanları belirli bir oranda artırmak için kullanılır.
    Rigidbody2D rb; // Rigidbody2D, Unity'de 2D fizik simülasyonu için kullanılan bir bileşendir. Bu değişken, oyuncu GameObject'inin Rigidbody2D bileşenine referans tutar.
    public UIDocument uiDocument; // Bu, Unity'nin UI Toolkit sistemini kullanarak oluşturulmuş bir kullanıcı arayüzü belgesine referans tutan bir değişkendir. UIDocument, UI öğelerini tanımlamak ve düzenlemek için kullanılan bir bileşendir.
    private Label scoreText; // Bu, oyuncunun skorunu göstermek için kullanılan bir UI Label bileşenine referans tutan bir değişkendir. Label, UI Toolkit'te metin içeren bir kullanıcı arayüzü öğesidir.
    private Button restartButton; // Bu, oyuncunun oyunu yeniden başlatmak için kullanabileceği bir UI Button bileşenine referans tutan bir değişkendir. Button, UI Toolkit'te kullanıcı etkileşimleri için kullanılan bir kullanıcı arayüzü öğesidir.
    public GameObject boosterFlame; // Bu, oyuncunun hareket ederken görünecek olan bir görsel efekti temsil eden bir GameObject'tir. Booster flame, genellikle bir nesnenin hareketini artırmak için kullanılan bir görsel efekt türüdür.
    public GameObject explosionEffect; // Bu, oyuncunun çarpıştığında görünecek olan bir görsel efekti temsil eden bir GameObject'tir. Explosion effect, genellikle bir nesnenin yok olması veya büyük bir etki yaratması durumunda kullanılan bir görsel efekt türüdür.
    [Header("Lazer Sistemi")]
    // Assets klasöründeki hazırladığımız o kırmızı lazer Prefab'ını bu boşluğa atacağız.
    public GameObject laserPrefab;

    // Geminin ucunda lazerlerin doğacağı tam noktayı temsil eden boş bir obje.
    public Transform laserSpawnPoint;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>(); // Bu satır, oyuncu GameObject'inin Rigidbody2D bileşenini alır ve rb değişkenine atar. Bu sayede, oyuncunun fiziksel hareketini kontrol etmek için Rigidbody2D özelliklerini kullanabilirsiniz. 
        scoreText = uiDocument.rootVisualElement.Q<Label>("ScoreLable");/*Bu satır, uiDocument içindeki kök görsel öğesinden (rootVisualElement) "ScoreLable" adında bir Label öğesi bulur ve scoreText değişkenine atar. Bu sayede, oyuncunun skorunu göstermek için bu Label öğesini kullanabilirsiniz. Q<Label>() yöntemi, belirli bir türdeki (bu durumda Label) bir görsel öğeyi sorgulamak için kullanılır.*/
        restartButton = uiDocument.rootVisualElement.Q<Button>("RestartButton");/*Bu satır, uiDocument içindeki kök görsel öğesinden (rootVisualElement) "RestartButton" adında bir Button öğesi bulur ve restartButton değişkenine atar. Bu sayede, oyuncunun oyunu yeniden başlatmak için bu Button öğesini kullanabilirsiniz. Q<Button>() yöntemi, belirli bir türdeki (bu durumda Button) bir görsel öğeyi sorgulamak için kullanılır.*/
        restartButton.style.display = DisplayStyle.None;/*Bu satır, restartButton adlı Button öğesinin görünürlüğünü kontrol eder. style.display özelliği, bir UI öğesinin nasıl görüntüleneceğini belirler. DisplayStyle.None olarak ayarlandığında, restartButton görünmez hale gelir ve kullanıcı tarafından erişilemez olur. Bu, genellikle oyuncunun oyunu yeniden başlatmak için bu düğmeye basmasını istemediğiniz durumlarda kullanılır.*/
        restartButton.clicked += ReloadScene;/*Bu satır, restartButton adlı Button öğesine bir tıklama olayı ekler. clicked olayı, kullanıcı bu düğmeye tıkladığında tetiklenir ve ReloadScene adlı fonksiyonu çağırır. Bu sayede, oyuncu bu düğmeye tıkladığında oyunu yeniden başlatmak için ReloadScene fonksiyonu çalışır.*/
    }

    // Update is called once per frame
    void Update()
    {
        elapsedTime += Time.deltaTime; // Bu satır, her karede elapsedTime değişkenine Time.deltaTime ekler. Time.deltaTime, bir önceki kare ile şu anki kare arasındaki süreyi temsil eder ve bu sayede elapsedTime, oyuncunun hareket süresini doğru bir şekilde takip eder.
        score = Mathf.FloorToInt(elapsedTime * scoreMultiplier);/*Bu satır, oyuncunun skorunu hesaplar. Skor, elapsedTime (hareket süresi) ile scoreMultiplier (skor çarpanı) çarpılarak hesaplanır ve ardından Mathf.FloorToInt() fonksiyonu kullanılarak tam sayıya yuvarlanır. Bu, oyuncunun hareket süresine bağlı olarak artan bir skor sağlar ve scoreMultiplier ile bu artışı kontrol etmenize olanak tanır.*/
        Debug.Log("Skor: " + score);/*Bu satır, Unity Konsoluna oyuncunun mevcut skorunu yazdırır. Bu, oyuncunun skorunu test etmek ve takip etmek için kullanılır. Skor, "Skor: " ifadesiyle birlikte yazdırılır, böylece konsolda skorun ne olduğunu kolayca görebilirsiniz.*/
        scoreText.text = "Skor: " + score;/*Bu satır, scoreText adlı Label bileşeninin metin özelliğini günceller. Label, oyuncunun skorunu göstermek için kullanılır ve bu satır sayesinde her karede skorun güncel değeri ekranda görüntülenir. Skor, "Skor: " ifadesiyle birlikte gösterilir, böylece oyuncu skorunu kolayca görebilir.*/
        /*Bu, sol fare düğmesinin şu anda basılı olup olmadığını kontrol eder.
                      Debug.Log() fonksiyonu , Unity'nin Konsol penceresine bir mesaj gönderir ve bu mesajı test amaçlı kullanabilirsiniz.*/
        if (Mouse.current.leftButton.isPressed)
        {
            /*Mouse.current.position.ReadValue() ifadesi, fare imlecinin ekran üzerindeki mevcut konumunu okur ve bir Vector3 türünde döndürür.*/
            /*Bu konum, genellikle ekran koordinatları olarak ifade edilir ve x, y, z bileşenlerini içerir.*/
            // Debug.Log() fonksiyonu, Unity'nin Konsol penceresine bir mesaj gönderir. Bu mesaj, "Fare çalışıyor" ifadesi ve fare konumunu içerir.*/
            Vector3 mousePos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());

            // EKLENEN DÜZELTME: 2D düzlemde doğru yönü bulmak için kameranın Z derinliğini sıfırlıyoruz.
            mousePos.z = 0f;

            Debug.Log("Fare çalışıyor" + mousePos);
            /*Oyuncu GameObject'inin konumu ile fare konumu arasındaki yön vektörünü hesaplayarak ve ardından Oyuncu GameObject'inin transform.up özelliğini bu yöne ayarlayarak yapacaksınız.
                             Unity'de, `transform.up` bir GameObject'in 2 boyutlu uzayda hangi yöne baktığını kontrol eder; bu, yerel Y ekseni yönüdür.
                            `transform.up = direction` olarak ayarladığınızda , 
                              Unity'ye GameObject'i yukarı ekseni bu yön vektörüne doğru bakacak şekilde döndürmesini söylüyorsunuz.*/
            Vector2 direction = (mousePos - transform.position).normalized;/*Bu satır, oyuncu GameObject'inin konumu ile fare konumu arasındaki yön vektörünü hesaplar. Bu, fare konumundan oyuncu konumunu çıkararak yapılır ve ardından normalize edilerek birim vektör haline getirilir. Bu, sadece yön bilgisini içerir ve büyüklüğü 1'dir.*/
            transform.up = direction;
            rb.AddForce(direction * thrustForce);/*Bu satır, oyuncu GameObject'ine bir kuvvet uygular. Kuvvetin yönü, fare konumu ile oyuncu konumu arasındaki yön vektörüdür ve büyüklüğü thrustForce değişkeniyle çarpılır. Bu, oyuncunun fareye doğru hareket etmesini sağlar.*/

            if (rb.linearVelocity.magnitude > maxSpeed)/*Bu satır, oyuncu GameObject'inin mevcut hızının (rb.velocity.magnitude) maxSpeed değişkenini aşıp aşmadığını kontrol eder. Eğer hız maxSpeed'i aşarsa, oyuncunun hızı maxSpeed'e sınırlandırılır.*/
            {
                rb.linearVelocity = rb.linearVelocity.normalized * maxSpeed;/*Bu satır, oyuncu GameObject'inin hızını maxSpeed'e sınırlandırır. rb.velocity.normalized ifadesi, mevcut hız vektörünün yönünü koruyarak büyüklüğünü 1 yapar ve ardından maxSpeed ile çarpılarak yeni bir hız vektörü oluşturulur. Bu, oyuncunun hızını maxSpeed'e sınırlandırır ancak hareket yönünü değiştirmez.*/
            }
        }

        // DÜZELTME: BoosterFlame açma/kapama mantığı isPressed bloğunun dışına çıkarıldı.
        if (Mouse.current.leftButton.wasPressedThisFrame)/*Bu satır, sol fare düğmesinin bu karede (bu güncelleme döngüsünde) basılıp basılmadığını kontrol eder. Eğer düğme bu karede basıldıysa, boosterFlame GameObject'ini etkinleştirir (görünür hale getirir). Bu, oyuncunun hareket ederken görünecek olan bir görsel efekti temsil eder.*/
        { boosterFlame.SetActive(true); }/*Bu satır, sol fare düğmesinin bu karede (bu güncelleme döngüsünde) basılıp basılmadığını kontrol eder. Eğer düğme bu karede basıldıysa, boosterFlame GameObject'ini etkinleştirir (görünür hale getirir). Bu, oyuncunun hareket ederken görünecek olan bir görsel efekti temsil eder.*/
        else if (Mouse.current.leftButton.wasReleasedThisFrame)/*Bu satır, sol fare düğmesinin bu karede (bu güncelleme döngüsünde) bırakılıp bırakılmadığını kontrol eder. Eğer düğme bu karede bırakıldıysa, boosterFlame GameObject'ini devre dışı bırakır (görünmez hale getirir). Bu, oyuncunun hareket etmeyi bıraktığında görsel efekti kapatır.*/
        {
            boosterFlame.SetActive(false);/*Bu satır, sol fare düğmesinin bu karede bırakılıp bırakılmadığını kontrol eder. Eğer düğme bu karede bırakıldıysa, boosterFlame GameObject'ini devre dışı bırakır (görünmez hale getirir). Bu, oyuncunun hareket etmeyi bıraktığında görsel efekti kapatır.*/
        }
        /* ATEŞ ETME (LAZER) SİSTEMİ:
           Aşağıdaki kod, farenin SAĞ tuşuna ('rightButton') tam tıklandığı 
           O İLK KAREDE ('wasPressedThisFrame') bir kez çalışır. */
        if (Mouse.current.rightButton.wasPressedThisFrame)
        {
            /* GÜVENLİK KONTROLÜ: Eğer Unity Inspector'da lazer Prefab'ını 
               veya lazerin doğacağı noktayı (SpawnPoint) atamayı unuttuysak, 
               kodun hata verip oyunu çökertmemesi için 'return' diyerek fonksiyondan çıkıyoruz. */
            if (laserPrefab == null || laserSpawnPoint == null)
            {
                // Unity konsoluna neden ateş edemediğimizi yazıp uyarı veriyoruz.
                Debug.LogWarning("Lazer Prefab veya SpawnPoint Inspector'da atanmadı!");
                return;
            }

            /* Instatiate ile 'laserPrefab' isimli lazer görselimizi, 
               geminin tam ucundaki noktada ('laserSpawnPoint.position') 
               ve geminin o anki açısıyla ('transform.rotation') sahneye fırlatıyoruz. 
               Geminin açısını vermemiz çok önemli, yoksa lazer hep yukarı gider. */
            Instantiate(laserPrefab, laserSpawnPoint.position, transform.rotation);
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        /*Bu, oyuncu GameObject'i başka bir nesneyle çarpıştığında tetiklenen bir Unity olay fonksiyonudur. 
          Bu fonksiyon, çarpışmanın gerçekleştiği nesnenin bilgilerini içeren Collision2D türünde bir parametre alır.*/

        // --- EKLENEN KAMERA SARSINTISI KODU ---
        /* Gemi patlamadan hemen önce, sahnemizdeki tek CameraShake scriptine (Instance) ulaşıyoruz.
           'Shake' fonksiyonunu, 0.6 saniye süre ve 0.4 şiddetiyle sarsacak şekilde çağırıyoruz. 
           Gemi patlarken o şiddeti hissetmeliyiz! */
        if (CameraShake.Instance != null) { CameraShake.Instance.Shake(0.6f, 0.4f); }
        // ------------------------------------

        Destroy(gameObject);/*Bu satır, oyuncu GameObject'ini sahneden kaldırır. Bu, genellikle oyuncunun bir engel veya düşmanla çarpıştığında ölmesi veya oyunun sona ermesi durumunda kullanılır.*/

        Debug.Log("Çarptık");/*Bu satır, Unity Konsoluna "Çarptık" mesajını yazdırır. Bu, oyuncu GameObject'inin başka bir nesneyle çarpıştığını test etmek için kullanılır.*/

        Instantiate(explosionEffect, transform.position, transform.rotation);/*Bu satır, explosionEffect adlı bir görsel efekti sahneye ekler. Bu efekt, oyuncu GameObject'inin konumunda ve rotasyonunda oluşturulur. Bu, oyuncunun çarpıştığında görünecek olan bir görsel efekti temsil eder.*/

        restartButton.style.display = DisplayStyle.Flex;/*Bu satır, restartButton adlı Button öğesinin görünürlüğünü kontrol eder. style.display özelliği, bir UI öğesinin nasıl görüntüleneceğini belirler. DisplayStyle.Flex olarak ayarlandığında, restartButton görünür hale gelir ve kullanıcı tarafından erişilebilir olur. Bu, genellikle oyuncunun oyunu yeniden başlatmak için bu düğmeye basmasını istediğiniz durumlarda kullanılır.*/
    }
    void ReloadScene()
    {
        /*Bu, oyunu yeniden başlatmak için kullanılan bir fonksiyondur. Bu fonksiyon, genellikle restartButton adlı Button öğesine tıklandığında çağrılır ve oyunu baştan yükler.*/
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);/*Bu satır, mevcut aktif sahnenin adını alır ve bu sahneyi yeniden yükler. Bu, oyunu baştan başlatmak için kullanılır. SceneManager, UnityEngine.SceneManagement ad alanında bulunan bir sınıftır ve sahne yönetimi işlemleri için kullanılır.*/
    }
}