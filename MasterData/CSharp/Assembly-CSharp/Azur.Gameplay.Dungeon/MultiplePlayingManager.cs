using System.Collections.Generic;
using Azur.Gameplay.Condition;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Settlement;
using Azur.Gameplay.Dungeon.MultipleComponent;
using Azur.Gameplay.Flows;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayTimer;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Protocal.Cs;

namespace Azur.Gameplay.Dungeon;

public class MultiplePlayingManager : IMultipleDungeonPlayingManager, IClass
{
	private int m_EnterSceneId;

	private IMultipleDungeonPlaying m_MultiplePlaying;

	private MultiplePlayingManagerData m_MultiplePlayingData;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public bool SyncServerBaseData(MultiCampaignBaseInfo baseInfo)
	{
		if (m_MultiplePlayingData == null)
		{
			m_MultiplePlayingData = ClassManager.Get<MultiplePlayingManagerData>();
		}
		m_MultiplePlayingData.ConvertServerData((int)(baseInfo.ShouldSerializeDungeonSceneId() ? baseInfo.dungeonSceneId : 0), (int)(baseInfo.ShouldSerializeDungeonId() ? baseInfo.dungeonId : 0), baseInfo.playerLists?.Count ?? 0);
		return true;
	}

	public bool OnSyncPlayStory(SCPlayerStoryStart data)
	{
		if (m_MultiplePlayingData == null)
		{
			return false;
		}
		if (m_MultiplePlaying != null)
		{
			return false;
		}
		PlayingData getCurrentPlayingData = m_MultiplePlayingData.GetCurrentPlayingData;
		if (getCurrentPlayingData == null)
		{
			return false;
		}
		if (!(getCurrentPlayingData is MultiplePlayingData multiplePlayingData))
		{
			return false;
		}
		multiplePlayingData.PlayStory((int)data.storyId, data.startTime, (int)data.targetId);
		return true;
	}

	public bool OnSyncStopStory(SCPlayerStoryStop data)
	{
		if (m_MultiplePlayingData == null)
		{
			return false;
		}
		PlayingData getCurrentPlayingData = m_MultiplePlayingData.GetCurrentPlayingData;
		if (getCurrentPlayingData == null)
		{
			return false;
		}
		if (!(getCurrentPlayingData is MultiplePlayingData multiplePlayingData))
		{
			return false;
		}
		multiplePlayingData.StopStory((int)data.storyId);
		return true;
	}

	public bool SyncServerData(object data)
	{
		if (m_MultiplePlayingData == null)
		{
			m_MultiplePlayingData = ClassManager.Get<MultiplePlayingManagerData>();
		}
		m_MultiplePlayingData.ConvertServerData(data);
		if (m_MultiplePlaying == null && m_EnterSceneId > 0 && m_MultiplePlayingData.GetCurrentPlayingData.GetDungeonScene().mapId == m_EnterSceneId)
		{
			Start();
		}
		if (m_MultiplePlayingData.GetStage == PlayingMangerData.EPlayingManagerStage.ENone)
		{
			m_MultiplePlayingData.SwitchStage(PlayingMangerData.EPlayingManagerStage.ESyncData);
		}
		if (m_MultiplePlayingData.GetStage == PlayingMangerData.EPlayingManagerStage.ERunning)
		{
			if (m_MultiplePlaying != null)
			{
				StartTimer();
			}
			else if (GameFlow.CurrentFlow == null)
			{
				LoadingAdapter.SetLoadingUIVisible(visible: false);
			}
		}
		if (m_MultiplePlayingData.GetStage == PlayingMangerData.EPlayingManagerStage.EWin && m_MultiplePlaying != null)
		{
			m_MultiplePlaying.GetDungeonComponent(EDungeonComponentType.MultipleTeamComponent).Refresh(null);
			StopTimer();
			IDungeonComponent dungeonComponent = m_MultiplePlaying.GetDungeonComponent(EDungeonComponentType.MultipleChallengeComponent);
			if (m_MultiplePlayingData.GetCurrentPlayingData is MultiplePlayingData multiplePlayingData)
			{
				MultipleChallengeRefreshServerData multipleChallengeRefreshServerData = ClassManager.Get<MultipleChallengeRefreshServerData>();
				int dungeonID = AzurWorld.MultipleDungeonMgr.GetDungeonID();
				int multiCampaignStarInfo = AzurWorld.DungeonEntrustManager.GetMultiCampaignStarInfo(dungeonID);
				multipleChallengeRefreshServerData.serverStar = multiplePlayingData.GetDungeonStar | multiCampaignStarInfo;
				dungeonComponent.Refresh(multipleChallengeRefreshServerData);
				ClassManager.Free(multipleChallengeRefreshServerData);
			}
			BattleManager.relationGraph.ClearRelationGraph();
			BattleManager.relationGraph.MarkDirtyIsInBattleRelation();
			EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.DungeonSettle, VarList.Get() < 3);
		}
		if (m_MultiplePlayingData.GetStage == PlayingMangerData.EPlayingManagerStage.ELose && m_MultiplePlaying != null)
		{
			AzurWorld.MultipleDungeonMgr.SetAllTeamDead(isAllDead: true);
			StopTimer();
			IDungeonComponent dungeonComponent2 = m_MultiplePlaying.GetDungeonComponent(EDungeonComponentType.MultipleWorldUnitAppear);
			if (m_MultiplePlayingData.GetCurrentPlayingData is MultiplePlayingData)
			{
				MultipleSettleServerData multipleSettleServerData = ClassManager.Get<MultipleSettleServerData>();
				multipleSettleServerData.status = m_MultiplePlayingData.GetStage;
				dungeonComponent2.Refresh(multipleSettleServerData);
				ClassManager.Free(multipleSettleServerData);
			}
			BattleManager.relationGraph.ClearRelationGraph();
			BattleManager.relationGraph.MarkDirtyIsInBattleRelation();
			EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.DungeonSettle, VarList.Get() < 4);
			AzurWorld.SettlementMgr.OpenFailSettle(ESettleType.MultiDungeonFail, ESettleCondition.SkillEnd);
		}
		if (m_MultiplePlayingData.GetStage == PlayingMangerData.EPlayingManagerStage.EQuit)
		{
			if (m_MultiplePlaying != null)
			{
				LoadingAdapter.SetLoadingUIVisible(visible: true);
				AzurWorld.playerMgr.myPlayerData.ClearSpawnPositionCache();
			}
			int valueOrDefault = (m_MultiplePlayingData?.GetCurrentPlayingData?.dungeonId).GetValueOrDefault();
			OnReset();
			if (valueOrDefault > 0)
			{
				EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnDungeonExit, VarList.Get() < valueOrDefault);
			}
			UIManager.Close("PageFailureMultiDungeon");
		}
		return true;
	}

	public IMultipleDungeonPlaying GetMultipleDungeonPlaying()
	{
		return m_MultiplePlaying;
	}

	public PlayingMangerData GetPlayingMangerData()
	{
		return m_MultiplePlayingData;
	}

	private bool Start()
	{
		if (m_MultiplePlaying == null)
		{
			m_MultiplePlaying = ClassManager.Get<MultiplePlaying>();
		}
		m_MultiplePlaying.SyncData(m_MultiplePlayingData.GetCurrentPlayingData);
		m_MultiplePlaying.Init();
		m_MultiplePlaying.Start();
		if (m_MultiplePlayingData.GetStage != PlayingMangerData.EPlayingManagerStage.ERunning && m_MultiplePlayingData.GetStage != PlayingMangerData.EPlayingManagerStage.EWin && m_MultiplePlayingData.GetStage != PlayingMangerData.EPlayingManagerStage.ELose && m_MultiplePlayingData.GetStage != PlayingMangerData.EPlayingManagerStage.EQuit)
		{
			m_MultiplePlayingData.SwitchStage(PlayingMangerData.EPlayingManagerStage.EStart);
		}
		if (m_MultiplePlayingData.GetStage == PlayingMangerData.EPlayingManagerStage.EWin || m_MultiplePlayingData.GetStage == PlayingMangerData.EPlayingManagerStage.EQuit)
		{
			IDungeonComponent dungeonComponent = m_MultiplePlaying.GetDungeonComponent(EDungeonComponentType.MultipleChallengeComponent);
			if (m_MultiplePlayingData.GetCurrentPlayingData is MultiplePlayingData multiplePlayingData)
			{
				MultipleChallengeRefreshServerData multipleChallengeRefreshServerData = ClassManager.Get<MultipleChallengeRefreshServerData>();
				int dungeonID = AzurWorld.MultipleDungeonMgr.GetDungeonID();
				int multiCampaignStarInfo = AzurWorld.DungeonEntrustManager.GetMultiCampaignStarInfo(dungeonID);
				multipleChallengeRefreshServerData.serverStar = multiplePlayingData.GetDungeonStar | multiCampaignStarInfo;
				dungeonComponent.Refresh(multipleChallengeRefreshServerData);
				ClassManager.Free(multipleChallengeRefreshServerData);
			}
		}
		if (m_MultiplePlayingData.GetStage == PlayingMangerData.EPlayingManagerStage.EWin || m_MultiplePlayingData.GetStage == PlayingMangerData.EPlayingManagerStage.EQuit || m_MultiplePlayingData.GetStage == PlayingMangerData.EPlayingManagerStage.ELose)
		{
			StopTimer();
		}
		else
		{
			StartTimer();
		}
		return true;
	}

	private void StartTimer()
	{
		long num = 0L;
		if (m_MultiplePlayingData.GetCurrentPlayingData is MultiplePlayingData multiplePlayingData)
		{
			num = multiplePlayingData.GetDungeonStartTimeStamp;
			if (num == 0L)
			{
				return;
			}
		}
		BasePlayTimer basePlayTimer = AzurWorld.PlayTimerManager.GetTimer(EPlayTimerType.Dungeon);
		if (basePlayTimer == null)
		{
			PlayTimerData playTimerData = ClassManager.Get<PlayTimerData>();
			if (AzurWorld.MultipleDungeonMgr.CheckIsMaterialDungeon())
			{
				playTimerData.mode = EPlayTimerMode.CountDown;
				playTimerData.totalTimeMS = GetDungeonLimitTime() * 1000;
				playTimerData.warnTimeMS = 10000L;
				playTimerData.tipLangKey = "notice_DungeonCountDown";
			}
			else
			{
				playTimerData.mode = EPlayTimerMode.Normal;
			}
			basePlayTimer = AzurWorld.PlayTimerManager.CreateTimer(EPlayTimerType.Dungeon, playTimerData);
		}
		((DungeonPlayTimer)basePlayTimer).sendDungeonStartMsg = false;
		if (!basePlayTimer.isStarted)
		{
			basePlayTimer.Start(num);
		}
		else
		{
			basePlayTimer.Resync(num);
		}
	}

	private int GetDungeonLimitTime()
	{
		int dungeonId = m_MultiplePlayingData.GetCurrentPlayingData.dungeonId;
		TDDungeon data = TDBaseTable<TDDungeonTable, TDDungeon, int>.GetData(dungeonId);
		if (data == null)
		{
			MJLog.LogError("[材料本] 找不到副本表. id:{0}", dungeonId, ELogModule.Dungeon);
			return 0;
		}
		string failCondition = data.failCondition;
		if (string.IsNullOrWhiteSpace(failCondition))
		{
			return 0;
		}
		List<int> list = ConditionLogicStringParser.FindFirstConditionParams(failCondition, ECondType.RogueRoomTimeLimited);
		if (list != null && list.Count >= 2)
		{
			return list.get_Item(1);
		}
		return 0;
	}

	private void StopTimer()
	{
		long runningTimeMS = 0L;
		if (m_MultiplePlayingData.GetCurrentPlayingData is MultiplePlayingData multiplePlayingData && multiplePlayingData.GetDungeonPassTime > 0)
		{
			runningTimeMS = multiplePlayingData.GetDungeonPassTime;
		}
		AzurWorld.PlayTimerManager.GetTimer(EPlayTimerType.Dungeon)?.Stop(runningTimeMS);
	}

	public bool EnterScene(int sceneId)
	{
		m_EnterSceneId = sceneId;
		if (m_MultiplePlayingData == null || m_MultiplePlayingData.GetCurrentPlayingData == null)
		{
			MJLog.LogError("多人副本没有数据初始化，就进入副本场景了", ELogModule.Dungeon);
			return false;
		}
		if (m_MultiplePlayingData.GetCurrentPlayingData.GetDungeonScene() == null || m_MultiplePlayingData.GetCurrentPlayingData.GetDungeonScene().mapId != sceneId)
		{
			if (m_MultiplePlayingData.GetCurrentPlayingData.GetDungeonScene() == null)
			{
				MJLog.LogError("进入的多人场景获取不到场景数据 场景id{0}", m_MultiplePlayingData.GetCurrentPlayingData.dungeonId);
				return false;
			}
			MJLog.LogError("进入的多人副本场景不匹配，需要进入的场景id：{0}，当前进去的场景id：{1}", m_MultiplePlayingData.GetCurrentPlayingData.GetDungeonScene().mapId, sceneId);
			return false;
		}
		Start();
		LoadingAdapter.SetLoadingUIVisible(visible: false);
		if (m_MultiplePlayingData.GetCurrentPlayingData is MultiplePlayingData { GetDungeonStoryId: >0 } multiplePlayingData)
		{
			IDungeonComponent dungeonComponent = m_MultiplePlaying.GetDungeonComponent(EDungeonComponentType.MultipleStory);
			MultipleStoryRefreshServerData multipleStoryRefreshServerData = ClassManager.Get<MultipleStoryRefreshServerData>();
			multipleStoryRefreshServerData.storyId = multiplePlayingData.GetDungeonStoryId;
			multipleStoryRefreshServerData.targetId = multiplePlayingData.GetDungeonStoryTargetId;
			multipleStoryRefreshServerData.startTime = multiplePlayingData.GetDungeonStoryStartTime;
			dungeonComponent.Refresh(multipleStoryRefreshServerData);
			ClassManager.Free(multipleStoryRefreshServerData);
		}
		if (m_MultiplePlayingData.GetStage == PlayingMangerData.EPlayingManagerStage.ESyncData)
		{
			m_MultiplePlayingData.SwitchStage(PlayingMangerData.EPlayingManagerStage.EStart);
		}
		if (m_MultiplePlayingData.GetStage == PlayingMangerData.EPlayingManagerStage.ESwitch)
		{
			m_MultiplePlayingData.SwitchStage(PlayingMangerData.EPlayingManagerStage.ERunning);
		}
		if (m_MultiplePlayingData.GetStage == PlayingMangerData.EPlayingManagerStage.ELose)
		{
			AzurWorld.SettlementMgr.OpenFailSettle(ESettleType.MultiDungeonFail, ESettleCondition.SkillEnd);
		}
		return true;
	}

	public bool LeaveScene(int sceneId)
	{
		OnReset();
		return true;
	}

	public void Updata(float deltaTime)
	{
		if (m_MultiplePlaying != null)
		{
			m_MultiplePlaying.Updata(deltaTime);
		}
	}

	public void UpdateBlackboardValue(VarList blackboardValue)
	{
		m_MultiplePlaying?.UpdateBlackboardValue(blackboardValue);
	}

	public void Pause()
	{
		if (m_MultiplePlayingData.GetStage == PlayingMangerData.EPlayingManagerStage.ERunning)
		{
			m_MultiplePlayingData.SwitchStage(PlayingMangerData.EPlayingManagerStage.EPause);
		}
	}

	public void Resume()
	{
		if (m_MultiplePlayingData.GetStage == PlayingMangerData.EPlayingManagerStage.EPause)
		{
			m_MultiplePlayingData.SwitchStage(PlayingMangerData.EPlayingManagerStage.ERunning);
		}
	}

	public int GetDungeonStar()
	{
		if (m_MultiplePlayingData.GetCurrentPlayingData is MultiplePlayingData multiplePlayingData)
		{
			return multiplePlayingData.GetDungeonStar;
		}
		return 0;
	}

	public long GetDungeonScore()
	{
		if (m_MultiplePlayingData.GetCurrentPlayingData is MultiplePlayingData multiplePlayingData)
		{
			return multiplePlayingData.GetDungeonScore;
		}
		return 0L;
	}

	public long GetDungeonPassTime()
	{
		if (m_MultiplePlayingData.GetCurrentPlayingData is MultiplePlayingData multiplePlayingData)
		{
			return multiplePlayingData.GetDungeonPassTime;
		}
		return 0L;
	}

	public void OnReset()
	{
		AzurWorld.SettlementMgr.Cancel();
		m_EnterSceneId = 0;
		if (m_MultiplePlaying != null)
		{
			ClassManager.Free(m_MultiplePlaying);
			m_MultiplePlaying = null;
		}
		if (m_MultiplePlayingData != null)
		{
			ClassManager.Free(m_MultiplePlayingData);
			m_MultiplePlayingData = null;
		}
	}
}
