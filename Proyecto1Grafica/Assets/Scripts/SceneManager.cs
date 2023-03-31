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

    private GameObject camara;
    private Color[] coloresParedFrente;
    private Color[] coloresParedFondo;
    private Color[] coloresParedLateral;
    private Color[] coloresPiso;
    

    // Start is called before the first frame update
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
    }

    // Update is called once per frame
    void Update()
    {
        // Mueve la cámara horizontalmente con el mouse
        float mouseX = Input.GetAxis("Mouse X") * 1.2f;
        camara.transform.Rotate(Vector3.up, mouseX, Space.World);
    
        // Mueve la cámara verticalmente con el mouse
        //float mouseY = Input.GetAxis("Mouse Y") * 0.6f;
        //camara.transform.Rotate(Vector3.left, mouseY, Space.World);
    }

    void LateUpdate()
    {
        //Mueve la camara hacia adelante si el usuario presiona la tecla "W"
        if (Input.GetKey(KeyCode.W))
        {
            camara.transform.Translate(Vector3.forward * 0.2f);
        }

        //Mueve la camara hacia atras si el usuario presiona la tecla "S"
        if (Input.GetKey(KeyCode.S))
        {
            camara.transform.Translate(Vector3.back * 0.2f);
        }

        //Mueve la camara hacia la derecha si el usuario presiona la tecla "D"
        if (Input.GetKey(KeyCode.D))
        {
            camara.transform.Translate(Vector3.right * 0.2f);
        }

        //Mueve la camara hacia la izquierda si el usuario presiona la tecla "A"
        if (Input.GetKey(KeyCode.A))
        {
            camara.transform.Translate(Vector3.left * 0.2f);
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
