//Para poder ver el score final en la pantalla final al conseguir el premio
using UnityEngine;
using TMPro;

public class scrFinalScoreDisplay : MonoBehaviour
{
    public TextMeshProUGUI finalScoreText; // Asigna tu texto final desde el Canvas
    [TextArea(2, 4)]
    public string baseMessage = ""; // Texto editable en el Inspector

    void OnEnable()
    {
        // Cada vez que el objeto se active, actualiza el texto
        if (finalScoreText != null)
        {
            int finalScore = scrGameManager.Instance != null ? scrGameManager.Instance.score : 0;
            finalScoreText.text = baseMessage + finalScore.ToString();
        }
    }
}
