using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;

public class PlayerController : MonoBehaviour
{
    public float speed = 10f;
    public TextMeshProUGUI scoreText;   // Ekrandaki skor yazısı
    public GameObject winText;          // "Oyunu Tamamladınız!" yazısı (sadece son seviyede)
    public float fallLimit = -5f;       // Top bu yüksekliğin altına düşerse seviye yeniden başlar

    private Rigidbody rb;
    private Vector2 input;

    private static int score = 0;       // static: sahne değişse de değer korunur
    private int levelStartScore;        // Seviye başındaki skor (düşünce buna dönülür)
    private int collectedInLevel = 0;   // Bu seviyede toplanan nesne sayısı
    private int totalPickups;           // Bu seviyedeki toplam nesne sayısı
    private bool levelFinished = false;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        // Oyun ilk seviyeden başlıyorsa skoru sıfırla
        if (SceneManager.GetActiveScene().buildIndex == 0)
            score = 0;

        levelStartScore = score;

        // Sahnede "PickUp" etiketli kaç obje olduğunu say
        totalPickups = GameObject.FindGameObjectsWithTag("PickUp").Length;

        if (winText != null)
            winText.SetActive(false);

        UpdateScoreText();
    }

    void Update()
    {
        input = Vector2.zero;
        Keyboard kb = Keyboard.current;
        if (kb != null)
        {
            if (kb.wKey.isPressed || kb.upArrowKey.isPressed)    input.y += 1;
            if (kb.sKey.isPressed || kb.downArrowKey.isPressed)  input.y -= 1;
            if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) input.x += 1;
            if (kb.aKey.isPressed || kb.leftArrowKey.isPressed)  input.x -= 1;
        }

        // Platformdan düştüyse seviyeyi yeniden başlat
        if (transform.position.y < fallLimit)
            RestartLevel();
    }

    void FixedUpdate()
    {
        if (levelFinished) return;   // Seviye bittiyse hareket etme

        Vector3 movement = new Vector3(input.x, 0f, input.y);
        rb.AddForce(movement * speed);
    }

    void OnTriggerEnter(Collider other)
    {
        if (levelFinished) return;

        if (other.CompareTag("PickUp"))
        {
            other.gameObject.SetActive(false);
            score++;
            collectedInLevel++;
            UpdateScoreText();

            // Bu seviyedeki tüm nesneler toplandı mı?
            if (collectedInLevel >= totalPickups)
                LevelComplete();
        }
    }

    void LevelComplete()
    {
        levelFinished = true;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        int nextIndex = SceneManager.GetActiveScene().buildIndex + 1;

        if (nextIndex < SceneManager.sceneCountInBuildSettings)
        {
            // Sonraki seviye var: 1 saniye bekle, sonra geç
            Invoke(nameof(LoadNextLevel), 1f);
        }
        else
        {
            // Son seviyeydi: kazanma mesajını göster
            if (winText != null)
                winText.SetActive(true);
        }
    }

    void LoadNextLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

    void RestartLevel()
    {
        score = levelStartScore;   // Bu seviyede toplananları geri al
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    void UpdateScoreText()
    {
        scoreText.text = "Skor: " + score;
    }
}