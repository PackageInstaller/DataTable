using System.Collections.Generic;
using Azur.Gameplay.EditorTool.StorySimulator;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.BattleSimulator;
using Lens.Gameplay.Modules.BigWorld.Config.Base;
using Lens.Gameplay.Modules.BigWorld.KiboDuelSimulator;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Util;
using UnityEngine;

namespace Azur.Gameplay.PlayerModule;

public static class FormationUtil
{
	public static void ApplyPlayerMainRoleAvatar(ref HeroCreateData data)
	{
		if (data == null || data.heroConfigId == 0 || !ShouldKeepPlayerAvatar(data))
		{
			return;
		}
		AvatarData avatarData = AzurWorld.avatarMgr?.GetSelfData();
		if (avatarData == null)
		{
			if (AzurWorld.formationMgr != null)
			{
				AzurWorld.formationMgr.GetFormationIsTemporary();
			}
		}
		else
		{
			data.avatarData = avatarData.Clone();
		}
	}

	private static bool ShouldKeepPlayerAvatar(HeroCreateData data)
	{
		if (data != null && data.heroConfigId != 0)
		{
			return GameUtil.IsMainHero(data.heroConfigId);
		}
		return false;
	}

	public static void GetFormationHeroCreateDataByGuid(ulong guid, ref HeroCreateData heroCreateData)
	{
		if (guid != 0L)
		{
			MyPlayerHelper.GetHeroCreateDataByGuid(guid, ref heroCreateData);
		}
	}

	public static void GetFormationHeroCreateDataByConfigId(int configId, ref HeroCreateData heroCreateData)
	{
		if (configId != 0)
		{
			MyPlayerHelper.GetHeroCreateDataByConfigId(configId, ref heroCreateData);
		}
	}

	public static void GetClientFormationHeroCreateDataByConfigId(int configId, ref HeroCreateData heroCreateData)
	{
		if (configId != 0)
		{
			MyPlayerHelper.GetHeroCreateDataByConfigId(configId, ref heroCreateData);
			FillHeroCreateWorldPos(ref heroCreateData, EPosLedgerSource.SwitchControl | EPosLedgerSource.LiveControlling, EPosLedgerUsage.EntityCreateSeed);
			heroCreateData.createModule = ECreateModule.None;
			heroCreateData.isPhantomHero = true;
		}
	}

	private static void FillHeroCreateWorldPos(ref HeroCreateData heroCreateData, EPosLedgerSource mask, EPosLedgerUsage usage)
	{
		SeedLiveFromControllingEntity();
		if (AzurWorld.positionMgr.TryGet(mask, usage, out var snapshot))
		{
			heroCreateData.position = snapshot.position;
			heroCreateData.rotation = snapshot.rotation;
		}
	}

	private static void SeedLiveFromControllingEntity()
	{
		MyPlayerData myPlayerData = AzurWorld.playerMgr?.myPlayerData;
		if (myPlayerData != null && myPlayerData.TryGetControllingEntPosRot(out var pos, out var rot))
		{
			AzurWorld.positionMgr.Set(EPosLedgerSource.LiveControlling, pos, rot);
		}
	}

	public static bool GetServerFormationCreateDataList(ref Dictionary<int, HeroCreateData> data, ref int mainControlIndex, ulong forceSetMainControlGuid = 0uL, ECreateModule createModule = ECreateModule.None)
	{
		data.Clear();
		if (AzurWorld.formationMgr == null)
		{
			MJLog.LogError("GetServerFormationCreateDataList: AzurWorld.formationMgr is null!");
			return false;
		}
		uint curFormationType = AzurWorld.formationMgr.GetCurFormationType();
		Formation formation = AzurWorld.formationMgr.GetFormation(curFormationType);
		if (formation == null)
		{
			MJLog.LogError("GetServerFormationCreateDataList: curUseFormation is null for formationType={0}!", curFormationType);
			return false;
		}
		List<ulong> posData = formation.posData;
		for (int i = 0; i < posData.Count; i++)
		{
			ulong num = posData.get_Item(i);
			if (num != 0L && AzurWorld.playerMgr.myPlayerData.heroData.GetHero(num) == null)
			{
				return false;
			}
		}
		int num2 = -1;
		for (int j = 0; j < posData.Count; j++)
		{
			ulong num3 = posData.get_Item(j);
			HeroCreateData heroCreateData = ClassManager.Get<HeroCreateData>();
			heroCreateData.createModule = createModule;
			if (num3 == 0L)
			{
				data.Add(j, heroCreateData);
				continue;
			}
			GetFormationHeroCreateDataByGuid(num3, ref heroCreateData);
			FillHeroCreateWorldPos(ref heroCreateData, EPosLedgerSource.ServerSync | EPosLedgerSource.ServerSceneBirth | EPosLedgerSource.ClientSceneBirth | EPosLedgerSource.LiveControlling, EPosLedgerUsage.EntityCreateSeed);
			data.Add(j, heroCreateData);
			if (formation.mainControl == num3)
			{
				mainControlIndex = j;
			}
			if (forceSetMainControlGuid == num3)
			{
				num2 = j;
			}
		}
		if (forceSetMainControlGuid != 0L)
		{
			mainControlIndex = num2;
		}
		return true;
	}

	public static void TryGetCurFormationWithHero(ref Dictionary<int, HeroCreateData> data, ref int mainControlIndex, ulong forceSetMainControlGuid = 0uL, int forceSetMainControlConfigId = 0, ECreateModule createModule = ECreateModule.None)
	{
		data.Clear();
		Dictionary<int, FormationHero> formationHeroes = AzurWorld.playerMgr.myPlayerData.formationHeroes;
		int formationMainControlIndex = AzurWorld.playerMgr.myPlayerData.formationMainControlIndex;
		int num = -1;
		foreach (KeyValuePair<int, FormationHero> item in formationHeroes)
		{
			int key = item.Key;
			FormationHero value = item.Value;
			if (key == -1)
			{
				continue;
			}
			ulong heroGuid = value.createData.heroGuid;
			int heroConfigId = value.createData.heroConfigId;
			HeroCreateData heroCreateData = ClassManager.Get<HeroCreateData>();
			if (heroGuid == 0L && heroConfigId == 0)
			{
				data.Add(key, heroCreateData);
				continue;
			}
			if (heroGuid != 0L)
			{
				GetFormationHeroCreateDataByGuid(heroGuid, ref heroCreateData);
				if (forceSetMainControlGuid == heroGuid)
				{
					num = key;
				}
			}
			else
			{
				GetFormationHeroCreateDataByConfigId(heroConfigId, ref heroCreateData);
				if (forceSetMainControlConfigId == heroConfigId)
				{
					num = key;
				}
			}
			FillHeroCreateWorldPos(ref heroCreateData, EPosLedgerSource.SwitchControl | EPosLedgerSource.LiveControlling, EPosLedgerUsage.EntityCreateSeed);
			data.Add(key, heroCreateData);
			if (formationMainControlIndex == key)
			{
				mainControlIndex = key;
			}
		}
		if (forceSetMainControlGuid == 0L && forceSetMainControlConfigId == 0)
		{
			return;
		}
		mainControlIndex = num;
		if (mainControlIndex == -1)
		{
			HeroCreateData heroCreateData2 = ClassManager.Get<HeroCreateData>();
			heroCreateData2.createModule = createModule;
			if (forceSetMainControlGuid != 0L)
			{
				GetFormationHeroCreateDataByGuid(forceSetMainControlGuid, ref heroCreateData2);
			}
			else
			{
				GetFormationHeroCreateDataByConfigId(forceSetMainControlConfigId, ref heroCreateData2);
			}
			FillHeroCreateWorldPos(ref heroCreateData2, EPosLedgerSource.SwitchControl | EPosLedgerSource.LiveControlling, EPosLedgerUsage.EntityCreateSeed);
			data.Add(-1, heroCreateData2);
		}
	}

	public static void GetSimulatorFormationCreateDataList(ref Dictionary<int, HeroCreateData> data, ref int mainControlIndex, ECreateModule createModule = ECreateModule.None)
	{
		data.Clear();
		List<Lens.Gameplay.Modules.BigWorld.BattleSimulator.TeamHeroData> selectHeroList = BattleSimulatorManager.instance.battleTeam.GetSelectHeroList();
		for (int i = 0; i < selectHeroList.Count; i++)
		{
			HeroCreateData data2 = ClassManager.Get<HeroCreateData>();
			data2.createModule = createModule;
			if (selectHeroList.get_Item(i).id <= 0)
			{
				data.Add(i, data2);
				continue;
			}
			MyPlayerHelper.GetHeroCreateDataByConfigId(selectHeroList.get_Item(i).id, ref data2);
			if (AzurWorld.positionMgr.TryGet(EPosLedgerSource.ServerSync | EPosLedgerSource.ServerSceneBirth | EPosLedgerSource.ClientSceneBirth, out var snapshot))
			{
				data2.position = snapshot.position;
				data2.rotation = snapshot.rotation;
			}
			if (selectHeroList.get_Item(i).teamPetData != null && selectHeroList.get_Item(i).teamPetData.id > 0)
			{
				data2.petConfigId = selectHeroList.get_Item(i).teamPetData.id;
			}
			HeroSkinHelper.GetHeroCreateDataFormSimulator(ref data2);
			data.Add(i, data2);
		}
		mainControlIndex = BattleSimulatorManager.instance.battleTeam.controlId;
	}

	public static void GetDefaultFormationCreateDataList(ref Dictionary<int, HeroCreateData> data, bool isConfig = false, bool ignorePet = false, bool isServerPos = false, ECreateModule createModule = ECreateModule.None)
	{
		data.Clear();
		HeroCreateData data2 = ClassManager.Get<HeroCreateData>();
		data2.createModule = createModule;
		if (isConfig)
		{
			MyPlayerHelper.GetHeroCreateDataByConfigId(MyPlayerHelper.GetPlayerDefaultId(AzurWorld.playerMgr.myPlayerData.baseInfoData.sex), ref data2);
		}
		else
		{
			MyPlayerHelper.GetHeroCreateDataByGuid(AzurWorld.heroMgr.GetDefaultHeroGuid(), ref data2, ignorePet);
		}
		if (AzurWorld.positionMgr.TryGet(EPosLedgerSource.ServerSync | EPosLedgerSource.ServerSceneBirth | EPosLedgerSource.ClientSceneBirth, out var snapshot))
		{
			data2.position = snapshot.position;
			data2.rotation = snapshot.rotation;
		}
		data.Add(0, data2);
	}

	public static void GetClientFormationCreateDataList(ref Dictionary<int, HeroCreateData> data, ECreateModule createModule = ECreateModule.None)
	{
		data.Clear();
		HeroCreateData data2 = ClassManager.Get<HeroCreateData>();
		data2.createModule = createModule;
		MyPlayerHelper.GetHeroCreateDataByConfigId((BattleSimulatorManager.instance.defaultHeroId == 0) ? MyPlayerHelper.GetPlayerDefaultId() : BattleSimulatorManager.instance.defaultHeroId, ref data2);
		MyPlayerHelper.GetCurSceneBirthPos(ref data2.position, ref data2.rotation);
		data.Add(0, data2);
	}

	public static void GetStorySimulatorFormationCreateDataList(ref Dictionary<int, HeroCreateData> data)
	{
		data.Clear();
		HeroCreateData data2 = ClassManager.Get<HeroCreateData>();
		MyPlayerHelper.GetHeroCreateDataByConfigId(AzurWorld.fishingMgr.heroConfigId, ref data2);
		data2.heroConfigId = StorySimulator.GetMainHeroConfigID();
		data2.position = StorySimulator.GetStoryPosition();
		data.Add(0, data2);
	}

	public static void GetKiBoDuelFormationCreateDataList(ref Dictionary<int, HeroCreateData> data, ECreateModule createModule = ECreateModule.KiBoDuel)
	{
		data.Clear();
		ulong num = 0uL;
		num = ((!AzurWorld.KiboDuelSystemMgr.IsInNestCoop() || !AzurWorld.KiboDuelSystemMgr.IsTrialNest(AzurWorld.KiboDuelSystemMgr.GetNestLevelId())) ? StoreManager.GetStore<KiBoDuelStore>().curPetDuelHeroGuid : StoreManager.GetStore<KiBoDuelStore>().curNestHeroGuid);
		HeroCreateData data2 = ClassManager.Get<HeroCreateData>();
		data2.createModule = createModule;
		MyPlayerHelper.GetHeroCreateDataByGuid(num, ref data2);
		data2.petGuid = 0uL;
		data2.petConfigId = 0;
		Vector3 playerPosition = AzurWorld.playerMgr.myPlayerData.mapData.GetPlayerPosition();
		float playerAngle = AzurWorld.playerMgr.myPlayerData.mapData.GetPlayerAngle();
		Quaternion rotation = Quaternion.Euler(new Vector3(0f, playerAngle, 0f));
		data2.position = playerPosition;
		data2.rotation = rotation;
		data.Add(0, data2);
	}

	public static void GetPopperPartyFormationCreateDataList(ref Dictionary<int, HeroCreateData> data, ECreateModule createModule = ECreateModule.PopperParty)
	{
		data.Clear();
		ulong curHeroGuid = StoreManager.GetStore<PopperPartyStore>().curHeroGuid;
		HeroCreateData data2 = ClassManager.Get<HeroCreateData>();
		data2.createModule = createModule;
		HeroData hero = AzurWorld.playerMgr.myPlayerData.heroData.GetHero(curHeroGuid);
		data2.heroGuid = curHeroGuid;
		MyPlayerHelper.GetHeroCreateDataByConfigId(hero.configId, ref data2);
		data2.petGuid = 0uL;
		data2.petConfigId = 0;
		Vector3 playerPosition = AzurWorld.playerMgr.myPlayerData.mapData.GetPlayerPosition();
		float playerAngle = AzurWorld.playerMgr.myPlayerData.mapData.GetPlayerAngle();
		Quaternion rotation = Quaternion.Euler(new Vector3(0f, playerAngle, 0f));
		data2.position = playerPosition;
		data2.rotation = rotation;
		data.Add(0, data2);
	}

	public static void GetNestCoopFormationCreateDataList(ref Dictionary<int, HeroCreateData> data, ECreateModule createModule = ECreateModule.NestCoop)
	{
		data.Clear();
		KiBoDuelStore store = StoreManager.GetStore<KiBoDuelStore>();
		ulong curNestHeroGuid = store.curNestHeroGuid;
		HeroCreateData data2 = ClassManager.Get<HeroCreateData>();
		data2.createModule = createModule;
		HeroData hero = store.GetHero(curNestHeroGuid);
		data2.heroGuid = curNestHeroGuid;
		MyPlayerHelper.GetHeroCreateDataByConfigId(hero.configId, ref data2);
		data2.petGuid = 0uL;
		data2.petConfigId = 0;
		Vector3 playerPosition = AzurWorld.playerMgr.myPlayerData.mapData.GetPlayerPosition();
		float playerAngle = AzurWorld.playerMgr.myPlayerData.mapData.GetPlayerAngle();
		Quaternion rotation = Quaternion.Euler(new Vector3(0f, playerAngle, 0f));
		data2.position = playerPosition;
		data2.rotation = rotation;
		data.Add(0, data2);
	}

	public static void GetKiboDuelArenaFormationCreateDataList(ref Dictionary<int, HeroCreateData> data, ECreateModule createModule = ECreateModule.PopperParty)
	{
		data.Clear();
		ulong curHeroGuid = StoreManager.GetStore<KiBoDuelStore>().curHeroGuid;
		HeroCreateData data2 = ClassManager.Get<HeroCreateData>();
		data2.createModule = createModule;
		HeroData hero = AzurWorld.playerMgr.myPlayerData.heroData.GetHero(curHeroGuid);
		data2.heroGuid = curHeroGuid;
		MyPlayerHelper.GetHeroCreateDataByConfigId(hero.configId, ref data2);
		data2.petGuid = 0uL;
		data2.petConfigId = 0;
		Vector3 playerPosition = AzurWorld.playerMgr.myPlayerData.mapData.GetPlayerPosition();
		float playerAngle = AzurWorld.playerMgr.myPlayerData.mapData.GetPlayerAngle();
		Quaternion rotation = Quaternion.Euler(new Vector3(0f, playerAngle, 0f));
		data2.position = playerPosition;
		data2.rotation = rotation;
		data.Add(0, data2);
	}

	public static void GetKiBoDuelSimulatorFormationCreateDataList(ref Dictionary<int, HeroCreateData> data, ECreateModule createModule = ECreateModule.None)
	{
		data.Clear();
		int entityId = KiboDuelSimulatorManager.instance.kiboDuelTeam.heroData.GetEntityId();
		HeroCreateData data2 = ClassManager.Get<HeroCreateData>();
		data2.createModule = createModule;
		MyPlayerHelper.GetHeroCreateDataByConfigId(entityId, ref data2);
		MyPlayerHelper.GetCurSceneBirthPos(ref data2.position, ref data2.rotation);
		if (Macro.IsKiboDuelSimulator && KiboDuelSimulatorManager.instance.inSimulatorBattle)
		{
			if (Macro.IsKiboRingSimulator && KiboDuelSimulatorManager.instance.kiboDuelTeam.GetMapTd().worldBorthPos == 0)
			{
				TDKiboDuelMap mapTd = KiboDuelSimulatorManager.instance.kiboDuelTeam.GetMapTd();
				TDWorldPosPath data3 = TDWorldPosPathTable.GetData(mapTd.prefabID, mapTd.nestBorthPos1.get_Item(1), mapTd.nestBorthPos1.get_Item(2));
				if (data3 != null)
				{
					data2.position = data3.posPoint.ToVec3();
				}
			}
			else
			{
				TDWorldBorthpos data4 = TDBaseTable<TDWorldBorthposTable, TDWorldBorthpos, int>.GetData(KiboDuelSimulatorManager.instance.kiboDuelTeam.GetMapTd().worldBorthPos);
				data2.position = data4.borthPoint.ToVec3();
			}
		}
		data2.petGuid = 0uL;
		data2.petConfigId = 0;
		data.Add(0, data2);
	}

	public static void GetFishingFormationCreateDataList(ref Dictionary<int, HeroCreateData> data, ECreateModule createModule = ECreateModule.Fishing)
	{
		data.Clear();
		HeroCreateData data2 = ClassManager.Get<HeroCreateData>();
		data2.createModule = createModule;
		MyPlayerHelper.GetHeroCreateDataByConfigId(AzurWorld.fishingMgr.heroConfigId, ref data2);
		EntityHandle entity = EntityManager.GetEntity(AzurWorld.fishingMgr.fishingInteractiveEntityId);
		data2.position = entity.entity.data.transform.position;
		data2.rotation = entity.entity.data.transform.rotation;
		data2.createModule = ECreateModule.Fishing;
		data.Add(0, data2);
	}

	public static bool ShouldPlaySwitchVoice(ESwitchSource source)
	{
		return source switch
		{
			ESwitchSource.Normal => true, 
			ESwitchSource.ServerSync => true, 
			ESwitchSource.Playable => false, 
			ESwitchSource.Battle => false, 
			ESwitchSource.Task => false, 
			_ => true, 
		};
	}
}
