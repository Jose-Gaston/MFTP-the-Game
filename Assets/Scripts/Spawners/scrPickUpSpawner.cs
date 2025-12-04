//Script atado a el PickUpSpawner de Playing para contolar logica de spawner

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class scrPickUpSpawner : MonoBehaviour
{
    public GameObject prefabPickUp; // Prefab de PickUp
    public Vector3 spawnPosition = new Vector3(0, 20, 0); // Posición inicial
    public Sprite[] sprites; // Array de sprites para asignar aleatoriamente
    public float spawnInterval = 3f; // Intervalo inicial de generación
    private float timeSinceLastSpawn = 0f; // Timer

    private void Start()
    {

    }

    void Update()
    {
        // Ajusta el intervalo de generación según el puntaje del jugador
        AdjustSpawnInterval();
        // Actualiza el tiempo transcurrido
        timeSinceLastSpawn += Time.deltaTime;

        // Comprueba si es hora de generar un nuevo PickUp
        if (timeSinceLastSpawn >= spawnInterval)
        {
            SpawnPickUp();
            timeSinceLastSpawn = 0f; // Reinicia el tiempo transcurrido
        }


    }

    void SpawnPickUp()
    {
        // Generar una posición aleatoria en el eje X
        float randomX = Random.Range(-6.35f, 6.5f); //Dimensiones mapa
        Vector3 randomPosition = new Vector3(randomX, spawnPosition.y, spawnPosition.z);

        // Instanciar el PickUp
        GameObject spawnedPickUp = Instantiate(prefabPickUp, randomPosition, Quaternion.identity);

        // Asignar un sprite aleatorio
        SpriteRenderer spriteRenderer = spawnedPickUp.GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            spriteRenderer.sprite = sprites[Random.Range(0, sprites.Length)];
        }
    }

    void AdjustSpawnInterval()//Tiempo de generacion en segundos, si pone 1, genera cada segundo
    {
        // Ajustar el intervalo de generación dinámicamente según el puntaje
        int score = scrGameManager.Instance.score;
        spawnInterval = Mathf.Clamp(3f - score * 0.03f, 0.2f, 3f); //Empieza con 3s, va bajando en 0.03s, el minimo es 0.5s el maximo 3s(Cambiar tambien arriba en declarados)
    }
    void OnDrawGizmos()//Activa Gizmos para v
    {
        // Cambia el color a rojo para visualizar los límites
        Gizmos.color = Color.red;

        // Dibujar líneas en los puntos de spawn
        Vector3 leftLimit = new Vector3(-6.35f, spawnPosition.y, spawnPosition.z);
        Vector3 rightLimit = new Vector3(6.5f, spawnPosition.y, spawnPosition.z);

        Gizmos.DrawLine(leftLimit, leftLimit + Vector3.down * 10f);
        Gizmos.DrawLine(rightLimit, rightLimit + Vector3.down * 10f);
    }

}
