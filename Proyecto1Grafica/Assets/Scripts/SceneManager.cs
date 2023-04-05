using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SceneManager : MonoBehaviour
{
    // ParedFrente
    private GameObject paredFrenteA;
    private GameObject paredFrenteB;
    private Vector3[] verticesParedFrente;
    private int[] triangulosParedFrente;

    // ParedFondo
    private GameObject paredFondo;
    private Vector3[] verticesParedFondo;
    private int[] triangulosParedFondo;

    // ParedesLaterales
    private GameObject paredLateralA;
    private GameObject paredLateralB;
    private Vector3[] verticesParedLateral;
    private int[] triangulosParedLateral;

    // Piso
    private GameObject piso;
    private Vector3[] verticesPiso;
    private int[] triangulosPiso;

    // Techo
    private GameObject techo;

    // Camaras
    private GameObject camara;
    private GameObject camaraOrbital;

    // Colores
    private Color[] coloresParedFrente;
    private Color[] coloresParedFondo;
    private Color[] coloresParedLateral;
    private Color[] coloresPiso;

    // Rotacion y movimiento de la camara
    private float speedH = 1.0f;
    private float speedV = 1.0f;
    private float yaw = 0.0f;
    private float pitch = 0.0f;
    private float movimientoHorizontal, movimientoVertical;
    private float velocidad = 6.0f;
    private Vector3 centro = new Vector3(4.0f, 0.0f, 6.0f); // Centro de la escena a la cual la camara orbitara

    void Start()
    {
        ParedFrente();
        paredFrenteA = new GameObject();
        paredFrenteA.name = "ParedFrenteA";
        paredFrenteA.AddComponent<MeshFilter>();
        paredFrenteA.GetComponent<MeshFilter>().mesh = new Mesh();
        paredFrenteA.AddComponent<MeshRenderer>();
        UpdateMeshParedFrente(paredFrenteA);
        CreateMaterial(paredFrenteA);

        paredFrenteB = new GameObject();
        paredFrenteB.name = "ParedFrenteB";
        paredFrenteB.AddComponent<MeshFilter>();
        paredFrenteB.GetComponent<MeshFilter>().mesh = new Mesh();
        paredFrenteB.AddComponent<MeshRenderer>();
        UpdateMeshParedFrente(paredFrenteB);
        CreateMaterial(paredFrenteB);
        paredFrenteB.transform.rotation = Quaternion.Euler(0,180,0);
        paredFrenteB.transform.position = new Vector3(8,0,0);

        ParedFondo();
        paredFondo = new GameObject();
        paredFondo.name = "ParedFondo";
        paredFondo.AddComponent<MeshFilter>();
        paredFondo.GetComponent<MeshFilter>().mesh = new Mesh();
        paredFondo.AddComponent<MeshRenderer>();
        UpdateMeshParedFondo(paredFondo);
        CreateMaterial(paredFondo);
        paredFondo.transform.rotation = Quaternion.Euler(0,180,0);
        paredFondo.transform.position = new Vector3(8,0,12);

        ParedLateral();
        paredLateralA = new GameObject();
        paredLateralA.name = "ParedLateralA";
        paredLateralA.AddComponent<MeshFilter>();
        paredLateralA.GetComponent<MeshFilter>().mesh = new Mesh();
        paredLateralA.AddComponent<MeshRenderer>();
        UpdateMeshParedLateral(paredLateralA);
        CreateMaterial(paredLateralA);

        paredLateralB = new GameObject();
        paredLateralB.name = "ParedLateralB";
        paredLateralB.AddComponent<MeshFilter>();
        paredLateralB.GetComponent<MeshFilter>().mesh = new Mesh();
        paredLateralB.AddComponent<MeshRenderer>();
        UpdateMeshParedLateral(paredLateralB);
        CreateMaterial(paredLateralB);
        paredLateralB.transform.rotation = Quaternion.Euler(0,180,0);
        paredLateralB.transform.position = new Vector3(8,0,12);

        Piso();
        piso = new GameObject();
        piso.name = "Piso";
        piso.AddComponent<MeshFilter>();
        piso.GetComponent<MeshFilter>().mesh = new Mesh();
        piso.AddComponent<MeshRenderer>();
        UpdateMeshPiso(piso);
        CreateMaterial(piso);

        techo = new GameObject();
        techo.name = "Techo";
        techo.AddComponent<MeshFilter>();
        techo.GetComponent<MeshFilter>().mesh = new Mesh();
        techo.AddComponent<MeshRenderer>();
        UpdateMeshPiso(techo);
        CreateMaterial(techo);
        techo.transform.rotation = Quaternion.Euler(0,0,180);
        techo.transform.position = new Vector3(8,3.5f,0);

        CreateCamera();
        CreateOrbitalCamera();
    }

    void Update()
    {
        // Movimiento de la camara principal con teclado
        if (camara.activeSelf)
        {
            movimientoHorizontal = Input.GetAxis("Horizontal");
            movimientoVertical = Input.GetAxis("Vertical");

            Vector3 movimiento = new Vector3(movimientoHorizontal, 0.0f, movimientoVertical);
            movimiento = camara.transform.TransformDirection(movimiento);
            movimiento[1] = 0.0f; //Luego de la transformacion con respecto al mundo, vuelvo a setear el eje Y en 0 para que la camara este siempre al mismo nivel
            camara.transform.position += movimiento * velocidad * Time.deltaTime;
        }

        // Rotacion de la camara principal manteniendo el click izquierdo apretado
        if (camara.activeSelf && Input.GetKey(KeyCode.Mouse0))
        {
            yaw += speedH * Input.GetAxis("Mouse X");
            pitch -= speedV * Input.GetAxis("Mouse Y");

            // Limito el rango de la rotacion vertical
            pitch = Mathf.Clamp(pitch, -90f, 90f);

            camara.transform.eulerAngles = new Vector3(pitch, yaw, 0.0f);
        }

        // Rotacion de la camara orbital con teclas Q y E
        if (camaraOrbital.activeSelf && Input.GetKey(KeyCode.E))
        {
            camaraOrbital.transform.RotateAround(centro, -Vector3.up, 2.0f);
            camaraOrbital.transform.rotation = Quaternion.LookRotation(centro - camaraOrbital.transform.position);
        }

        if (camaraOrbital.activeSelf && Input.GetKey(KeyCode.Q))
        {
            camaraOrbital.transform.RotateAround(centro, Vector3.up, 2.0f);
            camaraOrbital.transform.rotation = Quaternion.LookRotation(centro - camaraOrbital.transform.position);
        }

        // Activar y desactivar techo
        if (Input.GetKey(KeyCode.T))
        {
            ocultarTecho(techo.activeSelf);
        }

        // Activar y desactivar paredes
        if (Input.GetKey(KeyCode.P))
        {
            ocultarParedes(paredFrenteA.activeSelf);
        }

        // Cambiar de camara principal a orbital y viceversa
        if (Input.GetKey(KeyCode.C))
        {
            cambiarCamara(camara.activeSelf);
        }
    }

    private void ocultarTecho(bool visible)
    {
        if (visible)
            techo.SetActive(false);
        else
            techo.SetActive(true);
    }

    private void ocultarParedes(bool visibles)
    {
        if (visibles)
        {
            paredFrenteA.SetActive(false);
            paredFrenteB.SetActive(false);
            paredFondo.SetActive(false);
            paredLateralA.SetActive(false);
            paredLateralB.SetActive(false);
        }
        else
        {
            paredFrenteA.SetActive(true);
            paredFrenteB.SetActive(true);
            paredFondo.SetActive(true);
            paredLateralA.SetActive(true);
            paredLateralB.SetActive(true);
        }
    }

    private void cambiarCamara(bool camaraPrincipal)
    {
        if (camaraPrincipal)
        {
            camara.SetActive(false);
            camaraOrbital.SetActive(true);
        }
        else
        {
            camara.SetActive(true);
            camaraOrbital.SetActive(false);
        }

    }

    private void ParedFrente()
    {
        verticesParedFrente = new Vector3[] 
        {
            new Vector3(0,0,0), //v0
            new Vector3(3,0,0), //v1
            new Vector3(0,3.5f,0), //v2
            new Vector3(3,3.5f,0), //v3
            new Vector3(3,2,0), //v4
            new Vector3(5,2,0), //v5
            new Vector3(5,3.5f,0), //v6
            new Vector3(5,0,0), //v7
            new Vector3(8,0,0), //v8
            new Vector3(8,3.5f,0), //v9
        };

        triangulosParedFrente = new int[] 
        { 
            0,2,1,
            1,2,3,
            4,3,5,
            5,3,6,
            7,6,8,
            6,9,8 
        };

        coloresParedFrente = new Color[]
        {
            new Color(0.5f, 0.5f, 0.5f, 1),
            new Color(0.5f, 0.5f, 0.5f, 1),
            new Color(0.5f, 0.5f, 0.5f, 1),
            new Color(0.5f, 0.5f, 0.5f, 1),
            new Color(0.5f, 0.5f, 0.5f, 1),
            new Color(0.5f, 0.5f, 0.5f, 1),
            new Color(0.5f, 0.5f, 0.5f, 1),
            new Color(0.5f, 0.5f, 0.5f, 1),
            new Color(0.5f, 0.5f, 0.5f, 1),
            new Color(0.5f, 0.5f, 0.5f, 1)
        };
    }

    private void ParedFondo()
    {
        verticesParedFondo = new Vector3[] 
        {
            new Vector3(0,0,0), //v0
            new Vector3(0,3.5f,0), //v1
            new Vector3(8,0,0), //v2
            new Vector3(8,3.5f,0), //v3
        };

        triangulosParedFondo = new int[] 
        {   
            0,2,1,
            1,2,3,
        };

        coloresParedFondo = new Color[]
        {
            new Color(0.5f, 0.5f, 0.5f, 1),
            new Color(0.5f, 0.5f, 0.5f, 1),
            new Color(0.5f, 0.5f, 0.5f, 1),
            new Color(0.5f, 0.5f, 0.5f, 1),
        };
    }

    private void ParedLateral()
    {
        verticesParedLateral = new Vector3[] 
        {
            new Vector3(0,0,0), //v0
            new Vector3(0,3.5f,0), //v1
            new Vector3(0,0,12), //v2
            new Vector3(0,3.5f,12), //v3
        };

        triangulosParedLateral = new int[] 
        {   
            0,1,2,
            1,3,2,
        };

        coloresParedLateral = new Color[]
        {
            new Color(0.5f, 0.5f, 0.5f, 1),
            new Color(0.5f, 0.5f, 0.5f, 1),
            new Color(0.5f, 0.5f, 0.5f, 1),
            new Color(0.5f, 0.5f, 0.5f, 1),
        };
    }

    private void Piso()
    {
        verticesPiso = new Vector3[] 
        {
            new Vector3(0,0,0), //v0
            new Vector3(0,0,12), //v1
            new Vector3(8,0,0), //v2
            new Vector3(8,0,12) //v3
        };

        triangulosPiso = new int[] 
        {
            0,1,2,
            2,1,3
        };

        coloresPiso = new Color[]
        {
            new Color(0.5f, 0.5f, 0.5f, 1),
            new Color(0.5f, 0.5f, 0.5f, 1),
            new Color(0.5f, 0.5f, 0.5f, 1),
            new Color(0.5f, 0.5f, 0.5f, 1)
        };
    }

    private void CreateCamera()
    {
        camara = new GameObject();
        camara.name = "Camara";
        camara.AddComponent<Camera>();
        camara.transform.position = new Vector3(4, 1.5f, -4);

        camara.GetComponent<Camera>().clearFlags = CameraClearFlags.SolidColor;
        camara.GetComponent<Camera>().backgroundColor = Color.black;
    }

    private void CreateOrbitalCamera()
    {
        camaraOrbital = new GameObject();
        camaraOrbital.name = "Camara Orbital";
        camaraOrbital.AddComponent<Camera>();
        camaraOrbital.transform.position = new Vector3(4, 8f, -8);
        camaraOrbital.transform.rotation = Quaternion.Euler(35,0,0);
        camaraOrbital.transform.rotation = Quaternion.LookRotation(centro - camaraOrbital.transform.position);

        camaraOrbital.GetComponent<Camera>().clearFlags = CameraClearFlags.SolidColor;
        camaraOrbital.GetComponent<Camera>().backgroundColor = Color.black;

        camaraOrbital.SetActive(false);
    }

    private void UpdateMeshParedFrente(GameObject obj)
    {
        obj.GetComponent<MeshFilter>().mesh.vertices = verticesParedFrente;
        obj.GetComponent<MeshFilter>().mesh.triangles = triangulosParedFrente;
        obj.GetComponent<MeshFilter>().mesh.colors = coloresParedFrente;
    }

    private void UpdateMeshParedFondo(GameObject obj)
    {
        obj.GetComponent<MeshFilter>().mesh.vertices = verticesParedFondo;
        obj.GetComponent<MeshFilter>().mesh.triangles = triangulosParedFondo;
        obj.GetComponent<MeshFilter>().mesh.colors = coloresParedFondo;
    }

    private void UpdateMeshParedLateral(GameObject obj)
    {
        obj.GetComponent<MeshFilter>().mesh.vertices = verticesParedLateral;
        obj.GetComponent<MeshFilter>().mesh.triangles = triangulosParedLateral;
        obj.GetComponent<MeshFilter>().mesh.colors = coloresParedLateral;
    }

    private void UpdateMeshPiso(GameObject obj)
    {
        obj.GetComponent<MeshFilter>().mesh.vertices = verticesPiso;
        obj.GetComponent<MeshFilter>().mesh.triangles = triangulosPiso;
        obj.GetComponent<MeshFilter>().mesh.colors = coloresPiso;
    }

    private void CreateMaterial(GameObject obj)
    {
        Material miMaterial = new Material(Shader.Find("Shader"));
        obj.GetComponent<MeshRenderer>().material = miMaterial;
    }
}