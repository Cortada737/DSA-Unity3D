using UnityEngine;

namespace DSA
{
    public static class Effects
    {
        public static void Sparks(Vector3 point, Vector3 normal, Material material, int count)
        {
            var fx = new GameObject("Espurnes").AddComponent<ParticleSystem>();
            fx.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            fx.transform.SetPositionAndRotation(point, Quaternion.LookRotation(normal));
            var main = fx.main;
            main.loop = false;
            main.startLifetime = new ParticleSystem.MinMaxCurve(.045f, .16f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(1, 3.5f);
            main.startSize = new ParticleSystem.MinMaxCurve(.02f, .068f);
            var emission = fx.emission;
            emission.enabled = false;
            var shape = fx.shape;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.radius = .025f;
            shape.angle = 45;
            fx.GetComponent<ParticleSystemRenderer>().sharedMaterial = material;
            fx.Play();
            fx.Emit(count);
            Object.Destroy(fx.gameObject, .25f);
        }
    }
}
