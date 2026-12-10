using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Proprotate : MonoBehaviour
{

    public float rotationSpeed = 2700f;

    void Update()
    {
        // Negative angle along the axis spins clockwise when looking down that axis
        transform.Rotate(Vector3.forward*Time.deltaTime*rotationSpeed);
    }
}