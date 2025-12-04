////Intermediario entre botones y Game Manager para que no se borre el gameobject
///cuando renovamos escena hacia el menu principal porque se duplica 
///se borra una y no la detectan los botones
///Script asociado a todos los botones del juego para modificar facil con onClic event
using UnityEngine;

public class ButtonHandler : MonoBehaviour
{
    
    public void OnPlayButtonClicked()
    {
        scrGameManager.Instance.LoadPlayingScene();
    }

    public void OnGuideButtonClicked()
    {
        scrGameManager.Instance.LoadGuideScene();
    }

    public void OnRestaurantMenuButtonClicked()
    {
        scrGameManager.Instance.LoadRestaurantMenuScene();
    }
    public void OnMainMenuButtonClicked()
    {
        scrGameManager.Instance.LoadMainMenuScene();
    }
    public void OnTutorialButtonClicked()
    {
        scrGameManager.Instance.LoadTutorialScene();

    }
    public void OnNext1Clicked()
    {
        scrGameManager.Instance.LoadCoffeeDrinksScene();
    }
    public void OnNext2Clicked()
    {
        scrGameManager.Instance.LoadCoffeeScene();
    }
    public void OnNext3Clicked()
    {
        scrGameManager.Instance.LoadDessertsScene();
    }
    public void OnNext4Clicked()
    {
        scrGameManager.Instance.LoadSnapsScene();
    }
    public void OnNext5Clicked()
    {
        scrGameManager.Instance.LoadMerchScene();
    }
    public void OnNext6Clicked()
    {
        scrGameManager.Instance.LoadMoraKnivScene();
    }
    public void OnInGameBackClicked()
    {
        scrGameManager.Instance.ResetStatsAndReturnToMenu();
    }
}
