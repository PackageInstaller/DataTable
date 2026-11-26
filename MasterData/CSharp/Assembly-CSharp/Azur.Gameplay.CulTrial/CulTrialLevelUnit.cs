using System.Collections.Generic;
using Azur.Gameplay.Condition;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.Units;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Protocal.Cs;

namespace Azur.Gameplay.CulTrial;

public class CulTrialLevelUnit : AzurUnit
{
	public CulTrialLevelData culTrialLevelData;

	protected override void OnCreate(VarList varList = null)
	{
		AddComponent<CulTrialWorldMapComponent>();
		AddComponent<CulTrialTargetComponent>();
		AddComponent<CulTrialGraphComponent>();
		AddComponent<CulTrialTimerComponent>();
		AddComponent<CulTrialSettlementComponent>();
	}

	protected override void OnDispose(VarList varList = null)
	{
		culTrialLevelData = default;
	}

	protected override void OnUpdate(float deltaTime)
	{
	}

	protected override void OnWorldUpdate(float deltaTime)
	{
	}

	public void ServerInfoSync(CampaignInfo info)
	{
		if (info == null)
		{
			return;
		}
		if (info.ShouldSerializeDungeonId() && info.dungeonId != 0 && culTrialLevelData.dungeonId != (int)info.dungeonId)
		{
			culTrialLevelData.dungeonId = (int)info.dungeonId;
			culTrialLevelData.serverLastStar = 0;
			SetDungeonLimitTime();
			AzurWorld.culTrialMgr.Dispatch(ECulTrialEvent.CulTrialSetDungeonChallenge);
		}
		if ((info.status == CampaignStatusType.CstWin || info.status == CampaignStatusType.CstLose) && culTrialLevelData.status != info.status)
		{
			culTrialLevelData.battleScore = culTrialLevelData.score;
		}
		culTrialLevelData.score = (int)info.score;
		switch (info.status)
		{
		case CampaignStatusType.CstWin:
			if (culTrialLevelData.status != info.status)
			{
				culTrialLevelData.serverLastStar = (int)info.star;
				AzurWorld.culTrialMgr.Dispatch(ECulTrialEvent.CulTrialRefreshDungeonChallenge);
				AzurWorld.culTrialMgr.Dispatch(ECulTrialEvent.CulTrialSettle, VarList.Get() < (int)info.status);
				EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.DungeonSettle, VarList.Get() < (int)info.status);
				LeaveBattle();
			}
			break;
		case CampaignStatusType.CstLose:
			if (culTrialLevelData.status != info.status)
			{
				culTrialLevelData.serverLastStar = (int)info.star;
				AzurWorld.culTrialMgr.Dispatch(ECulTrialEvent.CulTrialRefreshDungeonChallenge);
				AzurWorld.culTrialMgr.Dispatch(ECulTrialEvent.CulTrialSettle, VarList.Get() < (int)info.status);
				EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.DungeonSettle, VarList.Get() < (int)info.status);
				LeaveBattle();
			}
			break;
		case CampaignStatusType.CstStart:
			if (info.ShouldSerializeWaves() && info.waves != 0)
			{
				AzurWorld.culTrialMgr.Dispatch(ECulTrialEvent.CulTrialCreateWorldMapByTags, VarList.Get() < info.waves);
			}
			break;
		}
		culTrialLevelData.status = info.status;
		culTrialLevelData.totalElapseTime = (long)info.totalElapseTime;
		culTrialLevelData.waves = (int)info.waves;
	}

	public void EnsureEnemyGroupBattleWaveComponent(bool waveMode)
	{
		AddComponent<CulTrialEnemyGroupBattleWaveComponent>().SetWaveMode(waveMode);
	}

	public bool CheckInfinity()
	{
		TDDungeon data = TDBaseTable<TDDungeonTable, TDDungeon, int>.GetData(culTrialLevelData.dungeonId);
		if (data == null)
		{
			return false;
		}
		return data.dungeonType == 102;
	}

	public void SetReconnectLimitTime()
	{
		SetDungeonLimitTime();
		long totalElapseTime = culTrialLevelData.totalElapseTime;
		if (totalElapseTime <= culTrialLevelData.limitTime)
		{
			culTrialLevelData.limitTime -= (int)totalElapseTime;
		}
	}

	private void SetDungeonLimitTime()
	{
		culTrialLevelData.limitTime = 0;
		TDDungeon data = TDBaseTable<TDDungeonTable, TDDungeon, int>.GetData(culTrialLevelData.dungeonId);
		if (data == null)
		{
			MJLog.LogError("找不到副本表. id:{0}", culTrialLevelData.dungeonId, ELogModule.CulTrial);
			return;
		}
		string failCondition = data.failCondition;
		if (!string.IsNullOrWhiteSpace(failCondition))
		{
			List<int> list = ConditionLogicStringParser.FindFirstConditionParams(failCondition, ECondType.RogueRoomTimeLimited);
			if (list != null && list.Count >= 2)
			{
				culTrialLevelData.limitTime = list.get_Item(1);
			}
		}
	}

	private void LeaveBattle()
	{
		AzurWorld.culTrialMgr.Dispatch(ECulTrialEvent.CulTrialLeaveBattle);
		BattleManager.relationGraph.ClearRelationGraph();
		BattleManager.relationGraph.MarkDirtyIsInBattleRelation();
	}
}
