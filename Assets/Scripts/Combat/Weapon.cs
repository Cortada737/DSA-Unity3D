using UnityEngine;

namespace DSA
{
    public class Weapon : MonoBehaviour
    {
        public bool automatic = true;
        public float shotsPerSecond = 7, bulletSpeed = 85, range = 60;
        public int damage = 10;
        public Transform muzzle;
        public Material trailMaterial, hitMaterial;
        public Vector3 hip = new Vector3(.21f, -.19f, .34f);
        public Vector3 aim = new Vector3(0, -.087f, .29f);
    }
}
