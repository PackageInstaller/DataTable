using Protocal.Cs;

namespace Lens.Gameplay.Modules.BigWorld.Mount;

public class MountWaterSurfaceState : BaseWaterSurfaceState
{
	protected override void EnterDefaultPose()
	{
		MountEntity entity = p_MountEntity.GetEntity<MountEntity>();
		AliveEntity aliveEntity = entity?.data.rider?.GetEntity<AliveEntity>();
		if (aliveEntity != null)
		{
			entity.ChangeMountStatus(WorldMapPlayerMountStatusType.WmpmstWaterSurface);
			aliveEntity.data.animator.SetOverrideTypeId(entity.data.mountControlConfig.WaterRiderOverrideIndex);
		}
	}
}
