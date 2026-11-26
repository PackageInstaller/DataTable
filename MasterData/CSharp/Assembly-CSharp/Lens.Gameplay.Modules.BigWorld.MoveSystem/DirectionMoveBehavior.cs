using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.MoveSystem;

public class DirectionMoveBehavior : MoveBehavior
{
	public Vector3 Direction { get; set; }

	public override void Init(EntityHandle entity, DoMoveSystem _system)
	{
		base.Init(entity, _system);
		Priority = 1;
	}

	public override void OnStart()
	{
		base.OnStart();
	}

	public override void Decorate(DoMoveState state)
	{
		state.FsmStateType = EFsmStateType.Run;
		base.Decorate(state);
		state.TargetDirection = Direction.normalized;
		state.TargetVelocity = Direction.normalized * state.TargetSpeed;
	}

	public override void OnReset()
	{
		base.OnReset();
	}
}
