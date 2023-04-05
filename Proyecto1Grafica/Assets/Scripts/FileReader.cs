using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class FileReader : MonoBehaviour
{
    private Vector3[] vertices;
    private int[] caras;

    void Start()
    {
        string fileName = "Bed1";
        string path = "Assets/Modelos3d/" + fileName + ".obj";

        StreamReader reader = new StreamReader(path);
        string fileData = (reader.ReadToEnd());

        ReadEachLine(fileData);

        reader.Close();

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

        // Guardo los vertices y las caras en los arreglos
        for (int i = 0; i < cantVertices; i++)
        {
            if (lines[i].StartsWith("v ")) //Vertices
            {
                string[] coordenadas = lines[i].Split(' ');
                float x = float.Parse(coordenadas[1]);
                float y = float.Parse(coordenadas[2]);
                float z = float.Parse(coordenadas[3]);

                vertices = new Vector3[]
                {
                    new Vector3(x,y,z)
                };
            }
        }

        for (int i = 0; i < cantCaras; i++)
        {
            if (lines[i].StartsWith("f ")) //Caras
            {
                string[] cara = lines[i].Split(' '); //Separo los vertices
                string[] verticesCaras = cara[1].Split('/'); //Separo v, vt y vn
                caras[punteroCaras++] = int.Parse(verticesCaras[0]);

                verticesCaras = cara[2].Split('/'); //Separo v, vt y vn
                caras[punteroCaras++] = int.Parse(verticesCaras[0]);

                verticesCaras = cara[3].Split('/'); //Separo v, vt y vn
                caras[punteroCaras++] = int.Parse(verticesCaras[0]);

            }
        }

        Debug.Log(cantCaras);
        Debug.Log(cantVertices);
    }

}