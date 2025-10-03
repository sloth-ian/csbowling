using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BiggerPlanet : MonoBehaviour
{
    [SerializeField]
    Transform bigplanet;

    public static int numBoxes = 100;
    public static int orbitSpeed = 2;
    public GameObject[] planets;

    // Start is called before the first frame update
    void Start()
    {
        planets = new GameObject[numBoxes];
        for (int i = 0; i < numBoxes; i++)
        {
            planets[i] = GameObject.CreatePrimitive(PrimitiveType.Cube);
            planets[i].transform.localScale = new Vector3(1f / bigplanet.localScale.x, 1f / bigplanet.localScale.y, 1f / bigplanet.localScale.z);
            Planet planetscript = planets[i].AddComponent<Planet>();
            planetscript.planet = planets[i].transform;
        }
    }

    // Update is called once per frame
    void Update()
    {
        float radians = 2 * Mathf.PI / numBoxes;
        int radius = 10 + (int)bigplanet.localScale.x;

        for (int i = 0; i < numBoxes; i++)
        {
            float vertical = Mathf.Sin(radians * i + Time.fixedTime);
            float horizontal = Mathf.Cos(radians * i + Time.fixedTime);
            float wave = Mathf.Sin(Time.fixedTime + i);

            planets[i].GetComponent<Renderer>().material.SetFloat("_Metallic", Random.value);
            planets[i].GetComponent<Renderer>().material.SetFloat("_Glossiness", Random.value);
            planets[i].transform.localPosition = new Vector3(radius * vertical, radius * wave * 1 / 2, radius * horizontal);
            //planets[i].transform.RotateAround(bigplanet.transform.position, Vector3.up, Random.Range(0, 360) * Time.fixedTime);
            planets[i].transform.localRotation = Quaternion.Euler(Random.Range(0, 360), Random.Range(0, 360), Random.Range(0, 360));
            //Vector3 direction = (bigplanet.transform.position - planets[i].transform.position).normalized;
            //planets[i].transform.position = bigplanet.transform.position + direction * 5;
        }

        bigplanet.localRotation = Quaternion.Euler(Random.Range(0, 360), Random.Range(0, 360), Random.Range(0, 360));
    }
}