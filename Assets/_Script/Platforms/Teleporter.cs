using UnityEngine;

public class Teleporter : MonoBehaviour
{
    [SerializeField] Teleporter targetTeleporter;

    const float ChargeUpDuration = 2f;
    float stayDuration = 0f;
    bool isChargingUp = false;

    Transform playerTransform;

    void Update()
    {
        if (isChargingUp)
        {
            stayDuration += Time.deltaTime;
            if (stayDuration >= ChargeUpDuration)
            {
                playerTransform.position = targetTeleporter.transform.position;

                // Teleportation logic will be handled in OnTriggerStay
                isChargingUp = false; // Reset charging state after teleportation
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // VFX
            isChargingUp = true;
            playerTransform = other.transform;
            stayDuration = 0f;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerTransform = null;
            isChargingUp = false; // Reset charging state if player leaves the teleporter
            stayDuration = 0f;
        }
    }
}
