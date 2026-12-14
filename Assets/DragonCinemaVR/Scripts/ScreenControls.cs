using UnityEngine;
using UnityEngine.Video;
using UnityEngine.UI;

namespace DragonCinemaVR
{
    public class ScreenControls : MonoBehaviour
    {
        [SerializeField] VideoPlayer videoPlayer;
        [SerializeField] Transform screen;
        [SerializeField] Text playbackLabel;

        void Start()
        {
            if (videoPlayer != null) DragonCinemaApp.Instance?.SetPlayer(videoPlayer);
            if (screen != null && DragonCinemaApp.Instance != null)
                DragonCinemaApp.Instance.ScreenTransform = screen;
            Refresh();
        }

        public void PlayPause()
        {
            if (videoPlayer == null) return;
            if (videoPlayer.isPlaying) videoPlayer.Pause(); else videoPlayer.Play();
            Refresh();
        }

        public void Stop()
        {
            if (videoPlayer != null) videoPlayer.Stop();
            Refresh();
        }

        public void Bigger() { if (screen != null) screen.localScale *= 1.12f; }
        public void Smaller() { if (screen != null) screen.localScale *= .89f; }
        public void Recenter() => DragonCinemaApp.Instance?.RecenterScreen();

        void Refresh()
        {
            if (playbackLabel != null)
                playbackLabel.text = videoPlayer != null && videoPlayer.isPlaying ? "PAUSE" : "PLAY";
        }
    }
}
