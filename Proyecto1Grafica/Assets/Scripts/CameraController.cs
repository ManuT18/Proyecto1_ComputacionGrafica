using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    public Transform target; //Objeto target
    public float speed = 10.0f; //Velocidad de rotacion de la csmara
    public float radius = 5.0f; //Radio de la orbita de la csmara

    private Vector3 offset; //Distancia entre la csmara y el objeto objetivo

    void Start()
    {
        offset = transform.position - target.position;
    }

    void LateUpdate()
    {
        float horizontal = Input.GetAxis("Horizontal"); //Entrada horizontal del teclado
        float vertical = Input.GetAxis("Vertical"); //Entrada vertical del teclado

        //Rota la camara alrededor del objeto objetivo
        transform.position = target.position + offset;
        transform.RotateAround(target.position, Vector3.up, horizontal * speed * Time.deltaTime);
        transform.RotateAround(target.position, transform.right, vertical * speed * Time.deltaTime);

        //Mueve la camara hacia atras si el usuario presiona la tecla "C"
        if (Input.GetKey(KeyCode.C))
        {
            transform.Translate(Vector3.back * radius);
        }

        //Mueve la camara hacia adelante si el usuario presiona la tecla "V"
        if (Input.GetKey(KeyCode.V))
        {
            transform.Translate(Vector3.forward * radius);
        }
    }
}
