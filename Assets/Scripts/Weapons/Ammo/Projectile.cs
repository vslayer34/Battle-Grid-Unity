using BattleGridUnity.ScriptableObjects.Wepaons;
using BattleGridUnity.Scripts.Vehicles;
using UnityEngine;

namespace BattleGridUnity.Scripts.Weapons.Ammo
{
    public class Projectile : MonoBehaviour
    {
        [field: SerializeField]
        public WeaponState Stats { get; protected set; }

        [field: SerializeField]
        public VehicleAmmoSpawner FireSource { get; protected set; }

        [SerializeField]
        protected LayerMask _groundLayerMask;

        [field: SerializeField]
        public AmmoPool ParentAmmoPool { get; set; }

        [SerializeField, Header("TracerRounds")]
        private ParticleSystem _tracerEffect;

        [SerializeField]
        private Light _tracerPointlight;



        // Game Loop Methods-----------------------------------------------------------------------

        public void EnableTracerRounds(bool active = true)
        {
            _tracerEffect.gameObject.SetActive(active);
            _tracerPointlight.gameObject.SetActive(active);
        }

        // Member Methods--------------------------------------------------------------------------

        protected virtual void MoveForward() { }

    }
}