using TMPro;
using UnityEngine;

public class ScoreController : MonoBehaviour
{
    [SerializeField] private Transform playerTransform;
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private float hightScore;
    [SerializeField] private float currentScore;

    void Start()
    {
        hightScore = PreferencesService.GetMaxScore();
    }
    void Update()
    {
        currentScore = playerTransform.transform.position.y;
        if (currentScore > hightScore)
        {
            PreferencesService.SetMaxScore(currentScore);
            hightScore = currentScore;
        }
        UpdateScore();
    }

    private void UpdateScore()
    {
        scoreText.text = $"{((int)hightScore).ToString()}m";
    }
}
