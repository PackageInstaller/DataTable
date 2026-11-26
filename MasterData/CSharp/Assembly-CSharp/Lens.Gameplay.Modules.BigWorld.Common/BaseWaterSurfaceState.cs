namespace Lens.Gameplay.Modules.BigWorld.Common;

public class BaseWaterSurfaceState : BaseState
{
	public override void Enter(IFsmArgs args)
	{
		base.Enter(args);
		m_entity.GetEntity<AliveEntity>().SetCurrentMoveType(ControlProperty.EMoveType.WaterSurface);
	}

	protected override void EnterDefaultPose()
	{
	}
}
