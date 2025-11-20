using System.Collections;
using UnityEngine;

public class TargetSpawner : MonoBehaviour
{
    [SerializeField] private TargetPool _targetPool;
    [SerializeField] private Transform _spawnPosition;
    
    private Target _target;

    private void Start()
    {
        _spawnPosition.transform.position = new Vector3(-4.8f, 1.5f, -6.096f);
        
        StartCoroutine(SpawnObject());
    }
    private IEnumerator SpawnObject()
    {
        while (true)
        {       
            _target = _targetPool.GetObject();
            _target.transform.position = _spawnPosition.position;
           
            yield return new WaitForSeconds(2);
        }

    }
}
