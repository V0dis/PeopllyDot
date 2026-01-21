using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class HeaderWaypoints : MonoBehaviour
{
    [SerializeField] private List<Transform> _waypoints;

    public List<Transform> GetWaypoints()
    {
        return new List<Transform>(_waypoints);
    }
}
