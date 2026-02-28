using UnityEngine;

public class PlayerCollision : MonoBehaviour
{
    private GameManager gameManager;
    private AudioManager audioManager;
    private HeartUi heartUi;
    private void Awake()
    {
        gameManager = FindAnyObjectByType<GameManager>();
        audioManager = FindAnyObjectByType<AudioManager>();
        heartUi = FindAnyObjectByType<HeartUi>();
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Coin"))
        {
            Destroy(collision.gameObject);
            gameManager.AddScore(1);
            audioManager.PlayCoinSound();
        }
        else if (collision.CompareTag("Enemy"))
        {
            heartUi.TakeDame();
        }
        else if (collision.CompareTag("Trap"))
        {
            heartUi.TakeDame();
        }
        else if (collision.CompareTag("Key"))
        {
            gameManager.GameWin();
            Destroy(collision.gameObject);
        }
        else if (collision.CompareTag("water"))
        {
            gameManager.GameOver();
        }
    }
}
