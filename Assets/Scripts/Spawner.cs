using System.Collections;
using UnityEngine;
using Random = UnityEngine.Random;

public class Spawner : MonoBehaviour
{
    [SerializeField] private Pool _pool;
    [SerializeField] private float _radiusSpawn = 15f;
    [SerializeField] private float _interval = 2f;
    [SerializeField] private HeaderWaypoints _headerWaypoints;

    private Coroutine _spawnRoutine;

    private void OnEnable()
    {
        _spawnRoutine = StartCoroutine(SpawnLoop());
    }

    private IEnumerator SpawnLoop()
    {
        var wait = new WaitForSeconds(_interval);
        
        while (_pool.IsEmpty == false)
        {
            Enemy enemy = _pool.Get();
            
            if(enemy == null)
                yield break;
            
            enemy.gameObject.SetActive(true);
            
            float randomAngle = Random.Range(0f, 360f);
            enemy.transform.rotation = Quaternion.Euler(0f, randomAngle, 0f);
            enemy.transform.position = SelectRandomPlace();
            
            enemy.Initialize(_headerWaypoints.GetWaypoints());

            yield return wait;
        }
    }

    private Vector3 SelectRandomPlace()
    {
        return new Vector3(
            transform.position.x + (Random.value - 0.5f) * 2 * _radiusSpawn,
            transform.position.y,
            transform.position.z + (Random.value - 0.5f) * 2 * _radiusSpawn);
    }
}