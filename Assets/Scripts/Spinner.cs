using UnityEngine;

public class Spinner : MonoBehaviour
{
    public float speed = 60f;   // Saniyede kaç derece dönecek

    void Update()
    {
        // Sadece Y ekseninde (yatay olarak) döndür
        transform.Rotate(0f, speed * Time.deltaTime, 0f);
    }
}