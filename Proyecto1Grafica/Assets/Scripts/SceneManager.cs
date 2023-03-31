using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SceneManager : MonoBehaviour
{
    // ParedFrente
    private GameObject paredFrente;
    private Vector3[] verticesParedFrente;
    private int[] triangulosParedFrente;

    // Piso
    private GameObject piso;
    private Vector3[] verticesPiso;
    private int[] triangulosPiso;

    private GameObject miCamara;
    private Color[] coloresParedFrente;
    private Color[] coloresPiso;

    // Start is called before the first frame update
    void Start()
    {
        ParedFrente();
        paredFrente = new GameObject();
        paredFrente.AddComponent<MeshFilter>();
        paredFrente.GetComponent<MeshFilter>().mesh = new Mesh();
        paredFrente.AddComponent<MeshRenderer>();
        UpdateMeshPared(paredFrente);
        CreateMaterial(paredFrente);

        Piso();
        piso = new GameObject();
        piso.AddComponent<MeshFilter>();
        piso.GetComponent<MeshFilter>().mesh = new Mesh();
        piso.AddComponent<MeshRenderer>();
        UpdateMeshPiso(piso);
        CreateMaterial(piso);


        CreateCamera();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void ParedFrente()
    {

        verticesParedFrente = new Vector3[] {
            new Vector3(0,0,0), //v0
            new Vector3(0,3,0), //v1
            new Vector3(4.5f,0,0), //v2
            new Vector3(4.5f,3,0), //v3
            new Vector3(4.5f,2,0), //v4
            new Vector3(6,2,0), //v5
            new Vector3(6,3,0), //v6
            new Vector3(5.5f,0,0), //v7
            new Vector3(5.5f,2,0), //v8
            new Vector3(6,0,0), //v9

        };

        triangulosParedFrente = new int[] {
            
            0,1,2,
            2,1,3,
            4,3,5,
            5,3,6,
            7,8,9,
            9,8,5
            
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
    private void Piso()
    {

        verticesPiso = new Vector3[] {
            new Vector3(0,0,0), //v0
            new Vector3(0,0,10), //v1
            new Vector3(6,0,0), //v2
            new Vector3(6,0,10) //v3

        };

        triangulosPiso = new int[] {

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

        miCamara = new GameObject();
        miCamara.AddComponent<Camera>();
        miCamara.transform.position = new Vector3(3, 1.5f, -5);
        //miCamara.transform.rotation = Quaternion.Euler(0, 0, 0);

        miCamara.GetComponent<Camera>().clearFlags = CameraClearFlags.SolidColor;
        miCamara.GetComponent<Camera>().backgroundColor = Color.black;
    }
    private void UpdateMeshPared(GameObject obj)
    {

        obj.GetComponent<MeshFilter>().mesh.vertices = verticesParedFrente;
        obj.GetComponent<MeshFilter>().mesh.triangles = triangulosParedFrente;
        obj.GetComponent<MeshFilter>().mesh.colors = coloresParedFrente;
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
