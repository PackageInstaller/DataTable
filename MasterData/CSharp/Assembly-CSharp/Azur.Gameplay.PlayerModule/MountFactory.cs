using System.Collections.Generic;
using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using Protocal.Cs;
using UnityEngine;

namespace Azur.Gameplay.PlayerModule;

public static class MountFactory
{
	private delegate EntityManager.CreateMountData GuidCreator(int riderEntityId, ulong guid, Vector3 position, Quaternion rotation, WorldMapPlayerMountStatusType mountStatus, bool isPreload);

	private delegate EntityManager.CreateMountData ConfigCreator(int riderEntityId, int configId, Vector3 position, Quaternion rotation, WorldMapPlayerMountStatusType mountStatus, int petType);

	private static readonly Dictionary<EMountType, GuidCreator> s_guidFactory = new Dictionary<EMountType, GuidCreator>
	{
		{
			EMountType.Kibo,
			CreatePetMountDataByGuid
		},
		{
			EMountType.Vehicle,
			CreateVehicleMountDataByGuid
		}
	};

	private static readonly Dictionary<EMountType, ConfigCreator> s_configFactory = new Dictionary<EMountType, ConfigCreator>
	{
		{
			EMountType.Kibo,
			CreatePetMountDataByConfig
		},
		{
			EMountType.Vehicle,
			CreateVehicleMountDataByConfig
		}
	};

	public static EntityManager.CreateMountData CreateDataByGuid(int riderEntityId, ulong guid, Vector3 position, Quaternion rotation, WorldMapPlayerMountStatusType mountStatus, bool isPreload = false)
	{
		if (!MountUtil.TryGetMountType(guid, out var mountType))
		{
			return default;
		}
		if (!s_guidFactory.TryGetValue(mountType, out var value))
		{
			MJLog.LogError("MountFactory.CreateDataByGuid: unhandled mount type {0}, guid:{1}", mountType, guid);
			return default;
		}
		return value(riderEntityId, guid, position, rotation, mountStatus, isPreload);
	}

	public static EntityManager.CreateMountData CreateDataByConfigId(int riderEntityId, int configId, Vector3 position, Quaternion rotation, WorldMapPlayerMountStatusType mountStatus, int petType = 0)
	{
		if (!MountUtil.TryGetMountType(configId, out var mountType))
		{
			return default;
		}
		if (!s_configFactory.TryGetValue(mountType, out var value))
		{
			MJLog.LogError("MountFactory.CreateDataByConfigId: unhandled mount type {0}, configId:{1}", mountType, configId);
			return default;
		}
		return value(riderEntityId, configId, position, rotation, mountStatus, petType);
	}

	private static EntityManager.CreateMountData CreateBaseData(ulong uid, int configId, int riderEntityId, Vector3 position, Quaternion rotation, WorldMapPlayerMountStatusType mountStatus, EMountType mountType)
	{
		return new EntityManager.CreateMountData
		{
			uid = uid,
			configID = configId,
			position = position,
			rotation = rotation,
			riderEntityId = riderEntityId,
			mountStatus = mountStatus,
			mountType = mountType
		};
	}

	private static EntityManager.CreateMountData CreatePetMountDataByGuid(int riderEntityId, ulong guid, Vector3 position, Quaternion rotation, WorldMapPlayerMountStatusType mountStatus, bool isPreload)
	{
		Lens.Gameplay.UI.PetData pet = StoreManager.GetStore<PetStore>().GetPet(guid);
		if (pet == null)
		{
			return default;
		}
		EntityManager.CreateMountData result = CreateBaseData(pet.guid, pet.configId, riderEntityId, position, rotation, mountStatus, EMountType.Kibo);
		result.isPreload = isPreload;
		EntityManager.CreateMountPetInfo mountInfo = new EntityManager.CreateMountPetInfo
		{
			petData = new InjectData.PetData()
		};
		MyPlayerHelper.GetInjectPetData(mountInfo.petData, pet);
		result.SetMountInfo(mountInfo);
		return result;
	}

	private static EntityManager.CreateMountData CreatePetMountDataByConfig(int riderEntityId, int configId, Vector3 position, Quaternion rotation, WorldMapPlayerMountStatusType mountStatus, int petType)
	{
		EntityManager.CreateMountData result = CreateBaseData(1uL, configId, riderEntityId, position, rotation, mountStatus, EMountType.Kibo);
		result.SetMountInfo(new EntityManager.CreateMountPetInfo
		{
			petType = petType
		});
		return result;
	}

	private static EntityManager.CreateMountData CreateVehicleMountDataByGuid(int riderEntityId, ulong guid, Vector3 position, Quaternion rotation, WorldMapPlayerMountStatusType mountStatus, bool isPreload)
	{
		if (!StoreManager.GetStore<MountStore>().VehicleDataDic.TryGetValue(guid, out var value))
		{
			return default;
		}
		EntityManager.CreateMountData result = CreateBaseData(guid, value.CfgId, riderEntityId, position, rotation, mountStatus, EMountType.Vehicle);
		result.isPreload = isPreload;
		EntityManager.CreateMountVehicleInfo mountInfo = new EntityManager.CreateMountVehicleInfo
		{
			vehicleData = new InjectData.VehicleData()
		};
		MyPlayerHelper.GetInjectVehicleData(mountInfo.vehicleData, value);
		result.SetMountInfo(mountInfo);
		return result;
	}

	private static EntityManager.CreateMountData CreateVehicleMountDataByConfig(int riderEntityId, int configId, Vector3 position, Quaternion rotation, WorldMapPlayerMountStatusType mountStatus, int petType)
	{
		EntityManager.CreateMountData result = CreateBaseData(1uL, configId, riderEntityId, position, rotation, mountStatus, EMountType.Vehicle);
		result.SetMountInfo(default(EntityManager.CreateMountVehicleInfo));
		return result;
	}
}
