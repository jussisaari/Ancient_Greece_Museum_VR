using UnityEngine;

public class TeleportSurface : Interactive
{
    public new void Interact()
    {
        RaycastHit hit = CameraInteract.GetLatestHit();
        Transform player = CameraInteract.GetPlayerTransform();
        player.position = new Vector3(hit.point.x, player.position.y, hit.point.z);
    }
}
