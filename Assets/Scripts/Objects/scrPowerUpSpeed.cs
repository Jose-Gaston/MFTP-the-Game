using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class scrPowerUpSpeed : MonoBehaviour
{
    private float velocityModifier = 1f;//Modificador para powerups
    private float powerUpVelocity = -0.015f;//velocidad powerUps


    void Update()
    {
        // Aplicar la velocidad de caída
        transform.Translate(0, powerUpVelocity * velocityModifier, 0);
    }

}