using UnityEngine;

public class PlayerSetup : MonoBehaviour
{
    public Transform playerCamera;

    private void Start()
    {
        float eyeHeight =
            GameSettings.Instance.EyeHeightMeters;

        Vector3 cameraPosition =
            playerCamera.localPosition;

        cameraPosition.y = eyeHeight;

        playerCamera.localPosition = cameraPosition;
    }
}