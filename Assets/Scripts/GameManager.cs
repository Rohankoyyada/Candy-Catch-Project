using TMPro.Examples;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
   public static GameManager instance;

    int score = 0;

    bool gameOver=false;

    public Text scoreText;

    int lives = 3;

    public GameObject LivesHolder;

    public GameObject gameOverPanel;
   private void Awake()
    {
        instance = this;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void IncrementScore()
    {
        if (!gameOver)
        {
            score++;
            scoreText.text = score.ToString();
            // print(score);
        }
    }
    public void DecrementLife()
    {
        if(lives > 0)
        {
            lives--;
            print(lives);

            LivesHolder.transform.GetChild(lives).gameObject.SetActive(false);
        }
         if(lives <= 0)
        {
            gameOver = true;
          
            GameOver();

        }
    }
    public void GameOver()
    {
        CandySpawner.instance.StopSpawingCandies();

        GameObject.Find("Player").GetComponent<PlayerController>().canMove = false;
        gameOverPanel.SetActive(true);

        print("GameOver");


    }
}
