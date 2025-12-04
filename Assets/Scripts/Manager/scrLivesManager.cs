using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

/// <summary>
/// scrLivesManager controla la vida del jugador, la puntuación, los cupones y la pantalla de Game Over.
/// Maneja la lógica de mostrar/ocultar HUD, overlay de cupón y el texto final con score.
/// </summary>
public class scrLivesManager : MonoBehaviour
{
    public List<Image> lifeImages; // Lista de imágenes que representan las vidas
    public Image gameOverImage; // Imagen de Game Over normal
    public Image gameOverCouponImage; // Imagen de Game Over si recogiste un cupón
    public Image couponImage; // Imagen del cupón en el HUD
    public GameObject couponOverlay; // Imagen semi-transparente del cupón
    public TextMeshProUGUI couponText; // Texto sobre el cupón
    public TextMeshProUGUI finalScoreText; // Texto final que aparece tras pulsar overlay
    public string finalScoreMessage = "YOU WIN!\nCongratulations!\nShow this to your waiter to claim your prize.\nScore: "; // Texto editable

    private scrGameManager gameManager; // Referencia al GameManager
    public TextMeshProUGUI gameOverText; // Texto del mensaje GameOver
    private bool hasCoupon = false; // Verifica si el jugador recogió al menos un cupón

    // Canvas
    public GameObject lifeCanvas;
    public GameObject scoreCanvas;

    /// <summary>
    /// Inicializa variables, oculta HUD y textos al iniciar la escena.
    /// </summary>
    void Start()
    {
        hasCoupon = false;
        gameManager = scrGameManager.Instance;
        UpdateLivesUI();

        if (gameOverImage != null) gameOverImage.enabled = false;
        if (gameOverCouponImage != null) gameOverCouponImage.enabled = false;
        if (couponImage != null) couponImage.gameObject.SetActive(false);
        if (couponOverlay != null) couponOverlay.SetActive(false);
        if (finalScoreText != null) finalScoreText.gameObject.SetActive(false);
        if (couponText != null) couponText.gameObject.SetActive(false);
    }

    /// <summary>
    /// Detecta clic del jugador para ocultar el overlay del cupón y mostrar el score final.
    /// </summary>
    void Update()
    {
        if (Time.timeScale == 0 && hasCoupon && Input.GetMouseButtonDown(0))
        {
            HideCouponOverlayAndText();
        }
    }

    /// <summary>
    /// Oculta el overlay y el texto del cupón y activa el texto final con la puntuación.
    /// </summary>
    private void HideCouponOverlayAndText()
    {
        if (couponOverlay != null) couponOverlay.SetActive(false);
        if (couponText != null) couponText.gameObject.SetActive(false);
        if (couponImage != null) couponImage.gameObject.SetActive(true);

        if (finalScoreText != null)
        {
            finalScoreText.gameObject.SetActive(true);
            finalScoreText.text = finalScoreMessage + gameManager.score.ToString();
        }
    }

    /// <summary>
    /// Actualiza la UI de vidas según la cantidad de vidas actuales.
    /// </summary>
    public void UpdateLivesUI()
    {
        for (int i = 0; i < lifeImages.Count; i++)
        {
            lifeImages[i].enabled = (i < gameManager.lives);
        }
    }

    /// <summary>
    /// Disminuye una vida y actualiza la UI. Si no quedan vidas, muestra Game Over.
    /// </summary>
    public void LoseLife()
    {
        if (gameManager.lives > 0)
        {
            gameManager.lives--;
            UpdateLivesUI();
        }
        if (gameManager.lives <= 0)
        {
            ShowGameOverMessage();
        }
    }

    /// <summary>
    /// Muestra la pantalla de Game Over dependiendo si el jugador tenía cupón o no.
    /// </summary>
    private void ShowGameOverMessage()
    {
        if (lifeCanvas != null) lifeCanvas.SetActive(false);
        if (scoreCanvas != null) scoreCanvas.SetActive(false);

        if (hasCoupon)
        {
            if (gameOverCouponImage != null)
            {
                gameOverCouponImage.gameObject.SetActive(true);
                gameOverCouponImage.enabled = true;
                gameOverCouponImage.color = new Color(1, 1, 1, 1);
            }
            ShowCouponOverlay();
            if (gameOverText != null) gameOverText.gameObject.SetActive(false);
        }
        else
        {
            if (gameOverImage != null)
            {
                gameOverImage.gameObject.SetActive(true);
                gameOverImage.enabled = true;
                gameOverImage.color = new Color(1, 1, 1, 1);
            }
            if (gameOverText != null)
            {
                gameOverText.text = $"Game Over! Final Score: {gameManager.score}";
                gameOverText.gameObject.SetActive(true);
            }
        }

        Canvas.ForceUpdateCanvases();
        Time.timeScale = 0;
    }

    /// <summary>
    /// Marca que el jugador ha recogido un cupón y activa su icono en el HUD.
    /// </summary>
    public void ShowCoupon()
    {
        if (couponImage != null) couponImage.gameObject.SetActive(true);
        hasCoupon = true;
    }

    /// <summary>
    /// Muestra el overlay y el texto del cupón.
    /// </summary>
    private void ShowCouponOverlay()
    {
        if (couponOverlay != null) couponOverlay.SetActive(true);
        if (couponText != null)
        {
            couponText.text = $"Game Over!\nFinal Score: {gameManager.score}\n\nTap to unlock your GIFT!\n\nTake a screenshot to show it to one of our waiters!";
            couponText.gameObject.SetActive(true);
        }
    }

    /// <summary>
    /// Oculta el overlay y el texto del cupón.
    /// </summary>
    public void ResetCouponOverlay()
    {
        if (couponOverlay != null) couponOverlay.SetActive(false);
        if (couponText != null) couponText.gameObject.SetActive(false);
    }

    /// <summary>
    /// Reinicia todo el estado de vidas, HUD, cupones y textos al iniciar nueva partida.
    /// </summary>
    public void ResetLivesState()
    {
        hasCoupon = false;
        Time.timeScale = 1f;

        if (lifeCanvas != null) lifeCanvas.SetActive(true);
        if (scoreCanvas != null) scoreCanvas.SetActive(true);
        if (gameOverImage != null) gameOverImage.enabled = false;
        if (gameOverCouponImage != null) gameOverCouponImage.enabled = false;
        if (couponOverlay != null) couponOverlay.SetActive(false);
        if (couponText != null) couponText.gameObject.SetActive(false);
        if (couponImage != null) couponImage.gameObject.SetActive(false);
        if (finalScoreText != null) finalScoreText.gameObject.SetActive(false);

        UpdateLivesUI();
    }
}
