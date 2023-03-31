using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SceneManager : MonoBehaviour
{

    private GameObject triangulo;

    private Vector3[] vertices;
    private int[] triangles;
    private GameObject miCamara;
    private Color[] colores;

    // Start is called before the first frame update
    void Start()
    {
        CreateModel();

        triangulo = new GameObject();

        triangulo.AddComponent<MeshFilter>();
        triangulo.GetComponent<MeshFilter>().mesh = new Mesh();
        triangulo.AddComponent<MeshRenderer>();

        UpdateMesh(triangulo);
        CreateMaterial(triangulo);

        
        CreateCamera();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void CreateModel()
    {

        vertices = new Vector3[] {
            new Vector3(0,0,0), //v0
            new Vector3(0,0,1), //v1
            new Vector3(1,0,0), //v2      
        };

        triangles = new int[] {
            0,1,2
        };

        colores = new Color[]
        {
            new Color(1, 0.92f, 0.016f, 1),
            new Color(1, 0.92f, 0.016f, 1),
            new Color(1, 0.92f, 0.016f, 1)
        };
    }
    private void CreateCamera()
    {

        miCamara = new GameObject();
        miCamara.AddComponent<Camera>();
        miCamara.transform.position = new Vector3(0, 8, 2);
        miCamara.transform.rotation = Quaternion.Euler(90, 0, 0);

        miCamara.GetComponent<Camera>().clearFlags = CameraClearFlags.SolidColor;
        miCamara.GetComponent<Camera>().backgroundColor = Color.black;
    }

    private void UpdateMesh(GameObject triangulo)
    {

        triangulo.GetComponent<MeshFilter>().mesh.vertices = vertices;
        triangulo.GetComponent<MeshFilter>().mesh.triangles = triangles;
        triangulo.GetComponent<MeshFilter>().mesh.colors = colores;
    }
    private void CreateMaterial(GameObject triangulo)
    {

        Material miMaterial = new Material(Shader.Find("primerShader"));
        triangulo.GetComponent<MeshRenderer>().material = miMaterial;

    }
}
