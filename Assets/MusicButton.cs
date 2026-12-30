using UnityEngine;

public class MusicButton : MonoBehaviour
{
    public AudioSource speaker;
    public AudioClip song;

    void OnTriggerEnter(Collider other)
{
    if (other.GetComponentInParent<BatSpeed>() != null)
    {
        speaker.clip = song;
        speaker.Play();
    }
}
}