using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CircleBoxes : MonoBehaviour
{
    public static int numBoxes = 10;
    public GameObject[] boxes = new GameObject[numBoxes];
    // Start is called before the first frame update
    void Start()
    {
        for(int i = 0; i < numBoxes; i++)
        {
            GameObject box = GameObject.CreatePrimitive(PrimitiveType.Cube);
            boxes[i] = box;
        }
    }

    // Update is called once per frame
    void Update()
    {
        float radians = (2 * Mathf.PI) / numBoxes;
        int j = 0;
        foreach (GameObject box in boxes)
        {
            float vertical = Mathf.Sin(radians * j + Time.fixedTime);
            float horizontal = Mathf.Cos(radians * j + Time.fixedTime);
            float wave = Mathf.Sin(Time.fixedTime + j);
            box.transform.position = new Vector3(5 * horizontal, wave, 5 * vertical);
            box.transform.LookAt(Vector3.zero);
            j++;
        }
    }
}
