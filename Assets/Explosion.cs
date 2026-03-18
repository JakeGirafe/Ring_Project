using UnityEngine;

public class Explosion : MonoBehaviour
{
    public GameObject x;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter(Collider other)
    {
        Destroy(gameObject);
        Instantiate(x, transform.position, transform.rotation);
    }
}
