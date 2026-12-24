using UnityEngine;
using UnityEngine.AI;
using Unity.AI.Navigation;

namespace DSA
{
    [DefaultExecutionOrder(-100)]
    public class Arena : MonoBehaviour
    {
        void Awake()
        {
            // Només es cou la pista i les seves cobertures fixes.
            var surface = gameObject.AddComponent<NavMeshSurface>();
            surface.collectObjects = CollectObjects.All;
            surface.layerMask = LayerMask.GetMask("Arena");
            surface.useGeometry = NavMeshCollectGeometry.PhysicsColliders;
            surface.BuildNavMesh();
        }
    }
}
