using DG.Tweening;
using UnityEngine;
using Cysharp.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;


public class MovingPlatform : MonoBehaviour
{
    [Header("Platform Settings")]
    public List<Vector3> waypoints;

    [Header("Movement Settings")]
    [SerializeField] private float timeBetweenWaypoints = 2f;
    [SerializeField] private float waitTimeAtWaypoints = 1f;
    [SerializeField] private float speed = 1f;


    float elapsedTime = 0f;
    float timeToNextWaypoint = 0f;


    private int prevWaypointIndex = 0;
    private int targetWaypointIndex = 0;

    private void Start()
    {
        if (waypoints.Count == 0)
        {
            Debug.LogError("No waypoints assigned to the MovingPlatform.");
            enabled = false;
            return;
        }

        waypoints = waypoints.Select((pt) => transform.TransformPoint(pt)).ToList(); // Convert to local space

        // MovePlatform().Forget();
    }

    private void FixedUpdate()
    {
        elapsedTime += Time.deltaTime;
        var elsapedPercentage = elapsedTime / timeToNextWaypoint;
        // Ensure the platform moves smoothly with physics interactions
        transform.position = Vector3.Lerp(waypoints[prevWaypointIndex], waypoints[targetWaypointIndex], elsapedPercentage);

        if (elsapedPercentage >= 1f)
        {
            TargetNextWaypoint();
        }
    }

    private void TargetNextWaypoint()
    {
        prevWaypointIndex = targetWaypointIndex;
        targetWaypointIndex = (targetWaypointIndex + 1) % waypoints.Count;

        elapsedTime = 0f;

        var distance = Vector3.Distance(waypoints[prevWaypointIndex], waypoints[targetWaypointIndex]);
        timeToNextWaypoint = distance / speed;
    }

    // private async UniTask MovePlatform()
    // {
    //     await transform.DOMove(waypoints[currentWaypointIndex], timeBetweenWaypoints).SetEase(Ease.OutCubic).AsyncWaitForCompletion();
    //
    //     currentWaypointIndex = (currentWaypointIndex + 1) % waypoints.Count;
    //     await UniTask.WaitForSeconds(waitTimeAtWaypoints);
    //
    //     MovePlatform().Forget();
    // }

    // Add this inside the MovingPlatform class
    private void OnDrawGizmos()
    {
        if (waypoints == null || waypoints.Count < 2) return;

        Gizmos.color = Color.yellow;
        for (int i = 0; i < waypoints.Count; i++)
        {
            Vector3 worldPt = transform.TransformPoint(waypoints[i]);
            Vector3 nextPt = transform.TransformPoint(waypoints[(i + 1) % waypoints.Count]);

            Gizmos.DrawSphere(worldPt, 0.2f); // Draw a small ball at each point
            Gizmos.DrawLine(worldPt, nextPt); // Draw a line between points
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Collision detected with: " + other.gameObject.name);
        if (other.transform.CompareTag("Player"))
        {
            other.transform.SetParent(transform);
        }
    }

    private void OnTriggerExit(Collider other)
    {

        Debug.Log("Collision exit detected with: " + other.gameObject.name);
        if (other.transform.CompareTag("Player"))
        {
            other.transform.SetParent(null);
        }
    }
}


