using System;
using UnityEngine;

public class Mover : MonoBehaviour
{
    [SerializeField] private float _speed = 1f;
    [SerializeField] private float _rangeToChange = 0.5f;
    
    private float _sqrRange;
    private Transform _waypoint;
    
    public event Action IsReached;

    public void Initialize()
    {
        _sqrRange = _rangeToChange * _rangeToChange;
    }

    public void SetTarget(Transform waypoint)
    {
        _waypoint = waypoint;
    }

    public void Move()
    {
        LookAtTarget(_waypoint);
        
        transform.Translate(Vector3.forward * (_speed * Time.deltaTime));
        
        if((transform.position - _waypoint.position).sqrMagnitude < _sqrRange)
            IsReached?.Invoke();
    }

    private void LookAtTarget(Transform waypoint)
    { 
        transform.LookAt(waypoint.transform.position);
    }
}
