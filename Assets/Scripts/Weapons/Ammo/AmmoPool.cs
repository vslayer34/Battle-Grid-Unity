using BattleGridUnity.Scripts.Utils;
using UnityEngine;

namespace BattleGridUnity.Scripts.Weapons.Ammo
{
    public class AmmoPool : GeneralObjectPool
    {
        private Projectile _newProjectile;




        // Game Loop Methods---------------------------------------------------------------------------

        protected override void Awake()
        {
            base.Awake();
        }
    
        // Member Methods------------------------------------------------------------------------------

        public Projectile GetItem()
        {
            _newProjectile = GameObjectPool.Get().GetComponent<Projectile>();
            _newProjectile.ParentAmmoPool = this;
            return _newProjectile;
        }

        public void ReleaseItem(Projectile effect)
        {
            GameObjectPool.Release(effect.gameObject);
        }
    }
}