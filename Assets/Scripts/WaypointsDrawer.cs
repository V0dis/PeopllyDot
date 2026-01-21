using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class WaypointsDrawer : MonoBehaviour
{
    [Header("Settings")]
    [Header("Waypoint")]
    [SerializeField] private Color _waypointColor = Color.cyan;
    [SerializeField] private float _waypointSphereSize = 0.25f;
    
    [Header("Header")]
    [SerializeField] private Color _headerColor = Color.darkRed;
    [SerializeField] private float _waypointHeaderSize = 0.25f;

    [Header("Path")]
    [SerializeField] private Color _lineColor = Color.grey;
    [SerializeField] private Color _directionColor = Color.red;
    [SerializeField] private float _drawLength = 0.5f;
    
    [Header("Name")]
    [SerializeField] private int _nameSize = 11;
    [SerializeField] private float _namePosition = 1;
    
    [SerializeField] private HeaderWaypoints _headerWaypoints;

    private List<Transform> _waypoints;
    
    private void OnDrawGizmos()
    {
        DrawHeader();

        _waypoints = _headerWaypoints.GetWaypoints();

        if (_waypoints == null || _waypoints.Count < 2) return;

        for (int i = 0; i < _waypoints.Count; i++)
        {
            Transform waypoint = _waypoints[i];
            
            DrawWaypoint(waypoint);
            DrawName(waypoint);
            DrawPath(waypoint, i);
        }
    }

    private void DrawPath(Transform waypoint, int index)
    {
        int nextIndex = (index + 1) % _waypoints.Count;
        
        Vector3 nextPosition = _waypoints[nextIndex].position;
        
        DrawLine(waypoint.position, nextPosition);
        DrawDirection(waypoint.position, nextPosition);
    }

    private void DrawLine(Vector3 currentPosition, Vector3 nextPosition)
    {
        Gizmos.color = _lineColor;
        Gizmos.DrawLine(currentPosition, nextPosition);
    }

    private void DrawDirection(Vector3 currentPosition, Vector3 nextWaypointPosition)
    {
        Gizmos.color = _directionColor;
        float arrowLength = 0.2f;
        float arrowWidth = 0.05f;

        Vector3 direction = (nextWaypointPosition - currentPosition).normalized;
        Vector3 endOfLine = currentPosition + direction * _drawLength;
        Gizmos.DrawLine(currentPosition, endOfLine);

        Vector3 arrowBack = endOfLine - direction * arrowLength;
        Gizmos.DrawLine(endOfLine, arrowBack + Vector3.up * arrowWidth);
        Gizmos.DrawLine(endOfLine, arrowBack - Vector3.up * arrowWidth);
    }
    
    private void DrawName(Transform waypoint)
    {
        Handles.Label(waypoint.position + Vector3.up * _namePosition, waypoint.name,
            new GUIStyle { normal = { textColor = _waypointColor }, fontSize = _nameSize });
    }

    private void DrawWaypoint(Transform waypoint)
    {
        Gizmos.color = _waypointColor;
        Gizmos.DrawSphere(waypoint.position, _waypointSphereSize);
    }
    
    private void DrawHeader()
    {
        Gizmos.color = _headerColor;
        Gizmos.DrawSphere(transform.position, _waypointHeaderSize);
    }
}