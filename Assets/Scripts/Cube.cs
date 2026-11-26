using System.Collections;
using UnityEngine;
using System;

[RequireComponent(typeof(MeshFilter))]
[RequireComponent(typeof(MeshRenderer))]
[RequireComponent(typeof(BoxCollider))]
[RequireComponent(typeof(Rigidbody))]
public class Cube : DynamicObject
{
    [SerializeField] private Cube _cube;

    private Transform _transform;
    private Rigidbody _rigidbody;
    private Color _defaulColor = Color.blue;
    private bool _haveDefaulColor = true;

    public event Action<Cube> LifeExpired;

    protected override void Awake()
    {
        base.Awake();
        _transform = GetComponent<Transform>();
        _rigidbody = GetComponent<Rigidbody>();
        Renderer.material.color = _defaulColor;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (_haveDefaulColor && collision.gameObject.TryGetComponent(out Platform _))
        {
            ChangeColor();
            StartCoroutine(ComputeTimeLife());
        }
    }

    public void ResetState()
    {
        Renderer.material.color = _defaulColor;
        _haveDefaulColor = true;
        _rigidbody.angularVelocity = Vector3.zero;
        _rigidbody.velocity = Vector3.zero;
        _transform.transform.rotation = Quaternion.identity;
    }

    private void ChangeColor()
    {
        Renderer.material.color = UnityEngine.Random.ColorHSV();
        _haveDefaulColor = false;
    }

    private IEnumerator ComputeTimeLife()
    {
        SetTimeLife();

        yield return new WaitForSecondsRealtime(TimeLife);

        LifeExpired?.Invoke(_cube);
    }
}