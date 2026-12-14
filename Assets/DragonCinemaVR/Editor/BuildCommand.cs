using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEditor.Build;
using UnityEngine;
using System.IO;

namespace DragonCinemaVR.Editor
{
    public static class BuildCommand
    {
        public static void BuildAndroid()
        {
            DragonCinemaSceneBuilder.GenerateAll();
            EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);
            PlayerSettings.companyName = "Dragon";
            PlayerSettings.productName = "Dragon Cinema VR";
            PlayerSettings.applicationIdentifier = "com.dragon.cinemavr";
            PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
            string[] scenes = {
                "Assets/DragonCinemaVR/Scenes/MainMenu.unity",
                "Assets/DragonCinemaVR/Scenes/ARCinema.unity",
                "Assets/DragonCinemaVR/Scenes/VirtualCinema.unity"
            };
            Directory.CreateDirectory("Builds/Android");
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions {
                scenes = scenes,
                locationPathName = "Builds/Android/DragonCinemaVR.apk",
                target = BuildTarget.Android,
                options = BuildOptions.None
            });
            if(report.summary.result != BuildResult.Succeeded)
                throw new BuildFailedException("Dragon Cinema VR Android build failed: " + report.summary.result);
            Debug.Log("Dragon Cinema VR APK: " + report.summary.outputPath);
        }
    }
}
