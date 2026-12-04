using CSnap.Core;
using CSnap.Math;
using Entitas;

namespace CustomGamePlay;

internal class MonsterMovementFSMState_Walk : MovementFSMState_Walk
{
	public MonsterMovementFSMState_Walk(Entity entity, World w, MovementConfigBase movementConfig, bool isAutonomous)
		: base(entity, w, movementConfig, isAutonomous)
	{
	}

	protected override float3 GetVelocity(AccelerationComponent accelerationComponent, VelocityComponent velocityComponent, float dt, WalkMoveConfig.WalkVelocityParam param)
	{
		_ = float3.zero;
		INavigationAgent monsterInputComponent = GetMonsterInputComponent();
		PawnEntity.GetComponent<MonsterMovementDataComponent, Game>();
		PawnEntity.GetComponent<MonsterRotationDataComponent, Game>();
		return monsterInputComponent.GetDesiredVelocity();
	}

	public override float3 GetInputAcceleration()
	{
		return GetMonsterInputComponent().GetAcceleration();
	}

	protected override bool GetIsSprint()
	{
		MonsterMovementDataComponent component = entity.GetComponent<MonsterMovementDataComponent, Game>();
		return math.length(GetOwnerEntityInputAxis()) >= component.RunSpeed;
	}
}
