using UnityEngine;

public class Obstacle : MonoBehaviour
{
    public float destroyZ = -10f;
    public float moveSpeed = 8f;

    void Update()
    {
        transform.Translate(Vector3.back * moveSpeed * Time.deltaTime, Space.World);
        if (transform.position.z < destroyZ)
            Destroy(gameObject);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            GameManager.Instance.GameOver();
        }
    }
}
