using UnityEngine;
using System.Collections.Generic;

public class Enemy : MonoBehaviour
{
    [SerializeField] private Mover _mover;
    [SerializeField] private Route _route;

    private void OnEnable()
    {
        _mover.IsReached += SelectTarget;
    }

    private void Update()
    {
        _mover.Move();
    }

    private void OnDisable()
    {
        _mover.IsReached -= SelectTarget;
    }

    public void Initialize(List<Transform> waypoints)
    {
        _mover.Initialize();
        _route.Initialize(waypoints);
        
        _mover.SetTarget(_route.GetWaypoint());
    }

    private void SelectTarget()
    {
        _mover.SetTarget(_route.GetWaypoint());
    }
}