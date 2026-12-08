using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.XR.Management;

public class MainMenuDisableVR : MonoBehaviour
{
    [Header("Scene Settings")]
    [Tooltip("VR stays disabled in scenes with this build index or lower.")]
    public int lastNonVRSceneIndex = 2;

    private bool isStartingXR = false;

    private XRManagerSettings XRManager
    {
        get
        {
            if (XRGeneralSettings.Instance == null)
                return null;

            return XRGeneralSettings.Instance.Manager;
        }
    }

    private void Awake()
    {
        // Keep this controller alive when changing scenes.
        DontDestroyOnLoad(gameObject);

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void Start()
    {
        // Make sure the MainMenu starts in 2D.
        if (SceneManager.GetActiveScene().buildIndex <= lastNonVRSceneIndex)
        {
            DisableXR();
        }
        else
        {
            StartCoroutine(StartXR());
        }
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.buildIndex <= lastNonVRSceneIndex)
        {
            // Main menu / calibration scenes: 2D mode.
            DisableXR();
        }
        else
        {
            // Gameplay scenes: VR mode.
            if (XRManager != null && !XRManager.isInitializationComplete)
            {
                StartCoroutine(StartXR());
            }
        }
    }

    private void DisableXR()
    {
        XRManagerSettings manager = XRManager;

        if (manager == null)
            return;

        if (manager.isInitializationComplete)
        {
            manager.StopSubsystems();
            manager.DeinitializeLoader();
        }

        // Restore normal camera proportions for the 2D menu.
        Camera mainCamera = Camera.main;

        if (mainCamera != null)
        {
            mainCamera.ResetAspect();
            mainCamera.fieldOfView = 60f;
            mainCamera.ResetProjectionMatrix();
        }

        isStartingXR = false;
    }

    private IEnumerator StartXR()
    {
        XRManagerSettings manager = XRManager;

        if (manager == null)
        {
            yield break;
        }

        if (manager.isInitializationComplete)
        {
            manager.StartSubsystems();
            yield break;
        }

        if (isStartingXR)
            yield break;

        isStartingXR = true;

        yield return manager.InitializeLoader();

        if (manager.activeLoader == null)
        {
            isStartingXR = false;
            yield break;
        }

        manager.StartSubsystems();

        yield return null;

        isStartingXR = false;

    }
}
