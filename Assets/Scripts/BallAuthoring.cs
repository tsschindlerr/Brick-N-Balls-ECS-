using UnityEngine;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Physics;
using Unity.Physics.Authoring;

public class BallAuthoring : MonoBehaviour
{
    public float Speed;
    public float3 Direction;

    private class Baker : Baker<BallAuthoring>
    {
        public override void Bake(BallAuthoring authoring)
        {
            Entity entity = GetEntity(TransformUsageFlags.Dynamic);

            AddComponent(entity, new BallData
            {
                Speed = authoring.Speed,
                Direction = authoring.Direction
            });

            AddComponent(entity, PhysicsMass.CreateDynamic(MassProperties.UnitSphere, 1f));
            AddComponent(entity, new PhysicsVelocity());
        }
    }
}


