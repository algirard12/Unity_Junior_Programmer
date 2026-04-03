using UnityEngine;

public class DestroyOutOfBand : MonoBehaviour
{
    private float topBand = 30;
    private float lowerBand = -10;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (transform.position.z > topBand)
        {
            Destroy(gameObject);
        }
        else if (transform.position.z < lowerBand)
        {
            Debug.Log("Game Over");
            Destroy(gameObject);
        }
    }
}
