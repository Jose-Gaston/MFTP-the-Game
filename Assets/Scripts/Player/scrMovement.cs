//Asignado al Player para controlar movimiento
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class scrMovement : MonoBehaviour
{
    public float moveSpeed = 5f; // Velocidad del jugador
    private float defaultSpeed; // Guardará la velocidad original para restaurarla
    public GameObject PotatisFloor; //Suelo
    private float screenWidth; //Tamaño pantalla
    private SpriteRenderer spriteRenderer;
    private bool isBlinking = false;//si parpadera
    

    void Start()
    {
     
        Application.targetFrameRate = 60; // Fijar los FPS del juego en 60        
        defaultSpeed = moveSpeed; // Guardamos la velocidad inicial
        screenWidth = Screen.width; // Obtén el ancho de la pantalla
        spriteRenderer = GetComponent<SpriteRenderer>(); // Obtener referencia al SpriteRenderer
        PotatisFloor.SetActive(false);//Aseguramos no activar suelo Potatis
    }

    void Update()
    {
        // Si hay al menos un toque activo en la pantalla
        if (Input.touchCount > 0)
        {
            // Variables para comprobar si las mitades están tocadas
            bool isTouchingLeft = false;
            bool isTouchingRight = false;

            // Recorre todos los toques activos
            for (int i = 0; i < Input.touchCount; i++)
            {
                Touch touch = Input.GetTouch(i);

                // Comprueba si el toque es válido (Began o Stationary/Moved)
                if (touch.phase == TouchPhase.Began || touch.phase == TouchPhase.Stationary)
                {
                    // Mitad izquierda
                    if (touch.position.x < screenWidth / 2)
                    {
                        isTouchingLeft = true;
                    }
                    // Mitad derecha
                    else if (touch.position.x >= screenWidth / 2)
                    {
                        isTouchingRight = true;
                    }
                }
            }

            // Lógica para el movimiento táctil
            if (isTouchingLeft && !isTouchingRight)
            {
                MoveLeft();
            }
            else if (isTouchingRight && !isTouchingLeft)
            {
                MoveRight();
            }
            else
            {
                StopMovement();
            }
        }
        else
        {
            // Controles para teclado (PC)
            if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A))
            {
                MoveLeft();
            }
            else if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D))
            {
                MoveRight();
            }
            else
            {
                // Si no hay toques ni teclas activas, detén el movimiento
                StopMovement();
            }
        }
    }

    void MoveLeft()//Mover a la izquierda
    {
        transform.Translate(Vector3.left * moveSpeed * Time.deltaTime);
    }

    void MoveRight()//Mover a la derecha
    {
        transform.Translate(Vector3.right * moveSpeed * Time.deltaTime);
    }

    void StopMovement()
    {
        // Si se necesita parar algo adicional como animaciones, se hace aquí
    }
    public void StartBlinking()//Parpadeo del personaje cuando le toca un enemigo
    {
        if (!isBlinking)//Si no está ya parpadeando
        {
            StartCoroutine(BlinkEffect());//Lanzamos BlinkEffect
        }
    }
    private IEnumerator BlinkEffect()//Parpadeo del personaje cuando le toca un enemigo (Corrutina)
    {
        isBlinking = true;//Marcamos como que está parpadeando
        for (int i = 0; i < 6; i++) // Número de parpadeos
        {
            spriteRenderer.enabled = !spriteRenderer.enabled; // Alterna la visibilidad
            yield return new WaitForSeconds(0.1f); // Tiempo entre parpadeos
        }
        spriteRenderer.enabled = true; // Asegurar que el jugador sea visible al final
        isBlinking = false;//Marcamos como que ya no parpadea
    }

    public void ApplySpeedDownChange(float newSpeed, float duration)//Cambio de velocidad cuando tocamos patata
    {
        StartCoroutine(SpeedDownChangeCoroutine(newSpeed, duration));//Cambiamos velocidad y ponemos duracion de efecto
    }

    private IEnumerator SpeedDownChangeCoroutine(float newSpeed, float duration) // Corrutina
    {
        moveSpeed = newSpeed; // Aplicar nueva velocidad
        PotatisFloor.SetActive(true); // Activar sprite del suelo Potatis
        Debug.Log("Velocidad cambiada a: " + newSpeed);

        yield return new WaitForSeconds(duration); // Esperar el tiempo indicado

        moveSpeed = defaultSpeed; // Restaurar velocidad original
        PotatisFloor.SetActive(false); // Desactivar sprite del suelo Potatis
        Debug.Log("Velocidad restaurada a: " + defaultSpeed);
    }
    public void ApplySpeedUpChange(float newSpeed, float duration)//Cambio de velocidad cuando tocamos Lingon
    {
        StartCoroutine(SpeedUpChangeCoroutine(newSpeed, duration));//Cambiamos velocidad y ponemos duracion de efecto
    }
    private IEnumerator SpeedUpChangeCoroutine(float newSpeed, float duration) // Corrutina
    {
        moveSpeed = newSpeed; // Aplicar nueva velocidad
        //PotatisFloor.SetActive(true); // Activar sprite efecto lingon
        Debug.Log("Velocidad cambiada a: " + newSpeed);

        yield return new WaitForSeconds(duration); // Esperar el tiempo indicado

        moveSpeed = defaultSpeed; // Restaurar velocidad original
        //PotatisFloor.SetActive(false); // Desactivar sprite efecto lingon
        Debug.Log("Velocidad restaurada a: " + defaultSpeed);
    }


}
