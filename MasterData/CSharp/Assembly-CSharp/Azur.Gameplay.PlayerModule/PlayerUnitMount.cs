using Gameplay.Modules.BigWorld.Core.Enum;
using Lens.Gameplay.Modules.BigWorld;
using Protocal.Cs;

namespace Azur.Gameplay.PlayerModule;

public class PlayerUnitMount
{
	public ulong mountGuid;

	public int mountConfigId;

	public int mountSkinId;

	public WorldMapPlayerMountStatusType mountStatus = WorldMapPlayerMountStatusType.WmpmstGround;

	public int mountEntityId;

	public EntityCreateStatus mountEntityCreateStatus;

	public int riderEntityId;

	public int skillLeaveEntityId;

	public EPetCreateType petCreateType = EPetCreateType.None;

	public double mountCdTime;

	public bool isSkillLeaveAniPlaying;

	public EMountRideState rideState;

	public void Clear()
	{
		mountGuid = 0uL;
		mountConfigId = 0;
		mountSkinId = 0;
		mountStatus = WorldMapPlayerMountStatusType.WmpmstGround;
		mountEntityCreateStatus = EntityCreateStatus.Completed;
		riderEntityId = 0;
		skillLeaveEntityId = 0;
		petCreateType = EPetCreateType.None;
		mountCdTime = 0.0;
		isSkillLeaveAniPlaying = false;
		rideState = EMountRideState.Idle;
	}

	internal EntityHandle GetMountEntity()
	{
		if (mountEntityId != 0 && mountEntityCreateStatus == EntityCreateStatus.Completed)
		{
			EntityHandle entity = EntityManager.GetEntity(mountEntityId);
			if (entity != null && entity.IsValid() && !entity.GetEntity<MountEntity>().IsWaitDelete())
			{
				return entity;
			}
		}
		return null;
	}

	internal EntityHandle GetRiderEntity()
	{
		EntityHandle mountEntity = GetMountEntity();
		if (mountEntity == null || !mountEntity.IsValid())
		{
			return null;
		}
		return mountEntity.GetEntity<MountEntity>().data.rider;
	}

	public bool GetIsRidingMount()
	{
		if (mountEntityId != 0 && mountEntityCreateStatus == EntityCreateStatus.Completed)
		{
			return riderEntityId != 0;
		}
		return false;
	}
}
