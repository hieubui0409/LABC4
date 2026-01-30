using UnityEngine;
using UnityEngine.Video;

public class Lab5_PlayVideo : MonoBehaviour
{
    public VideoPlayer videoPlayer;

    void Reset()
    {
        videoPlayer = GetComponent<VideoPlayer>();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.V))
        {
            if (videoPlayer != null)
                videoPlayer.Play();
        }
    }
}
