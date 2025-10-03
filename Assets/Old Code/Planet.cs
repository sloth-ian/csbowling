using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Planet : MonoBehaviour
{
    public Transform planet;

    public static int numBoxes = 20;
    public static int orbitSpeed = 5;
    public GameObject[] xbox;
    public GameObject[] ybox;
    public GameObject[] zbox;

    // Start is called before the first frame update
    void Start()
    {
        xbox = new GameObject[numBoxes];
        ybox = new GameObject[numBoxes];
        zbox = new GameObject[numBoxes];
        for (int i = 0; i < numBoxes; i++)
        {
            xbox[i] = GameObject.CreatePrimitive(PrimitiveType.Cube);
            xbox[i].transform.SetParent(planet);
            xbox[i].transform.localScale = Vector3.one * 0.5f;
            //new Vector3(1f / planet.localScale.x, 1f / planet.localScale.y, 1f / planet.localScale.z)
            ybox[i] = GameObject.CreatePrimitive(PrimitiveType.Cube);
            ybox[i].transform.SetParent(planet);
            ybox[i].transform.localScale = Vector3.one * 0.5f;

            zbox[i] = GameObject.CreatePrimitive(PrimitiveType.Cube);
            zbox[i].transform.SetParent(planet);
            zbox[i].transform.localScale = Vector3.one * 0.5f;
        }
    }

    // Update is called once per frame
    void Update()
    {
        float radians = 2 * Mathf.PI / numBoxes;
        float radius = 0.5f + (int)planet.localScale.x;

        for (int i = 0; i < numBoxes; i++)
        {
            GameObject x = xbox[i];
            GameObject y = ybox[i];
            GameObject z = zbox[i];

            Transform xt = x.transform;
            Transform yt = y.transform;
            Transform zt = z.transform;

            Color color = new Color(Random.value, Random.value, Random.value);
            x.GetComponent<Renderer>().material.color = color;
            y.GetComponent<Renderer>().material.color = color;
            z.GetComponent<Renderer>().material.color = color;

            xt.LookAt(planet.position);
            yt.LookAt(planet.position);
            zt.LookAt(planet.position);

            float horizontal = Mathf.Cos((Time.fixedTime * orbitSpeed) + (radians * i));
            float vertical = Mathf.Sin((Time.fixedTime * orbitSpeed) + (radians * i));

            xt.localPosition = new Vector3(radius * horizontal, 0, radius * vertical);
            yt.localPosition = new Vector3(radius * vertical, radius * horizontal, 0);
            zt.localPosition = new Vector3(0, radius * vertical, radius * horizontal);
        }
    }
}