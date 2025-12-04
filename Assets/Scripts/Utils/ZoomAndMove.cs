using UnityEngine;

public class ZoomAndMove : MonoBehaviour
{
    public Camera cameraToMove; // Cámara a mover
    public float zoomSpeed = 0.1f; // Velocidad de zoom
    public float moveSpeed = 10f; // Velocidad de movimiento de la cámara

    private float minZoom = 5f; // Zoom mínimo
    private float maxZoom = 15f; // Zoom máximo

    private Vector3 initialPosition; // Posición inicial de la cámara
    private float initialZoom; // Zoom inicial de la cámara

    private float pinchStartDistance = 0f; // Distancia inicial para el zoom (gesto de pellizcar)

    // Variables para el doble toque
    private float lastTapTime = 0f; // Tiempo del último toque
    private float tapThreshold = 0.3f; // Tiempo máximo entre toques para que sea considerado un doble toque

    void Start()
    {
        // Guardar la posición inicial de la cámara
        initialPosition = cameraToMove.transform.position;

        // Guardar el zoom inicial de la cámara
        initialZoom = cameraToMove.orthographicSize;
    }

    void Update()
    {
        // Detectar doble toque para resetear la cámara
        if (Input.touchCount == 1)
        {
            Touch touch = Input.GetTouch(0);

            if (touch.phase == TouchPhase.Began)
            {
                float timeSinceLastTap = Time.time - lastTapTime;

                if (timeSinceLastTap <= tapThreshold)
                {
                    ResetCameraPosition(); // Resetear cámara
                }

                lastTapTime = Time.time;
            }
        }

        // Verificar dos toques para el zoom (gesto de pellizco)
        if (Input.touchCount == 2)
        {
            Touch touch1 = Input.GetTouch(0);
            Touch touch2 = Input.GetTouch(1);

            // Calcular la distancia entre los dos toques
            float currentPinchDistance = Vector2.Distance(touch1.position, touch2.position);

            if (pinchStartDistance == 0f)
                pinchStartDistance = currentPinchDistance;

            float pinchDelta = currentPinchDistance - pinchStartDistance;
            float scaleFactor = cameraToMove.orthographicSize - pinchDelta * zoomSpeed;

            // Limitar el zoom
            scaleFactor = Mathf.Clamp(scaleFactor, minZoom, maxZoom);

            cameraToMove.orthographicSize = scaleFactor; // Ajustar el zoom de la cámara
        }
        else
        {
            pinchStartDistance = 0f; // Resetear cuando no haya un gesto de pellizco
        }
    }

    public void MoveUp()
    {
        cameraToMove.transform.position += new Vector3(0, moveSpeed * Time.deltaTime, 0);
        ClampCameraPosition();
    }

    public void MoveDown()
    {
        cameraToMove.transform.position -= new Vector3(0, moveSpeed * Time.deltaTime, 0);
        ClampCameraPosition();
    }

    public void MoveLeft()
    {
        cameraToMove.transform.position -= new Vector3(moveSpeed * Time.deltaTime, 0, 0);
        ClampCameraPosition();
    }

    public void MoveRight()
    {
        cameraToMove.transform.position += new Vector3(moveSpeed * Time.deltaTime, 0, 0);
        ClampCameraPosition();
    }

    // Limitar el movimiento de la cámara para que no se salga de los límites de la imagen
    private void ClampCameraPosition()
    {
        // Limitar el movimiento de la cámara
        Vector3 position = cameraToMove.transform.position;

        // Definir los límites de la cámara
        float minX = 0f; // Límite izquierdo
        float maxX = 0f; // Límite derecho
        float minY = 0f; // Límite inferior
        float maxY = 0f; // Límite superior

        cameraToMove.transform.position = new Vector3(
            Mathf.Clamp(position.x, minX, maxX),
            Mathf.Clamp(position.y, minY, maxY),
            position.z
        );
    }

    // Resetear la posición y zoom de la cámara a los valores iniciales
    private void ResetCameraPosition()
    {
        cameraToMove.transform.position = initialPosition; // Resetear la posición de la cámara
        cameraToMove.orthographicSize = initialZoom; // Resetear el zoom de la cámara
    }
}
