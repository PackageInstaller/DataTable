using CSnap.Core;
using CSnap.HFSM;
using Entitas;
using UnityEngine;

namespace CustomGamePlay;

internal class MovementFSMState_CommonProceduralMove : MovementFSMState_DisplacementCurveMove
{
	public MovementFSMState_CommonProceduralMove(Entity entity, World w, MovementConfigBase movementConfig, bool isAutonomous)
		: base(entity, w, movementConfig, isAutonomous)
	{
	}

	public override void AddTransition()
	{
		MovementFsmComponent.CustomFSM.AddTransition(new Transition<byte>(11, 0, (Transition<byte> t) => CheckTime() && OwnerEntityIsIdle()));
		MovementFsmComponent.CustomFSM.AddTransition(new Transition<byte>(11, 1, (Transition<byte> t) => CheckTime() && !OwnerEntityIsIdle()));
	}

	protected override void OnEnterState()
	{
		base.OnEnterState();
	}

	protected bool CheckTime()
	{
		if (passedTime >= GetDuration())
		{
			return true;
		}
		return false;
	}

	protected override bool CheckTransition()
	{
		return CheckTime();
	}

	public override void OnMovementHit(Collider hitCollider, Vector3 hitNormal, Vector3 hitPoint, ref HitStabilityReport hitStabilityReport)
	{
		if (World.IsRunningDedicatedServer())
		{
			uint movementSourceEntityId = MovementConfigBase.movementSourceEntityId;
			uint pawnEntityID = PawnEntityID;
			PassiveSkillUtils.DoCommand(World, movementSourceEntityId, pawnEntityID, CommandID.EOnMakeEntityHitWall);
		}
	}
}
