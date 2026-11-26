using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using UnityEngine;

namespace Azur.Gameplay.PlayerModule;

public class PlayerHelper
{
	public static EntityManager.CreatePetData GetPetCreateDataByGuid(ulong petGuid, Vector3 position, Quaternion rotation)
	{
		Lens.Gameplay.UI.PetData pet = StoreManager.GetStore<PetStore>().GetPet(petGuid);
		if (pet == null)
		{
			MJLog.LogError("[通过guid构造宠物数据失败][本地没有{0}服务器数据]", petGuid, ELogModule.PlayerUnit);
			return default;
		}
		EntityManager.CreatePetData result = new EntityManager.CreatePetData
		{
			uid = pet.guid,
			configID = pet.configId,
			position = position,
			rotation = rotation,
			mounted = false,
			petData = new InjectData.PetData(),
			onlineMode = AzurWorld.Instance.OnlineMode
		};
		MyPlayerHelper.GetInjectPetData(result.petData, pet);
		return result;
	}

	public static EntityManager.CreatePetData GetPetCreateDataByConfigId(int configId, Vector3 position, Quaternion rotation)
	{
		return new EntityManager.CreatePetData
		{
			uid = 1uL,
			configID = configId,
			position = position,
			rotation = rotation,
			mounted = false,
			onlineMode = AzurWorld.Instance.OnlineMode
		};
	}

	public static PlayerInternalData GetInternalData(long playerId)
	{
		MyPlayerData myPlayerData = AzurWorld.playerMgr.myPlayerData;
		PlayerInternalData result = new PlayerInternalData
		{
			heroDatas = myPlayerData.heroDataIds
		};
		if (AzurWorld.playerMgr.myPlayerId == playerId)
		{
			int mainControlEntityId = AzurWorld.playerMgr.myPlayerData.mainControlEntityId;
			Entity entity = EntityManager.GetEntity(mainControlEntityId)?.entity;
			if (entity == null)
			{
				MJLog.LogError("[获取玩家数据块失败][玩家{0}数据块不存在] entity{1}", playerId, mainControlEntityId, ELogModule.PlayerUnit);
				return result;
			}
			if (entity is HeroEntity heroEntity)
			{
				result.mainGuid = heroEntity.data.UUID;
				result.heroGuid = heroEntity.data.UUID;
			}
			if (entity is MountEntity mountEntity)
			{
				result.heroGuid = (EntityManager.GetEntity(myPlayerData.mountData.riderEntityId)?.entity as HeroEntity)?.data.UUID ?? 0;
				result.mountGuid = mountEntity.data.UUID;
				result.mainGuid = mountEntity.data.UUID;
			}
		}
		else
		{
			result.heroDatas = myPlayerData.heroDataIds;
			AliveEntity aliveEntity = EntityManager.GetEntity(AzurWorld.playerMgr.myPlayerData.mainControlEntityId)?.GetEntity<AliveEntity>();
			if (aliveEntity != null)
			{
				result.mainGuid = aliveEntity.data.UUID;
			}
			OtherPlayerFormationHero otherPlayerFormationHero = AzurWorld.playerMgr.GetOtherPlayerData((uint)playerId)?.mainControlFormationHero;
			if (otherPlayerFormationHero != null)
			{
				EntityHandle heroEntity2 = otherPlayerFormationHero.GetHeroEntity();
				result.heroGuid = 0uL;
				if (heroEntity2 != null && heroEntity2.IsValid())
				{
					result.heroGuid = heroEntity2.GetEntity<HeroEntity>().data.UUID;
				}
				EntityHandle petEntity = otherPlayerFormationHero.GetPetEntity();
				result.petGuid = 0uL;
				if (petEntity != null && petEntity.IsValid())
				{
					result.petGuid = petEntity.GetEntity<PetEntity>().data.UUID;
				}
			}
		}
		return result;
	}

	public static ulong EncodePlayerId(uint globalZoneId, uint playerId)
	{
		return ((ulong)globalZoneId << 32) | playerId;
	}

	public static uint DecodeDisplayPlayerId(uint globalZoneId, ulong displayPlayerId)
	{
		return (uint)(displayPlayerId ^ ((ulong)globalZoneId << 32));
	}
}
