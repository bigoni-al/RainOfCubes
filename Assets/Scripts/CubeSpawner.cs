using System.Collections;
using UnityEngine;
using System;

public class CubeSpawner : Spawner<Cube>
{
    [SerializeField] private Transform _spawner;
    [SerializeField] private float _delay = 1f;

    private float _shiftPositionX = 10f;
    private float _shiftPositionZ = 10f;
    private WaitForSecondsRealtime _wait;

    public event Action<Vector3> CubeReturned;
 
    protected override void Awake()
    {
        base.Awake();

        _wait = new WaitForSecondsRealtime(_delay);
    }

    private void Start()
    {
        StartCoroutine(CreateCubes());
    }

    protected override void ActionOnGet(Cube obj)
    {
        base.ActionOnGet(obj);
        obj.transform.position = GetStartPosition();
        obj.gameObject.SetActive(true);
        obj.LifeExpired += ReturnToPool;
    }

    protected override void ActionOnRelease(Cube obj)
    {
        base.ActionOnRelease(obj);
        obj.ResetState();
        obj.gameObject.SetActive(false);
        obj.LifeExpired -= ReturnToPool;
    }

    protected override void ReturnToPool(Cube cube)
    {
        CubeReturned?.Invoke(cube.transform.position);
        base.ReturnToPool(cube);
    }

    private Vector3 GetStartPosition()
    {
        Vector3 newPosition = new(
            UnityEngine.Random.Range(_spawner.transform.position.x - _shiftPositionX, _spawner.transform.position.x + _shiftPositionX),
            _spawner.transform.position.y,
            UnityEngine.Random.Range(_spawner.transform.position.z - _shiftPositionZ, _spawner.transform.position.z + _shiftPositionZ));

        return newPosition;
    }

    private IEnumerator CreateCubes()
    {
        while (enabled)
        {
            yield return _wait;

            Pool.Get();
        }
    }
}