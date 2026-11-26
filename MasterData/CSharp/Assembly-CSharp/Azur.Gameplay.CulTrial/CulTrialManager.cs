using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Table;
using Azur.Gameplay.World.Proxy;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Scenario;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;

namespace Azur.Gameplay.CulTrial;

public class CulTrialManager : BasePlay<ECulTrialEvent>
{
	private CulTrialLevelUnit m_CulTrialLevelUnit;

	private CulTrialNetRequestController m_NetRequest;

	private CulTrialNetRespondController m_NetResponse;

	private uint curSceneId;

	private Dictionary<int, InstanceInfo> m_ServerInstanceInfoDict = new Dictionary<int, InstanceInfo>();

	public bool IsInCulTrial => m_CulTrialLevelUnit != null;

	public int dungeonId => m_CulTrialLevelUnit?.culTrialLevelData.dungeonId ?? 0;

	public int waves => m_CulTrialLevelUnit?.culTrialLevelData.waves ?? 0;

	public bool IsReconnectResume { get; private set; }

	protected override void OnCreate()
	{
		base.OnCreate();
		m_NetRequest = new CulTrialNetRequestController();
		m_NetRequest.Create();
		m_NetResponse = new CulTrialNetRespondController();
		m_NetResponse.Create();
	}

	protected override void OnDispose()
	{
		base.OnDispose();
		m_NetResponse?.Dispose();
		m_NetResponse = null;
		m_NetRequest?.Dispose();
		m_NetRequest = null;
		curSceneId = 0u;
		m_ServerInstanceInfoDict.Clear();
		if (m_CulTrialLevelUnit != null)
		{
			AzurWorld.unitMatrix.RecycleAzurUnit(m_CulTrialLevelUnit);
			m_CulTrialLevelUnit = null;
		}
	}

	protected override void OnUpdate(float deltaTime)
	{
		m_CulTrialLevelUnit?.Update(deltaTime);
	}

	public void EnterCulTrial()
	{
		if (m_CulTrialLevelUnit == null)
		{
			m_CulTrialLevelUnit = AzurWorld.unitMatrix.ProduceAzurUnit<CulTrialLevelUnit>();
			m_CulTrialLevelUnit.Create();
		}
	}

	public void ServerExtraInfoSync(SCProtoCampaignExtraInfo info)
	{
		if (info == null || info.extraInfo == null)
		{
			return;
		}
		int key = (int)info.dungeonId;
		TDDungeon data = TDBaseTable<TDDungeonTable, TDDungeon, int>.GetData(key, showErrorTips: false);
		if (data == null || data.dungeonType != 102 || m_CulTrialLevelUnit == null)
		{
			return;
		}
		m_CulTrialLevelUnit.culTrialLevelData.campaignExtraInfo = new CulTrialCampaignExtraInfo
		{
			DungeonId = key,
			ActivityId = (int)info.extraInfo.activityId,
			TrialId = (int)info.extraInfo.id,
			ArchiveId = (int)info.extraInfo.archiveId
		};
		ScenarioManager scenarioManager = AzurWorld.scenarioManager;
		if (scenarioManager == null)
		{
			return;
		}
		ScenarioEndlessTrial endlessTrial = scenarioManager.EndlessTrial;
		if (endlessTrial == null || endlessTrial.IsInTrial)
		{
			return;
		}
		CulTrialCampaignExtraInfo campaignExtraInfo = m_CulTrialLevelUnit.culTrialLevelData.campaignExtraInfo;
		if (!campaignExtraInfo.IsValid)
		{
			return;
		}
		int num = campaignExtraInfo.ActivityId;
		if (num <= 0)
		{
			num = scenarioManager.GlobalData.CurSelectionID;
		}
		if (num <= 0)
		{
			return;
		}
		scenarioManager.GlobalData.CurSelectionID = num;
		if (endlessTrial.RestoreTrial(num, campaignExtraInfo.TrialId, campaignExtraInfo.ArchiveId))
		{
			CampaignStatusType status = m_CulTrialLevelUnit.culTrialLevelData.status;
			if (status == CampaignStatusType.CstLose || status == CampaignStatusType.CstWin)
			{
				Dispatch(ECulTrialEvent.CulTrialSettle, VarList.Get() < (int)status);
			}
		}
	}

	public void CheckReconnect()
	{
		if (m_CulTrialLevelUnit != null && m_CulTrialLevelUnit.culTrialLevelData.waves != 0)
		{
			IsReconnectResume = true;
			Dispatch(ECulTrialEvent.CulTrialReconnect);
			m_CulTrialLevelUnit?.SetReconnectLimitTime();
		}
	}

	public void ExitCulTrial(int nextCityId = 0)
	{
		IsReconnectResume = false;
		if (nextCityId != curSceneId)
		{
			curSceneId = 0u;
			if (m_CulTrialLevelUnit != null)
			{
				AzurWorld.unitMatrix.RecycleAzurUnit(m_CulTrialLevelUnit);
				m_CulTrialLevelUnit = null;
			}
		}
		m_NetRequest?.Reset();
	}

	public int GetLimitTime()
	{
		return m_CulTrialLevelUnit?.culTrialLevelData.limitTime ?? 0;
	}

	public int GetSettlementStar()
	{
		return m_CulTrialLevelUnit?.culTrialLevelData.serverLastStar ?? 0;
	}

	public int GetSettlementScore()
	{
		return m_CulTrialLevelUnit?.culTrialLevelData.score ?? 0;
	}

	public int GetBattleScore()
	{
		return m_CulTrialLevelUnit?.culTrialLevelData.battleScore ?? 0;
	}

	public bool ServerInfoSync(CampaignInfo info)
	{
		if (info == null || info.curSceneId == 0)
		{
			return false;
		}
		TDDungeonScene data = TDBaseTable<TDDungeonSceneTable, TDDungeonScene, int>.GetData((int)info.curSceneId);
		if (data == null)
		{
			return false;
		}
		TDWorldCity data2 = TDBaseTable<TDWorldCityTable, TDWorldCity, int>.GetData(data.mapId);
		if (data2 == null)
		{
			return false;
		}
		if (data2.WorldType != EWorldType.CulTrial)
		{
			return false;
		}
		if (info.curSceneId != curSceneId)
		{
			if (info.status != CampaignStatusType.CstStart)
			{
				return false;
			}
			ExitCulTrial();
		}
		if (m_CulTrialLevelUnit == null || m_CulTrialLevelUnit.culTrialLevelData.status != info.status)
		{
			if (info.status == CampaignStatusType.CstStart)
			{
				EnterCulTrial();
			}
			if (info.status == CampaignStatusType.CstQuit)
			{
				ExitCulTrial();
				if (data != null)
				{
					AzurWorld.service.map.ResetWorldMapData();
				}
				return true;
			}
			if (info.status == CampaignStatusType.CstWin)
			{
				foreach (EntityHandle allEntity in EntityManager.GetAllEntities())
				{
					if (allEntity != null && allEntity.entity != null)
					{
						EEntityType entityType = allEntity.entity.data.entityType;
						if (entityType == EEntityType.Hero || entityType == EEntityType.Pet || entityType == EEntityType.Mount)
						{
							allEntity.entity.GetSystem<AliveElementSystem>().ClearElement(isForceRemove: true);
							allEntity.entity.GetSystem<AliveElementSystem>().OnTransmit(ETransmitType.SyncWorldBuffElement, null);
						}
					}
				}
			}
		}
		curSceneId = info.curSceneId;
		m_CulTrialLevelUnit?.ServerInfoSync(info);
		GameTime.RefreshSceneTime();
		return true;
	}

	public void RefreshInstanceInfo(InstanceInfo info)
	{
		m_ServerInstanceInfoDict.set_Item((int)info.insId, info);
	}

	public InstanceInfo GetDungeonInstanceInfo(int dungeonId)
	{
		return m_ServerInstanceInfoDict.GetValueOrDefault(dungeonId, null);
	}

	public void EnsureEnemyGroupBattleWaveComponent(bool waveMode)
	{
		m_CulTrialLevelUnit?.EnsureEnemyGroupBattleWaveComponent(waveMode);
	}

	public bool CheckInfinity()
	{
		if (!IsInCulTrial)
		{
			return false;
		}
		return m_CulTrialLevelUnit.CheckInfinity();
	}

	public bool CheckCulTrialScene(int sceneId)
	{
		TDWorldCity data = TDBaseTable<TDWorldCityTable, TDWorldCity, int>.GetData(sceneId);
		if (data == null)
		{
			return false;
		}
		return data.type == 27;
	}

	public int GetCurrentWave()
	{
		return (m_CulTrialLevelUnit?.GetComponent<CulTrialWorldMapComponent>())?.GetCurrentWave() ?? 0;
	}

	public int GetInfinityDifficultyFactor()
	{
		return (m_CulTrialLevelUnit?.GetComponent<CulTrialWorldMapComponent>())?.GetDifficultyFactor() ?? 0;
	}

	public int GetTrialId()
	{
		int num = 0;
		num = ((!AzurWorld.scenarioManager.EndlessTrial.IsInTrial) ? AzurWorld.scenarioManager.RuntimeData.GetCurTrialID() : AzurWorld.scenarioManager.EndlessTrial.TrialId);
		if (num == 0 && m_CulTrialLevelUnit != null)
		{
			CulTrialCampaignExtraInfo campaignExtraInfo = m_CulTrialLevelUnit.culTrialLevelData.campaignExtraInfo;
			if (campaignExtraInfo.IsValid && dungeonId == campaignExtraInfo.DungeonId)
			{
				num = campaignExtraInfo.TrialId;
			}
		}
		return num;
	}

	public bool GetIsReqExit()
	{
		return m_NetRequest.GetIsReqExitCulTrial;
	}

	public void EscExitCulTrial()
	{
		PageCommonTipParams pageCommonTipParams = PoolManager.Instance.FastGet<PageCommonTipParams>();
		if (AzurWorld.scenarioManager.GlobalData.CurSelectionID == 60002)
		{
			pageCommonTipParams.txtContent = TDWordsTable.GetValue("Cul104001_pageScenarioTravel_cul104001_1060");
		}
		else
		{
			pageCommonTipParams.txtContent = TDWordsTable.GetValue("residual_code_dungeonmanager_02");
		}
		pageCommonTipParams.confirmCallback = ConfirmCallback;
		GameUtil.ShowCommonTip(pageCommonTipParams);
	}

	private void ConfirmCallback()
	{
		if (!AzurWorld.playerMgr.myPlayerData.GetIsReviveStatus() && !GetIsReqExit())
		{
			AzurWorld.scenarioManager.OnEscExitCulTrial();
		}
	}

	public void ReqExitCulTrial()
	{
		m_NetRequest?.ReqExitCulTrial();
	}

	public void ReqReEnterCulTrial(uint activityId, uint trialId, uint archiveId = 0u, bool includeArchive = false)
	{
		AzurWorld.scenarioManager.RuntimeData.SetRealTimeScore(0);
		m_NetRequest?.ReqReEnterCulTrial(activityId, trialId, archiveId, includeArchive);
	}
}
