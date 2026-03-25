using UnityEngine;

/* DOÐRU YER BURASI: Bu komut, bu Lazer scripti hangi objeye eklenmiþse (Lazer Prefab'ý), 
   Unity'ye o objenin mutlaka bir Rigidbody2D bileþenine ihtiyaç duyduðunu söyler. Sýnýfýn üstünde olmalýdýr. */
[RequireComponent(typeof(Rigidbody2D))]
public class Laser : MonoBehaviour
{
    // Lazerin fýrlatýldýðýnda ne kadar hýzlý gideceðini belirleyen deðiþken.
    public float laserSpeed = 10f;

    // Lazerin, bir engele çarpmazsa, oyun sahnesini çöpe çevirmemesi için kaç saniye yaþayacaðýný tutan zamanlayýcý.
    public float lifetime = 2.5f;

    Rigidbody2D rb;

    void Start()
    {
        // Lazer objesinin üzerindeki Rigidbody2D bileþenini alýp 'rb' deðiþkenine atýyoruz.
        rb = GetComponent<Rigidbody2D>();

        /* GÜVENLÝK AYARI: Lazerin yerçekiminden etkilenip aþaðý düþmemesi için 
           Rigidbody2D'deki Gravity Scale özelliðini tamamen kapatýyoruz (0f yapýyoruz). */
        rb.gravityScale = 0f;

        /* DÝNAMÝK YOK ETME: Lazer fýrlatýldýðý an, Unity'ye "Bu objeyi tam 'lifetime' (2.5) saniye sonra sil" 
           emrini veriyoruz. Böylece bir yere çarpmasa bile lazerler birikip oyunu yavaþlatmaz. */
        Destroy(gameObject, lifetime);
    }

    void FixedUpdate()
    {
        /* Lazerin ileri (kendi baktýðý yukarý ekseni - 'transform.up') yönde gitmesini saðlayan fizik iþlemi.
           Lazerin hýzýný ('laserSpeed'), fizik güncellenme süresiyle ('Time.fixedDeltaTime') çarpýp 
           Rigidbody2D'nin pozisyonuna ekleyerek yumuþak bir hareket saðlýyoruz. */
        rb.MovePosition(rb.position + (Vector2)transform.up * laserSpeed * Time.fixedDeltaTime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        /* Hatýrlarsan AÞAMA 1'de Collider'da 'Is Trigger' kutucuðunu iþaretlemiþtik. 
           Bu sayede lazer bir engele deðdiðinde bu fonksiyon çalýþýr. 
           'other' parametresi, çarptýðýmýz nesnenin bilgilerini taþýr. */

        // Eðer çarptýðýmýz nesne 'Obstacle' (Engel) scriptine sahipse...
        if (other.GetComponent<Obstacle>() != null)
        {
            /* Çarptýðýmýz engele (altýgene) müdahale ediyoruz. 
               Engel scriptinin içine (bir sonraki aþamada) 'DieByLaser' isminde bir fonksiyon ekleyeceðiz.
               Bu komutla engele "Lazerle vuruldun, patlama efektini çýkar ve kendini sil" emrini veriyoruz. */
            other.GetComponent<Obstacle>().DieByLaser();

            /* Lazer, engele deðdiðine göre görevini tamamlamýþtýr. 
               Lazer objesinin kendisini anýnda oyun sahnesinden yok ediyoruz. */
            Destroy(gameObject);
        }
    }
}