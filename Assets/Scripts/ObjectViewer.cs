using TMPro;
using UnityEngine;

public abstract class ObjectViewer : MonoBehaviour
{
    [SerializeField] protected TextMeshProUGUI ValueSpawnedObjects;
    [SerializeField] protected TextMeshProUGUI ValueCreatedObjects;
    [SerializeField] protected TextMeshProUGUI ValueActiveObjects;

    protected void ShowValueCreatedObjects(int valueCreatedObjects)
    {
        ValueCreatedObjects.text = valueCreatedObjects.ToString();
    }

    protected void ShowValueActiveObjects(int valueActiveObjects)
    {
        ValueActiveObjects.text = valueActiveObjects.ToString();
    }

    protected void ShowValueSpawnedObjects(int valueSpawnedObjects)
    {
        ValueSpawnedObjects.text = valueSpawnedObjects.ToString();
    }
}

