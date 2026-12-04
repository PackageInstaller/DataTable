#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;

namespace CustomGamePlay;

[Singleton]
[Replication(EReplicationComponentType.AuthorityState, EReplicationCondition.AlwaysRep, true)]
public class GameFaceDataComponent : BaseComponent
{
	[DontSerialize]
	private GameFaceDataComponent_Net_BattleMapID_OnRepNotify _OnRep_Net_BattleMapID;

	[DontSerialize]
	private GameFaceDataComponent_Net_ExtendModeID_OnRepNotify _OnRep_Net_ExtendModeID;

	[DontSerialize]
	private GameFaceDataComponent_Net_MapGroupID_OnRepNotify _OnRep_Net_MapGroupID;

	[DontSerialize]
	private GameFaceDataComponent_CurLevelState_OnRepNotify _OnRep_CurLevelState;

	[DontSerialize]
	private GameFaceDataComponent_CurActionState_OnRepNotify _OnRep_CurActionState;

	[DontSerialize]
	private GameFaceDataComponent_LevelStateChangeFrame_OnRepNotify _OnRep_LevelStateChangeFrame;

	[ValueChangeNotify]
	public uint Net_BattleMapID;

	public int Net_SceneId;

	public int Net_ModeId;

	[ValueChangeNotify]
	public uint Net_ExtendModeID;

	[ValueChangeNotify]
	public int Net_MapGroupID;

	[ValueChangeNotify]
	public LevelState CurLevelState;

	[ValueChangeNotify]
	public EGameResultPendState CurActionState;

	[DontSerialize]
	public LevelState PreLevelState;

	[ValueChangeNotify]
	public uint LevelStateChangeFrame;

	[DontSerialize]
	private LevelState _willSetNextLevelState;

	public VersionList<uint> playerIDChoosedBossCard = new VersionList<uint>();

	public float SurrenderOpenTime;

	public float SurrenderCdEndTime;

	[DontSerialize]
	public List<IAOETriggerHitDuration> IAOETriggerHitDurations = new List<IAOETriggerHitDuration>();

	[DontSerialize]
	public List<AOEFromParams> IAOETriggerHitDurationParams = new List<AOEFromParams>();

	[DontSerialize]
	public EGameResultPendState GMSetGameResult;

	[DontSerialize]
	public uint GMSetGameResultParam;

	[DontSerialize]
	public EGameResultPendState GMSetRoundResult;

	[DontSerialize]
	public uint GMSetRoundResultParam;

	[DontSerialize]
	public bool GMSetTimeOver;

	[DontSerialize]
	public bool GMSetTimeStop;

	[DontSerialize]
	public DSLaunchData DSLaunchData;

	[DontSerialize]
	public BaseGameFace mGameFace;

	[DontSerialize]
	public bool isResetInConnected;

	[DontSerialize]
	public uint SameTriggerTimes;

	[DontSerialize]
	public HashSet<uint> ClientCallBackSet = new HashSet<uint>();

	[DontSerialize]
	public int Net_PVETowerFloorID;

	[DontSerialize]
	public int Net_PVEMemberCount;

	[DontSerialize]
	public bool AiTickStop;

	[DontSerialize]
	public HashSet<uint> ClientRecord = new HashSet<uint>();

	[DontSerialize]
	public uint Tmp_SceneAndModeId;

	[DontSerialize]
	public int Tmp_SceneId;

	[DontSerialize]
	public int Tmp_ModeId;

	[DontSerialize]
	public uint Tmp_ExtendId;

	[DontSerialize]
	public List<int> LogicTimeListenerList = new List<int>();

	[DontSerialize]
	public Dictionary<int, int> AwardedCommunityItemDic = new Dictionary<int, int>();

	[DontSerialize]
	private Dictionary<uint, Dictionary<int, int>> mRecordItemDic = new Dictionary<uint, Dictionary<int, int>>();

	[DontSerialize]
	private HashSet<uint> mRecordItemFinishPlayerSet = new HashSet<uint>();

	[DontSerialize]
	public HashSet<uint> DirectionGuideSet = new HashSet<uint>();

	[DontSerialize]
	public bool bNeedPlayTimeline;

	[DontSerialize]
	public int TimelineInstanceId;

	[DontSerialize]
	public int CurPlayingTimeLineId;

	[DontSerialize]
	public float TimelineWaitTime;

	[DontSerialize]
	public List<uint> HealedRoleEntityIdList = new List<uint>();

	[DontSerialize]
	public List<RoleKillAssistPassiveTriggerData> roleKillPassiveTriggerDataList = new List<RoleKillAssistPassiveTriggerData>();

	public GameFaceDataComponent_Net_BattleMapID_OnRepNotify OnRep_Net_BattleMapID
	{
		get
		{
			if (_OnRep_Net_BattleMapID == null)
			{
				_OnRep_Net_BattleMapID = new GameFaceDataComponent_Net_BattleMapID_OnRepNotify();
			}
			return _OnRep_Net_BattleMapID;
		}
	}

	public bool Has_OnRep_Net_BattleMapID => _OnRep_Net_BattleMapID != null;

	public GameFaceDataComponent_Net_ExtendModeID_OnRepNotify OnRep_Net_ExtendModeID
	{
		get
		{
			if (_OnRep_Net_ExtendModeID == null)
			{
				_OnRep_Net_ExtendModeID = new GameFaceDataComponent_Net_ExtendModeID_OnRepNotify();
			}
			return _OnRep_Net_ExtendModeID;
		}
	}

	public bool Has_OnRep_Net_ExtendModeID => _OnRep_Net_ExtendModeID != null;

	public GameFaceDataComponent_Net_MapGroupID_OnRepNotify OnRep_Net_MapGroupID
	{
		get
		{
			if (_OnRep_Net_MapGroupID == null)
			{
				_OnRep_Net_MapGroupID = new GameFaceDataComponent_Net_MapGroupID_OnRepNotify();
			}
			return _OnRep_Net_MapGroupID;
		}
	}

	public bool Has_OnRep_Net_MapGroupID => _OnRep_Net_MapGroupID != null;

	public GameFaceDataComponent_CurLevelState_OnRepNotify OnRep_CurLevelState
	{
		get
		{
			if (_OnRep_CurLevelState == null)
			{
				_OnRep_CurLevelState = new GameFaceDataComponent_CurLevelState_OnRepNotify();
			}
			return _OnRep_CurLevelState;
		}
	}

	public bool Has_OnRep_CurLevelState => _OnRep_CurLevelState != null;

	public GameFaceDataComponent_CurActionState_OnRepNotify OnRep_CurActionState
	{
		get
		{
			if (_OnRep_CurActionState == null)
			{
				_OnRep_CurActionState = new GameFaceDataComponent_CurActionState_OnRepNotify();
			}
			return _OnRep_CurActionState;
		}
	}

	public bool Has_OnRep_CurActionState => _OnRep_CurActionState != null;

	public GameFaceDataComponent_LevelStateChangeFrame_OnRepNotify OnRep_LevelStateChangeFrame
	{
		get
		{
			if (_OnRep_LevelStateChangeFrame == null)
			{
				_OnRep_LevelStateChangeFrame = new GameFaceDataComponent_LevelStateChangeFrame_OnRepNotify();
			}
			return _OnRep_LevelStateChangeFrame;
		}
	}

	public bool Has_OnRep_LevelStateChangeFrame => _OnRep_LevelStateChangeFrame != null;

	public LevelState willSetNextLevelState
	{
		get
		{
			return _willSetNextLevelState;
		}
		set
		{
			_willSetNextLevelState = value;
		}
	}

	public void SetAndSimulateOnRepNet_BattleMapID(World world, uint newValue)
	{
		OnRep_Net_BattleMapID.SaveOldValueParam(Net_BattleMapID);
		OnRep_Net_BattleMapID.SaveNewValueParam(newValue);
		Net_BattleMapID = newValue;
		world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(OnRep_Net_BattleMapID);
	}

	public void SetAndSimulateOnRepNet_ExtendModeID(World world, uint newValue)
	{
		OnRep_Net_ExtendModeID.SaveOldValueParam(Net_ExtendModeID);
		OnRep_Net_ExtendModeID.SaveNewValueParam(newValue);
		Net_ExtendModeID = newValue;
		world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(OnRep_Net_ExtendModeID);
	}

	public void SetAndSimulateOnRepNet_MapGroupID(World world, int newValue)
	{
		OnRep_Net_MapGroupID.SaveOldValueParam(Net_MapGroupID);
		OnRep_Net_MapGroupID.SaveNewValueParam(newValue);
		Net_MapGroupID = newValue;
		world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(OnRep_Net_MapGroupID);
	}

	public void SetAndSimulateOnRepCurLevelState(World world, LevelState newValue)
	{
		OnRep_CurLevelState.SaveOldValueParam(CurLevelState);
		OnRep_CurLevelState.SaveNewValueParam(newValue);
		CurLevelState = newValue;
		world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(OnRep_CurLevelState);
	}

	public void SetAndSimulateOnRepCurActionState(World world, EGameResultPendState newValue)
	{
		OnRep_CurActionState.SaveOldValueParam(CurActionState);
		OnRep_CurActionState.SaveNewValueParam(newValue);
		CurActionState = newValue;
		world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(OnRep_CurActionState);
	}

	public void SetAndSimulateOnRepLevelStateChangeFrame(World world, uint newValue)
	{
		OnRep_LevelStateChangeFrame.SaveOldValueParam(LevelStateChangeFrame);
		OnRep_LevelStateChangeFrame.SaveNewValueParam(newValue);
		LevelStateChangeFrame = newValue;
		world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(OnRep_LevelStateChangeFrame);
	}

	protected override void OnPartialReset()
	{
		_OnRep_Net_BattleMapID?.Reset();
		_OnRep_Net_ExtendModeID?.Reset();
		_OnRep_Net_MapGroupID?.Reset();
		_OnRep_CurLevelState?.Reset();
		_OnRep_CurActionState?.Reset();
		_OnRep_LevelStateChangeFrame?.Reset();
	}

	public override void ResetInConnected()
	{
		Log.Publish("[Connected]:GameFaceDataComponent ResetInConnected");
		base.ResetInConnected();
		OnReset();
	}

	public override void OnReset()
	{
		DSLaunchData = null;
		PreLevelState = LevelState.None;
		willSetNextLevelState = LevelState.None;
		CurLevelState = LevelState.None;
		CurActionState = EGameResultPendState.None;
		GMSetGameResult = EGameResultPendState.None;
		GMSetGameResultParam = 0u;
		GMSetRoundResult = EGameResultPendState.None;
		GMSetRoundResultParam = 0u;
		Net_BattleMapID = 0u;
		Net_SceneId = 0;
		Net_ModeId = 0;
		AiTickStop = false;
		GMSetTimeOver = false;
		GMSetTimeStop = false;
		ClientCallBackSet.Clear();
		LogicTimeListenerList.Clear();
		AwardedCommunityItemDic.Clear();
		mRecordItemDic.Clear();
		mRecordItemFinishPlayerSet.Clear();
		HealedRoleEntityIdList.Clear();
		roleKillPassiveTriggerDataList.Clear();
		isResetInConnected = true;
	}

	public void ResetOnSwitchPOI()
	{
		mRecordItemDic.Clear();
		AwardedCommunityItemDic.Clear();
		GMSetGameResult = EGameResultPendState.None;
		GMSetGameResultParam = 0u;
		GMSetRoundResult = EGameResultPendState.None;
		GMSetRoundResultParam = 0u;
		DirectionGuideSet.Clear();
		GMSetTimeOver = false;
		GMSetTimeStop = false;
	}

	public void ClearOnReInitialize()
	{
		playerIDChoosedBossCard.Clear();
	}

	public void AddRecordItem(uint _teamId, int _itemId, int _itemNum)
	{
		if (!mRecordItemDic.TryGetValue(_teamId, out Dictionary<int, int> value))
		{
			value = new Dictionary<int, int>();
			mRecordItemDic.Add(_teamId, value);
		}
		if (!value.TryGetValue(_itemId, out var value2))
		{
			value.Add(_itemId, math.max(_itemNum, 0));
		}
		else
		{
			value[_itemId] = math.max(_itemNum + value2, 0);
		}
	}

	public Dictionary<int, int> GetRecordItem(uint _playerId, uint _playerEntityId, uint _teamId)
	{
		if (!mRecordItemFinishPlayerSet.Add(_playerId))
		{
			Log.Publish($"[Item][PlayerCoinScore]GameFaceDataCom GetRecordItem Fail!!! Player Has Already Finished RecordItem!!! PlayerEntity : 【{_playerEntityId}】 PlayerId : 【{_playerId}】");
			return null;
		}
		if (!mRecordItemDic.TryGetValue(_teamId, out Dictionary<int, int> value))
		{
			return null;
		}
		return value;
	}
}
