using UnityEngine;
using UnityEngine.Video;

public class Lab7_VideoControls : MonoBehaviour
{
    [Header("References")]
    public VideoPlayer videoPlayer;
    public GameObject controlPanel;

    [Header("Playlist")]
    public VideoClip[] videoClips;
    private int currentIndex = 0;

    void Start()
    {
        // Nếu có list clip và VideoPlayer chưa có clip thì gán clip đầu
        if (videoPlayer != null && videoClips != null && videoClips.Length > 0)
        {
            if (videoPlayer.clip == null)
                videoPlayer.clip = videoClips[0];
        }
    }

    void Update()
    {
        // Space = Play/Pause
        if (Input.GetKeyDown(KeyCode.Space))
            TogglePlayPause();

        // F = Fullscreen
        if (Input.GetKeyDown(KeyCode.F))
            ToggleFullscreen();

        // H = Hide/Show UI
        if (Input.GetKeyDown(KeyCode.H))
            ToggleUI();
    }

    // ====== UI Buttons ======

    // Button_PlayPause -> OnClick -> Lab7_VideoControls.TogglePlay_toggle()
    public void TogglePlay_toggle()
    {
        TogglePlayPause();
    }

    // Button_Stop -> OnClick -> Lab7_VideoControls.StopVideo()
    public void StopVideo()
    {
        if (videoPlayer == null) return;
        videoPlayer.Stop();
    }

    // Button_NextVideo -> OnClick -> Lab7_VideoControls.NextVideo()
    public void NextVideo()
    {
        if (videoPlayer == null) return;
        if (videoClips == null || videoClips.Length == 0) return;

        currentIndex = (currentIndex + 1) % videoClips.Length;
        videoPlayer.clip = videoClips[currentIndex];
        videoPlayer.Play();
    }

    // Button_Fullscreen -> OnClick -> Lab7_VideoControls.ToggleFullscreen()
    public void ToggleFullscreen()
    {
        Screen.fullScreen = !Screen.fullScreen;
    }

    // (Nếu có button ẩn/hiện UI) -> OnClick -> Lab7_VideoControls.ToggleUI()
    public void ToggleUI()
    {
        if (controlPanel == null) return;
        controlPanel.SetActive(!controlPanel.activeSelf);
    }

    // ====== Internal ======
    private void TogglePlayPause()
    {
        if (videoPlayer == null) return;

        if (videoPlayer.isPlaying)
            videoPlayer.Pause();
        else
            videoPlayer.Play();
    }
}
