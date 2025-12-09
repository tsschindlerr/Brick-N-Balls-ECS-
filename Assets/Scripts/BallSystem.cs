using UnityEngine;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;
using Unity.Physics;
using UnityEngine.InputSystem;

public partial struct BallSystem : ISystem
{
    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<BallData>();
    }

    public void OnUpdate(ref SystemState state)
    {
        BallJob job = new BallJob
        {
            DeltaTime = SystemAPI.Time.DeltaTime
        };

        job.ScheduleParallel();
    }

    public partial struct BallJob : IJobEntity
    {
        public float DeltaTime;

        public void Execute (ref PhysicsVelocity velocity, in BallData ball, in PhysicsMass mass)
        {
         

            float3 force = ball.Direction * ball.Speed;

            float3 accel = force * mass.InverseMass;
            velocity.Linear += accel * DeltaTime;

            
        }
    }
}
