using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.MoveSystem;
using UnityEngine;

namespace Azur.Gameplay.Units.World.UnitMove;

public class UnitMoveState
{
	public float CurrentSpeed { get; set; }

	public float TargetSpeed { get; set; }

	public Vector3 CurrentDirection { get; set; }

	public Vector3 TargetDirection { get; set; }

	public Vector3 CurrentVelocity { get; set; }

	public Vector3 TargetVelocity { get; set; }

	public Quaternion CurrentRotation { get; set; }

	public Quaternion TargetRotation { get; set; }

	public Vector3 CurrentPosition { get; set; }

	public Vector3 EndOfPath { get; set; }

	public EWorldMoveSpeedType MoveSpeedType { get; set; }

	public void ResetTargetState()
	{
		TargetSpeed = 0f;
		TargetDirection = Vector3.zero;
		TargetVelocity = Vector3.zero;
		TargetRotation = Quaternion.identity;
	}

	public void CopyToEntityMoveState(DoMoveState moveState)
	{
		moveState.CurrentDirection = CurrentDirection;
		moveState.CurrentSpeed = CurrentSpeed;
		moveState.CurrentVelocity = CurrentVelocity;
		moveState.CurrentRotation = CurrentRotation;
		moveState.TargetDirection = TargetDirection;
		moveState.TargetSpeed = TargetSpeed;
		moveState.TargetVelocity = TargetVelocity;
		moveState.TargetRotation = TargetRotation;
		moveState.FsmStateType = ((CurrentSpeed > 0f) ? EFsmStateType.Run : EFsmStateType.None);
	}
}
