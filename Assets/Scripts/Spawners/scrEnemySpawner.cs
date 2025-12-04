//Script atado a el EnemySpawner de Playing para contolar logica de spawner
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class scrEnemySpawner : MonoBehaviour
{


    public GameObject prefabEnemy; // Prefab de Enemy
    public Vector3 spawnPosition = new Vector3(0, 20, 0); // Posición inicial
    public Sprite[] sprites; // Array de sprites para asignar aleatoriamente
    public float spawnInterval = 4f; // Intervalo inicial de generación
    private float timeSinceLastSpawn = 0f; //Timer



    // Update is called once per frame
    void Update()
    {
        // Ajusta el intervalo de generación según el puntaje del jugador
        AdjustSpawnInterval();
        // Actualiza el tiempo transcurrido
        timeSinceLastSpawn += Time.deltaTime;

        // Comprueba si es hora de generar un nuevo enemigo
        if (timeSinceLastSpawn >= spawnInterval)
        {
            SpawnEnemy();
            timeSinceLastSpawn = 0f; // Reinicia el tiempo transcurrido
        }


    }
    void SpawnEnemy()
    {
        // Generar una posición aleatoria en el eje X
        float randomX = Random.Range(-6.35f, 6.5f); //Dimensiones mapa
        Vector3 randomPosition = new Vector3(randomX, spawnPosition.y, spawnPosition.z);

        // Instanciar el enemigo para cambiar el sprite
        GameObject spawnedEnemy = Instantiate(prefabEnemy, randomPosition, Quaternion.identity);

        // Asignar un sprite aleatorio de dentro del array
        SpriteRenderer spriteRenderer = spawnedEnemy.GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            spriteRenderer.sprite = sprites[Random.Range(0, sprites.Length)];
        }
    }

    void AdjustSpawnInterval()//Tiempo de generacion en segundos, si pone 1, genera cada segundo
    {
        // Ajustar el intervalo de generación dinámicamente según el puntaje
        int score = scrGameManager.Instance.score;
        spawnInterval = Mathf.Clamp(3.5f - score * 0.03f, 0.3f, 3.5f); //Empieza con 5s, va bajando en 0.05s, el minimo es 0.5s el maximo 5s(Cambiar tambien arriba en declarados)
    }
}