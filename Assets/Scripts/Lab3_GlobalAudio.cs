using UnityEngine;

public class Lab3_GlobalAudio : MonoBehaviour
{
    bool muted = false;
    bool paused = false;

    void Update()
    {
        // M: Mute / Unmute toàn bộ audio
        if (Input.GetKeyDown(KeyCode.M))
        {
            muted = !muted;
            AudioListener.volume = muted ? 0f : 1f;
        }

        // P: Pause / Resume toàn bộ audio
        if (Input.GetKeyDown(KeyCode.P))
        {
            paused = !paused;
            AudioListener.pause = paused;
        }
    }
}
