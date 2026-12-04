using CSnap.Core;

namespace CustomGamePlay;

[Game]
[Replication(EReplicationComponentType.AutonomousState, EReplicationCondition.AlwaysRep, true)]
public class SummonedMovementDataComponent : SummonedBaseComponent
{
	public AIGait Gait;

	public AIStance Stance;

	[DontSerialize]
	public float WalkSpeed;

	[DontSerialize]
	public float RunSpeed;

	[DontSerialize]
	public float SprintSpeed;

	[DontSerialize]
	public float Acceleration;

	[DontSerialize]
	public float Deceleration;

	[DontSerialize]
	public float Weight;

	public override void OnInit(SummonedInfoComponent _infoComponent)
	{
		WalkSpeed = _infoComponent.BaseProperty.Movement.WalkSpeed;
		RunSpeed = _infoComponent.BaseProperty.Movement.RunSpeed;
		SprintSpeed = _infoComponent.BaseProperty.Movement.SprintSpeed;
		Acceleration = _infoComponent.BaseProperty.Movement.Acceleration;
		Deceleration = _infoComponent.BaseProperty.Movement.Deceleration;
		Weight = _infoComponent.BaseProperty.Movement.Weight;
	}

	public override void OnReset()
	{
		Gait = AIGait.Walk;
		Stance = AIStance.Stand;
		WalkSpeed = 0f;
		RunSpeed = 0f;
		SprintSpeed = 0f;
		Acceleration = 0f;
		Deceleration = 0f;
		Weight = 0f;
	}
}
