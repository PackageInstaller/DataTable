using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using Protocal.Cs;
using UnityEngine;

namespace Azur.Gameplay.PlayerModule;

public static class MountUtil
{
	public readonly struct MountConfig
	{
		public readonly List<int> moveTypes;

		public readonly float minWaterDepth;

		public readonly ControlProperty.EMoveType defaultMoveTypeInAir;

		public readonly ControlProperty.EMoveType defaultMoveTypeInWater;

		public readonly float paragliderMaxStamina;

		public readonly float paragliderStaminaGiveOut;

		internal MountConfig(TDMount data)
		{
			moveTypes = data.GetMoveType();
			minWaterDepth = data.min_water_depth;
			defaultMoveTypeInAir = (ControlProperty.EMoveType)data.defaultMoveTypeAir;
			defaultMoveTypeInWater = (ControlProperty.EMoveType)data.defaultMoveTypeWater;
			paragliderMaxStamina = data.paragliderMaxStamina;
			paragliderStaminaGiveOut = data.paragliderStaminaGiveOut;
		}

		internal MountConfig(TDVehicle data)
		{
			moveTypes = data.GetMoveType();
			minWaterDepth = data.min_water_depth;
			defaultMoveTypeInAir = (ControlProperty.EMoveType)data.defaultMoveTypeAir;
			defaultMoveTypeInWater = (ControlProperty.EMoveType)data.defaultMoveTypeWater;
			paragliderMaxStamina = data.paragliderMaxStamina;
			paragliderStaminaGiveOut = data.paragliderStaminaGiveOut;
		}
	}

	public const ulong LOCAL_MOUNT_GUID = 1uL;

	private static readonly Dictionary<FightObjType, EMountType> s_fightType2MountType = new Dictionary<FightObjType, EMountType>
	{
		{
			FightObjType.FOPet,
			EMountType.Kibo
		},
		{
			FightObjType.FOVehicle,
			EMountType.Vehicle
		}
	};

	private static readonly Dictionary<EMountType, Func<int, MountConfig?>> s_configResolvers = new Dictionary<EMountType, Func<int, MountConfig?>>
	{
		{
			EMountType.Kibo,
			(int configId) =>
			{
				TDMount data = TDBaseTable<TDMountTable, TDMount, int>.GetData(configId);
				return (!(data != default(TDMount))) ? ((MountConfig?)null) : new MountConfig?(new MountConfig(data));
			}
		},
		{
			EMountType.Vehicle,
			(int configId) =>
			{
				TDVehicle data = TDBaseTable<TDVehicleTable, TDVehicle, int>.GetData(configId);
				return (!(data != default(TDVehicle))) ? ((MountConfig?)null) : new MountConfig?(new MountConfig(data));
			}
		}
	};

	private static readonly Dictionary<EMountType, Func<ulong, int>> s_configIdResolvers = new Dictionary<EMountType, Func<ulong, int>>
	{
		{
			EMountType.Kibo,
			ResolveKiboConfigId
		},
		{
			EMountType.Vehicle,
			ResolveVehicleConfigId
		}
	};

	public static bool IsLocalMountGuid(ulong guid)
	{
		return guid == 1;
	}

	public static bool IsServerMountGuid(ulong guid)
	{
		if (guid != 0L)
		{
			return !IsLocalMountGuid(guid);
		}
		return false;
	}

	private static int ResolveKiboConfigId(ulong guid)
	{
		return StoreManager.GetStore<PetStore>().GetPet(guid)?.configId ?? 0;
	}

	private static int ResolveVehicleConfigId(ulong guid)
	{
		if (StoreManager.GetStore<MountStore>().VehicleDataDic.TryGetValue(guid, out var value))
		{
			return value.CfgId;
		}
		return 0;
	}

	public static bool TryGetMountType(ulong guid, out EMountType mountType)
	{
		FightObjType fightObjType = EntityManager.GetFightObjType(guid);
		return s_fightType2MountType.TryGetValue(fightObjType, out mountType);
	}

	public static bool TryGetMountType(int configId, out EMountType mountType)
	{
		foreach (KeyValuePair<EMountType, Func<int, MountConfig?>> s_configResolver in s_configResolvers)
		{
			if (s_configResolver.Value(configId).HasValue)
			{
				mountType = s_configResolver.Key;
				return true;
			}
		}
		mountType = EMountType.Kibo;
		return false;
	}

	public static int GetMountConfigId(ulong guid)
	{
		if (!TryGetMountType(guid, out var mountType))
		{
			return 0;
		}
		if (!s_configIdResolvers.TryGetValue(mountType, out var value))
		{
			return 0;
		}
		return value(guid);
	}

	public static MountConfig? GetMountConfigByGuid(ulong mountId)
	{
		int mountConfigId = GetMountConfigId(mountId);
		if (mountConfigId != 0)
		{
			return GetMountConfigByConfigId(mountConfigId);
		}
		return null;
	}

	public static MountConfig? GetMountConfigByConfigId(int configId)
	{
		foreach (KeyValuePair<EMountType, Func<int, MountConfig?>> s_configResolver in s_configResolvers)
		{
			MountConfig? result = s_configResolver.Value(configId);
			if (result.HasValue)
			{
				return result;
			}
		}
		return null;
	}

	public static bool CheckSceneCanMount()
	{
		TDWorldCity data = TDBaseTable<TDWorldCityTable, TDWorldCity, int>.GetData(AzurWorld.Instance.CurWorldId);
		if (data != null)
		{
			return data.mountAvailable != 0;
		}
		return false;
	}

	public static bool CheckMountSystemOpen()
	{
		return WorldAdapter.GetSystemUnlock(10);
	}

	public static bool CheckCanMountSwitchToStatusByConfigId(int configId, WorldMapPlayerMountStatusType status)
	{
		if (configId == 0)
		{
			return false;
		}
		List<int> list = GetMountConfigByConfigId(configId)?.moveTypes;
		if (list == null)
		{
			return false;
		}
		if (WorldHelper.IsInFlyForbidArea() && list.Contains(1) && (status == WorldMapPlayerMountStatusType.WmpmstFly || status == WorldMapPlayerMountStatusType.WmpmstHookfly))
		{
			return false;
		}
		return list.Contains((int)status);
	}

	public static bool CheckCanMountSwitchToStatus(ulong mountId, WorldMapPlayerMountStatusType status)
	{
		return CheckCanMountSwitchToStatusByConfigId(GetMountConfigId(mountId), status);
	}

	public static bool CheckMountCanFlyByConfigId(int configId)
	{
		if (configId == 0)
		{
			return false;
		}
		List<int> list = GetMountConfigByConfigId(configId)?.moveTypes;
		if (list == null)
		{
			return false;
		}
		if (!list.Contains(2) && !list.Contains(5))
		{
			return list.Contains(6);
		}
		return true;
	}

	public static bool CheckMountCanFly(ulong mountId)
	{
		return CheckMountCanFlyByConfigId(GetMountConfigId(mountId));
	}

	public static bool CheckMountContainMoveTypeByConfigId(int configId, WorldMapPlayerMountStatusType moveType)
	{
		if (configId == 0)
		{
			return false;
		}
		return (GetMountConfigByConfigId(configId)?.moveTypes)?.Contains((int)moveType) ?? false;
	}

	public static bool CheckMountContainMoveType(ulong mountId, WorldMapPlayerMountStatusType moveType)
	{
		return CheckMountContainMoveTypeByConfigId(GetMountConfigId(mountId), moveType);
	}

	public static bool CheckWaterAreaCanMount(ulong mountId, EntityHandle entityHandle)
	{
		AliveEntity entity = entityHandle.GetEntity<AliveEntity>();
		float num = GetMountConfigByGuid(mountId)?.minWaterDepth ?? 0f;
		if (num <= 0f)
		{
			return true;
		}
		Vector3 position = entity.transform.position;
		position.y = entity.transform.position.y + entity.characterMovement.height;
		WorldSceneManager.GetPositionHeight(position, out var _, out var waterDepth);
		return num > waterDepth;
	}

	public static bool CheckSpaceAreaCanMount(ulong mountId, EntityHandle entityHandle, bool inAir = false)
	{
		if (!TryGetMountType(mountId, out var mountType))
		{
			return false;
		}
		int mountConfigId = GetMountConfigId(mountId);
		if (mountConfigId == 0)
		{
			return false;
		}
		return EntityManager.CheckCreatMountSpace(entityHandle, mountConfigId, mountType, inAir);
	}

	public static bool IsMoveTypeInAir(ControlProperty.EMoveType moveType)
	{
		if (moveType != ControlProperty.EMoveType.Air && moveType != ControlProperty.EMoveType.Glide)
		{
			return moveType == ControlProperty.EMoveType.HookAir;
		}
		return true;
	}

	public static WorldMapPlayerMountStatusType GetMoveTypeByMountStatus(ControlProperty.EMoveType moveType)
	{
		switch (moveType)
		{
		case ControlProperty.EMoveType.Ground:
			return WorldMapPlayerMountStatusType.WmpmstGround;
		case ControlProperty.EMoveType.Air:
			return WorldMapPlayerMountStatusType.WmpmstFly;
		case ControlProperty.EMoveType.WaterSurface:
			return WorldMapPlayerMountStatusType.WmpmstWaterSurface;
		case ControlProperty.EMoveType.WaterUnder:
			return WorldMapPlayerMountStatusType.WmpmstWaterUnder;
		case ControlProperty.EMoveType.Glide:
			return WorldMapPlayerMountStatusType.WmpmstGlide;
		case ControlProperty.EMoveType.HookAir:
			return WorldMapPlayerMountStatusType.WmpmstHookfly;
		default:
			MJLog.LogError("MoveTypeToMountStatus not defined: {0}", moveType);
			return WorldMapPlayerMountStatusType.WmpmstGround;
		}
	}

	public static bool CheckSlotCanPreload(EMountPreloadSlot slot)
	{
		switch (slot)
		{
		case EMountPreloadSlot.Default:
			return Macro.MOUNT_PRELOAD;
		case EMountPreloadSlot.Fly:
			return Macro.MOUNT_FLY_PRELOAD;
		default:
			MJLog.LogError("EMountPreloadSlot strategy not defined: {0}", slot);
			return false;
		}
	}

	public static bool CheckMountCanJump(EntityHandle contrlEntity = null)
	{
		if (contrlEntity == null)
		{
			contrlEntity = EntityManager.ControllingEntity;
		}
		if (contrlEntity == null)
		{
			return false;
		}
		MountEntity entity = contrlEntity.GetEntity<MountEntity>();
		if (entity != null)
		{
			if (entity.data.canOperateJumpState == 0)
			{
				return false;
			}
			if (!entity.data.controlProperty.canJump || !entity.data.moveProperty.OnAnyGround)
			{
				return entity.data.controlProperty.CanForceReceiveInputType(EInputEventType.Jump);
			}
			return true;
		}
		return false;
	}

	public static bool GetCanOperateJump(EntityHandle contrlEntity = null)
	{
		if (contrlEntity == null)
		{
			contrlEntity = EntityManager.ControllingEntity;
		}
		if (contrlEntity == null)
		{
			return false;
		}
		MountEntity entity = contrlEntity.GetEntity<MountEntity>();
		if (entity != null)
		{
			return entity.data.canOperateJumpState != 0;
		}
		return false;
	}

	public static bool IsMountHasSkill(int skillType)
	{
		bool result = false;
		EntityHandle entityHandle = AzurWorld.playerMgr.myPlayerData.GetHeroEntity()?.GetEntity<HeroEntity>()?.data.mountPetEntity;
		if (entityHandle != null && entityHandle.IsValid() && entityHandle.GetEntity<MountEntity>()?.data?.skillProperty?.GetSkillBySlot(skillType) != null)
		{
			result = true;
		}
		return result;
	}

	public static bool CheckFlightInNoFlyState(ulong mountId)
	{
		List<int> list = GetMountConfigByGuid(mountId)?.moveTypes;
		if (list == null)
		{
			return false;
		}
		if (WorldHelper.IsInFlyForbidArea() && list.Contains(1) && list.Contains(2))
		{
			return false;
		}
		return true;
	}

	public static bool IsRidingLocalMount()
	{
		MountManager mountMgr = AzurWorld.mountMgr;
		if (mountMgr != null && mountMgr.IsLocalMount)
		{
			return AzurWorld.playerMgr.myPlayerData.GetPlayerIsRidingMount();
		}
		return false;
	}

	public static bool IsRidingMountOfType(EMountType mountType)
	{
		MyPlayerData myPlayerData = AzurWorld.playerMgr.myPlayerData;
		if (myPlayerData.mainControlType != EPlayerMainControlType.Mount)
		{
			return false;
		}
		PlayerUnitMount mountData = myPlayerData.mountData;
		if (mountData.mountGuid != 0L)
		{
			if (TryGetMountType(mountData.mountGuid, out var mountType2))
			{
				return mountType2 == mountType;
			}
			return false;
		}
		if (mountData.mountConfigId != 0 && TryGetMountType(mountData.mountConfigId, out var mountType3))
		{
			return mountType3 == mountType;
		}
		return false;
	}
}
