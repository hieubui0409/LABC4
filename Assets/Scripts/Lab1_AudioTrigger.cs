using UnityEngine;

public class Lab1_AudioTrigger : MonoBehaviour
{
    public AudioSource audioSource;

    void Reset()
    {
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
            audioSource.Play();

        if (Input.GetKeyDown(KeyCode.S))
            audioSource.Stop();
    }
}
