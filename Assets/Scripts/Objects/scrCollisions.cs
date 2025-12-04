//Asignado a los Prefabs de los objetos que caen para crear colisiones y decidir que pasa cuando colisiona
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class scrCollisions : MonoBehaviour
{


    public scrGameManager gameManager;


    private void OnCollisionEnter2D(Collision2D collision)
    {
        //  Evitar que los objetos del juego colisionen entre sí (PickUps, Enemies y Coupons)
        if (collision.gameObject.CompareTag("PickUp") || collision.gameObject.CompareTag("Enemy") || collision.gameObject.CompareTag("Coupon"))
        {
            Debug.Log("Colisión entre objetos del juego, ignorando...");
            return; // No hacer nada si colisionan entre sí
        }

        // Si el objeto colisiona con el jugador (Player), ejecutar su efecto
        if (collision.gameObject.CompareTag("Player"))
        {
            // Obtener referencias a los componentes del jugador (movimiento y velocidad)
            scrMovement playerMovement = collision.gameObject.GetComponent<scrMovement>();
            scrPickUpSpeed pickUpVelocity = collision.gameObject.GetComponent<scrPickUpSpeed>();

            // Evaluar el tipo de objeto que colisionó con el jugador
            switch (gameObject.tag)
            {
                case "Enemy": // Si es un enemigo, restar una vida
                    if (scrGameManager.Instance != null)
                    {
                        Debug.Log("Vidas restantes: " + scrGameManager.Instance.lives);
                        FindObjectOfType<scrLivesManager>().LoseLife(); // Restar vida
                    }
                    else
                    {
                        Debug.LogError("scrGameManager.Instance es null.");
                    }

                    // Activar parpadeo del jugador como efecto visual de daño
                    if (playerMovement != null)
                    {
                        playerMovement.StartBlinking();
                    }
                    else
                    {
                        Debug.LogWarning("scrMovement no encontrado en el jugador.");
                    }
                    break;

                case "PickUp": // Si es un objeto recolectable, sumar puntos
                    if (scrGameManager.Instance != null)
                    {
                        scrGameManager.Instance.score += 1;
                        Debug.Log("Puntuación actual: " + scrGameManager.Instance.score);
                    }
                    else
                    {
                        Debug.LogError("scrGameManager.Instance es null.");
                    }
                    break;

                case "Ralentizar": // Si es un objeto que reduce la velocidad del jugador
                    if (playerMovement != null)
                    {
                        playerMovement.ApplySpeedDownChange(2f, 6f); // Velocidad baja a 2 por 6 segundos
                    }
                    else
                    {
                        Debug.LogWarning("scrMovement no encontrado en el jugador.");
                    }
                    break;

                case "Lingon": // Si es un objeto que aumenta la velocidad del jugador
                    if (playerMovement != null)
                    {
                        playerMovement.ApplySpeedUpChange(8f, 6f); // Velocidad aumenta a 8 por 6 segundos
                    }
                    else
                    {
                        Debug.LogWarning("scrMovement no encontrado en el jugador.");
                    }
                    break;

                case "Gurka": // Si es un objeto que afecta la velocidad de caída de todos los objetos
                    Debug.Log("¡Gurka recogido! Todo baja más rápido.");
                    break;

                case "Coupon": // Si el jugador recoge un cupón de descuento
                    scrLivesManager livesManager = FindObjectOfType<scrLivesManager>(); // Buscar el UI manager
                    if (livesManager != null)
                    {
                        livesManager.ShowCoupon(); // Mostrar el cupón en la interfaz
                    }
                    Destroy(gameObject); // Destruir el cupón después de recogerlo
                    Debug.Log("Descuento recogido");
                    break;

                default: // Si el objeto tiene un tag desconocido, ignorarlo
                    Debug.Log("Tag desconocido, ninguna acción ejecutada.");
                    break;
            }

            //  Destruir el objeto después de colisionar con el jugador
            Destroy(gameObject);
        }
        else if (collision.gameObject.CompareTag("Ground")) // Si el objeto toca el suelo, se destruye
        {
            Debug.Log(gameObject.name + " tocó el suelo y fue destruido.");
            Destroy(gameObject);
        }
    }
}
    