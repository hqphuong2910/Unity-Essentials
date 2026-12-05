using UnityEngine;

public class Collectible : MonoBehaviour
{
    public float rotationSpeed = 0.25f;

    // Update is called once per frame
    private void Update()
    {
        transform.Rotate(0, rotationSpeed, 0);
    }

    private void OnTriggerEnter(Collider other)
    {
        Destroy(gameObject);
    }
}