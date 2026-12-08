using UnityEngine;

public class PlayerSpawn : MonoBehaviour
{
    [SerializeField] private Transform archaicSpawn;
    [SerializeField] private Transform classicalSpawn;
    [SerializeField] private Transform hellenisticSpawn;

    void Start()
    {
        Transform spawnPoint = null;
        float? rotationY = null;

        switch (Teleport.PreviousScene)
        {
            case "Archaic":
                spawnPoint = archaicSpawn;
                rotationY = 90f;
                break;

            case "Classical":
                spawnPoint = classicalSpawn;
                break;

            case "Hellenistic":
                spawnPoint = hellenisticSpawn;
                rotationY = -90f;
                break;
        }

        if (spawnPoint != null)
        {
            transform.position = new Vector3(
                spawnPoint.position.x,
                transform.position.y,
                spawnPoint.position.z
            );

            if (rotationY.HasValue)
            {
                Vector3 rotation = transform.eulerAngles;
                rotation.y = rotationY.Value;
                transform.eulerAngles = rotation;
            }
        }
    }
}