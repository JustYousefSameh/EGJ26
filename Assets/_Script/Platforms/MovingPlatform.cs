using DG.Tweening;
using UnityEngine;
using Cysharp.Threading.Tasks;
using System.Collections.Generic;


public class MovingPlatform : MonoBehaviour
{
    [Header("Platform Settings")]
    public List<Vector3> waypoints;

    [Header("Movement Settings")]
    [SerializeField] private float timeBetweenWaypoints = 2f;

    private int currentWaypointIndex = 0;

    private void Start()
    {
        if (waypoints.Count == 0)
        {
            Debug.LogError("No waypoints assigned to the MovingPlatform.");
            enabled = false;
            return;
        }
    }



    private async UniTask MovePlatform()
    {
        // await transform.DOMove(waypoints[currentWaypointIndex].position, timeBetweenWaypoints).SetEase(Ease.OutCubic).AsyncWaitForCompletion();

        currentWaypointIndex = (currentWaypointIndex + 1) % waypoints.Count;
        await UniTask.WaitForSeconds(timeBetweenWaypoints);

        MovePlatform().Forget();
    }
}

