using CSnap.Core;

namespace CustomGamePlay;

[Game]
[Replication(EReplicationComponentType.AutonomousState, EReplicationCondition.AlwaysRep, true)]
public class MonsterMovementDataComponent : MonsterBaseComponent
{
	[DontSerialize]
	private Field_Gait_OnRepNotify _OnRep_Gait;

	public AIGait Gait;

	public AIStance Stance;

	public bool IsLanding;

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

	[DontSerialize]
	public bool IsProceduralMoving;

	public Field_Gait_OnRepNotify OnRep_Gait
	{
		get
		{
			if (_OnRep_Gait == null)
			{
				_OnRep_Gait = new Field_Gait_OnRepNotify();
			}
			return _OnRep_Gait;
		}
	}

	public bool Has_OnRep_Gait => _OnRep_Gait != null;

	protected override void OnPartialReset()
	{
		_OnRep_Gait?.Reset();
	}

	public override void OnInit(MonsterInfoComponent infoComponent)
	{
		WalkSpeed = infoComponent.BaseProperty.Movement.WalkSpeed;
		RunSpeed = infoComponent.BaseProperty.Movement.RunSpeed;
		SprintSpeed = infoComponent.BaseProperty.Movement.SprintSpeed;
		Acceleration = infoComponent.BaseProperty.Movement.Acceleration;
		Deceleration = infoComponent.BaseProperty.Movement.Deceleration;
		Weight = infoComponent.BaseProperty.Movement.Weight;
	}

	public override void OnReset()
	{
		Gait = AIGait.Walk;
		Stance = AIStance.Stand;
		IsLanding = false;
		WalkSpeed = 0f;
		RunSpeed = 0f;
		SprintSpeed = 0f;
		Acceleration = 0f;
		Deceleration = 0f;
		Weight = 0f;
		IsProceduralMoving = false;
	}
}
