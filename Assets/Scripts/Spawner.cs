using UnityEngine;
using UnityEngine.Pool;
using System;

public abstract class Spawner<T> : MonoBehaviour where T : DynamicObject
{
    [SerializeField] protected T Prefab;
    [SerializeField] protected int PoolCapacity = 20;
    [SerializeField] protected int PoolMaxSize = 20;

    protected ObjectPool<T> Pool;

    private int _countSpawnedObject = 0;
    private int _countCreatedObject = 0;
    private int _countActiveObject = 0;

    public event Action<int> ObjectSpawned;
    public event Action<int> ObjectCreated;
    public event Action<int> ActiveObjectsChanged;

    protected virtual void Awake()
    {
        Pool = new ObjectPool<T>(
            createFunc: Create,
            actionOnGet: (obj) => ActionOnGet(obj),
            actionOnRelease: (obj) => ActionOnRelease(obj),
            actionOnDestroy: (obj) => Destroy(obj),
            collectionCheck: true,
            defaultCapacity: PoolCapacity,
            maxSize: PoolMaxSize);
    }

    protected virtual T Create() 
    {
        T obj = Instantiate(Prefab);
        ++_countCreatedObject;
        ObjectCreated?.Invoke(_countCreatedObject);

        return obj;
    }

    protected virtual void ActionOnGet(T obj) 
    {
        ++_countSpawnedObject;
        ObjectSpawned?.Invoke(_countSpawnedObject);
        ++_countActiveObject;
        ActiveObjectsChanged?.Invoke(_countActiveObject);
    }

    protected virtual void ActionOnRelease(T obj) 
    {
        --_countActiveObject;
        ActiveObjectsChanged?.Invoke(_countActiveObject);
    }

    protected virtual void ReturnToPool(T obj) 
    {
        Pool.Release(obj);
    }
}
