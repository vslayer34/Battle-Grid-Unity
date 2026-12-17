using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.VFX;


namespace BattleGridUnity.Scripts.Weapons.Ammo
{
    public class Shell : Projectile
    {
        // [SerializeField]
        // private float _recoilForce;

        [SerializeField]
        protected Rigidbody _rigidBody;

        [SerializeField]
        protected float _projectileSpeed = 10.0f;

        [SerializeField]
        protected VisualEffect _groundHit;




        // Game Loop Methods-----------------------------------------------------------------------

        private async void OnEnable()
        {
            await Awaitable.NextFrameAsync();
            MoveForward();

            await Awaitable.WaitForSecondsAsync(5.0f);
            ParentAmmoPool.ReleaseItem(this);
        }

        private void OnCollisionEnter(Collision collision)
        {
            // if (collision.gameObject.layer == (int)_groundLayerMask)
            // {
            //     Debug.Log("Ground Hit");
            //     _groundHit.transform.SetParent(null);
            //     _groundHit.transform.position = collision.GetContact(0).point;
            //     _groundHit.Play();
            // }
        }

        private void OnDisable()
        {
            _rigidBody.linearVelocity = Vector3.zero;
            _rigidBody.rotation = Quaternion.identity;
            EnableTracerRounds(false);
        }

        // Member Methods--------------------------------------------------------------------------

        protected override void MoveForward()
        {
            _rigidBody.AddForce(_projectileSpeed * transform.forward, ForceMode.Impulse);
        }
    }
}