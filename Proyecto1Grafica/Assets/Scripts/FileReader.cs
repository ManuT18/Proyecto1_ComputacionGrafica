using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEngine;

public class FileReader : MonoBehaviour
{
    private Vector3[] vertices;
    private int[] caras;
    private GameObject objeto;

    void Start()
    {
        string fileName = "Bed1";
        string path = "Assets/Modelos3d/" + fileName + ".obj";

        StreamReader reader = new StreamReader(path);
        string fileData = (reader.ReadToEnd());

        ReadEachLine(fileData);

        reader.Close();

        objeto = new GameObject();
        objeto.name = fileName;
        objeto.AddComponent<MeshFilter>();
        objeto.GetComponent<MeshFilter>().mesh = new Mesh();
        objeto.AddComponent<MeshRenderer>();
        UpdateMesh(objeto);
        CreateMaterial(objeto);

        Debug.Log(fileData);
    }

    void ReadEachLine(string fileData)
    {
        string[] lines = fileData.Split('\n');

        // Cuento la cantidad de vertices y caras que tiene mi modelo
        int cantVertices = 0;
        int cantCaras = 0;
        int punteroCaras = 0;

        for (int i = 0; i < lines.Length; i++)
        {
            if (lines[i].StartsWith("v ")) //Es un vertice
            {
                cantVertices++;
            }

            if (lines[i].StartsWith("f ")) //Es una cara
            {
                cantCaras++;
            }

            //Debug.Log(lines[i]);
        }

        Debug.Log("Cantidad total de caras: " + cantCaras);
        Debug.Log("Cantidad total de vertices: " + cantVertices);

        // Guardo los vertices y las caras en los arreglos
        for (int i = 0; i < lines.Length; i++)
        {
            if (lines[i].StartsWith("v ")) //Vertices
            {
                string[] coordenadas = lines[i].Split(' ');
                float x = float.Parse(coordenadas[1], CultureInfo.InvariantCulture);
                float y = float.Parse(coordenadas[2], CultureInfo.InvariantCulture);
                float z = float.Parse(coordenadas[3], CultureInfo.InvariantCulture);

                vertices = new Vector3[]
                {
                    new Vector3(x,y,z)
                };

                //Debug.Log("X: " + x + " - Y: " + y + " - Z: " + z);
            }
        }

        for (int i = 0; i < lines.Length; i++)
        {
            if (lines[i].StartsWith("f  ")) //Caras
            {
                string[] cara = lines[i].Split(' '); //Separo los vertices
                Debug.Log("cara1: " + cara[1]);
                Debug.Log("cara2: " + cara[2]);
                Debug.Log("cara3: " + cara[3]);
                Debug.Log("cara4: " + cara[4]);

                string[] verticesCaras = cara[2].Split('/'); //Separo v, vt y vn
                caras[punteroCaras++] = int.Parse(verticesCaras[2]);

                verticesCaras = cara[3].Split('/'); //Separo v, vt y vn
                caras[punteroCaras++] = int.Parse(verticesCaras[3]);

                verticesCaras = cara[4].Split('/'); //Separo v, vt y vn
                caras[punteroCaras++] = int.Parse(verticesCaras[4]);
            }
        }
    }

    private void UpdateMesh(GameObject obj)
    {
        obj.GetComponent<MeshFilter>().mesh.vertices = vertices;
        obj.GetComponent<MeshFilter>().mesh.triangles = caras;
        //obj.GetComponent<MeshFilter>().mesh.colors = coloresParedFrente;
    }

    private void CreateMaterial(GameObject obj)
    {
        Material miMaterial = new Material(Shader.Find("Shader"));
        obj.GetComponent<MeshRenderer>().material = miMaterial;
    }
}