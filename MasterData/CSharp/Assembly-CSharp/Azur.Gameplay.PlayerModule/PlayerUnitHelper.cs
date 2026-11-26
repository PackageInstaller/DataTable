using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.PlayerModule;

public class PlayerUnitHelper
{
	public static void SetHeroEntityVisibleRender(bool isShow)
	{
		int formationMainControlIndex = AzurWorld.playerMgr.myPlayerData.formationMainControlIndex;
		if (AzurWorld.playerMgr.myPlayerData.formationHeroes.ContainsKey(formationMainControlIndex))
		{
			FormationHero formationHero = AzurWorld.playerMgr.myPlayerData.formationHeroes.get_Item(formationMainControlIndex);
			if (formationHero.heroEntityId != 0 && formationHero.heroEntityCreateStatus == EntityCreateStatus.Completed)
			{
				AzurWorld.visbleMgr.SetEntityVisibleForFormationRender(isShow, formationHero.heroEntityId);
			}
		}
	}

	public static void SetHeroEntityVisible(bool isShow, EEntityHideSource reason = EEntityHideSource.PlayerUnit)
	{
		SetHeroEntityVisible(AzurWorld.playerMgr.myPlayerData.formationMainControlIndex, isShow, reason);
	}

	public static void SetHeroEntityVisible(int index, bool isShow, EEntityHideSource reason = EEntityHideSource.PlayerUnit)
	{
		if (AzurWorld.playerMgr.myPlayerData.formationHeroes.ContainsKey(index))
		{
			FormationHero formationHero = AzurWorld.playerMgr.myPlayerData.formationHeroes.get_Item(index);
			if (formationHero.heroEntityId != 0 && formationHero.heroEntityCreateStatus == EntityCreateStatus.Completed)
			{
				AzurWorld.visbleMgr.SetEntityVisible(isShow, formationHero.heroEntityId, reason);
			}
		}
	}

	public static void SetPetEntityVisible(bool isShow, EEntityHideSource reason = EEntityHideSource.PlayerUnit)
	{
		SetPetEntityVisible(AzurWorld.playerMgr.myPlayerData.formationMainControlIndex, isShow, reason);
	}

	public static void SetPetEntityVisible(int index, bool isShow, EEntityHideSource reason = EEntityHideSource.PlayerUnit)
	{
		EntityHandle petEntity = AzurWorld.playerMgr.myPlayerData.GetPetEntity(index);
		if (petEntity != null && petEntity.IsValid())
		{
			FormationHero formationHero = AzurWorld.playerMgr.myPlayerData.formationHeroes.get_Item(index);
			AzurWorld.visbleMgr.SetEntityVisible(isShow, formationHero.petEntityId, reason);
			PetEntity entity = AzurWorld.playerMgr.myPlayerData.GetPetEntity(index).GetEntity<PetEntity>();
			entity.data.SetIsManualStopBT(!isShow);
			if (!isShow && (entity.data.petState == 1 || entity.data.petState == 3))
			{
				entity.data.SetPetState(0);
			}
		}
	}

	public static int GetPlayerTeamIndex()
	{
		List<uint> list = AzurCollectionPool<List<uint>, uint>.Get();
		list.Clear();
		list.Add(AzurWorld.playerMgr.myPlayerId);
		list.AddRange(AzurWorld.playerMgr.playerDataCenter.allPlayerDatas.Keys);
		list.Sort();
		int result = list.IndexOf(AzurWorld.playerMgr.myPlayerId);
		list.Clear();
		AzurCollectionPool<List<uint>, uint>.Release(list);
		return result;
	}

	public static bool GetPlayerTeamHero(ref List<long> playerIdList)
	{
		playerIdList.Clear();
		foreach (uint key in AzurWorld.playerMgr.playerDataCenter.allPlayerDatas.Keys)
		{
			playerIdList.Add(key);
		}
		return true;
	}
}
