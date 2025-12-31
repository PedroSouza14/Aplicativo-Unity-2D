
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public static UIManager instance;
    public Text scoreText;
    public Text livesText;

    void Awake()
    {
        instance = this;
    }

    public void UpdateScore(int score)
    {
        scoreText.text = "Pontos: " + score;
    }

    public void UpdateLives(int lives)
    {
        livesText.text = "Vidas: " + lives;
    }
}
