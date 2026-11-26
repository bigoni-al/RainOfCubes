using UnityEngine;

public class BombSpawner : Spawner<Bomb>
{
    [SerializeField] private CubeSpawner _cubeSpawner;

    private Vector3 _positionBomb;

    private void OnEnable()
    {
        _cubeSpawner.CubeReturned += CreateBomb;
    }

    private void OnDisable()
    {
        _cubeSpawner.CubeReturned -= CreateBomb;
    }

    protected override void ActionOnGet(Bomb obj)
    {
        base.ActionOnGet(obj);
        obj.gameObject.SetActive(true);
        obj.LifeExpired += ReturnToPool;
        obj.LaunchState();
        obj.transform.position = _positionBomb;
    }

    protected override void ActionOnRelease(Bomb obj)
    {
        base.ActionOnRelease(obj);
        obj.ResetState();
        obj.gameObject.SetActive(false);
        obj.LifeExpired -= ReturnToPool;
    }

    private void CreateBomb(Vector3 position)
    {
        _positionBomb = position;
        Pool.Get();     
    }
}
