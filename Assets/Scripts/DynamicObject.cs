using UnityEngine;

public abstract class DynamicObject : MonoBehaviour
{
    protected Renderer Renderer;
    protected float TimeLifeMin = 2;
    protected float TimeLifeMax = 5;

    public float TimeLife { get; private set; }

    protected virtual void Awake() 
    {
        Renderer = GetComponent<Renderer>();
    }

    protected void SetTimeLife() 
    {
        TimeLife = Random.Range(TimeLifeMin, TimeLifeMax);
    }
}
