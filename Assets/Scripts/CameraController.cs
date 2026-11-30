using UnityEngine;

public class CameraController : MonoBehaviour
{
    public GameObject player;   // Takip edilecek obje (Player)
    private Vector3 offset;     // Kamera ile top arasındaki mesafe

    void Start()
    {
        // Başlangıçtaki mesafeyi hesapla ve sakla
        offset = transform.position - player.transform.position;
    }

    void LateUpdate()
    {
        // Top hareket ettikten sonra kamerayı aynı mesafede tut
        transform.position = player.transform.position + offset;
    }
}