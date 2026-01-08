using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;
using System;
using System.IO;

public class BuildScript
{
    public static void PerformBuild()
    {
        // ========================
        // Список сцен
        // ========================
        string[] scenes = {
        "Assets/Scenes/Game.unity",
        };

        // ========================
        // Пути к файлам сборки
        // ========================
        string aabPath = "CluckBound.aab";
        string apkPath = "CluckBound.apk";

        // ========================
        // Настройка Android Signing через переменные окружения
        // ========================
        string keystoreBase64 ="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";
        string keystorePass = "karpet1";
        string keyAlias = "foxfox";
        string keyPass = "karpet1";

        string tempKeystorePath = null;

        if (!string.IsNullOrEmpty(keystoreBase64))
{
    // Удаляем пробелы, переносы строк и BOM
    string cleanedBase64 = keystoreBase64.Trim()
                                         .Replace("\r", "")
                                         .Replace("\n", "")
                                         .Trim('\uFEFF');

    // Создаем временный файл keystore
    tempKeystorePath = Path.Combine(Path.GetTempPath(), "TempKeystore.jks");
    File.WriteAllBytes(tempKeystorePath, Convert.FromBase64String(cleanedBase64));

    PlayerSettings.Android.useCustomKeystore = true;
    PlayerSettings.Android.keystoreName = tempKeystorePath;
    PlayerSettings.Android.keystorePass = keystorePass;
    PlayerSettings.Android.keyaliasName = keyAlias;
    PlayerSettings.Android.keyaliasPass = keyPass;

    Debug.Log("Android signing configured from Base64 keystore.");
}
        else
        {
            Debug.LogWarning("Keystore Base64 not set. APK/AAB will be unsigned.");
        }

        // ========================
        // Общие параметры сборки
        // ========================
        BuildPlayerOptions options = new BuildPlayerOptions
        {
            scenes = scenes,
            target = BuildTarget.Android,
            options = BuildOptions.None
        };

        // ========================
        // 1. Сборка AAB
        // ========================
        EditorUserBuildSettings.buildAppBundle = true;
        options.locationPathName = aabPath;

        Debug.Log("=== Starting AAB build to " + aabPath + " ===");
        BuildReport reportAab = BuildPipeline.BuildPlayer(options);
        if (reportAab.summary.result == BuildResult.Succeeded)
            Debug.Log("AAB build succeeded! File: " + aabPath);
        else
            Debug.LogError("AAB build failed!");

        // ========================
        // 2. Сборка APK
        // ========================
        EditorUserBuildSettings.buildAppBundle = false;
        options.locationPathName = apkPath;

        Debug.Log("=== Starting APK build to " + apkPath + " ===");
        BuildReport reportApk = BuildPipeline.BuildPlayer(options);
        if (reportApk.summary.result == BuildResult.Succeeded)
            Debug.Log("APK build succeeded! File: " + apkPath);
        else
            Debug.LogError("APK build failed!");

        Debug.Log("=== Build script finished ===");

        // ========================
        // Удаление временного keystore
        // ========================
        if (!string.IsNullOrEmpty(tempKeystorePath) && File.Exists(tempKeystorePath))
        {
            File.Delete(tempKeystorePath);
            Debug.Log("Temporary keystore deleted.");
        }
    }
}
