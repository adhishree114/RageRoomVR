using UnityEngine;
using UnityEngine.SceneManagement;

public class ReplayButton : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
{
    if (other.GetComponentInParent<BatSpeed>() != null)
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
}