using BattleGridUnity.ScriptableObjects.Wepaons;
using UnityEngine;



namespace BattleGridUnity.Scripts.Vehicles.Ground
{
    [CreateAssetMenu(fileName = "New GroundVehicle Stats", menuName = "Vehicle/Ground/VehicleStats")]
    public class GroundVehicleStats : ScriptableObject
    {
        [field: SerializeField, Header("Mobility")]
        public float HullRotationSpeed { get; private set; }

        [field: SerializeField]
        public float MaxForwardSpeed { get; private set; }

        [field: SerializeField]
        public float BackwardSpeed { get; private set; }

        [field: SerializeField]
        public float MotorTorque { get; private set; }

        [field: SerializeField]
        public float BrakeTorque { get; private set; }

        [field: SerializeField]
        public float SteeringRange { get; private set; }

        [field: SerializeField]
        public float SteeringRangeAtMaxSpeed { get; private set; }

        [field: SerializeField]
        public float CenterOfGravityOffset { get; private set; }
        


        [field: SerializeField, Header("Firepower")]
        public float GunRotationSpeed { get; private set; }

        [field: SerializeField]
        public float TurretRotationSpeed { get; private set; }

        [field: SerializeField]
        public float MaxElevationMainGunAngle { get; private set; }

        [field: SerializeField]
        public float MinDepressionMainGunAngle { get; private set; }


        [field: SerializeField, Header("Armaments")]
        public WeaponState MainGun { get; private set; }

        [field: SerializeField]
        public WeaponState SecondaryGun { get; private set; }

        [field: SerializeField]
        public int MainGunAmmo { get; private set; }

        [field: SerializeField]
        public int SecondaryGunAmmo { get; private set; }
    }
}