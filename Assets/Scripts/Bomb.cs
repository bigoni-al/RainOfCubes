using System;
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(MeshRenderer))]
[RequireComponent(typeof(Rigidbody))]
public class Bomb : DynamicObject
{
    [SerializeField] private Exploder _exploder;

    private Color _defaulColor = Color.black;
    private float _valueAlfaMin = 0;
    private float _valueAlfaMax = 1;
    private float _delay = 0.05f;
    private float _stepValueAlfa;
    private Coroutine _coroutine;
    private WaitForSecondsRealtime _wait;

    public event Action<Bomb> LifeExpired;

    protected override void Awake()
    {
        base.Awake();
        _wait = new WaitForSecondsRealtime(_delay);
        Renderer.material.color = _defaulColor;
    }

    private void Start()
    {
        LaunchState();
    }

    public void LaunchState() 
    {
        if (_coroutine != null)
            StopCoroutine(_coroutine);

        SetTimeLife();
        _stepValueAlfa = _delay / TimeLife;

        _coroutine = StartCoroutine(ChangeColorAlfa());
    }

    public void ResetState()
    {
        Renderer.material.color = new Color
                (Renderer.material.color.r, Renderer.material.color.g, Renderer.material.color.b, _valueAlfaMax);
    }

    private IEnumerator ChangeColorAlfa() 
    {
        while (Renderer.material.color.a != _valueAlfaMin) 
        {
            yield return _wait;

            float currentAlfa = Mathf.MoveTowards(Renderer.material.color.a, _valueAlfaMin, _stepValueAlfa);

            Renderer.material.color = new Color
                (Renderer.material.color.r, Renderer.material.color.g, Renderer.material.color.b, currentAlfa);
        }

        StopCoroutine(_coroutine);
        _exploder.Explode(transform.position);

        LifeExpired?.Invoke(this);
    }
}
