using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class two : MonoBehaviour
{
    public GameObject[,] boxes;
    public static int spacing = 2;
    public static int numBoxes = 100;
    // Start is called before the first frame update
    void Start()
    {
        boxes = new GameObject[numBoxes, numBoxes];
        for (int i = 0; i < numBoxes; i++)
        {
            for (int j = 0; j < numBoxes; j++)
            {
                boxes[i, j] = GameObject.CreatePrimitive(PrimitiveType.Cube);
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        float radians = (2 * Mathf.PI) / Mathf.Pow(numBoxes, 2);
        int k = 0;
        for (int i = 0; i < numBoxes; i++)
        {
            for (int j = 0; j < numBoxes; j++)
            {
                float vertical = Mathf.Sin(radians * k + Time.fixedTime);
                float horizontal = Mathf.Cos(radians * k + Time.fixedTime);
                boxes[i,j].transform.LookAt(Vector3.zero);
                float wave = Mathf.Sin(Time.fixedTime + i + j) * numBoxes;
                boxes[i, j].transform.position = new Vector3((j + 1) * horizontal * 2, wave, (j+1) * vertical * 2);
                k++;
            }
        }
    }
}