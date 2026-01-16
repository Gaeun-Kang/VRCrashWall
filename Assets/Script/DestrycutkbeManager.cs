using UnityEngine;
using System;
using Meta.XR.MRUtilityKit;
using System.Collections.Generic;

public class DestrycutkbeManager : MonoBehaviour
{
    [Header("Destructible Mesh")]
    public DestructibleGlobalMeshSpawner meshSapwner;
    private List<GameObject> Meshseg = new List<GameObject>();
    private DestructibleMeshComponent currentComponent;

    [Header("Attack Object")]
    public Rinaboard rinaboard;
    void Start()
    {
        rinaboard.OnBeamHit.AddListener(DestroyMeshSegment);
        meshSapwner.OnDestructibleMeshCreated.AddListener(SetupDestructibleComponents);
    }

    public void SetupDestructibleComponents(DestructibleMeshComponent component)
    {
        currentComponent = component;

        component.GetDestructibleMeshSegments(Meshseg);

        foreach (var item in Meshseg)
        {
            item.AddComponent<MeshCollider>();
        }

    }

    public void DestroyMeshSegment(GameObject mesh)
    {
        {
            if (Meshseg.Contains(mesh) && currentComponent.ReservedSegment != mesh)
            {
                currentComponent.DestroySegment(mesh);
            }
        }
    }
}
