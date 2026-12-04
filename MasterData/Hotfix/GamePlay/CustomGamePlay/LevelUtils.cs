#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using CustomGamePlay.MessageService;
using Entitas;
using GamePlay;

namespace CustomGamePlay;

public static class LevelUtils
{
	public static bool Approximately(float a, float b)
	{
		return (double)math.abs(b - a) < (double)math.max(1E-06f * math.max(math.abs(a), math.abs(b)), 9.403955E-38f);
	}

	public static uint GetSceneIdByIdMS(uint idMS)
	{
		return idMS / 10000;
	}

	public static int GetSceneIdByIdMS(int idMS)
	{
		return idMS / 10000;
	}

	public static uint GetModeIdByIdMS(uint idMS)
	{
		return idMS % 10000;
	}

	public static int GetModeIdByIdMS(int idMS)
	{
		return idMS % 10000;
	}

	public static void ShuffleList<T>(List<T> _list)
	{
		if (_list == null)
		{
			return;
		}
		int count = _list.Count;
		if (count < 2)
		{
			return;
		}
		for (int i = 0; i < count; i++)
		{
			int num = RandomUtil.worldRandomInt(0, count);
			if (num != i)
			{
				T value = _list[num];
				_list[num] = _list[i];
				_list[i] = value;
			}
		}
	}

	public static void ShuffleListFrom<T>(List<T> _list, uint _from, uint _to)
	{
		if (_list == null)
		{
			return;
		}
		int count = _list.Count;
		if (count < 2 || _from == _to)
		{
			return;
		}
		int num = math.min((int)_from, (int)_to);
		if (num >= count)
		{
			return;
		}
		int num2 = math.min(math.max((int)_from, (int)_to), count);
		for (int i = num; i < num2; i++)
		{
			int num3 = RandomUtil.worldRandomInt(num, num2);
			if (num3 != i)
			{
				T value = _list[num3];
				_list[num3] = _list[i];
				_list[i] = value;
			}
		}
	}

	public static bool ChecKWorldValid(World _world)
	{
		if (_world != null)
		{
			return _world.WorldState == EWorldState.Running;
		}
		return false;
	}

	public static T GetModuleDataImpl<T>(World _world, EModuleCfgType _moduleType) where T : LevelModuleDataImplBase
	{
		if (!ChecKWorldValid(_world))
		{
			return null;
		}
		GameLevelDynamicDataCacheComponent singletonComponent = _world.GetSingletonComponent<GameLevelDynamicDataCacheComponent>(createNew: false);
		if (singletonComponent == null)
		{
			return null;
		}
		return singletonComponent.GetSubModuleImpl<T>(_moduleType);
	}

	public static uint GetSceneAndModeId(World _world)
	{
		if (!ChecKWorldValid(_world))
		{
			return 0u;
		}
		GameFaceDataComponent singletonComponent = _world.GetSingletonComponent<GameFaceDataComponent>(createNew: false);
		if (singletonComponent == null)
		{
			return 0u;
		}
		if (!_world.IsRunningDedicatedServer() && !_world.IsStandalone)
		{
			return singletonComponent.Tmp_SceneAndModeId;
		}
		return singletonComponent.Net_BattleMapID;
	}

	public static int GetSceneId(World _world)
	{
		if (!ChecKWorldValid(_world))
		{
			return 0;
		}
		GameFaceDataComponent singletonComponent = _world.GetSingletonComponent<GameFaceDataComponent>(createNew: false);
		if (singletonComponent == null)
		{
			return 0;
		}
		if (!_world.IsRunningDedicatedServer() && !_world.IsStandalone)
		{
			return singletonComponent.Tmp_SceneId;
		}
		return singletonComponent.Net_SceneId;
	}

	public static int GetModeId(World _world)
	{
		if (!ChecKWorldValid(_world))
		{
			return 0;
		}
		GameFaceDataComponent singletonComponent = _world.GetSingletonComponent<GameFaceDataComponent>(createNew: false);
		if (singletonComponent == null)
		{
			return 0;
		}
		if (!_world.IsRunningDedicatedServer() && !_world.IsStandalone)
		{
			return singletonComponent.Tmp_ModeId;
		}
		return singletonComponent.Net_ModeId;
	}

	public static uint GetExtendId(World _world)
	{
		if (!ChecKWorldValid(_world))
		{
			return 0u;
		}
		GameFaceDataComponent singletonComponent = _world.GetSingletonComponent<GameFaceDataComponent>(createNew: false);
		if (singletonComponent == null)
		{
			return 0u;
		}
		if (!_world.IsRunningDedicatedServer() && !_world.IsStandalone)
		{
			return singletonComponent.Tmp_ExtendId;
		}
		return singletonComponent.Net_ExtendModeID;
	}

	public static int GetMapGroupId(World _world)
	{
		if (!ChecKWorldValid(_world))
		{
			return 0;
		}
		return _world.GetSingletonComponent<GameFaceDataComponent>(createNew: false)?.Net_MapGroupID ?? 0;
	}

	public static int GetTowerLayer(World _world)
	{
		if (!ChecKWorldValid(_world))
		{
			return 0;
		}
		GameFaceDataComponent singletonComponent = _world.GetSingletonComponent<GameFaceDataComponent>(createNew: false);
		if (singletonComponent == null)
		{
			return 0;
		}
		bool flag;
		switch (GetGameMode(_world))
		{
		case EGameMode.GM_PVE_Tower:
			return singletonComponent.Net_PVETowerFloorID;
		case EGameMode.GM_PVE_POI:
		case EGameMode.GM_PVE_LITE:
			flag = true;
			break;
		default:
			flag = false;
			break;
		}
		if (flag)
		{
			TowerStageConfig? curPveTowerStageData = GetCurPveTowerStageData(_world);
			if (!curPveTowerStageData.HasValue)
			{
				return 0;
			}
			return curPveTowerStageData.Value.TowerID;
		}
		return 0;
	}

	public static EGameMode GetGameMode(World _world)
	{
		if (!ChecKWorldValid(_world))
		{
			return EGameMode.GM_None;
		}
		return _world.GetSingletonComponent<GameStateComponent>(createNew: false)?.GameMode ?? EGameMode.GM_None;
	}

	public static bool CheckGameMode(World _world, EGameMode _checkMode)
	{
		return GetGameMode(_world) == _checkMode;
	}

	public static int CalcSceneId(uint _sm)
	{
		return (int)_sm / 10000;
	}

	public static int CalcModeId(uint _sm)
	{
		return (int)_sm % 10000;
	}

	public static EGameMode CalcGameMode(int _modeId)
	{
		if (_modeId > 1000 && _modeId < 9999)
		{
			return (EGameMode)_modeId;
		}
		return EGameMode.GM_None;
	}

	public static DSLaunchData GetDSLaunchData(World _world)
	{
		if (!ChecKWorldValid(_world))
		{
			return null;
		}
		return _world.GetSingletonComponent<GameFaceDataComponent>(createNew: false)?.DSLaunchData;
	}

	public static bool CheckMatchPhase(World _world, EGameMatchPhase _checkPhase)
	{
		if (!ChecKWorldValid(_world))
		{
			return false;
		}
		MatchPhaseBaseComponent singletonComponent = _world.GetSingletonComponent<MatchPhaseBaseComponent>();
		return _checkPhase == singletonComponent.CurrentMatchPhase;
	}

	public static bool CheckMatchPhase(World _world, EGameMatchPhaseExtend _checkPhase)
	{
		return CheckMatchPhase(_world, (EGameMatchPhase)_checkPhase);
	}

	public static bool CheckMatchPhase(World _world, List<EGameMatchPhaseExtend> _checkPhaseList)
	{
		foreach (EGameMatchPhaseExtend _checkPhase in _checkPhaseList)
		{
			if (CheckMatchPhase(_world, (EGameMatchPhase)_checkPhase))
			{
				return true;
			}
		}
		return false;
	}

	public static bool CheckInOperPhase(World _world, EGameMatchPhase _checkPhase)
	{
		return CheckInOperPhase(_world, (EGameMatchPhaseExtend)_checkPhase);
	}

	public static bool CheckInOperPhase(World _world, EGameMatchPhaseExtend _checkPhase)
	{
		if (!ChecKWorldValid(_world))
		{
			return false;
		}
		if (_world.IsStandalone)
		{
			return true;
		}
		if (GameModeUtils.IsPVEMode(_world) && !GameModeUtils.IsMatchGameMode(_world, EGameMode.GM_PVE_LITE))
		{
			if (EGameMatchPhaseExtend.kMatchRoundInProgress != _checkPhase && EGameMatchPhaseExtend.kMatchPhasePOIBossVote != _checkPhase)
			{
				return EGameMatchPhaseExtend.kMatchPhasePOIBossWaitSwitch == _checkPhase;
			}
			return true;
		}
		if (EGameMatchPhaseExtend.kMatchPhaseRoundPrepare != _checkPhase && EGameMatchPhaseExtend.kMatchPhasePrepare != _checkPhase)
		{
			return EGameMatchPhaseExtend.kMatchRoundInProgress == _checkPhase;
		}
		return true;
	}

	public static bool CheckInOperLockTime(World _world)
	{
		if (!ChecKWorldValid(_world))
		{
			return false;
		}
		float lockInputTime = _world.GetSingletonComponent<GameStateComponent>().LockInputTime;
		if (lockInputTime != 0f)
		{
			return _world.CommandFrameTime > lockInputTime;
		}
		return true;
	}

	public static bool CheckBeforeInprogressPhase(World _world)
	{
		if (!ChecKWorldValid(_world))
		{
			return true;
		}
		if (_world.IsStandalone)
		{
			return false;
		}
		EGameMatchPhaseExtend matchPhase = GetMatchPhase(_world);
		if (EGameMatchPhaseExtend.kMatchPhaseInit != matchPhase && EGameMatchPhaseExtend.kMatchPhasePrepare != matchPhase && EGameMatchPhaseExtend.kMatchPhaseGamePrePlot != matchPhase)
		{
			return EGameMatchPhaseExtend.kMatchPhaseRoundPrepare == matchPhase;
		}
		return true;
	}

	public static bool CheckInPreparePhase(World _world)
	{
		if (_world.IsStandalone)
		{
			return false;
		}
		if (GameModeUtils.IsPVEMode(_world) && !GameModeUtils.IsMatchGameMode(_world, EGameMode.GM_PVE_LITE))
		{
			return CheckMatchPhase(_world, EGameMatchPhaseExtend.kMatchPhaseGamePrePlot);
		}
		return CheckMatchPhase(_world, EGameMatchPhaseExtend.kMatchPhaseRoundPrepare);
	}

	public static bool CheckInHurtPhase(World _world)
	{
		if (CheckMatchPhase(_world, EGameMatchPhaseExtend.kMatchPhasePrepare))
		{
			return !GameConfigManager.GetCurModeConfigData(_world).MatchPrepareInvincible;
		}
		if (_world.IsStandalone)
		{
			return true;
		}
		if (GameModeUtils.IsPVEMode(_world))
		{
			return CheckMatchPhase(_world, EGameMatchPhaseExtend.kMatchRoundInProgress);
		}
		if (GameModeUtils.IsPVPMode(_world))
		{
			return CheckMatchPhase(_world, EGameMatchPhaseExtend.kMatchRoundInProgress);
		}
		return false;
	}

	public static EGameMatchPhaseExtend GetMatchPhase(World _world)
	{
		if (!ChecKWorldValid(_world))
		{
			return EGameMatchPhaseExtend.kInvaidMathPhase;
		}
		return (EGameMatchPhaseExtend)_world.GetSingletonComponent<MatchPhaseBaseComponent>().CurrentMatchPhase;
	}

	public static bool CheckMovementSysTickable(World _world)
	{
		if (_world.IsRunningClient())
		{
			if (!_world.GetSingletonEntity().HasTag(1))
			{
				return false;
			}
			return true;
		}
		if (!_world.GetSingletonEntity().HasTag(9))
		{
			return false;
		}
		return CheckInOperPhase(_world, GetMatchPhase(_world));
	}

	public static bool CheckIsLoadingHideMatchPhase(World _world, EGameMatchPhaseExtend _matchPhase)
	{
		if (!GameModeUtils.IsPVEMode(_world))
		{
			return false;
		}
		if (_matchPhase != EGameMatchPhaseExtend.kMatchPhaseInit)
		{
			return _matchPhase == EGameMatchPhaseExtend.kMatchPhasePrepare;
		}
		return true;
	}

	public static bool CheckLevelState(World _world, LevelState _checkState)
	{
		if (!ChecKWorldValid(_world))
		{
			return false;
		}
		GameFaceDataComponent singletonComponent = _world.GetSingletonComponent<GameFaceDataComponent>(createNew: false);
		if (singletonComponent == null)
		{
			return false;
		}
		return _checkState == singletonComponent.CurLevelState;
	}

	public static void ChangeLevelState(World _world, LevelState _nextState)
	{
		if (ChecKWorldValid(_world))
		{
			GameFaceDataComponent singletonComponent = _world.GetSingletonComponent<GameFaceDataComponent>(createNew: false);
			if (singletonComponent != null)
			{
				singletonComponent.willSetNextLevelState = _nextState;
				Log.Publish($"[LevelProcess][LevelState][POI]LevelUtils.ChangeLevelState SetNextLevelState 【{singletonComponent.CurLevelState}】 ===> 【{singletonComponent.willSetNextLevelState}】");
			}
		}
	}

	public static void SetGameResult(World _world, EGameResultPendState _gameResult, bool _onlyGameFace = false)
	{
		if (ChecKWorldValid(_world) && GameModeUtils.IsPVEMode(_world))
		{
			Log.Publish($"[LevelProcess][POI][GameResult]LevelUtils SetGameResult _gameResult : {_gameResult} _onlyGameFace : {_onlyGameFace}");
			_world.GetSingletonComponent<GameFaceDataComponent>().CurActionState = _gameResult;
			ChangeLevelState(_world, LevelState.Finishing);
			if (!_onlyGameFace)
			{
				_world.GetSingletonComponent<GameStateComponent>().LastUpdateScoreGroupID = ((_gameResult == EGameResultPendState.Win) ? 1u : 253u);
			}
		}
	}

	public static EGameResultPendState GetGameResult(World _world)
	{
		if (!ChecKWorldValid(_world))
		{
			return EGameResultPendState.Failed;
		}
		return _world.GetSingletonComponent<GameFaceDataComponent>().CurActionState;
	}

	public static bool CheckGameEnd(World _world)
	{
		if (!ChecKWorldValid(_world))
		{
			return true;
		}
		return _world.GetSingletonComponent<GameFaceDataComponent>().CurActionState != EGameResultPendState.None;
	}

	public static Entity GetPlayerByPosIndex(World _world, int _index, bool _includeRobot, bool _forceGet)
	{
		if (!ChecKWorldValid(_world))
		{
			return null;
		}
		int num = _index - 1;
		if (num < 0)
		{
			return null;
		}
		IMatcher matcher = (_includeRobot ? CommonMatcher.AllPawnNotOBMatcher : CommonMatcher.AllRealPawnMatcher);
		Entity[] entities = _world.GetContexts().GetContext<Game>().GetGroup(matcher)
			.GetEntities();
		if (_forceGet)
		{
			return entities[num % entities.Length];
		}
		if (num < entities.Length)
		{
			return entities[num];
		}
		return null;
	}

	public static int GetCurPlayerNum(World _world, bool _includeRobot)
	{
		if (!ChecKWorldValid(_world))
		{
			return 0;
		}
		IMatcher matcher = (_includeRobot ? CommonMatcher.AllPawnNotOBMatcher : CommonMatcher.AllRealPawnMatcher);
		return _world.GetContexts().GetContext<Game>().GetGroup(matcher)
			.GetEntities()
			.Length;
	}

	public static Dictionary<int, int> GetAwardedCommunityItemDic(World _world)
	{
		if (!ChecKWorldValid(_world))
		{
			return null;
		}
		return _world.GetSingletonComponent<GameFaceDataComponent>(createNew: false)?.AwardedCommunityItemDic;
	}

	public static void ChangeAwardedCommunityItem(World _world, int _itemId, int _itemNum)
	{
		if (_itemNum != 0)
		{
			if (_itemNum > 0)
			{
				AddAwardedCommunityItem(_world, _itemId, _itemNum);
			}
			else
			{
				RemoveAwardedCommunityItem(_world, _itemId, -_itemNum);
			}
		}
	}

	public static void AddAwardedCommunityItem(World _world, int _itemId, int _itemNum)
	{
		if (!ChecKWorldValid(_world))
		{
			return;
		}
		GameFaceDataComponent singletonComponent = _world.GetSingletonComponent<GameFaceDataComponent>(createNew: false);
		if (singletonComponent != null)
		{
			Dictionary<int, int> awardedCommunityItemDic = singletonComponent.AwardedCommunityItemDic;
			if (awardedCommunityItemDic.TryGetValue(_itemId, out var value))
			{
				awardedCommunityItemDic[_itemId] = value + _itemNum;
			}
			else
			{
				awardedCommunityItemDic.Add(_itemId, _itemNum);
			}
		}
	}

	public static void RemoveAwardedCommunityItem(World _world, int _itemId, int _itemNum)
	{
		if (!ChecKWorldValid(_world))
		{
			return;
		}
		GameFaceDataComponent singletonComponent = _world.GetSingletonComponent<GameFaceDataComponent>(createNew: false);
		if (singletonComponent == null)
		{
			return;
		}
		Dictionary<int, int> awardedCommunityItemDic = singletonComponent.AwardedCommunityItemDic;
		if (awardedCommunityItemDic.TryGetValue(_itemId, out var value))
		{
			if (value <= _itemNum)
			{
				awardedCommunityItemDic.Remove(_itemId);
			}
			else
			{
				awardedCommunityItemDic[_itemId] = value - _itemNum;
			}
		}
	}

	public static void ClearAwardedCommunityItem(World _world)
	{
		if (ChecKWorldValid(_world))
		{
			_world.GetSingletonComponent<GameFaceDataComponent>(createNew: false)?.AwardedCommunityItemDic.Clear();
		}
	}

	public static void AddRecordItem(World _world, uint _teamId, int _itemId, int _itemNum)
	{
		if (ChecKWorldValid(_world))
		{
			_world.GetSingletonComponent<GameFaceDataComponent>(createNew: false)?.AddRecordItem(_teamId, _itemId, _itemNum);
		}
	}

	public static Dictionary<int, int> GetRecordItemDic(World _world, Entity _playerEntity)
	{
		if (!ChecKWorldValid(_world))
		{
			return null;
		}
		if (_playerEntity == null)
		{
			return null;
		}
		GameFaceDataComponent singletonComponent = _world.GetSingletonComponent<GameFaceDataComponent>(createNew: false);
		if (singletonComponent == null)
		{
			return null;
		}
		uint playerId = _playerEntity.GetComponent<PlayerIdComponent>().PlayerId;
		uint teamGroupId = TeamUtils.GetTeamGroupId(_world, _playerEntity);
		return singletonComponent.GetRecordItem(playerId, _playerEntity.ID, teamGroupId);
	}

	public static void LevelAddTeamScore(World _world, Entity _entity, int _score, bool _allTeam)
	{
		if (_score <= 0 || !ChecKWorldValid(_world) || (_world.IsRunningClient() && !_world.IsStandalone))
		{
			return;
		}
		GameStateComponent singletonComponent = _world.GetSingletonComponent<GameStateComponent>(createNew: false);
		if (singletonComponent == null)
		{
			return;
		}
		if (_entity == null)
		{
			if (_allTeam)
			{
				for (int i = 0; i < singletonComponent.TeamPointsList.Count; i++)
				{
					singletonComponent.AddTeamPoints(_world, (uint)(i + 1), EExpObtainChannel.Mission, _score);
				}
			}
		}
		else
		{
			uint teamGroupId = TeamUtils.GetTeamGroupId(_world, _entity.ID);
			singletonComponent.AddTeamPoints(_world, teamGroupId, EExpObtainChannel.Mission, _score);
		}
	}

	public static void LevelAddBossProgress(World _world, float _progress)
	{
	}

	public static void RegisterBossProgressListener(World _world, int _millimeterValue)
	{
		if (_millimeterValue < 0 || !ChecKWorldValid(_world))
		{
			return;
		}
		PVEGameFaceDataComponent singletonComponent = _world.GetSingletonComponent<PVEGameFaceDataComponent>(createNew: false);
		if (singletonComponent == null)
		{
			return;
		}
		List<int> bossProgressListenerList = singletonComponent.BossProgressListenerList;
		for (int i = 0; i < bossProgressListenerList.Count; i++)
		{
			int num = bossProgressListenerList[i];
			if (_millimeterValue == num)
			{
				return;
			}
			if (_millimeterValue < num)
			{
				bossProgressListenerList.Insert(i, _millimeterValue);
				return;
			}
		}
		bossProgressListenerList.Add(_millimeterValue);
	}

	public static float GetMathPhaseStartTime(World _world)
	{
		MatchPhaseBaseComponent singletonComponent = _world.GetSingletonComponent<MatchPhaseBaseComponent>(createNew: false);
		if (singletonComponent == null)
		{
			return 0f;
		}
		return (float)singletonComponent.EnterMatchPhaseFrame * _world.ConstantCommandFrameInterval;
	}

	public static float GetMatchPhaseEndTime(World _world)
	{
		MatchPhaseBaseComponent singletonComponent = _world.GetSingletonComponent<MatchPhaseBaseComponent>(createNew: false);
		if (singletonComponent == null)
		{
			return 0f;
		}
		return (float)singletonComponent.LeaveMatchPhaseFrame * _world.ConstantCommandFrameInterval;
	}

	public static void RegisterLogicTimeListener(World _world, int _timeMs, bool _isRevert)
	{
		if (_timeMs < 0 || !ChecKWorldValid(_world))
		{
			return;
		}
		GameFaceDataComponent singletonComponent = _world.GetSingletonComponent<GameFaceDataComponent>(createNew: false);
		if (singletonComponent == null)
		{
			return;
		}
		(int, bool) poiTime = GameConfigManager.GetCurSingleGameConfigData(_world).GetPoiTime();
		if ((poiTime.Item1 <= 0) & _isRevert)
		{
			Log.Publish($"[LogicTime]RegisterLogicTimeListener Fail!!! Total Time <= 0 But IsRevert Is True!!! ConfigTime : {poiTime.Item1} IsAutoSuccess : {poiTime.Item2}");
			return;
		}
		int num = poiTime.Item1 * 1000;
		int num2 = (_isRevert ? (num - _timeMs) : _timeMs);
		List<int> logicTimeListenerList = singletonComponent.LogicTimeListenerList;
		for (int i = 0; i < logicTimeListenerList.Count; i++)
		{
			int num3 = logicTimeListenerList[i];
			if (num2 == num3)
			{
				Log.Publish($"[LogicTime]RegisterLogicTimeListener Fail!!! Time Listener Already Exist!!! _timeMs : {_timeMs} _isRevert : {_isRevert}");
			}
			if (num2 < num3)
			{
				logicTimeListenerList.Insert(i, num2);
				return;
			}
		}
		logicTimeListenerList.Add(num2);
	}

	public static TowerStageConfig? GetCurPveTowerStageData(World _world)
	{
		if (!ChecKWorldValid(_world))
		{
			return null;
		}
		if (!CheckGameMode(_world, EGameMode.GM_PVE_POI) && !CheckGameMode(_world, EGameMode.GM_PVE_LITE))
		{
			return null;
		}
		PVEGameFaceDataComponent singletonComponent = _world.GetSingletonComponent<PVEGameFaceDataComponent>(createNew: false);
		if (singletonComponent == null)
		{
			return null;
		}
		if (singletonComponent.Tower2Stages.TryGetValue(singletonComponent.Net_CurTowerID, out var value))
		{
			return value;
		}
		return null;
	}

	public static TowerPOIIDMS? GetCurPveTowerPoiData(World _world)
	{
		if (!ChecKWorldValid(_world))
		{
			return null;
		}
		if (!CheckGameMode(_world, EGameMode.GM_PVE_POI) && !CheckGameMode(_world, EGameMode.GM_PVE_LITE))
		{
			return null;
		}
		PVEGameFaceDataComponent singletonComponent = _world.GetSingletonComponent<PVEGameFaceDataComponent>(createNew: false);
		if (singletonComponent == null)
		{
			return null;
		}
		if (!singletonComponent.Tower2StagePOIs.TryGetValue(singletonComponent.Net_CurTowerID, out List<TowerPOIIDMS> value))
		{
			return null;
		}
		if (singletonComponent.CurTower2POIIndex < 0 || singletonComponent.CurTower2POIIndex >= value.Count)
		{
			return null;
		}
		return value[singletonComponent.CurTower2POIIndex];
	}

	public static int GetLevelDifficultId(World _world)
	{
		if (!ChecKWorldValid(_world))
		{
			return 0;
		}
		return _world.GetSingletonComponent<PVEGameFaceDataComponent>(createNew: false)?.CurrentDifficultLevel ?? 0;
	}

	public static bool CheckInTowerBoss(World _world)
	{
		if (!ChecKWorldValid(_world))
		{
			return false;
		}
		if (CheckGameMode(_world, EGameMode.GM_PVE_POI) && !CheckGameMode(_world, EGameMode.GM_PVE_LITE))
		{
			TowerPOIIDMS? curPveTowerPoiData = GetCurPveTowerPoiData(_world);
			if (!curPveTowerPoiData.HasValue)
			{
				return false;
			}
			if (!curPveTowerPoiData.Value.isSubLastTower)
			{
				return curPveTowerPoiData.Value.isTotalLastTower;
			}
			return true;
		}
		if (CheckGameMode(_world, EGameMode.GM_PVE_Tower))
		{
			return _world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbGameModesConfig.Get((int)GetSceneAndModeId(_world))?.BossFlag ?? false;
		}
		return false;
	}

	public static bool CheckInTowerFinalBoss(World _world)
	{
		if (!ChecKWorldValid(_world))
		{
			return false;
		}
		if (!CheckGameMode(_world, EGameMode.GM_PVE_POI) && !CheckGameMode(_world, EGameMode.GM_PVE_LITE))
		{
			return false;
		}
		TowerPOIIDMS? curPveTowerPoiData = GetCurPveTowerPoiData(_world);
		if (!curPveTowerPoiData.HasValue)
		{
			return false;
		}
		return curPveTowerPoiData.Value.isTotalLastTower;
	}

	public static void AddLogicLevelUnitBindInfo(World _world, int _instanceId, int _groupId, int _indexInGroup, uint _entityId)
	{
		if (ChecKWorldValid(_world))
		{
			LevelUnitBindComponent singletonComponent = _world.GetSingletonComponent<LevelUnitBindComponent>(createNew: false);
			if (singletonComponent != null && singletonComponent.AddUnitLogic(_world, _instanceId, _groupId, _indexInGroup, _entityId))
			{
				_world.GetSingletonEntity().ModifyComponent<LevelUnitBindComponent>(1);
			}
		}
	}

	public static void RemoveLogicLevelUnitBindInfo(World _world, int _instanceId, int _groupId, uint _entityId)
	{
		if (ChecKWorldValid(_world))
		{
			LevelUnitBindComponent singletonComponent = _world.GetSingletonComponent<LevelUnitBindComponent>(createNew: false);
			if (singletonComponent != null && singletonComponent.RemoveUnitLogic(_world, _instanceId, _groupId, _entityId))
			{
				_world.GetSingletonEntity().ModifyComponent<LevelUnitBindComponent>(1);
			}
		}
	}

	public static void RegisterLogicLevelUnitBindInfo(World _world, List<int> _bindInfoList, uint _entityId)
	{
		if (!ChecKWorldValid(_world))
		{
			return;
		}
		LevelUnitBindComponent singletonComponent = _world.GetSingletonComponent<LevelUnitBindComponent>(createNew: false);
		if (singletonComponent == null)
		{
			return;
		}
		for (int i = 0; i < _bindInfoList.Count && i + 2 < _bindInfoList.Count; i += 3)
		{
			int instanceId = _bindInfoList[i];
			int groupId = _bindInfoList[i + 1];
			int indexInGroup = _bindInfoList[i + 2];
			if (singletonComponent.AddUnitLogic(_world, instanceId, groupId, indexInGroup, _entityId))
			{
				_world.GetSingletonEntity().ModifyComponent<LevelUnitBindComponent>(1);
			}
		}
	}

	public static void UnRegisterLogicLevelUnitBindInfo(World _world, uint _entityId)
	{
		if (!ChecKWorldValid(_world))
		{
			return;
		}
		LevelUnitBindComponent singletonComponent = _world.GetSingletonComponent<LevelUnitBindComponent>(createNew: false);
		if (singletonComponent == null)
		{
			return;
		}
		List<int> list = CollectionPool<List<int>, int>.Get();
		singletonComponent.CollectAllLogicBindOfUnit(_world, _entityId, list);
		for (int i = 0; i < list.Count; i += 2)
		{
			int instanceId = list[i];
			int groupId = list[i + 1];
			if (singletonComponent.RemoveUnitLogic(_world, instanceId, groupId, _entityId))
			{
				_world.GetSingletonEntity().ModifyComponent<LevelUnitBindComponent>(1);
			}
		}
		CollectionPool<List<int>, int>.Release(list);
	}

	public static bool HasLogicLevelUnitBindInfo(World world, int instanceId, int groupId, uint entityId)
	{
		if (world == null)
		{
			return false;
		}
		return world.GetSingletonComponent<LevelUnitBindComponent>(createNew: false)?.HasLogicBindOfUnit(world, instanceId, groupId, entityId) ?? false;
	}

	public static void AddTimeCountTips(World _world, uint _tipsId, uint _startFrame, uint _timeMs)
	{
		if (ChecKWorldValid(_world))
		{
			GameFaceTipsDataComponent singletonComponent = _world.GetSingletonComponent<GameFaceTipsDataComponent>();
			singletonComponent.TipsList.Add(_tipsId);
			singletonComponent.TipsList.Add(_startFrame);
			singletonComponent.TipsList.Add(_timeMs);
			_world.GetSingletonEntity().ModifyComponent<GameFaceTipsDataComponent>(1);
		}
	}

	public static void RemoveTimeCountTips(World _world, uint _tipsId)
	{
		if (!ChecKWorldValid(_world))
		{
			return;
		}
		GameFaceTipsDataComponent singletonComponent = _world.GetSingletonComponent<GameFaceTipsDataComponent>(createNew: false);
		if (singletonComponent == null)
		{
			return;
		}
		bool flag = false;
		int num = 0;
		while (num < singletonComponent.TipsList.Count)
		{
			if (_tipsId == singletonComponent.TipsList.get_Item(num))
			{
				for (int i = 0; i < 3; i++)
				{
					singletonComponent.TipsList.RemoveAt(num);
				}
				flag = true;
			}
			else
			{
				num += 3;
			}
		}
		if (flag)
		{
			_world.GetSingletonEntity().ModifyComponent<GameFaceTipsDataComponent>(1);
		}
	}

	public static void AddGlobalPassiveRecord(World _world, ETeam _team, List<int> _passiveGroupList)
	{
		Log.Publish($"[GlobalBd]LevelUtils AddGlobalPassiveRecord _team : {_team} NewBDCount : {_passiveGroupList.Count}");
		if (!ChecKWorldValid(_world) || (_world.IsRunningClient() && !_world.IsStandalone))
		{
			return;
		}
		GameLevelDynamicDataCacheComponent singletonComponent = _world.GetSingletonComponent<GameLevelDynamicDataCacheComponent>(createNew: false);
		if (singletonComponent == null)
		{
			return;
		}
		singletonComponent.AddGlobalPassive(_team, _passiveGroupList);
		Entity[] entities;
		if (ETeam.TeamMonster == _team)
		{
			entities = _world.GetContexts().GetContext<Game>().GetGroup(Matcher<Game>.AllOf<MonsterInfoComponent>().NoneOfTags(17))
				.GetEntities();
			foreach (Entity entity in entities)
			{
				foreach (int _passiveGroup in _passiveGroupList)
				{
					PassiveGroupFromParams passiveGroupFromParams = new PassiveGroupFromParams();
					passiveGroupFromParams.CasterEntityId = entity.ID;
					passiveGroupFromParams.TargetEntityID = entity.ID;
					passiveGroupFromParams.PassiveGroupID = _passiveGroup;
					PassiveGroupFromParams pParams = passiveGroupFromParams;
					PassiveSkillUtils.AddPassiveSkillGroup(_world, pParams);
				}
			}
			return;
		}
		if (_team == ETeam.NoTeam)
		{
			entities = _world.GetContexts().GetContext<Game>().GetGroup(Matcher.AllOfTags(1001))
				.GetEntities();
			foreach (Entity entity2 in entities)
			{
				foreach (int _passiveGroup2 in _passiveGroupList)
				{
					PassiveGroupFromParams passiveGroupFromParams = new PassiveGroupFromParams();
					passiveGroupFromParams.CasterEntityId = entity2.ID;
					passiveGroupFromParams.TargetEntityID = entity2.ID;
					passiveGroupFromParams.PassiveGroupID = _passiveGroup2;
					PassiveGroupFromParams pParams2 = passiveGroupFromParams;
					PassiveSkillUtils.AddPassiveSkillGroup(_world, pParams2);
				}
			}
			return;
		}
		entities = _world.GetContexts().GetContext<Game>().GetGroup(Matcher.AllOfTags(1001))
			.GetEntities();
		foreach (Entity entity3 in entities)
		{
			uint teamGroupId = TeamUtils.GetTeamGroupId(_world, entity3);
			if (_team != (ETeam)teamGroupId)
			{
				continue;
			}
			foreach (int _passiveGroup3 in _passiveGroupList)
			{
				PassiveGroupFromParams passiveGroupFromParams = new PassiveGroupFromParams();
				passiveGroupFromParams.CasterEntityId = entity3.ID;
				passiveGroupFromParams.TargetEntityID = entity3.ID;
				passiveGroupFromParams.PassiveGroupID = _passiveGroup3;
				PassiveGroupFromParams pParams3 = passiveGroupFromParams;
				PassiveSkillUtils.AddPassiveSkillGroup(_world, pParams3);
			}
		}
	}

	public static List<int> GetGlobalPassiveRecordUnsafe(World _world, ETeam _team)
	{
		if (!ChecKWorldValid(_world))
		{
			return null;
		}
		if (_world.IsRunningClient() && !_world.IsStandalone)
		{
			return null;
		}
		return _world.GetSingletonComponent<GameLevelDynamicDataCacheComponent>(createNew: false)?.GetGlobalPassiveUnsafe(_team);
	}

	public static void GetGlobalPassive(World _world, ETeam _team, List<int> _recvList)
	{
		if (ChecKWorldValid(_world) && (!_world.IsRunningClient() || _world.IsStandalone))
		{
			_world.GetSingletonComponent<GameLevelDynamicDataCacheComponent>(createNew: false)?.GetGlobalPassive(_team, _recvList);
		}
	}

	public static bool CheckKCCCollisionVilid(World _world, Entity _moveEntity, Entity _collisionEntity)
	{
		return true;
	}

	public static void InitAllLevelModule(World mWorld)
	{
		GameLevelDynamicDataCacheComponent singletonComponent = mWorld.GetSingletonComponent<GameLevelDynamicDataCacheComponent>();
		singletonComponent.OnReset();
		LevelModuleDataImpl_Ai oneObject = CommonObjectPool.Instance().GetOneObject<LevelModuleDataImpl_Ai>();
		oneObject.Init(mWorld, EModuleCfgType.AI);
		singletonComponent.AddSubModuleImpl(oneObject);
		LevelModuleDataImpl_Interact oneObject2 = CommonObjectPool.Instance().GetOneObject<LevelModuleDataImpl_Interact>();
		oneObject2.Init(mWorld, EModuleCfgType.Interact);
		singletonComponent.AddSubModuleImpl(oneObject2);
		LevelModuleDataImpl_DropItem oneObject3 = CommonObjectPool.Instance().GetOneObject<LevelModuleDataImpl_DropItem>();
		oneObject3.Init(mWorld, EModuleCfgType.Drop);
		singletonComponent.AddSubModuleImpl(oneObject3);
		LevelModuleDataImpl_NavMesh oneObject4 = CommonObjectPool.Instance().GetOneObject<LevelModuleDataImpl_NavMesh>();
		oneObject4.Init(mWorld, EModuleCfgType.NavMeshData);
		singletonComponent.AddSubModuleImpl(oneObject4);
		LevelModuleDataImpl_DriftPlatform oneObject5 = CommonObjectPool.Instance().GetOneObject<LevelModuleDataImpl_DriftPlatform>();
		oneObject5.Init(mWorld, EModuleCfgType.DriftPlatform);
		singletonComponent.AddSubModuleImpl(oneObject5);
	}

	public static void ReCreateLevelModule(World mWorld)
	{
		GetModuleDataImpl<LevelModuleDataImpl_Ai>(mWorld, EModuleCfgType.AI)?.ReGetListPool();
		GetModuleDataImpl<LevelModuleDataImpl_Interact>(mWorld, EModuleCfgType.Interact)?.ReGetListPool();
		GetModuleDataImpl<LevelModuleDataImpl_DropItem>(mWorld, EModuleCfgType.Drop)?.ReGetListPool();
		GetModuleDataImpl<LevelModuleDataImpl_NavMesh>(mWorld, EModuleCfgType.NavMeshData)?.ReGetListPool();
		GetModuleDataImpl<LevelModuleDataImpl_DriftPlatform>(mWorld, EModuleCfgType.DriftPlatform)?.ReGetListPool();
	}

	public static void DestroyAllOfLevelModuleDataImpl(World mWorld, LevelModuleDataImplBase subModuleImpl)
	{
		List<uint> list = CollectionPool<List<uint>, uint>.Get();
		subModuleImpl.GetAllEntityIdSafe(list);
		foreach (uint item in list)
		{
			Entity entity = mWorld.GetEntity(item);
			if (entity != null)
			{
				mWorld.DestroyEntity(entity);
			}
		}
		subModuleImpl.Reset();
		CollectionPool<List<uint>, uint>.Release(list);
	}

	public static void DestroySceneInteractEntity(World mWorld)
	{
		if (mWorld.IsRunningDedicatedServer() || mWorld.IsRunningSimlateDedicatedServer())
		{
			LevelModuleDataImpl_Interact moduleDataImpl = GetModuleDataImpl<LevelModuleDataImpl_Interact>(mWorld, EModuleCfgType.Interact);
			if (moduleDataImpl != null)
			{
				DestroyAllOfLevelModuleDataImpl(mWorld, moduleDataImpl);
			}
		}
	}

	public static void DestroySceneDriftPlatformEntity(World mWorld)
	{
		if (mWorld.IsRunningDedicatedServer() || mWorld.IsRunningSimlateDedicatedServer())
		{
			LevelModuleDataImpl_DriftPlatform moduleDataImpl = GetModuleDataImpl<LevelModuleDataImpl_DriftPlatform>(mWorld, EModuleCfgType.DriftPlatform);
			if (moduleDataImpl != null)
			{
				DestroyAllOfLevelModuleDataImpl(mWorld, moduleDataImpl);
			}
		}
	}

	public static void DestroySceneCompositeOrganEntity(World mWorld)
	{
		if (!mWorld.IsRunningDedicatedServer() && !mWorld.IsRunningSimlateDedicatedServer())
		{
			return;
		}
		IAllOfMatcher matcher = Matcher.AllOfTags(1019);
		Entity[] entities = mWorld.GetContexts().GetContext<Game>().GetGroup(matcher)
			.GetEntities();
		List<Entity> list = CollectionPool<List<Entity>, Entity>.Get();
		Entity[] array = entities;
		foreach (Entity item in array)
		{
			list.Add(item);
		}
		foreach (Entity item2 in list)
		{
			mWorld.DestroyEntity(item2);
		}
		CollectionPool<List<Entity>, Entity>.Release(list);
	}

	public static void DestroySceneDropItemEntity(World mWorld)
	{
		if (!mWorld.IsRunningDedicatedServer() && !mWorld.IsRunningSimlateDedicatedServer())
		{
			return;
		}
		IAllOfMatcher matcher = Matcher.AllOf(ComponentIndex<Game, DropItemDataComponent>.value, ComponentIndex<Game, DropItemNetDataComponent>.value);
		Entity[] entities = mWorld.GetContexts().GetContext<Game>().GetEntities(matcher);
		List<Entity> list = CollectionPool<List<Entity>, Entity>.Get();
		Entity[] array = entities;
		foreach (Entity item in array)
		{
			list.Add(item);
		}
		foreach (Entity item2 in list)
		{
			DropItemUtils.UnmarkDropEntityId(item2.ID);
			mWorld.DestroyEntity(item2);
		}
		CollectionPool<List<Entity>, Entity>.Release(list);
		GetModuleDataImpl<LevelModuleDataImpl_DropItem>(mWorld, EModuleCfgType.Drop).Reset();
	}

	public static void DestroySceneMonsterEntity(World mWorld)
	{
		if (!mWorld.IsRunningDedicatedServer() && !mWorld.IsRunningSimlateDedicatedServer())
		{
			return;
		}
		LevelModuleDataImpl_Ai moduleDataImpl = GetModuleDataImpl<LevelModuleDataImpl_Ai>(mWorld, EModuleCfgType.AI);
		if (moduleDataImpl == null)
		{
			return;
		}
		List<uint> allMonsterEntityIDS = moduleDataImpl.AllMonsterEntityIDS;
		if (allMonsterEntityIDS == null)
		{
			moduleDataImpl.Reset();
			return;
		}
		for (int num = allMonsterEntityIDS.Count - 1; num >= 0; num--)
		{
			uint id = allMonsterEntityIDS[num];
			Entity entity = mWorld.GetEntity(id);
			if (entity != null)
			{
				mWorld.DestroyEntity(entity);
			}
		}
		moduleDataImpl.Reset();
	}

	public static void ClearSingletonComponentsBeforeSwitchPOI(World mWorld)
	{
		PVEGameFaceDataComponent singletonComponent = mWorld.GetSingletonComponent<PVEGameFaceDataComponent>(createNew: false);
		if (singletonComponent != null)
		{
			singletonComponent.AllPlayerDeadTime = -1f;
			singletonComponent.GiveUpRescueNum.Clear();
		}
		LevelMissionComponent singletonComponent2 = mWorld.GetSingletonComponent<LevelMissionComponent>(createNew: false);
		if (singletonComponent2 != null)
		{
			singletonComponent2.OnReset();
			mWorld.GetSingletonEntity().ModifyComponent<LevelMissionComponent>(1);
		}
		mWorld.GetSingletonComponent<LevelMissionGroupComponent>(createNew: false)?.OnReset();
		mWorld.GetService<IAirBoxService>("AirBoxService")?.CloseAll(mWorld);
		mWorld.GetSingletonComponent<GameFaceDataComponent>(createNew: false)?.ResetOnSwitchPOI();
	}

	public static void ClearPlayerComponentsBeforeSwitchPOI(World mWorld)
	{
		IMatcher allPawnNotOBMatcher = CommonMatcher.AllPawnNotOBMatcher;
		Entity[] entities = mWorld.GetContexts().GetContext<Game>().GetGroup(allPawnNotOBMatcher)
			.GetEntities();
		foreach (Entity entity in entities)
		{
			TrackingUtils.TryMarkBHPvERoomOut(mWorld, entity);
			entity.GetComponent<PlayerBDDataComponent, Game>()?.ClearOnPOIChange();
		}
	}

	public static void ClearRolesComponentsBeforeSwitchPOI(World mWorld)
	{
		PawnUtil.RoleSwitchPOIBefore(mWorld);
		IAllOfMatcher matcher = Matcher.AllOfTags(1001);
		Entity[] entities = mWorld.GetContexts().GetContext<Game>().GetGroup(matcher)
			.GetEntities();
		foreach (Entity entity in entities)
		{
			PendingTeleportComponent component = entity.GetComponent<PendingTeleportComponent>();
			if (component != null)
			{
				component.TeleportEndCommandFrame = mWorld.CommandFrame;
			}
			if (entity.HasComponent<PendingRespawnComponent, Game>())
			{
				entity.RemoveComponent<PendingRespawnComponent, Game>(1);
			}
			if (entity.HasComponent<PlayerWaitRespawnComponent, Game>())
			{
				entity.RemoveComponent<PlayerWaitRespawnComponent, Game>(1);
			}
		}
	}

	public static void DestroySceneAoeEntity(World mWorld)
	{
		IMatcher matcher = Matcher.AllOfTags(1005);
		Entity[] entities = mWorld.GetContexts().GetContext<Game>().GetEntities(matcher);
		AllAoeDataComponent singletonComponent = mWorld.GetSingletonComponent<AllAoeDataComponent>();
		for (int num = entities.Length - 1; num >= 0; num--)
		{
			AoeDataInfo aoeDataInfoWithEntity = singletonComponent.GetAoeDataInfoWithEntity(entities[num].ID);
			if (singletonComponent.GetAoeModelInfoWithEntity(entities[num].ID).bIsDestroyWhenPoiJump)
			{
				aoeDataInfoWithEntity.bIsNeedForceRemove = true;
			}
		}
	}

	public static void DestroySceneObstacleItemEntity(World mWorld)
	{
		IMatcher matcher = Matcher.AllOfTags(1023);
		Entity[] entities = mWorld.GetContexts().GetContext<Game>().GetEntities(matcher);
		AllObstacleItemDataComponent singletonComponent = mWorld.GetSingletonComponent<AllObstacleItemDataComponent>();
		for (int num = entities.Length - 1; num >= 0; num--)
		{
			singletonComponent.GetObstacleItemDataInfoWithEntity(entities[num].ID).bIsNeedForceRemove = true;
		}
	}

	public static void StopFlowTick(World mWorld)
	{
		mWorld.GetService<IMessageSystem>("MessageService").DoBroadCast(3006u, EFlowControllerType.All, arg2: false);
	}

	public static void SetIsFightingDragon(World mWorld, bool value)
	{
		Log.Publish("SetIsFightingBoss " + value);
		if (mWorld.IsRunningDedicatedServer() || mWorld.IsRunningSimlateDedicatedServer())
		{
			LevelModuleDataImpl_Ai moduleDataImpl = GetModuleDataImpl<LevelModuleDataImpl_Ai>(mWorld, EModuleCfgType.AI);
			if (moduleDataImpl != null)
			{
				moduleDataImpl.IsFightingBoss = value;
			}
		}
	}

	public static bool IsFightingDragon(World mWorld)
	{
		if (mWorld.IsRunningDedicatedServer() || mWorld.IsRunningSimlateDedicatedServer())
		{
			return GetModuleDataImpl<LevelModuleDataImpl_Ai>(mWorld, EModuleCfgType.AI)?.IsFightingBoss ?? false;
		}
		return false;
	}

	public static bool HasDragonCanFight(World mWorld)
	{
		if (mWorld.IsRunningDedicatedServer() || mWorld.IsRunningSimlateDedicatedServer())
		{
			LevelModuleDataImpl_Ai moduleDataImpl = GetModuleDataImpl<LevelModuleDataImpl_Ai>(mWorld, EModuleCfgType.AI);
			if (moduleDataImpl == null)
			{
				return false;
			}
			if (!moduleDataImpl.LittleBossAlreadySpawn || moduleDataImpl.LittleBossAlreadyDead)
			{
				if (moduleDataImpl.BigBossAlreadySpawn)
				{
					return !moduleDataImpl.BigBossAlreadyDead;
				}
				return false;
			}
			return true;
		}
		return false;
	}
}
