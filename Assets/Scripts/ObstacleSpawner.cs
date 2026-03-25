using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    [Header("Üretim Ayarlarý")]
    // Üretilecek olan altýgen engelin Prefab dosyasý. (Assets klasöründeki mavi küplü dosya)
    public GameObject obstaclePrefab;

    // Engellerin kaç saniyede bir üretileceðini belirler. Baþlangýçta 2 saniyede bir çýksýn.
    public float spawnInterval = 2f;

    // Oyun zorlaþtýkça üretim süresinin inebileceði en düþük süre (çok hýzlý çýkýp oyunu imkansýz yapmasýnlar diye bir sýnýr).
    public float minSpawnInterval = 0.5f;

    // Her üretimden sonra üretim süresinin ne kadar kýsalacaðý (Zorluk artýþý çarpaný).
    // 0.98 demek, her seferinde süre %2 kýsalacak demektir.
    public float difficultyMultiplier = 0.98f;

    // Bir sonraki engelin tam olarak oyunun kaçýncý saniyesinde üretileceðini takip eden zamanlayýcý.
    private float nextSpawnTime;

    void Update()
    {
        // Zamanlayýcý kontrolü: Eðer oyunun o anki zamaný (Time.time), belirlediðimiz hedef zamaný (nextSpawnTime) geçtiyse...
        if (Time.time >= nextSpawnTime)
        {
            // Yeni bir engel üretmek için aþaðýdaki fonksiyonu çaðýr!
            SpawnObstacle();

            // Bir sonraki üretim zamanýný ayarla (Þu anki zaman + bekleme süresi).
            nextSpawnTime = Time.time + spawnInterval;

            // Oyunu giderek zorlaþtýrmak için bekleme süresini (spawnInterval) biraz kýsalt.
            // Mathf.Max kullanarak, çýkan sonucun asla 'minSpawnInterval' (0.5) deðerinden daha küçük olmamasýný garanti altýna alýyoruz.
            spawnInterval = Mathf.Max(spawnInterval * difficultyMultiplier, minSpawnInterval);
        }
    }

    void SpawnObstacle()
    {
        /* Ekranýn sýnýrlarýný (dünya koordinatlarý olarak) ana kameradan alýyoruz.
           Daha önce sarmalama (wrapping) yaparken kullandýðýmýz mantýðýn aynýsý. */
        Vector3 minWorld = Camera.main.ViewportToWorldPoint(new Vector3(0f, 0f, 0f));
        Vector3 maxWorld = Camera.main.ViewportToWorldPoint(new Vector3(1f, 1f, 0f));

        // Engelin doðacaðý pozisyonu (X ve Y) tutacak boþ bir deðiþken oluþturuyoruz.
        Vector2 spawnPosition = Vector2.zero;

        /* Engeller hep ayný yerden gelmesin diye 0 ile 4 arasýnda rastgele bir tam sayý seçiyoruz.
           (0: Üst, 1: Alt, 2: Sol, 3: Sað kenarý temsil edecek) */
        // ... (yukarýsý ayný)
        int edge = Random.Range(0, 4);

        // DÜZELTME: Engeller ekranýn dýþýnda deðil, hemen iç kenarýnda doðsun ki sýkýþmasýnlar.
        float offset = 0.5f;

        if (edge == 0) // ÜST kenar
        {
            spawnPosition.x = Random.Range(minWorld.x + offset, maxWorld.x - offset);
            spawnPosition.y = maxWorld.y - offset; // +1f yerine -offset yaptýk (içeri aldýk)
        }
        else if (edge == 1) // ALT kenar
        {
            spawnPosition.x = Random.Range(minWorld.x + offset, maxWorld.x - offset);
            spawnPosition.y = minWorld.y + offset;
        }
        else if (edge == 2) // SOL kenar
        {
            spawnPosition.x = minWorld.x + offset;
            spawnPosition.y = Random.Range(minWorld.y + offset, maxWorld.y - offset);
        }
        else if (edge == 3) // SAÐ kenar
        {
            spawnPosition.x = maxWorld.x - offset;
            spawnPosition.y = Random.Range(minWorld.y + offset, maxWorld.y - offset);
        }

        Instantiate(obstaclePrefab, spawnPosition, Quaternion.identity);
    }
    /* Sonuç: Belirlediðimiz bu rastgele kenar noktasýnda (spawnPosition), 
       engel Prefab'ýmýzý (obstaclePrefab) dümdüz bir açýyla (Quaternion.identity) sahneye yarat (Instantiate). */

}