//Asociado al Prefav de GameManager, Controla puntuacion, vida, y demas Stats del jugador
//No se borra entre escenas
//Controla Cambio de escenas
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class scrGameManager : MonoBehaviour
{
    public static scrGameManager Instance { get; private set; }

    public int lives = 3; //Numero de vidas
    public int score = 0; //Puntuacion

    void Awake()
    {
        // Configurar Singleton para cambiar permanencia
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // Hacer que persista entre escenas
        }
        else
        {
            Destroy(gameObject); // Destruir duplicados
        }
    }
    private void Update()
    {
        if (Input.GetKey(KeyCode.Escape))
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");//Si se aprieta Scape Te dirije al main menu
        }
    }
    public void ResetStatsAndReturnToMenu()
    {
        // 1) Reiniciar stats
        lives = 3;
        score = 0;

        // 2) Asegurar que el tiempo no esté pausado
        Time.timeScale = 1f;

        // 3) Reiniciar UI y variables de cupones si existe un LivesManager
        var livesManager = FindObjectOfType<scrLivesManager>();
        if (livesManager != null)
        {
            livesManager.ResetLivesState();
        }

        // 4) Destruir jugador persistente si existe
        GameObject player = GameObject.FindWithTag("Player");
        if (player != null)
        {
            Destroy(player);
        }

        // 5) Cargar escena principal
        LoadMainMenuScene();
    }

    // Métodos de carga de escenas
    public void LoadPlayingScene()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("Playing");//Vamos a Playing
    }

    public void LoadGuideScene()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("Guide");//Vamos a Guide
    }

    public void LoadRestaurantMenuScene()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("RestaurantMenu");//Vamos a RestaurantMenu
    }
    public void LoadMainMenuScene()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");//Vamos a MainMenu

    }
        public void LoadTutorialScene()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("Tutorial");//Vamos a Tutorial
    }

    internal void LoadMoraKnivScene()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("MoraKniv");//Vamos a MoraKniv
    }

    internal void LoadCoffeeDrinksScene()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("CoffeeDrinks");//Vamos a CoffeeDrinks
    }

    internal void LoadCoffeeScene()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("Coffee");//Vamos a Coffee
    }

    internal void LoadDessertsScene()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("Desserts");//Vamos a Desserts
    }

    internal void LoadSnapsScene()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("Snaps");//Vamos a Snaps
    }

    internal void LoadMerchScene()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("Merch");//Vamos a Merch
    }
}


