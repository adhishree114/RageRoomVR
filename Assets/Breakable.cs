using UnityEngine;

public class Breakable : MonoBehaviour
{
    public float minSpeed = 2f;

    void OnCollisionEnter(Collision collision)
    {
        BatSpeed bat = collision.gameObject.GetComponentInParent<BatSpeed>();
        if (bat != null && bat.speed > minSpeed)
        {
            FindAnyObjectByType<GameManager>().AddScore();
            Destroy(gameObject);
        }
    }
}