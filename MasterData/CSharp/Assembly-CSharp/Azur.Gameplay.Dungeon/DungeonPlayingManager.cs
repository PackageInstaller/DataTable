using System.Collections.Generic;
using Azur.Gameplay.Condition;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayTimer;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;

namespace Azur.Gameplay.Dungeon;

public class DungeonPlayingManager : IDungeonPlayingManager, IClass
{
	private Dictionary<EDungeonComponentType, IDungeonComponent> m_Components;

	private Dictionary<int, ServerDungeonSceneData> m_serverDungeonInfoDict = new Dictionary<int, ServerDungeonSceneData>();

	private List<int> m_sceneDataIds = new List<int>();

	private IDungeonPlaying m_currentDungeonPlaying;

	private ServerDungeonSceneData m_currentInfo;

	private CampaignStatusType m_CurrentPlayingStatus;

	private int m_DungeonId;

	private TDDungeon m_CurrentDungeon;

	private bool m_IsTimeLimit;

	private int m_LimitTime;

	private int m_VictoryCondId;

	private int m_FailCondId;

	private bool m_sceneChange;

	private int m_ServeLastStar;

	private bool m_isInitTarget;

	public CampaignStatusType currentPlayingStatus => m_CurrentPlayingStatus;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public bool Init()
	{
		m_Components = AzurCollectionPool<Dictionary<EDungeonComponentType, IDungeonComponent>, KeyValuePair<EDungeonComponentType, IDungeonComponent>>.Get();
		DungeonTargetComponent dungeonTargetComponent = ClassManager.Get<DungeonTargetComponent>();
		dungeonTargetComponent.Init(null);
		m_Components.Add(EDungeonComponentType.DungeonTarget, dungeonTargetComponent);
		m_sceneDataIds.Clear();
		return true;
	}

	public IDungeonComponent GetComponent(EDungeonComponentType type)
	{
		if (m_Components == null)
		{
			return null;
		}
		if (m_Components.TryGetValue(type, out var value))
		{
			return value;
		}
		return null;
	}

	public bool TryGetComponent(EDungeonComponentType type, out IDungeonComponent component)
	{
		if (m_Components == null)
		{
			component = null;
			return false;
		}
		return m_Components.TryGetValue(type, out component);
	}

	public bool TryGetComponent<T>(out T component) where T : class, IDungeonComponent
	{
		component = null;
		if (m_Components == null)
		{
			return false;
		}
		foreach (IDungeonComponent value in m_Components.Values)
		{
			if (value is T val)
			{
				component = val;
				return true;
			}
		}
		return false;
	}

	public T GetOrCreateComponent<T>(IDungeonComponentData initData = null) where T : class, IDungeonComponent
	{
		if (m_Components == null)
		{
			return null;
		}
		if (TryGetComponent<T>(out var component))
		{
			return component;
		}
		component = ClassManager.Get<T>();
		EDungeonComponentType componentType = component.GetComponentType();
		if (m_Components.TryGetValue(componentType, out var value))
		{
			MJLog.LogError("Dungeon component type {0} has been registered by an incompatible component {1}", componentType, value.GetType().Name, ELogModule.Dungeon);
			ClassManager.Free(component);
			return null;
		}
		component.Init(initData);
		m_Components.Add(componentType, component);
		return component;
	}

	public IDungeonComponent AddComponent(EDungeonComponentType type, IDungeonComponent comp)
	{
		if (m_Components.TryGetValue(type, out var value))
		{
			return value;
		}
		m_Components.Add(type, comp);
		return comp;
	}

	public void EnsureEnemyGroupBattleWaveComponent(bool waveMode)
	{
		if (!waveMode)
		{
			if (TryGetComponent<DungeonEnemyGroupBattleWaveComponent>(out var component))
			{
				component.SetWaveMode(waveMode: false);
			}
		}
		else
		{
			GetOrCreateComponent<DungeonEnemyGroupBattleWaveComponent>()?.SetWaveMode(waveMode: true);
		}
	}

	public IDungeonPlaying GetDungeonPlaying()
	{
		return m_currentDungeonPlaying;
	}

	public bool CreateWorldMapObject(int objectId)
	{
		CreateDungeonUnit(objectId);
		return true;
	}

	public bool CreateWorldMapObjects(List<int> objectIds)
	{
		for (int i = 0; i < objectIds.Count; i++)
		{
			CreateDungeonUnit(objectIds.get_Item(i));
		}
		return true;
	}

	private bool CreateDungeonUnit(int objId)
	{
		m_currentDungeonPlaying.CreateWorldMapEntity(objId);
		return true;
	}

	public bool Dispose()
	{
		m_LimitTime = 0;
		m_isInitTarget = false;
		m_ServeLastStar = 0;
		FreeVictoryAndFailConditions();
		m_currentDungeonPlaying?.Dispose();
		m_currentInfo = default;
		m_sceneDataIds.Clear();
		IDungeonComponent component = GetComponent(EDungeonComponentType.DungeonTarget);
		DungeonStatusData dungeonStatusData = ClassManager.Get<DungeonStatusData>();
		dungeonStatusData.state = EChallengeState.End;
		component.Refresh(dungeonStatusData);
		ClassManager.Free(dungeonStatusData);
		if (m_Components != null)
		{
			foreach (KeyValuePair<EDungeonComponentType, IDungeonComponent> component2 in m_Components)
			{
				ClassManager.Free(component2.Value);
			}
			m_Components.Clear();
			AzurCollectionPool<Dictionary<EDungeonComponentType, IDungeonComponent>, KeyValuePair<EDungeonComponentType, IDungeonComponent>>.Release(m_Components);
			m_Components = null;
		}
		AzurWorld.PlayTimerManager.FreeTimer(EPlayTimerType.Dungeon);
		return true;
	}

	public bool ServerInfoSync(ServerDungeonInfo info)
	{
		SetDungeonStatus(info);
		return true;
	}

	private bool CheckSceneChange(ServerDungeonInfo info)
	{
		if (info.curSceneId == m_currentInfo.sceneId)
		{
			return false;
		}
		return true;
	}

	private bool GetDungeon(ServerDungeonInfo info)
	{
		if (info.state == CampaignStatusType.CstQuit)
		{
			return true;
		}
		if (m_DungeonId == info.dungeonId)
		{
			return true;
		}
		m_CurrentDungeon = TDBaseTable<TDDungeonTable, TDDungeon, int>.GetData(info.dungeonId);
		if (m_CurrentDungeon == null)
		{
			return false;
		}
		ExtractLimitTimeFromFailCondition(m_CurrentDungeon.failCondition);
		return true;
	}

	private void ExtractLimitTimeFromFailCondition(string failConditionStr)
	{
		m_LimitTime = 0;
		if (!string.IsNullOrWhiteSpace(failConditionStr))
		{
			List<int> list = ConditionLogicStringParser.FindFirstConditionParams(failConditionStr, ECondType.DungeonTimeLimited);
			if (list != null && list.Count >= 2)
			{
				m_LimitTime = list.get_Item(1);
			}
		}
	}

	private bool SetDungeonStatus(ServerDungeonInfo info)
	{
		m_ServeLastStar = info.lastInstanceStart;
		if (!GetDungeon(info))
		{
			return false;
		}
		m_sceneChange = CheckSceneChange(info);
		CreateAllDungeonPlaying(info.sceneDatas);
		GetCurrentDungeonPlaying(info.curSceneId, out m_currentInfo);
		if (m_currentDungeonPlaying != null && m_sceneChange)
		{
			m_currentDungeonPlaying.Dispose();
			m_currentDungeonPlaying = null;
		}
		if (m_currentDungeonPlaying == null)
		{
			m_currentDungeonPlaying = new DungeonPlaying();
			if (GetComponent(EDungeonComponentType.DungeonTarget) is DungeonTargetComponent dungeonTargetComponent && m_currentDungeonPlaying is DungeonPlaying dungeonPlaying)
			{
				dungeonTargetComponent.SetDungeonPlaying(dungeonPlaying);
			}
		}
		switch (info.state)
		{
		case CampaignStatusType.CstStart:
			m_CurrentPlayingStatus = info.state;
			m_currentDungeonPlaying.DungeonPlayingChange(m_currentInfo);
			break;
		case CampaignStatusType.CstWin:
			if (m_sceneChange || m_CurrentPlayingStatus != info.state)
			{
				FreeVictoryAndFailConditions();
				m_CurrentPlayingStatus = info.state;
				m_currentDungeonPlaying?.DungeonChange(info.state);
				DungeonTargetComponent obj2 = GetComponent(EDungeonComponentType.DungeonTarget) as DungeonTargetComponent;
				obj2.StopCondition();
				DungeonStatusData dungeonStatusData2 = ClassManager.Get<DungeonStatusData>();
				dungeonStatusData2.state = EChallengeState.Success;
				obj2.Refresh(dungeonStatusData2);
				ClassManager.Free(dungeonStatusData2);
				AzurWorld.PlayTimerManager.GetTimer(EPlayTimerType.Dungeon)?.Stop(0L);
				m_ServeLastStar |= (int)info.star;
				RefreshChallengeByServer(overrideStatus: true);
			}
			break;
		case CampaignStatusType.CstLose:
			if (m_sceneChange || m_CurrentPlayingStatus != info.state)
			{
				FreeVictoryAndFailConditions();
				m_CurrentPlayingStatus = info.state;
				m_currentDungeonPlaying?.DungeonChange(info.state);
				DungeonTargetComponent obj = GetComponent(EDungeonComponentType.DungeonTarget) as DungeonTargetComponent;
				obj.StopCondition();
				DungeonStatusData dungeonStatusData = ClassManager.Get<DungeonStatusData>();
				dungeonStatusData.state = EChallengeState.Fail;
				obj.Refresh(dungeonStatusData);
				GetComponent(EDungeonComponentType.DungeonTimer)?.Refresh(dungeonStatusData);
				ClassManager.Free(dungeonStatusData);
				m_ServeLastStar |= (int)info.star;
				RefreshChallengeByServer(overrideStatus: true);
			}
			break;
		}
		return true;
	}

	public void Start()
	{
		InitDungeonTarget();
		m_currentDungeonPlaying.InitDungeonPlaying(m_currentInfo);
		if (GetComponent(EDungeonComponentType.DungeonTarget) is DungeonTargetComponent dungeonTargetComponent && m_currentDungeonPlaying is DungeonPlaying dungeonPlaying)
		{
			dungeonTargetComponent.SetDungeonPlaying(dungeonPlaying);
		}
		InitChallenge();
	}

	private void CreateVictoryAndFailConditions()
	{
		if (!(m_CurrentDungeon == null))
		{
			ConditionData victoryConditionData = m_CurrentDungeon.GetVictoryConditionData();
			if (victoryConditionData != null)
			{
				m_VictoryCondId = AzurWorld.ConditionMgr.CreateCond(victoryConditionData, OnVictoryFailConditionChanged)?.GetId() ?? 0;
			}
			ConditionData failConditionData = m_CurrentDungeon.GetFailConditionData();
			if (failConditionData != null)
			{
				m_FailCondId = AzurWorld.ConditionMgr.CreateCond(failConditionData, OnVictoryFailConditionChanged)?.GetId() ?? 0;
			}
		}
	}

	private void OnVictoryFailConditionChanged(int condId)
	{
		if (m_VictoryCondId != 0 && condId == m_VictoryCondId && AzurWorld.ConditionMgr.CheckCond(condId))
		{
			FreeVictoryAndFailConditions();
			TriggerVictorySettlement();
		}
		else if (m_FailCondId != 0 && condId == m_FailCondId && AzurWorld.ConditionMgr.CheckCond(condId))
		{
			FreeVictoryAndFailConditions();
			TriggerFailSettlement();
		}
	}

	private void FreeVictoryAndFailConditions()
	{
		if (m_VictoryCondId != 0)
		{
			AzurWorld.ConditionMgr.Free(m_VictoryCondId);
			m_VictoryCondId = 0;
		}
		if (m_FailCondId != 0)
		{
			AzurWorld.ConditionMgr.Free(m_FailCondId);
			m_FailCondId = 0;
		}
	}

	private void TriggerVictorySettlement()
	{
		m_CurrentPlayingStatus = CampaignStatusType.CstWin;
		m_currentDungeonPlaying?.DungeonChange(CampaignStatusType.CstWin);
		if (GetComponent(EDungeonComponentType.DungeonTarget) is DungeonTargetComponent dungeonTargetComponent)
		{
			dungeonTargetComponent.StopCondition();
			DungeonStatusData dungeonStatusData = ClassManager.Get<DungeonStatusData>();
			dungeonStatusData.state = EChallengeState.Success;
			dungeonTargetComponent.Refresh(dungeonStatusData);
			ClassManager.Free(dungeonStatusData);
		}
		AzurWorld.PlayTimerManager.GetTimer(EPlayTimerType.Dungeon)?.Stop(0L);
		RefreshChallengeByServer(overrideStatus: false);
	}

	private void TriggerFailSettlement()
	{
		m_CurrentPlayingStatus = CampaignStatusType.CstLose;
		m_currentDungeonPlaying?.DungeonChange(CampaignStatusType.CstLose);
		if (GetComponent(EDungeonComponentType.DungeonTarget) is DungeonTargetComponent dungeonTargetComponent)
		{
			dungeonTargetComponent.StopCondition();
			DungeonStatusData dungeonStatusData = ClassManager.Get<DungeonStatusData>();
			dungeonStatusData.state = EChallengeState.Fail;
			dungeonTargetComponent.Refresh(dungeonStatusData);
			GetComponent(EDungeonComponentType.DungeonTimer)?.Refresh(dungeonStatusData);
			ClassManager.Free(dungeonStatusData);
		}
		RefreshChallengeByServer(overrideStatus: false);
	}

	private bool CreateAllDungeonPlaying(List<ServerDungeonSceneData> sceneDatas)
	{
		if (sceneDatas == null)
		{
			return false;
		}
		m_sceneDataIds.Clear();
		for (int i = 0; i < sceneDatas.Count; i++)
		{
			m_serverDungeonInfoDict.set_Item(sceneDatas.get_Item(i).sceneId, sceneDatas.get_Item(i));
			m_sceneDataIds.Add(sceneDatas.get_Item(i).sceneId);
		}
		return true;
	}

	private bool GetCurrentDungeonPlaying(int sceneId, out ServerDungeonSceneData info)
	{
		return m_serverDungeonInfoDict.TryGetValue(sceneId, out info);
	}

	public bool FilterWorldObjectToTag(List<int> tag, ref List<int> objIds)
	{
		return m_currentDungeonPlaying.FilterWorldObjectToTag(tag, ref objIds);
	}

	public bool GetAllWorldObjectIds(ref List<int> objIds)
	{
		return m_currentDungeonPlaying.GetAllWorldObjectIds(ref objIds);
	}

	public CampaignSceneStatusType GetCurrentDungeonPlayingStatus()
	{
		return m_currentInfo.sceneStatue;
	}

	public bool CreateWorldMapByTag(List<int> tags)
	{
		return m_currentDungeonPlaying.CreateWorldMapByTag(tags);
	}

	public bool CheckIsLastPlaying()
	{
		for (int i = 0; i < m_sceneDataIds.Count; i++)
		{
			if (m_sceneDataIds.get_Item(i) == m_currentInfo.sceneId)
			{
				if (i == m_sceneDataIds.Count - 1)
				{
					return true;
				}
				return false;
			}
		}
		return false;
	}

	public int GetCurrentPlayingIndex()
	{
		return m_sceneDataIds.IndexOf(m_currentInfo.sceneId) + 1;
	}

	public int GetMaxPlayingCount()
	{
		return m_sceneDataIds.Count;
	}

	public void Update(float deltaTime)
	{
		m_currentDungeonPlaying?.Updata(deltaTime);
		foreach (IDungeonComponent value in m_Components.Values)
		{
			value?.Update(deltaTime);
		}
	}

	public void UpdateBlackboardValue(VarList blackboardValue)
	{
		m_currentDungeonPlaying?.UpdateBlackboardValue(blackboardValue);
	}

	public void Pause()
	{
		m_currentDungeonPlaying?.Pause();
	}

	public void Resume()
	{
		m_currentDungeonPlaying?.Resume();
	}

	public void SyncServer(VarList data)
	{
		m_currentDungeonPlaying?.SyncServer(data);
	}

	public void OnReset()
	{
		Dispose();
	}

	public void InitDungeonTarget()
	{
		if (!m_isInitTarget)
		{
			m_isInitTarget = true;
			IDungeonComponent component = GetComponent(EDungeonComponentType.DungeonTarget);
			if (m_LimitTime == 0)
			{
				DungeonStatusData dungeonStatusData = ClassManager.Get<DungeonStatusData>();
				dungeonStatusData.state = EChallengeState.Start;
				component.Refresh(dungeonStatusData);
				ClassManager.Free(dungeonStatusData);
				return;
			}
			DungeonStatusData dungeonStatusData2 = ClassManager.Get<DungeonStatusData>();
			dungeonStatusData2.state = EChallengeState.Start;
			dungeonStatusData2.startTime = (long)TimeUtility.NowServer;
			dungeonStatusData2.limitTime = m_LimitTime;
			component.Refresh(dungeonStatusData2);
			ClassManager.Free(dungeonStatusData2);
			string condition = 3006 + "#" + m_LimitTime;
			DungeonTargetSetData dungeonTargetSetData = ClassManager.Get<DungeonTargetSetData>();
			dungeonTargetSetData.index = 9999;
			dungeonTargetSetData.groupType = EChallengeType.TimeLimited;
			dungeonTargetSetData.condition = condition;
			dungeonTargetSetData.languageKey = "dungeon_show_2";
			dungeonTargetSetData.startTime = (long)TimeUtility.NowServer;
			dungeonTargetSetData.limitTime = m_LimitTime;
			component.Refresh(dungeonTargetSetData);
			ClassManager.Free(dungeonTargetSetData);
		}
	}

	private void InitChallenge()
	{
		if (!(m_CurrentDungeon == null))
		{
			IDungeonComponent component = GetComponent(EDungeonComponentType.DungeonTarget);
			DungeonChallengeSetData dungeonChallengeSetData = ClassManager.Get<DungeonChallengeSetData>();
			dungeonChallengeSetData.dungeonId = m_CurrentDungeon.id;
			dungeonChallengeSetData.serverStar = m_ServeLastStar;
			component.Refresh(dungeonChallengeSetData);
			ClassManager.Free(dungeonChallengeSetData);
		}
	}

	private void RefreshChallengeByServer(bool overrideStatus)
	{
		IDungeonComponent component = GetComponent(EDungeonComponentType.DungeonTarget);
		DungeonChallengeRefreshData dungeonChallengeRefreshData = ClassManager.Get<DungeonChallengeRefreshData>();
		dungeonChallengeRefreshData.serverStar = m_ServeLastStar;
		dungeonChallengeRefreshData.overrideStatus = overrideStatus;
		component.Refresh(dungeonChallengeRefreshData);
		ClassManager.Free(dungeonChallengeRefreshData);
	}

	public bool RefreshWorldMapEntity()
	{
		m_currentDungeonPlaying?.RefreshWorldMapEntity();
		return true;
	}

	public bool SetWorldVisibleByTag(List<int> tags, bool isVisiable)
	{
		m_currentDungeonPlaying?.SetWorldVisibleByTag(tags, isVisiable);
		return true;
	}
}
