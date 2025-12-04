//Script atado a el canvas de Playing para mostrar puntuacion

using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class scrScoreDisplay : MonoBehaviour
{
    public TextMeshProUGUI scoreText; // Arrastra el Text del Canvas aquí
    public scrGameManager gameManager; // Arrastra el GameManager aquí

    void Update()
    {
        if (gameManager != null && scoreText != null)//Si tenemos gameManager y textMesh
        {
            scoreText.text = "Score: " + scrGameManager.Instance.score; //Actualiza el score en tiempo real
        }
    }
}