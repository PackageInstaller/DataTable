namespace Lens.Gameplay.Modules.BigWorld.MoveSystem;

public class WaitFSMStateBehavior : SteeringBehavior
{
	public override void Init(EntityHandle entity, DoMoveSystem _system)
	{
		base.Init(entity, _system);
		Priority = 500;
	}

	public override void Decorate(DoMoveState state)
	{
		EFsmStateType currentStateType = m_entity.GetEntity<AliveEntity>().state.GetCurrentStateType();
		if (currentStateType == EFsmStateType.Stand || currentStateType == EFsmStateType.Down || currentStateType == EFsmStateType.KnockUp)
		{
			state.FsmStateType = EFsmStateType.None;
		}
	}
}
