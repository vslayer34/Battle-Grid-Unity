using System;
using System.Collections;
using BattleGridUnity.ScriptableObjects.Wepaons;
using BattleGridUnity.Scripts.Vehicles;
using BattleGridUnity.Scripts.Weapons.Ammo;
using UnityEngine;
using UnityEngine.VFX;

namespace BattleGridUnity.Scripts.Weapons
{
    public class VehicleAmmoSpawner : MonoBehaviour
    {
        [SerializeField]
        private AmmoPool _ammoPool;


        [SerializeField]
        private VehicleWeapon _vehicleWeapon;

        [SerializeField]
        private Rigidbody _fireSource;

        [SerializeField]
        private Projectile _firedAmmo;

        [SerializeField]
        private Transform _firePoint;


        [SerializeField]
        private WeaponState _weapon;

        [SerializeField]
        private bool _isThisGunRecoilable;

        [SerializeField]
        private Shell _shell;

        [SerializeField]
        private float _recoilForce;
        

        [SerializeField]
        private MuzzleEffectsHandler _effects;


        [SerializeField, Header("Casings")]
        private bool _areCasingEjecting;

        [SerializeField]
        private AmmoPool _casingPool;

        [SerializeField]
        private Transform _shellCasingThrowPoint;

        private int _roundsFired;




        // Game Loop Methods-----------------------------------------------------------------------

        private void Start()
        {
            // _weapon = _vehicleWeapon.Weapon;

            StartCoroutine(SetWeapon());
            _vehicleWeapon.OnWeaponFired += FireWeapon;

            if (_isThisGunRecoilable)
            {
                _vehicleWeapon.OnWeaponFired += RecoilVehicle;
            }
            
            if (_effects != null)
            {
                _vehicleWeapon.OnWeaponFired += _effects.FireVisualEffects;
            }
        }

        private void OnDestroy()
        {
            _vehicleWeapon.OnWeaponFired -= FireWeapon;
            
            if (_isThisGunRecoilable)
            {
                _vehicleWeapon.OnWeaponFired -= RecoilVehicle;
            }

            if (_effects != null)
            {
                _vehicleWeapon.OnWeaponFired -= _effects.FireVisualEffects;
            }
        }

        // Member Methods--------------------------------------------------------------------------


        // Check this thing it might work it might not
        private IEnumerator SetWeapon()
        {
            yield return new WaitUntil(() => _vehicleWeapon.Weapon != null);
            _weapon = _vehicleWeapon.Weapon;
        }

        private void AddRecoilForce(float recoilForce, Vector3 recoilDirection)
        {
            _fireSource.AddForce(recoilForce * recoilDirection, ForceMode.Impulse);
        }

        public void FireWeapon()
        {
            Debug.Log($"Weapon Fired {_weapon.WeaponName}");

            // var shell = Instantiate(_firedAmmo, _firePoint) as Shell;
            var projectile = _ammoPool.GetItem();
            // projectile.transform.SetParent(_firePoint);
            projectile.transform.SetPositionAndRotation(_firePoint.position, _firePoint.rotation);
            projectile.transform.SetParent(null);
            projectile.gameObject.SetActive(true);
            _roundsFired++;

            if (_roundsFired % 5 == 0)
            {
                Debug.Log($"[Vehicle Ammo Spawner] Rounds Fired: {_roundsFired}");
                projectile.EnableTracerRounds();
            }



            if (!_areCasingEjecting)
            {
                return;
            }


            EjectCasings();
            // Instantiate(_shell, )

            // int chance = UnityEngine.Random.Range(0, 5);

            // if (chance <= 1)
            // {
            //     _muzzleFlash.Play();
            // }
        }

        public void RecoilVehicle()
        {
            AddRecoilForce(_recoilForce, -transform.forward);
        }

        private void EjectCasings()
        {
            Debug.Log("Eject casings");
            var casing = _casingPool.GetItem();
            casing.transform.SetParent(_firePoint);
            casing.transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
            casing.transform.SetParent(null);
            casing.gameObject.SetActive(true);
        }
    }
}