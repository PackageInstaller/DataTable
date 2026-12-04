using System.Collections.Generic;
using IQIGame.Onigao.Game;
using NetProtocol.POD;

namespace IQIGame.Onigao.Logic;

public class LogicPlayerModule
{
	public static LogicPlayerModule Instance { get; } = new LogicPlayerModule();

	public void SyncEvent_UpdatePlayerInfo(LogicPlayer logicPlayer, DataSyncEventPOD eventPod)
	{
		logicPlayer.UpdatePlayerData(eventPod.playerUpdates);
	}

	public void SyncEvent_RemovePlayerParams(LogicPlayer logicPlayer, DataSyncEventPOD eventPod)
	{
		foreach (int intParam in eventPod.intParams)
		{
			logicPlayer.playerParams.Remove(intParam);
		}
	}

	public void SyncEvent_UpdatePlayerParams(LogicPlayer logicPlayer, DataSyncEventPOD eventPod)
	{
		foreach (KeyValuePair<int, int> dicParam in eventPod.dicParams)
		{
			logicPlayer.playerParams.Remove(dicParam.Key);
			logicPlayer.playerParams.Add(dicParam.Key, dicParam.Value);
		}
	}

	public void SyncEvent_AddFunctionType(LogicPlayer logicPlayer, DataSyncEventPOD eventPod)
	{
		logicPlayer.functionTypeList.Add(eventPod.intParams.get_Item(0));
	}

	public void SyncEvent_UpdateHeroes(LogicPlayer logicPlayer, DataSyncEventPOD eventPod)
	{
		List<LogicHeroData> list = ListPool<LogicHeroData>.Get();
		foreach (HeroPOD hero in eventPod.heroes)
		{
			if (logicPlayer.heroes.TryGetValue(hero.cid, out var value))
			{
				int level = value.level;
				value.SyncData(hero);
				if (level != value.level)
				{
					list.Add(value);
				}
			}
			else
			{
				value = new LogicHeroData(hero);
				logicPlayer.heroes.set_Item(hero.cid, value);
			}
		}
		logicPlayer.levelPlayer.OnHeroDataUpdate(eventPod.heroes, list);
		ListPool<LogicHeroData>.Put(list);
	}

	public void SyncEvent_UpdateFormation(LogicPlayer logicPlayer, DataSyncEventPOD eventPod)
	{
		FormationPOD formation = eventPod.formation;
		long leaderHeroId = logicPlayer.formation.leaderHeroId;
		logicPlayer.formation.SyncData(formation);
		logicPlayer.UpdateFormationCache();
		logicPlayer.levelPlayer.UpdateFormationHeroes(logicPlayer.formation, isSync: true);
		if (logicPlayer.formation.leaderHeroId != leaderHeroId)
		{
			(logicPlayer.levelPlayer?.level)?.OnLeaderChanged(logicPlayer.id, leaderHeroId, logicPlayer.formation.leaderHeroId);
		}
	}

	public void SyncEvent_AddPet(LogicPlayer logicPlayer, DataSyncEventPOD eventPod)
	{
		LogicPetData logicPetData = new LogicPetData(eventPod.pet);
		logicPlayer.pets.Add(logicPetData.id, logicPetData);
	}

	public void SyncEvent_UpdatePet(LogicPlayer logicPlayer, DataSyncEventPOD eventPod)
	{
		PetPOD pet = eventPod.pet;
		logicPlayer.pets.get_Item(pet.id).SyncData(pet);
	}

	public void SyncEvent_RemovePet(LogicPlayer logicPlayer, DataSyncEventPOD eventPod)
	{
		foreach (long longParam in eventPod.longParams)
		{
			logicPlayer.pets.Remove(longParam);
		}
	}
}
