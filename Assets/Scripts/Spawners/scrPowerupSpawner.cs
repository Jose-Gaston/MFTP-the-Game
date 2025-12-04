//Script atado a el PickUpSpawner de Playing para contolar logica de spawner

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class scrPowerUpSpawner : MonoBehaviour
{
    public GameObject[] powerUpPrefabs; // Array con diferentes Prefabs de PowerUps
    public Vector3 spawnPosition = new Vector3(0, 20, 0); // Posición inicial
    public float spawnInterval = 5f; // Intervalo inicial de generación
    private float timeSinceLastSpawn = 6f; // Timer


    void Start()
    {
        // Establecer un intervalo inicial aleatorio
        AdjustSpawnInterval();
    }

    void Update()
    {
        // Actualiza el tiempo transcurrido
        timeSinceLastSpawn += Time.deltaTime;

        // Comprueba si es hora de generar un nuevo PowerUp
        if (timeSinceLastSpawn >= spawnInterval)
        {
            SpawnRandomPowerUP();
            timeSinceLastSpawn = 0f; // Reinicia el tiempo transcurrido
            AdjustSpawnInterval(); // Establecer un nuevo intervalo aleatorio para la próxima generación
        }
    }
    void SpawnRandomPowerUP()
    {
        if (powerUpPrefabs.Length == 0)
        {
            Debug.LogWarning("No hay PowerUp Prefabs asignados en el Spawner.");
            return;
        }

        // Seleccionar un Prefab aleatorio del array
        int randomIndex = Random.Range(0, powerUpPrefabs.Length);
        GameObject selectedPrefab = powerUpPrefabs[randomIndex];

        // Generar una posición aleatoria en el eje X donde se generará
        float randomX = Random.Range(-6.35f, 6.5f); //Dimensiones mapa
        Vector3 randomPosition = new Vector3(randomX, spawnPosition.y, spawnPosition.z);

        // Instanciar el PowerUp
        GameObject spawnedPowerUp = Instantiate(selectedPrefab, randomPosition, Quaternion.identity);

    }

    void AdjustSpawnInterval()
    {
        // SOLO cambia el tiempo de generación DESPUÉS de generar un PowerUp
        spawnInterval = Random.Range(5f, 20f);
        Debug.Log("Nuevo tiempo de spawn: " + spawnInterval + " segundos");
    }
}
