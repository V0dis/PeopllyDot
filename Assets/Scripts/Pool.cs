using System.Collections.Generic;
using UnityEngine;

public class Pool : MonoBehaviour
{
    [SerializeField] private Enemy _enemy;
    [SerializeField] private int _poolSize = 10;

    private Stack<Enemy> _pool = new Stack<Enemy>();

    public bool IsEmpty { get; private set; } = false;

    private void Awake()
    {
        CreatePool();
    }

    public Enemy Get()
    {
        Enemy enemy = _pool.Pop();

        if (_pool.Count == 0)
            IsEmpty = true;
        
        return enemy;
    }
    
    private void CreatePool()
    {
        for (int i = 0; i < _poolSize; i++)
            Create();
    }

    private void Create()
    {
        Enemy instance = Instantiate(_enemy);
        
        instance.gameObject.SetActive(false);
        
        _pool.Push(instance);
    }
}