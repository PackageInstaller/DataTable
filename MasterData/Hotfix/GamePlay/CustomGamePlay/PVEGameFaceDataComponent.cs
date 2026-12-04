using System.Collections.Generic;
using CSnap.Core;

namespace CustomGamePlay;

[Singleton]
[Replication(EReplicationComponentType.AuthorityState, EReplicationCondition.AlwaysRep, true)]
public class PVEGameFaceDataComponent : BaseComponent
{
	[DontSerialize]
	private PVEGameFaceDataComponent_BossProgress_OnRepNotify _OnRep_BossProgress;

	[DontSerialize]
	private PVEGameFaceDataComponent_TimeCapsule_OnRepNotify _OnRep_TimeCapsule;

	[DontSerialize]
	private PVEGameFaceDataComponent_AllPlayerDeadTime_OnRepNotify _OnRep_AllPlayerDeadTime;

	[DontSerialize]
	private PVEGameFaceDataComponent_Net_CurTowerPOIGroupID_OnRepNotify _OnRep_Net_CurTowerPOIGroupID;

	[DontSerialize]
	private PVEGameFaceDataComponent_VoteRecord_OnRepNotify _OnRep_VoteRecord;

	[DontSerialize]
	private PVEGameFaceDataComponent_Net_CurTowerID_OnRepNotify _OnRep_Net_CurTowerID;

	[DontSerialize]
	public int AllMemberCount = -1;

	[DontSerialize]
	public int BotCount;

	[DontSerialize]
	public int CurrentDifficultLevel = -1;

	[ValueChangeNotify]
	public float BossProgress;

	[ValueChangeNotify]
	public int TimeCapsule;

	public uint LevelStageEnterFrame;

	public float LevelStageTotalTime;

	public float LevelStageTotalTimeExtend;

	public bool TimeOutSuccess;

	[ValueChangeNotify]
	public float AllPlayerDeadTime = -1f;

	[ValueChangeNotify]
	public int Net_CurTowerPOIGroupID;

	[ValueChangeNotify]
	public VersionList<long> VoteRecord = new VersionList<long>();

	[DontSerialize]
	public EPveSuccessType SuccessType = EPveSuccessType.AllMissionClear;

	[DontSerialize]
	public long TargetSuccessStep = long.MaxValue;

	[DontSerialize]
	public long CurSuccessStep;

	[DontSerialize]
	public EGameResultPendState SetResult;

	[DontSerialize]
	public float LastJammingTime = -1f;

	public int CurPoiIndex;

	[DontSerialize]
	public int LocalPoiIndex = -1;

	[DontSerialize]
	public List<int> PoiIdList = new List<int>();

	[DontSerialize]
	public List<int> PoiExtendIdList = new List<int>();

	[DontSerialize]
	public float LastAddBossProgressTime = -1f;

	[DontSerialize]
	public List<int> BossProgressListenerList = new List<int>();

	public int CurTower2POIIndex;

	public int CurTower2StageIndex;

	[ValueChangeNotify]
	public int Net_CurTowerID;

	[DontSerialize]
	public Dictionary<int, List<TowerPOIIDMS>> Tower2StagePOIs = new Dictionary<int, List<TowerPOIIDMS>>();

	[DontSerialize]
	public Dictionary<int, TowerStageConfig> Tower2Stages = new Dictionary<int, TowerStageConfig>();

	[DontSerialize]
	public HashSet<uint> GiveUpRescueNum = new HashSet<uint>();

	public PVEGameFaceDataComponent_BossProgress_OnRepNotify OnRep_BossProgress
	{
		get
		{
			if (_OnRep_BossProgress == null)
			{
				_OnRep_BossProgress = new PVEGameFaceDataComponent_BossProgress_OnRepNotify();
			}
			return _OnRep_BossProgress;
		}
	}

	public bool Has_OnRep_BossProgress => _OnRep_BossProgress != null;

	public PVEGameFaceDataComponent_TimeCapsule_OnRepNotify OnRep_TimeCapsule
	{
		get
		{
			if (_OnRep_TimeCapsule == null)
			{
				_OnRep_TimeCapsule = new PVEGameFaceDataComponent_TimeCapsule_OnRepNotify();
			}
			return _OnRep_TimeCapsule;
		}
	}

	public bool Has_OnRep_TimeCapsule => _OnRep_TimeCapsule != null;

	public PVEGameFaceDataComponent_AllPlayerDeadTime_OnRepNotify OnRep_AllPlayerDeadTime
	{
		get
		{
			if (_OnRep_AllPlayerDeadTime == null)
			{
				_OnRep_AllPlayerDeadTime = new PVEGameFaceDataComponent_AllPlayerDeadTime_OnRepNotify();
			}
			return _OnRep_AllPlayerDeadTime;
		}
	}

	public bool Has_OnRep_AllPlayerDeadTime => _OnRep_AllPlayerDeadTime != null;

	public PVEGameFaceDataComponent_Net_CurTowerPOIGroupID_OnRepNotify OnRep_Net_CurTowerPOIGroupID
	{
		get
		{
			if (_OnRep_Net_CurTowerPOIGroupID == null)
			{
				_OnRep_Net_CurTowerPOIGroupID = new PVEGameFaceDataComponent_Net_CurTowerPOIGroupID_OnRepNotify();
			}
			return _OnRep_Net_CurTowerPOIGroupID;
		}
	}

	public bool Has_OnRep_Net_CurTowerPOIGroupID => _OnRep_Net_CurTowerPOIGroupID != null;

	public PVEGameFaceDataComponent_VoteRecord_OnRepNotify OnRep_VoteRecord
	{
		get
		{
			if (_OnRep_VoteRecord == null)
			{
				_OnRep_VoteRecord = new PVEGameFaceDataComponent_VoteRecord_OnRepNotify();
			}
			return _OnRep_VoteRecord;
		}
	}

	public bool Has_OnRep_VoteRecord => _OnRep_VoteRecord != null;

	public PVEGameFaceDataComponent_Net_CurTowerID_OnRepNotify OnRep_Net_CurTowerID
	{
		get
		{
			if (_OnRep_Net_CurTowerID == null)
			{
				_OnRep_Net_CurTowerID = new PVEGameFaceDataComponent_Net_CurTowerID_OnRepNotify();
			}
			return _OnRep_Net_CurTowerID;
		}
	}

	public bool Has_OnRep_Net_CurTowerID => _OnRep_Net_CurTowerID != null;

	public void SetAndSimulateOnRepBossProgress(World world, float newValue)
	{
		OnRep_BossProgress.SaveOldValueParam(BossProgress);
		OnRep_BossProgress.SaveNewValueParam(newValue);
		BossProgress = newValue;
		world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(OnRep_BossProgress);
	}

	public void SetAndSimulateOnRepTimeCapsule(World world, int newValue)
	{
		OnRep_TimeCapsule.SaveOldValueParam(TimeCapsule);
		OnRep_TimeCapsule.SaveNewValueParam(newValue);
		TimeCapsule = newValue;
		world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(OnRep_TimeCapsule);
	}

	public void SetAndSimulateOnRepAllPlayerDeadTime(World world, float newValue)
	{
		OnRep_AllPlayerDeadTime.SaveOldValueParam(AllPlayerDeadTime);
		OnRep_AllPlayerDeadTime.SaveNewValueParam(newValue);
		AllPlayerDeadTime = newValue;
		world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(OnRep_AllPlayerDeadTime);
	}

	public void SetAndSimulateOnRepNet_CurTowerPOIGroupID(World world, int newValue)
	{
		OnRep_Net_CurTowerPOIGroupID.SaveOldValueParam(Net_CurTowerPOIGroupID);
		OnRep_Net_CurTowerPOIGroupID.SaveNewValueParam(newValue);
		Net_CurTowerPOIGroupID = newValue;
		world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(OnRep_Net_CurTowerPOIGroupID);
	}

	public void SetAndSimulateOnRepVoteRecord(World world, VersionList<long> newValue)
	{
		OnRep_VoteRecord.SaveOldValueParam(VoteRecord);
		OnRep_VoteRecord.SaveNewValueParam(newValue);
		VoteRecord = newValue;
		world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(OnRep_VoteRecord);
	}

	public void SetAndSimulateOnRepNet_CurTowerID(World world, int newValue)
	{
		OnRep_Net_CurTowerID.SaveOldValueParam(Net_CurTowerID);
		OnRep_Net_CurTowerID.SaveNewValueParam(newValue);
		Net_CurTowerID = newValue;
		world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(OnRep_Net_CurTowerID);
	}

	protected override void OnPartialReset()
	{
		_OnRep_BossProgress?.Reset();
		_OnRep_TimeCapsule?.Reset();
		_OnRep_AllPlayerDeadTime?.Reset();
		_OnRep_Net_CurTowerPOIGroupID?.Reset();
		_OnRep_VoteRecord?.Reset();
		_OnRep_Net_CurTowerID?.Reset();
	}

	public override void ResetInConnected()
	{
		base.ResetInConnected();
		OnReset();
	}

	public override void OnReset()
	{
		LastAddBossProgressTime = -1f;
		SuccessType = EPveSuccessType.AllMissionClear;
		TargetSuccessStep = long.MaxValue;
		CurSuccessStep = 0L;
		AllPlayerDeadTime = -1f;
		SetResult = EGameResultPendState.None;
		VoteRecord.Clear();
		AllMemberCount = 0;
		CurrentDifficultLevel = -1;
		LastJammingTime = -1f;
	}
}
