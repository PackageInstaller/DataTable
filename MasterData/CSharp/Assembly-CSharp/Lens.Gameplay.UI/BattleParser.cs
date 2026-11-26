using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.PlayerModule;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Protocal.Cs;

namespace Lens.Gameplay.UI;

public class BattleParser : IServerParser
{
	private Dictionary<FightObjType, Dictionary<int, uint>> m_fightType2Id2State = new Dictionary<FightObjType, Dictionary<int, uint>>();

	private Dictionary<FightObjType, Dictionary<int, List<int>>> m_fightType2Id2IndexList = new Dictionary<FightObjType, Dictionary<int, List<int>>>();

	public void Dispose()
	{
	}

	public void OnSocket_10006(int errorCode, SCHeroAttrInfoSync o)
	{
		if (errorCode != 0)
		{
			return;
		}
		foreach (HeroAttrInfo hero in o.heros)
		{
			if (HeroHelper.IsHeroTypeNeedDeal((int)hero.type))
			{
				SyncHero(hero);
			}
			if (hero.type == 2 || hero.type == 9 || hero.type == 19 || hero.type == 31)
			{
				SyncPet(hero);
			}
			else if (hero.type == 32)
			{
				SyncVehicleData(hero);
			}
		}
	}

	private void SyncHero(HeroAttrInfo heroInfo)
	{
		AzurWorld.playerMgr.myPlayerData.SyncHeroAttrInfo(heroInfo);
	}

	private void SyncPet(HeroAttrInfo petInfo)
	{
		StoreManager.GetStore<PetStore>().SyncPetAttrInfo(petInfo);
	}

	private void SyncVehicleData(HeroAttrInfo vehicleInfo)
	{
		StoreManager.GetStore<MountStore>().SyncVehicleAttrInfo(vehicleInfo);
	}

	public void OnSocket_10714(int errorCode, SCCatchPet petCatch)
	{
		if (petCatch == null)
		{
			return;
		}
		AzurWorld.PetCatchManagerMgr.CatchPetShowReward(petCatch);
		if (PetCatchManager.UseRealTimePetCatch)
		{
			AzurWorld.PetCatchManagerMgr.OnRealTimeCatchResult(petCatch.tarId, petCatch.success, petCatch.randRate, petCatch.guid);
			return;
		}
		if (petCatch.success)
		{
			AzurWorld.PetCatchManagerMgr.SetCurCatchPetGuid(petCatch.guid);
		}
		if (AzurWorld.PetCatchManagerMgr.IsSinglePetCatch())
		{
			AzurWorld.PetCatchManagerMgr.SingleReceivePetCatch(petCatch.success, petCatch.randRate);
		}
	}

	public void OnSocket_11224(int errorCode, SCCatchPetPlayOver data)
	{
		if (data != null && PetCatchManager.UseRealTimePetCatch)
		{
			AzurWorld.PetCatchManagerMgr.OnRealTimeCatchPlayOver(data.tarId);
		}
	}

	public void OnSocket_10751(int errorCode, SCGetCatchPetInfo catchPetInfo)
	{
		if (catchPetInfo == null)
		{
			return;
		}
		if (catchPetInfo.reason == 2)
		{
			AzurWorld.PetCatchManagerMgr.ReceivePetInfoFromServer(catchPetInfo.pets);
		}
		if (catchPetInfo.pets.Count <= 0)
		{
			return;
		}
		if (catchPetInfo.reason == 2)
		{
			AzurWorld.PetCatchManagerMgr.NotifyEnterMsgReceive(catchPetInfo.pets);
			if (catchPetInfo.pets.Count > 0)
			{
				_ = AzurWorld.proxyCenter.curProxy.proxyType;
				_ = 22;
			}
			for (int i = 0; i < catchPetInfo.pets.Count; i++)
			{
				CatchPetInfo catchPetInfo2 = catchPetInfo.pets.get_Item(i);
				_ = catchPetInfo2.uuid;
				_ = catchPetInfo2.rank;
			}
		}
		else
		{
			AzurWorld.ScanMgr.ParseScanCatchPetInfo(catchPetInfo.pets);
		}
		if (catchPetInfo.reason == 2)
		{
			StoreManager.GetStore<PetStore>().UpdatePetCatchHistoryInfos(catchPetInfo);
		}
		else if (catchPetInfo.reason == 1)
		{
			StoreManager.GetStore<PetStore>().UpdatePetCatchHistoryInfoByScan(catchPetInfo);
		}
	}

	public void OnSocket_10730(int errorCode, SCFightBeginTime data)
	{
		StoreManager.GetStore<BattleStore>().SetBeginTime((int)data.beginTime);
	}

	public void OnSocket_10808(int errorCode, SCWorldHatredSync data)
	{
		BattleManager.relationGraph.ClearRelationGraph();
		if (data.objInfoes != null)
		{
			for (int i = 0; i < data.objInfoes.Count; i++)
			{
				BattleManager.relationGraph.OnResRelationNodeChanged(data.objInfoes.get_Item(i), add: true, isPlayer: false);
			}
		}
		if (data.playerInfoes != null)
		{
			for (int j = 0; j < data.playerInfoes.Count; j++)
			{
				BattleManager.relationGraph.OnResRelationNodeChanged(data.playerInfoes.get_Item(j), add: true, isPlayer: true);
			}
		}
	}

	public void OnSocket_10805(int errorCode, SCObjHatredChange data)
	{
		BattleManager.relationGraph.OnResRelationNodeChanged(data.info, data.inc, isPlayer: false);
	}

	public void OnSocket_10806(int errorCode, SCObjHatredChange data)
	{
		BattleManager.relationGraph.OnResRelationNodeChanged(data.info, data.inc, isPlayer: true);
	}

	public void OnSocket_10807(int errorCode, SCHatredReset data)
	{
		BattleManager.relationGraph.OnResetHatred(data);
	}

	public void OnSocket_11225(int errorCode, CSCatchKeyExpireNtf data)
	{
		if (data != null)
		{
			EntityManager.OnServerDeleteCatchBullet((uint)data.catchKey);
			if (data.itemId > 0)
			{
				AzurWorld.PetCatchManagerMgr.ShowCatchCardRefundFlyMsg((uint)data.itemId);
			}
		}
	}

	private void HandleTaskMonsterStateChange(Dictionary<int, uint> id2State, Dictionary<int, List<int>> id2IndexList)
	{
	}

	private void HandleCommonMonsterFightStateChange(FightObjType fightObjType)
	{
	}

	private void ClearTempData()
	{
		foreach (Dictionary<int, uint> value in m_fightType2Id2State.Values)
		{
			value.Clear();
			AzurCollectionPool<Dictionary<int, uint>, KeyValuePair<int, uint>>.Release(value);
		}
		m_fightType2Id2State.Clear();
		foreach (Dictionary<int, List<int>> value2 in m_fightType2Id2IndexList.Values)
		{
			foreach (List<int> value3 in value2.Values)
			{
				value3.Clear();
				AzurCollectionPool<List<int>, int>.Release(value3);
			}
			value2.Clear();
			AzurCollectionPool<Dictionary<int, List<int>>, KeyValuePair<int, List<int>>>.Release(value2);
		}
		m_fightType2Id2IndexList.Clear();
	}

	internal void OnSocket_11020(int arg1, SCPetHandbookInfoSync sync)
	{
		StoreManager.GetStore<PetStore>().MarkAllAttrDirty();
	}

	public void OnSocket_11023(int arg1, SCPetHandbookReportRewardSync sync)
	{
		AzurWorld.PetCatchManagerMgr.OnPetHandbook(sync);
	}
}
