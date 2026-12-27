using System;
using Unity.XR.CoreUtils;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.XR.Management;
using UnityEditor.XR.Management.Metadata;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.XR;
using UnityEngine.Rendering;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.Management;

public static class BuildScript {
  public static void Build() {
    var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene);
    new GameObject("AR Session", typeof(ARSession), typeof(ARInputManager));
    var origin = new GameObject("XR Origin").AddComponent<XROrigin>();
    var cam = new GameObject("Camera", typeof(Camera), typeof(AudioListener), typeof(ARCameraManager), typeof(ARCameraBackground), typeof(TrackedPoseDriver));
    cam.tag = "MainCamera"; cam.transform.SetParent(origin.transform);
    var c = cam.GetComponent<Camera>(); c.clearFlags = CameraClearFlags.SolidColor; c.backgroundColor = Color.black; c.nearClipPlane = .1f;
    origin.Camera = c; origin.CameraFloorOffsetObject = origin.gameObject;
    var pose = cam.GetComponent<TrackedPoseDriver>();
    var pos = new InputAction("pos", binding: "<HandheldARInputDevice>/devicePosition", expectedControlType: "Vector3");
    var rot = new InputAction("rot", binding: "<HandheldARInputDevice>/deviceRotation", expectedControlType: "Quaternion");
    pose.positionInput = new InputActionProperty(pos);
    pose.rotationInput = new InputActionProperty(rot);
    var game = new GameObject("Game");
    var gm = game.AddComponent<GameManager>();
    gm.weapon = game.AddComponent<WeaponController>();
    gm.player = cam.AddComponent<PlayerHealth>();
    game.AddComponent<HudController>();
    gm.droneMat = Mat("Drone", Color.red);
    gm.ammoMat = Mat("Ammo", Color.green);
    EditorSceneManager.SaveScene(scene, "Assets/Main.unity");

    var xr = ScriptableObject.CreateInstance<XRGeneralSettingsPerBuildTarget>();
    AssetDatabase.CreateAsset(xr, "Assets/XRSettings.asset");
    EditorBuildSettings.AddConfigObject(XRGeneralSettings.k_SettingsKey, xr, true);
    xr.CreateDefaultSettingsForBuildTarget(BuildTargetGroup.Android);
    xr.CreateDefaultManagerSettingsForBuildTarget(BuildTargetGroup.Android);
    XRPackageMetadataStore.AssignLoader(xr.ManagerSettingsForBuildTarget(BuildTargetGroup.Android), "UnityEngine.XR.ARCore.ARCoreLoader", BuildTargetGroup.Android);
    AssetDatabase.SaveAssets();

    PlayerSettings.SetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.Android, "com.mehidi.arfps");
    PlayerSettings.SetScriptingBackend(UnityEditor.Build.NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
    PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
    PlayerSettings.Android.minSdkVersion = (AndroidSdkVersions)24;
    PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android, false);
    PlayerSettings.SetGraphicsAPIs(BuildTarget.Android, new[] { GraphicsDeviceType.OpenGLES3 });
    PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
    EditorUserBuildSettings.buildAppBundle = false;

    var args = Environment.GetCommandLineArgs();
    int i = Array.IndexOf(args, "-customBuildPath");
    var path = i >= 0 ? args[i + 1] : "build/Android/arfps.apk";
    var report = BuildPipeline.BuildPlayer(new[] { "Assets/Main.unity" }, path, BuildTarget.Android, BuildOptions.None);
    if (report.summary.result != UnityEditor.Build.Reporting.BuildResult.Succeeded) EditorApplication.Exit(1);
  }
  static Material Mat(string name, Color color) {
    var m = new Material(Shader.Find("Standard")) { color = color };
    m.EnableKeyword("_EMISSION"); m.SetColor("_EmissionColor", color * .6f);
    AssetDatabase.CreateAsset(m, $"Assets/{name}.mat");
    return m;
  }
}
