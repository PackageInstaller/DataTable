using System.Collections.Generic;
using Azur.Gameplay.FunctionModuleForbid;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Protocal.Cs;

namespace Azur.Gameplay.PlayerModule;

public static class MountStatusCalculator
{
	public static void CalculateMountStatus(PlayerUnitMount mountData, HeroEntity controllingEntity, ref bool isForceUp)
	{
		CalculateMountStatusInAir(mountData, controllingEntity, ref isForceUp);
		CalculateMountStatusWaterSurface(mountData, controllingEntity);
	}

	public static void CalculateMountStatusInAir(PlayerUnitMount mountData, HeroEntity controllingEntity, ref bool isForceUp)
	{
		int configId = ((mountData.mountConfigId != 0) ? mountData.mountConfigId : MountUtil.GetMountConfigId(mountData.mountGuid));
		if (MountUtil.CheckMountCanFlyByConfigId(configId) && !AzurWorld.FunctionModuleForbidMgr.CheckIsFunctionModuleForbid(EForbidModuleType.MountFly, isRefuseReq: true) && AzurWorld.PlayableUnitMgr.IsPlayableAllowFly() && (!WorldHelper.IsInFlyForbidArea() || MountUtil.CheckMountContainMoveTypeByConfigId(configId, WorldMapPlayerMountStatusType.WmpmstGlide)) && !controllingEntity.data.characterControlProperty.IsOnGround() && !controllingEntity.state.IsSwimming())
		{
			isForceUp = true;
			ControlProperty.EMoveType? eMoveType = MountUtil.GetMountConfigByConfigId(configId)?.defaultMoveTypeInAir;
			if (eMoveType.HasValue)
			{
				mountData.mountStatus = MountUtil.GetMoveTypeByMountStatus(eMoveType.Value);
			}
		}
	}

	public static void CalculateMountStatusWaterSurface(PlayerUnitMount mountData, HeroEntity controllingEntity)
	{
		if (controllingEntity.state.IsSwimming())
		{
			ControlProperty.EMoveType? eMoveType = MountUtil.GetMountConfigByConfigId((mountData.mountConfigId != 0) ? mountData.mountConfigId : MountUtil.GetMountConfigId(mountData.mountGuid))?.defaultMoveTypeInWater;
			if (eMoveType.HasValue)
			{
				mountData.mountStatus = MountUtil.GetMoveTypeByMountStatus(eMoveType.Value);
			}
		}
	}

	public static WorldMapPlayerMountStatusType GetMountStatusAfterReplace(ulong mountGuid, WorldMapPlayerMountStatusType prevStatus, List<WorldMapPlayerMountStatusType> skillMountStatus)
	{
		foreach (WorldMapPlayerMountStatusType item in skillMountStatus)
		{
			if (MountUtil.CheckCanMountSwitchToStatus(mountGuid, item))
			{
				return item;
			}
		}
		if (MountUtil.CheckCanMountSwitchToStatus(mountGuid, prevStatus))
		{
			return prevStatus;
		}
		return GetFallbackMountStatus(mountGuid, prevStatus);
	}

	private static WorldMapPlayerMountStatusType GetFallbackMountStatus(ulong mountGuid, WorldMapPlayerMountStatusType prevStatus)
	{
		if (TryFallbackMountStatus(mountGuid, prevStatus, WorldMapPlayerMountStatusType.WmpmstFly))
		{
			return WorldMapPlayerMountStatusType.WmpmstFly;
		}
		if (TryFallbackMountStatus(mountGuid, prevStatus, WorldMapPlayerMountStatusType.WmpmstHookfly))
		{
			return WorldMapPlayerMountStatusType.WmpmstHookfly;
		}
		if (TryFallbackMountStatus(mountGuid, prevStatus, WorldMapPlayerMountStatusType.WmpmstGlide))
		{
			return WorldMapPlayerMountStatusType.WmpmstGlide;
		}
		return WorldMapPlayerMountStatusType.WmpmstGround;
	}

	private static bool TryFallbackMountStatus(ulong mountGuid, WorldMapPlayerMountStatusType prevStatus, WorldMapPlayerMountStatusType tryStatus)
	{
		if (prevStatus != tryStatus)
		{
			return MountUtil.CheckCanMountSwitchToStatus(mountGuid, tryStatus);
		}
		return false;
	}
}
