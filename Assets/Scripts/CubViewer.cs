using UnityEngine;

public class CubViewer : ObjectViewer
{
    [SerializeField] private CubeSpawner _spawner;

    private void OnEnable()
    {
        _spawner.ObjectCreated += ShowValueCreatedObjects;
        _spawner.ActiveObjectsChanged += ShowValueActiveObjects;
        _spawner.ObjectSpawned += ShowValueSpawnedObjects;
    }

    private void OnDisable()
    {
        _spawner.ObjectCreated -= ShowValueCreatedObjects;
        _spawner.ActiveObjectsChanged -= ShowValueActiveObjects;
        _spawner.ObjectSpawned += ShowValueSpawnedObjects;
    }
}
