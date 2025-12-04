using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class scrEnemySpeed : MonoBehaviour
{
    private float velocityModifier = 1f;//Modificador para powerups
    private float enemyVelocity = -0.02f;//velocidad enemigos


    void Update()
    {
        // Aplicar la velocidad de caídas
        transform.Translate(0, enemyVelocity * velocityModifier, 0);
    }
}
