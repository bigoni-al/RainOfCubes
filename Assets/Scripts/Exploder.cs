using System.Collections.Generic;
using UnityEngine;

public class Exploder : MonoBehaviour
{
    [SerializeField] private float _explosionRadius = 20;
    [SerializeField] private float _explosionForce = 700;

    public void Explode(Vector3 position)
    {
        foreach (Rigidbody explodabledObject in GetExplodableObject(position)) 
        {
            explodabledObject.AddExplosionForce(_explosionForce, position, _explosionRadius);
        }
    }

    private List<Rigidbody> GetExplodableObject(Vector3 position) 
    {
        Collider[] hits = Physics.OverlapSphere(position, _explosionRadius);

        List<Rigidbody> objects = new();

        foreach (var hit in hits) 
        {
            if(hit.attachedRigidbody != null)
                objects.Add(hit.attachedRigidbody);
        }

        return objects;
    }
}
