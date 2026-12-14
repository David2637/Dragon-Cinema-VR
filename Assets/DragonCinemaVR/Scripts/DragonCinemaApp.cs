using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;
using UnityEngine.UI;
using System.Collections;

namespace DragonCinemaVR
{
    public class DragonCinemaApp : MonoBehaviour
    {
        public static DragonCinemaApp Instance { get; private set; }
        public VideoPlayer Player { get; private set; }
        public Text StatusText { get; set; }
        public Transform ScreenTransform { get; set; }

        void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        public void OpenAR() => SceneManager.LoadScene("ARCinema");
        public void OpenVirtualCinema() => SceneManager.LoadScene("VirtualCinema");
        public void OpenMenu() => SceneManager.LoadScene("MainMenu");
        public void Quit() => Application.Quit();

        public void SetPlayer(VideoPlayer player) => Player = player;
        public void TogglePlayback()
        {
            if (Player == null) return;
            if (Player.isPlaying) Player.Pause(); else Player.Play();
        }
        public void StopPlayback() { if (Player != null) Player.Stop(); }

        public void ResizeScreen(float multiplier)
        {
            if (ScreenTransform != null) ScreenTransform.localScale *= multiplier;
        }

        public void RecenterScreen()
        {
            if (ScreenTransform == null || Camera.main == null) return;
            var camera = Camera.main.transform;
            var forward = Vector3.ProjectOnPlane(camera.forward, Vector3.up).normalized;
            if (forward.sqrMagnitude < .01f) forward = Vector3.forward;
            ScreenTransform.position = camera.position + forward * 2.2f;
            ScreenTransform.rotation = Quaternion.LookRotation(forward, Vector3.up);
        }
    }
}
