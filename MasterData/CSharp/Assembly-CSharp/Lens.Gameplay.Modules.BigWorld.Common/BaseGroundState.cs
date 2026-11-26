namespace Lens.Gameplay.Modules.BigWorld.Common;

public class BaseGroundState : BaseState
{
	public override void Enter(IFsmArgs args)
	{
		base.Enter(args);
		m_entity.GetEntity<AliveEntity>().SetCurrentMoveType(ControlProperty.EMoveType.Ground);
	}

	protected override void EnterDefaultPose()
	{
	}
}
