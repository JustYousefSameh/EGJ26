using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(MovingPlatform))]
public class MovingPlatformEditor : Editor
{
    private void OnSceneGUI()
    {
        MovingPlatform platform = (MovingPlatform)target;

        for (int i = 0; i < platform.waypoints.Count; i++)
        {
            // Convert local waypoint to world space for the handle
            Vector3 worldPt = platform.transform.TransformPoint(platform.waypoints[i]);

            EditorGUI.BeginChangeCheck();

            // Create the draggable handle
            Vector3 newWorldPt = Handles.PositionHandle(worldPt, Quaternion.identity);

            if (EditorGUI.EndChangeCheck())
            {
                Undo.RecordObject(platform, "Move Waypoint");
                // Convert back to local space and save
                platform.waypoints[i] = platform.transform.InverseTransformPoint(newWorldPt);
            }

            // Draw a line to the next waypoint
            Handles.color = Color.cyan;
            Vector3 nextPt = platform.transform.TransformPoint(platform.waypoints[(i + 1) % platform.waypoints.Count]);
            Handles.DrawDottedLine(worldPt, nextPt, 2.0f);
        }
    }
}
