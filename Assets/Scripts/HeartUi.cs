using UnityEngine;
using UnityEngine.UI;

public class HeartUi : MonoBehaviour
{
    public int currentHeart;    
    private Image[] hearts;

    [SerializeField] private Sprite fullHeart;
    [SerializeField] private Sprite emptyHeart;

    private GameManager gameManager;    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameManager = FindAnyObjectByType<GameManager>();
        hearts = GetComponentsInChildren<Image>();
        currentHeart = hearts.Length;
        UpdateHearts();
    }

    // Update is called once per frame
    void Update()
    {

    }
    private void UpdateHearts()
    {
        for (int i = 0; i < hearts.Length; i++)
        {
            if (i < currentHeart)
            {
                hearts[i].sprite = fullHeart;
            }
            else
            {
                hearts[i].sprite = emptyHeart;
            }
        }
    }
    public void TakeDame() 
    {
        currentHeart--;
        UpdateHearts();
        if (currentHeart <= 0)
        {
            gameManager.GameOver();
        }
    }
}
