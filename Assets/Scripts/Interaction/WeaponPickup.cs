using UnityEngine;

namespace DSA
{
    public class WeaponPickup : Interactable
    {
        [SerializeField] Weapon model;

        protected override void Interact(GameObject player)
        {
            player.GetComponent<PlayerCombat>().Equip(model);
            gameObject.SetActive(false);
        }
    }
}
