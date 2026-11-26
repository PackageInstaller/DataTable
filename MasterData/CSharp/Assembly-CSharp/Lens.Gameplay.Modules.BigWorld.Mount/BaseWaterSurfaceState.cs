using Protocal.Cs;

namespace Lens.Gameplay.Modules.BigWorld.Mount;

public class BaseWaterSurfaceState : MountState
{
	public override void Enter(IFsmArgs args)
	{
		base.Enter(args);
		p_MountEntity.GetEntity<MountEntity>()?.ChangeMountStatus(WorldMapPlayerMountStatusType.WmpmstWaterSurface);
		RiderCameraTacticsManager.SetFixFollowCameraOffset(p_MountEntity);
	}
}
