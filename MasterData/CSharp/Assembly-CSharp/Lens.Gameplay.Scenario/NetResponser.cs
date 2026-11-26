using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.World.Proxy;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using Protocal.ProtoID;

namespace Lens.Gameplay.Scenario;

public class NetResponser
{
	public NetResponser()
	{
		NetManager.AddListener<ActivitySync>(CSProtoIDType.CSProtoActivitySync, OnActivitySync);
		NetManager.AddListener<CampaignChallengeTagsNtf>(CSProtoIDType.CSProtoCampaignChallengeTagsNtf, OnCampaignChallengeTagsNtf);
		NetManager.AddListener<SyncArchiveGrowupData>(CSProtoIDType.CSProtoSyncArchiveGrowupData, OnSyncArchiveGrowupData);
		NetManager.AddListener<SCActivityGrowUpEndQueryRsp>(CSProtoIDType.CSProtoActivityGrowUpEndQuerySync, OnSyncGrowupData_EndType);
		NetManager.AddListener<GetRankDetailRsp>(CSProtoIDType.CSProtoGetRankDetailNtf, OnSyncRank);
		NetManager.AddListener<SCActivityGrowUpDayChangeSync>(CSProtoIDType.CSProtoActivityGrowUpDayChangeSync, OnSyncDayChange);
		NetManager.AddListener<SyncGrowupTrainAssistCharData>(CSProtoIDType.CSProtoSyncGrowupTrainAssistCharData, OnSyncAssistCharData);
		NetManager.AddListener<SyncGrowupExcultivationAssistCharData>(CSProtoIDType.CSProtoSyncGrowupExcultivationAssistCharData, OnSyncUnlockAssistCharData);
		NetManager.AddListener<SyncGrowupExcultivationData>(CSProtoIDType.CSProtoSyncGrowupExcultivationData, OnSyncGrowUp);
		NetManager.AddListener<ActivityGrowUpAttrChangeSync>(CSProtoIDType.CSProtoActivityGrowUpAttrChangeSync, OnSyncAttrChange);
		NetManager.AddListener<SyncGrowupShopData>(CSProtoIDType.CSProtoSyncGrowupShopData, OnSyncShopData);
		NetManager.AddListener<SyncGrowupCreditCardData>(CSProtoIDType.CSProtoSyncGrowupCreditCardData, OnSyncCreditCardData);
	}

	private void OnActivitySync(int errCode, ActivitySync activitySync)
	{
		foreach (Activity activity in activitySync.activitys)
		{
			TDGameEvents data = TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetData((int)activity.id);
			if (data != null && data.type == 60)
			{
				AzurWorld.scenarioManager.GlobalData.SyncCondAccumData((int)activity.id, activity.data?.growUp.condAccumData);
				AzurWorld.scenarioManager.RuntimeData.CacheData((int)activity.id, activity.data.growUp);
				AzurWorld.scenarioManager.GlobalData.OnSyncReward(activity.rewards);
				AzurWorld.scenarioManager.GlobalData.SyncActivityProgress((int)activity.id, (int)activity.data.growUp.curStartingId, (int)activity.data.growUp.curGrowupStage, activity.data.growUp.finalWins);
			}
		}
		foreach (ActivityConf conf in activitySync.confs)
		{
			TDGameEvents data2 = TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetData((int)conf.activityId);
			if (data2 != null && data2.type == 60)
			{
				AzurWorld.scenarioManager.RuntimeData.TimeInfo = conf;
				AzurWorld.scenarioManager.GlobalData.UpdateActivityConf(conf);
			}
		}
		if (activitySync.delActivitys == null)
		{
			return;
		}
		uint[] delActivitys = activitySync.delActivitys;
		foreach (uint num in delActivitys)
		{
			if (num == AzurWorld.scenarioManager.RuntimeData.ActivityID)
			{
				TDGameEvents data3 = TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetData((int)num);
				string arg = ((data3 != null) ? data3.name.value : string.Empty);
				if (AzurWorld.proxyCenter.curWorldType == EWorldType.CulMain)
				{
					PageCommonTipParams pageCommonTipParams = ClassManager.Get<PageCommonTipParams>();
					pageCommonTipParams.txtContent = TDWordsTable.Get("game_events_end", arg);
					pageCommonTipParams.hideCancel = true;
					pageCommonTipParams.pageClosedCallback = AzurWorld.scenarioManager.LeaveScenario;
					GameUtil.ShowNetCommonTip(pageCommonTipParams);
					break;
				}
				if (AzurWorld.proxyCenter.curWorldType == EWorldType.CulTrial)
				{
					PageCommonTipParams pageCommonTipParams2 = ClassManager.Get<PageCommonTipParams>();
					pageCommonTipParams2.txtContent = TDWordsTable.Get("game_events_end", arg);
					pageCommonTipParams2.hideCancel = true;
					pageCommonTipParams2.pageClosedCallback = AzurWorld.culTrialMgr.ReqExitCulTrial;
					GameUtil.ShowNetCommonTip(pageCommonTipParams2);
					break;
				}
			}
		}
	}

	private void OnCampaignChallengeTagsNtf(int id, CampaignChallengeTagsNtf ntf)
	{
		if (ntf == null || ntf.tagsLists == null)
		{
			return;
		}
		RuntimeData runtimeData = AzurWorld.scenarioManager.RuntimeData;
		if (runtimeData == null)
		{
			return;
		}
		foreach (CampaignChallengeTagsNtf.CTagInfo tagsList in ntf.tagsLists)
		{
			if (tagsList != null && runtimeData.RealTimeScore != (int)tagsList.tagProgress)
			{
				runtimeData.SetRealTimeScore((int)tagsList.tagProgress);
			}
		}
	}

	private void OnSyncArchiveGrowupData(int errorCode, SyncArchiveGrowupData arg)
	{
		if (errorCode != 0 || arg == null)
		{
			MJLog.LogError("养成活动存档数据同步失败", ELogModule.Scenario);
		}
		else
		{
			AzurWorld.scenarioManager.EndlessTrial.OnGrowupSaveDataSync(arg);
		}
	}

	private void OnSyncRank(int ret, GetRankDetailRsp sync)
	{
		if (ret != 0 || sync == null)
		{
			MJLog.LogError("养成活动存档数据同步失败", ELogModule.Scenario);
			AzurWorld.scenarioManager.Dispatch(EScenarioEvent.CVRankRequestCompleted);
		}
		else if (sync.rankKey == null)
		{
			MJLog.LogError("Grow-up rank response is missing rankKey", ELogModule.Scenario);
			AzurWorld.scenarioManager.Dispatch(EScenarioEvent.CVRankRequestCompleted);
		}
		else
		{
			int activityId = (int)sync.rankKey.activityId;
			AzurWorld.scenarioManager.EndlessTrial.SetRank(activityId, (int)sync.permyriad);
			AzurWorld.scenarioManager.Dispatch(EScenarioEvent.CVRankRequestCompleted);
		}
	}

	private void OnSyncGrowupData_EndType(int errorCode, SCActivityGrowUpEndQueryRsp arg)
	{
		if (errorCode != 0 || arg == null)
		{
			MJLog.LogError("养成活动存档数据同步失败", ELogModule.Scenario);
		}
		else
		{
			AzurWorld.scenarioManager.GlobalData.OnEndDataSync(arg);
		}
	}

	private void OnSyncDayChange(int errorCode, SCActivityGrowUpDayChangeSync arg)
	{
		if (errorCode != 0 || arg == null)
		{
			MJLog.LogError("跨天数据同步失败", ELogModule.Scenario);
		}
		else
		{
			AzurWorld.scenarioManager.RuntimeData.OnSync_DayChange(arg);
		}
	}

	private void OnSyncAssistCharData(int errorCode, SyncGrowupTrainAssistCharData arg)
	{
		if (errorCode != 0 || arg == null)
		{
			MJLog.LogError("局内协助角色数据同步失败", ELogModule.Scenario);
		}
		else
		{
			AzurWorld.scenarioManager.RuntimeData.OnSync_AssistCharacter(arg);
		}
	}

	private void OnSyncUnlockAssistCharData(int errorCode, SyncGrowupExcultivationAssistCharData arg)
	{
		if (errorCode != 0 || arg == null)
		{
			MJLog.LogError("局外协助角色数据同步失败", ELogModule.Scenario);
		}
		else
		{
			AzurWorld.scenarioManager.GlobalData.OnSyncGrowupExcultivationAssistCharData(arg);
		}
	}

	private void OnSyncGrowUp(int ret, SyncGrowupExcultivationData sync)
	{
		if (ret != 0 || sync == null || sync.datas == null)
		{
			MJLog.LogError("副本数据同步失败", ELogModule.Scenario);
		}
		else
		{
			AzurWorld.scenarioManager.GlobalData.OnSyncAssistHeroData(sync.datas);
		}
	}

	private void OnSyncAttrChange(int ret, ActivityGrowUpAttrChangeSync sync)
	{
		if (ret != 0 || sync == null)
		{
			MJLog.LogError("属性变化同步失败", ELogModule.Scenario);
		}
		else
		{
			AzurWorld.scenarioManager.RuntimeData.OnSync_AttrChange(sync);
		}
	}

	private void OnSyncShopData(int errorCode, SyncGrowupShopData syncData)
	{
		if (syncData != null && (syncData.activityId != 0 || (syncData.datas != null && syncData.datas.Count != 0) || (syncData.subTypeDatas != null && syncData.subTypeDatas.Count != 0)))
		{
			RuntimeData runtimeData = AzurWorld.scenarioManager.RuntimeData;
			if (syncData.activityId == runtimeData.ActivityID)
			{
				runtimeData.growUpShopData.SyncAllData(syncData);
			}
		}
	}

	private void OnSyncCreditCardData(int errorCode, SyncGrowupCreditCardData syncData)
	{
		if (errorCode != 0 || syncData == null || syncData.data == null || syncData.data.datas == null)
		{
			MJLog.LogError("信用卡数据同步失败", ELogModule.Scenario);
		}
		else
		{
			AzurWorld.scenarioManager.RuntimeData.OnSync_CreditCardData(syncData);
		}
	}
}
