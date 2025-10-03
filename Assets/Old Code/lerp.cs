using UnityEngine;
using static UnityEngine.Mathf;
public class MathSurface : MonoBehaviour
{
    [SerializeField]
    GameObject SpherePreFab;

    public int gridSize = 10;
    public float spacing = 1.0f;
    public float amplitude = 1.0f;
    public float frequency = 1.0f;
    private GameObject[,,] boxes;

    void Start()
    {
        boxes = new GameObject[gridSize, gridSize, 4];

        for (int x = 0; x < gridSize; x++)
        {
            for (int z = 0; z < gridSize; z++)
            {
                Vector3 positionq1 = new Vector3(x * spacing, 0, z * spacing);
                Vector3 positionq2 = new Vector3(x * spacing * -1, 0, z * spacing);
                Vector3 positionq3 = new Vector3(x * spacing * -1, 0, z * spacing * -1);
                Vector3 positionq4 = new Vector3(x * spacing, 0, z * spacing * -1);
                GameObject b1 = Instantiate(SpherePreFab, positionq1, Quaternion.identity);
                GameObject b2 = Instantiate(SpherePreFab, positionq2, Quaternion.identity);
                GameObject b3 = Instantiate(SpherePreFab, positionq3, Quaternion.identity);
                GameObject b4 = Instantiate(SpherePreFab, positionq4, Quaternion.identity);
                boxes[x, z, 0] = b1;
                boxes[x, z, 1] = b2;
                boxes[x, z, 2] = b3;
                boxes[x, z, 3] = b4;
               
            }
        }
    }

    void Update()
    {
        for (int x = 0; x < gridSize; x++)
        {
            for (int z = 0; z < gridSize; z++)
            {
                for (int i = 0; i < 4; i++)
                {
                    GameObject box = boxes[x, z, i];
                    Vector3 position = box.transform.position;
                    position.y = Pow(x, 2) + Pow(z, 2);
                    box.transform.position = position;

                    // Apply color based on Y-position
                    Renderer renderer = box.GetComponent<Renderer>();
                    float colorValue = (position.y + amplitude) / (2 * amplitude); // Normalize between 0 and 1
                    renderer.material.color = Color.Lerp(Color.blue, Color.red, colorValue);
                }
            }
        }
    }
}
