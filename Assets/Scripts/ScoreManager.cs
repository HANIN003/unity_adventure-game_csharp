using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance;
    [SerializeField]
    private int gemsRequired = 3;
    
    private int score = 0;

    [SerializeField]
    private GameObject winText;

    [SerializeField]
    private TextMeshProUGUI scoreText;

    private void Awake()
    {
        Instance = this;

        scoreText.text = "Gems Collected: 0 / " + gemsRequired;
    }

    public void AddPoint()
    {
        score++;
        scoreText.text = "Gems Collected: " + score + " / " + gemsRequired;

        Debug.Log("Score: " + score);
        
        if (score >= gemsRequired)
        {
            Debug.Log("All gems collected! You win!");
            winText.SetActive(true);
        }
    }

}
