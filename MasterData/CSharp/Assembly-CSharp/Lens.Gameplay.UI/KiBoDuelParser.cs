using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;

namespace Lens.Gameplay.UI;

public class KiBoDuelParser : IServerParser
{
	public void OnSocket_10007(int errorCode, KiboDuelAllPetAttrInfo rspData)
	{
		if (errorCode == 0)
		{
			KiBoDuelStore store = StoreManager.GetStore<KiBoDuelStore>();
			store.SyncKiBoDuelPetInfo(rspData.infos);
			store.SyncKiBoDuelHeroInfo(rspData.heroInfo);
			store.curPetDuelHeroGuid = rspData.heroInfo.heroGuid;
		}
	}

	public void OnSocket_10740(int errorCode, PlayerKiboDuelBase rspData)
	{
		StoreManager.GetStore<KiBoDuelStore>().Rsp_PetDuelFormationData(rspData, errorCode);
	}

	public void OnSocket_11505(int errorCode, SCNestCoopCampaign rspData)
	{
		if (errorCode != 0)
		{
			return;
		}
		StoreManager.GetStore<KiBoDuelStore>().SyncNestGroupInfo(rspData.groupLists);
		KiBoDuelStore store = StoreManager.GetStore<KiBoDuelStore>();
		foreach (NestCoopCards cardsList in rspData.cardsLists)
		{
			StoreManager.GetStore<KiBoDuelStore>().SyncNestCards(cardsList);
		}
		AzurWorld.KiboDuelSystemMgr.InitNestPetNames();
		foreach (NestCoopCostInfo costList in rspData.costLists)
		{
			StoreManager.GetStore<KiBoDuelStore>().SyncNestCostInfo(costList);
		}
		if (rspData.npcLists != null)
		{
			foreach (NestCoopNpcInfo npcList in rspData.npcLists)
			{
				StoreManager.GetStore<KiBoDuelStore>().SyncNpcList(npcList);
			}
		}
		if (rspData.kiboLists != null)
		{
			foreach (NestCoopKibo kiboList in rspData.kiboLists)
			{
				StoreManager.GetStore<KiBoDuelStore>().SyncTowerList(kiboList);
			}
		}
		store.SetNestSiteId((int)rspData.nestcoopSiteId);
		StoreManager.GetStore<KiBoDuelStore>().InitEmptyNestStatisticsData(firstInit: true);
		if (rspData.stats != null)
		{
			StoreManager.GetStore<KiBoDuelStore>().SyncNestRecord(rspData.stats);
		}
	}

	public void OnSocket_11508(int errorCode, NestCoopCards rspData)
	{
		if (errorCode == 0)
		{
			StoreManager.GetStore<KiBoDuelStore>().SyncNestCards(rspData);
		}
	}

	public void OnSocket_11509(int errorCode, NestCoopGroup rspData)
	{
		if (errorCode == 0)
		{
			StoreManager.GetStore<KiBoDuelStore>().SyncNestOtherPlayerInfo(rspData.playerId, rspData.info);
		}
	}

	public void OnSocket_11507(int errorCode, NestCoopCostInfo rspData)
	{
		if (errorCode == 0)
		{
			StoreManager.GetStore<KiBoDuelStore>().SyncNestCostInfo(rspData);
		}
	}

	public void OnSocket_11520(int errorCode, NestCoopStat rspData)
	{
		if (errorCode == 0)
		{
			StoreManager.GetStore<KiBoDuelStore>().SyncNestRecord(rspData);
		}
	}

	public void OnSocket_11800(int errorCode, SCKiboDuelArenaInfo rspData)
	{
		if (errorCode == 0)
		{
			StoreManager.GetStore<KiboArenaStore>().OnSocket_11800(rspData);
		}
	}

	public void OnSocket_11802(int errorCode, SCKiboDuelArenaFirstInfo rspData)
	{
		if (errorCode == 0)
		{
			StoreManager.GetStore<KiboArenaStore>().SyncFirstCardInfo(rspData);
		}
	}

	public void OnSocket_11700(int errorCode, SCKiboDuelPVPAllInfo rspData)
	{
		if (errorCode == 0)
		{
			StoreManager.GetStore<KiboArenaStore>().SyncPlayerInfo(rspData);
		}
	}

	public void OnSocket_11803(int errorCode, SCKiboDuelArenaFirstConfirmInfo rspData)
	{
		if (errorCode == 0)
		{
			StoreManager.GetStore<KiboArenaStore>().SyncInitPickState(rspData);
		}
	}

	public void OnSocket_11805(int errorCode, SCKiboDuelArenaScoreInfo rspData)
	{
		if (errorCode == 0)
		{
			StoreManager.GetStore<KiboArenaStore>().SyncScoreInfo(rspData);
		}
	}

	public void OnSocket_11814(int errorCode, SCKiboDuelArenaActionPointSync rspData)
	{
		if (errorCode == 0)
		{
			StoreManager.GetStore<KiboArenaStore>().SyncCostInfo(rspData);
		}
	}

	public void OnSocket_11804(int errorCode, SCKiboDuelArenaCardInfo rspData)
	{
		if (errorCode == 0)
		{
			StoreManager.GetStore<KiboArenaStore>().SyncPlayerHandList(rspData);
			AzurWorld.KiboDuelArenaMgr.SetSummonCd(rspData.globalCdEndtime);
		}
	}

	public void OnSocket_10756(int errorCode, KiboDuelStats rspData)
	{
		if (errorCode == 0)
		{
			StoreManager.GetStore<KiBoDuelStore>().SyncKiboDuelStatsSync(rspData);
		}
	}

	public void OnSocket_10757(int errorCode, KiboDuelKillEvent rspData)
	{
		if (errorCode == 0)
		{
			StoreManager.GetStore<KiBoDuelStore>().KiboKillEvent(rspData);
		}
	}

	public void SyncKiboArenaInvite_9575(int errorCode, InviteSuccessDataSync rspData)
	{
		StoreManager.GetStore<KiboArenaStore>().SyncKiboArenaInvite_9575(errorCode, rspData);
	}

	public void SyncLeaveRoom_9563(int errorCode, CSUint32 rspData)
	{
		StoreManager.GetStore<KiboArenaStore>().SyncLeaveRoom_9563(errorCode, rspData);
	}

	public void SyncMultiCampaignPlayerLoaded_9603(int errorCode, CSUint32 rspData)
	{
		StoreManager.GetStore<KiboArenaStore>().SyncMultiCampaignPlayerLoaded_9603(errorCode, rspData);
	}

	public void SyncUIStatus_9565(int errorCode, PlayerUIStatusData rspData)
	{
		StoreManager.GetStore<KiboArenaStore>().SyncUIStatus_9565(errorCode, rspData);
	}

	public void SyncFormationUpdate_11709(int errorCode, SCKiboDuelGroup rspData)
	{
		StoreManager.GetStore<KiboArenaStore>().SyncFormationUpdate_11709(errorCode, rspData);
	}

	public void SnycMatchedRank_11862(int errorCode, SCMatchRankSync rspData)
	{
		StoreManager.GetStore<KiboArenaStore>().SnycMatchedRank_11862(errorCode, rspData);
	}

	public void SnycKiboDuelArenaCompetitionSeason_11864(int errorCode, SCKiboDuelArenaCompetitionSeasonSync rspData)
	{
		StoreManager.GetStore<KiboArenaStore>().SnycKiboDuelArenaCompetitionSeason_11864(errorCode, rspData);
	}

	public void Dispose()
	{
	}
}
