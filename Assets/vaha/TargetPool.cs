using System.Collections.Generic;
using UnityEngine;

public class TargetPool : MonoBehaviour
{
    [SerializeField] private Target _prefub;

    private List<Target> _targets;

    private int _maxValue = 15;

    public string _tag = "One";

    private void Awake()
    {
        _targets = new List<Target>();

        Create();
    }

    public Target GetObject() 
    {
        for(int i = 0; i < _maxValue; i++)
        {
            if (!_targets[i].gameObject.activeInHierarchy)
            {
                _targets[i].gameObject.SetActive(true);

                return _targets[i];
            }
        }
        return null;   
    }

    private void Create()
    {
        for (int i = 0; i < _maxValue; i++)
        {
            _targets.Add(Instantiate(_prefub));

            _targets[i].gameObject.SetActive(false);

            _targets[i].tag = _tag;

            _targets[i].transform.parent = transform;
        }
    }
}
