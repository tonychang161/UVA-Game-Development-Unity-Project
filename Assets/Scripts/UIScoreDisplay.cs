using TMPro;
using UnityEngine;

public class UIScoreDisplay : MonoBehaviour
{
    public TextMeshProUGUI scoreText;

    void Update()
    {
        if (LogicManager.Instance != null)
        {
            scoreText.text = "Score: " + LogicManager.Instance.score;
        }
    }
}
