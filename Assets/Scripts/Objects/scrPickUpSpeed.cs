using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class scrPickUpSpeed : MonoBehaviour
{
    private float velocityModifier = 1f;//Modificador para powerups
    private float pickUpVelocity = -0.02f;//velocidad carnes


    void Update()
    {

        // Aplicar la velocidad de caída
        transform.Translate(0, pickUpVelocity * velocityModifier, 0);
    }
}