#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using Entitas;

namespace CustomGamePlay;

[Game]
[Replication(EReplicationComponentType.AutonomousState, EReplicationCondition.AlwaysRep, true)]
[ComponentTypeQualifiers(EComponentTypeQualifiers.UseDirtyInfoFromEntityManager)]
public class MoveRoadTargetComponent : BaseComponent
{
	[DontSerialize]
	private bool mForward;

	[DontSerialize]
	private float mWaitTime;

	[DontSerialize]
	private float mCurTransTime;

	[DontSerialize]
	private float3 mCurVel;

	[DontSerialize]
	private int mFromIndex;

	[DontSerialize]
	private int mToIndex;

	[DontSerialize]
	private bool mArraveDestroy;

	[DontSerialize]
	private EMoveRoadTargetState mState = EMoveRoadTargetState.UnInitialized;

	[DontSerialize]
	private float FirstDelayTime;

	[DontSerialize]
	private float LastDelayTime;

	[DontSerialize]
	private float MidWayDelayTime;

	[DontSerialize]
	private float TransCostTime;

	[DontSerialize]
	private float TransCostTimeInterval;

	[DontSerialize]
	private EDriftPlatformRoadMoveType MoveType;

	[DontSerialize]
	private List<MoveRoadTargetData> mAllRoadTargetList = new List<MoveRoadTargetData>();

	[DontSerialize]
	private List<MoveRoadTargetData> RoadTargetList = new List<MoveRoadTargetData>();

	[DontSerialize]
	private CombatActorDriftPlatform mCombatActor;

	public bool Active;

	public float3 StartPos;

	public float3 TargetPos;

	public float3 CurVel;

	public float MoveStartTime;

	public float MoveTotalTime;

	public float MoveStopTime;

	[DontSerialize]
	public float ClientConsumedTime;

	public void Init(CombatActorDriftPlatform _combatActor, in DriftPlatformSpawnInfo _spawnInfo)
	{
		mCombatActor = _combatActor;
		mForward = true;
		Active = false;
		MoveStartTime = 0f;
		ClientConsumedTime = 0f;
		MoveStopTime = -1f;
		MoveType = _spawnInfo.RoadMoveType;
		FirstDelayTime = _spawnInfo.FirstDelayTime;
		MidWayDelayTime = _spawnInfo.MidwayDelayTime;
		LastDelayTime = _spawnInfo.LastDelayTime;
		TransCostTime = _spawnInfo.TransCostTime;
		TransCostTimeInterval = 1f / _spawnInfo.TransCostTime;
		if (InitAllRoadTargets(in _spawnInfo))
		{
			mState = EMoveRoadTargetState.DeActive;
		}
		else
		{
			mState = EMoveRoadTargetState.UnInitialized;
		}
	}

	public override void OnReset()
	{
		RoadTargetList.Clear();
		ClearAllRoadTargetList();
		Active = false;
		mState = EMoveRoadTargetState.UnInitialized;
		mCombatActor = null;
	}

	private void ClearAllRoadTargetList()
	{
		for (int i = 0; i < mAllRoadTargetList.Count; i++)
		{
			MoveRoadTargetData obj = mAllRoadTargetList[i];
			CommonObjectPool.Instance().RecycleToPool(ref obj);
		}
		mAllRoadTargetList.Clear();
	}

	private bool InitAllRoadTargets(in DriftPlatformSpawnInfo _spawnInfo)
	{
		for (int i = 0; i < _spawnInfo.RoadTargets.Count; i++)
		{
			EMoveRoadTargetType pointType = EMoveRoadTargetType.MidWayPoint;
			if (i == 0)
			{
				pointType = EMoveRoadTargetType.StartPoint;
			}
			else if (i == _spawnInfo.RoadTargets.Count - 1)
			{
				pointType = EMoveRoadTargetType.EndPoint;
			}
			MoveRoadTargetData item = PopRoadTargetData(i + 1, pointType, _spawnInfo.RoadTargets[i]);
			mAllRoadTargetList.Add(item);
		}
		if (mAllRoadTargetList.Count < 2)
		{
			Log.Error($"[DriftPlatform]InitAllRoadTargets Error!!! RoadTargets Count Smaller Than 2!!! EventName : {_spawnInfo.EventName} InstanceId : {_spawnInfo.InstanceId} Count : {mAllRoadTargetList.Count}");
			return false;
		}
		return true;
	}

	public void Start(World _world)
	{
		if (!CheckState(EMoveRoadTargetState.DeActive))
		{
			Log.Error($"[DriftPlatform]Start Error!!! State Not Fit!!! CurState : {mState}");
			return;
		}
		TryInitCurMoveRoadTargetList(null);
		DoArrivalTarget(_world, _isStartUp: true);
		Active = true;
		mCombatActor.CloseDoor();
	}

	public void StartWithTargetList(World _world, List<int> _targetIndexList)
	{
		if (!CheckState(EMoveRoadTargetState.DeActive))
		{
			Log.Error($"[DriftPlatform]Start Error!!! State Not Fit!!! CurState : {mState}");
		}
		else if (_targetIndexList == null || _targetIndexList.Count < 2)
		{
			Log.Error("[DriftPlatform]StartSpecificTargets Error!!! TargetIndexList is Null or Count Smaller Than 2!!!");
		}
		else if (TryInitCurMoveRoadTargetList(_targetIndexList))
		{
			DoArrivalTarget(_world, _isStartUp: true);
			Active = true;
			mCombatActor.CloseDoor();
		}
	}

	private bool TryInitCurMoveRoadTargetList(List<int> _targetIndexList)
	{
		RoadTargetList.Clear();
		int count = mAllRoadTargetList.Count;
		if (_targetIndexList == null)
		{
			for (int i = 0; i < count; i++)
			{
				MoveRoadTargetData moveRoadTargetData = mAllRoadTargetList[i];
				moveRoadTargetData.CurrentIndex = i + 1;
				moveRoadTargetData.CurrentRoadTargetType = CalcRoadTargetType(i, count);
				RoadTargetList.Add(moveRoadTargetData);
			}
			return true;
		}
		count = _targetIndexList.Count;
		for (int j = 0; j < count; j++)
		{
			int num = _targetIndexList[j] - 1;
			if (num >= 0 && num < mAllRoadTargetList.Count)
			{
				MoveRoadTargetData moveRoadTargetData2 = mAllRoadTargetList[num];
				moveRoadTargetData2.CurrentIndex = j + 1;
				moveRoadTargetData2.CurrentRoadTargetType = CalcRoadTargetType(j, count);
				RoadTargetList.Add(moveRoadTargetData2);
			}
		}
		if (RoadTargetList.Count < 2)
		{
			Log.Error($"[DriftPlatform]Start DriftPlatform Error!!! Not Has Enough RoadTarget!!! RoadTargetList.Count : {RoadTargetList.Count} mAllRoadTargetList.Count : {mAllRoadTargetList.Count}");
			return false;
		}
		return true;
	}

	private MoveRoadTargetData PopRoadTargetData(int _originalIndex, EMoveRoadTargetType _pointType, float3 _position)
	{
		MoveRoadTargetData oneObject = CommonObjectPool.Instance().GetOneObject<MoveRoadTargetData>();
		oneObject.OriginalIndex = _originalIndex;
		oneObject.CurrentIndex = _originalIndex;
		oneObject.OriginalRoadTargetType = _pointType;
		oneObject.CurrentRoadTargetType = _pointType;
		oneObject.Position = _position;
		return oneObject;
	}

	private void PushRoadTargetData(MoveRoadTargetData _data)
	{
		if (_data != null)
		{
			CommonObjectPool.Instance().RecycleToPool(ref _data);
		}
	}

	public void Stop(World _world)
	{
		Active = false;
		mState = EMoveRoadTargetState.DeActive;
		MoveStopTime = _world.CommandFrameTime - MoveStartTime;
		mCombatActor.OpenDoor();
	}

	public bool CheckInWaiting(World _world)
	{
		if (!CheckState(EMoveRoadTargetState.MidWait) && !CheckState(EMoveRoadTargetState.WaitStop))
		{
			return CheckState(EMoveRoadTargetState.FirstWait);
		}
		return true;
	}

	public bool CheckArriveRoadTarget(World _world)
	{
		mCurTransTime += _world.CurrentFrameCommandFrameInterval;
		return mCurTransTime > MoveTotalTime;
	}

	public void DoFirstStartEnd(World _world)
	{
		mState = EMoveRoadTargetState.FirstWait;
	}

	public bool DoWait(World _world)
	{
		mWaitTime -= _world.CurrentFrameCommandFrameInterval;
		return mWaitTime < 0f;
	}

	public void DoWaitEnd(World _world, Entity _entity)
	{
		CalcFromAndToIndex();
		CalcVelocity();
		CalcWaitEndState(_world, _entity);
	}

	public void DoArrivalTarget(World _world, bool _isStartUp)
	{
		mCurTransTime = 0f;
		CalcArriveState(_world, _isStartUp);
	}

	private EMoveRoadTargetType CalcRoadTargetType(int _index, int _totalCount)
	{
		if (_index == 0)
		{
			return EMoveRoadTargetType.StartPoint;
		}
		if (_totalCount - 1 == _index)
		{
			return EMoveRoadTargetType.EndPoint;
		}
		return EMoveRoadTargetType.MidWayPoint;
	}

	private void CalcArriveState(World _world, bool _isStartUp)
	{
		if (_isStartUp)
		{
			mWaitTime = FirstDelayTime;
			mState = EMoveRoadTargetState.FirstStart;
			return;
		}
		MoveRoadTargetData toRoadTargetData = GetToRoadTargetData();
		if (toRoadTargetData.CheckCurrentRoadTargetType(EMoveRoadTargetType.StartPoint) || toRoadTargetData.CheckCurrentRoadTargetType(EMoveRoadTargetType.EndPoint))
		{
			mWaitTime = LastDelayTime;
			if (EDriftPlatformRoadMoveType.AutoPingpong == MoveType)
			{
				mState = EMoveRoadTargetState.MidWait;
			}
			else
			{
				mState = EMoveRoadTargetState.WaitStop;
			}
		}
		else
		{
			mWaitTime = MidWayDelayTime;
			mState = ((mWaitTime > 0f) ? EMoveRoadTargetState.MidWait : EMoveRoadTargetState.NormalRunning);
		}
	}

	private void CalcFromAndToIndex()
	{
		if (CheckState(EMoveRoadTargetState.FirstWait))
		{
			mForward = true;
			mFromIndex = 0;
			mToIndex = RoadTargetList.Count - 1;
		}
		else if (CheckState(EMoveRoadTargetState.MidWait))
		{
			MoveRoadTargetData toRoadTargetData = GetToRoadTargetData();
			if (toRoadTargetData.CheckCurrentRoadTargetType(EMoveRoadTargetType.StartPoint))
			{
				mForward = true;
				mFromIndex = 0;
				mToIndex = 1;
			}
			else if (toRoadTargetData.CheckCurrentRoadTargetType(EMoveRoadTargetType.EndPoint))
			{
				mForward = false;
				mFromIndex = RoadTargetList.Count - 1;
				mToIndex = mFromIndex - 1;
			}
			else
			{
				mFromIndex = mToIndex;
				mToIndex++;
			}
		}
		StartPos = RoadTargetList[mFromIndex].Position;
		TargetPos = RoadTargetList[mToIndex].Position;
	}

	private void CalcVelocity()
	{
		MoveRoadTargetData fromRoadTargetData = GetFromRoadTargetData();
		MoveRoadTargetData toRoadTargetData = GetToRoadTargetData();
		int num = toRoadTargetData.OriginalIndex - fromRoadTargetData.OriginalIndex;
		if (num == 0)
		{
			mCurVel = float3.zero;
			CurVel = mCurVel;
		}
		else
		{
			mCurVel = (toRoadTargetData.Position - fromRoadTargetData.Position) * TransCostTimeInterval;
			mCurVel /= (float)math.abs(num);
			CurVel = mCurVel;
		}
	}

	private void CalcWaitEndState(World _world, Entity _entity)
	{
		mWaitTime = 0f;
		MoveStartTime = _world.CommandFrameTime;
		MoveRoadTargetData fromRoadTargetData = GetFromRoadTargetData();
		MoveRoadTargetData toRoadTargetData = GetToRoadTargetData();
		MoveTotalTime = TransCostTime * (float)math.abs(fromRoadTargetData.OriginalIndex - toRoadTargetData.OriginalIndex);
		if (CheckState(EMoveRoadTargetState.FirstWait))
		{
			mState = EMoveRoadTargetState.NormalRunning;
		}
		else if (EDriftPlatformRoadMoveType.SingleDestroy == MoveType)
		{
			_entity.AddTag(17);
			Stop(_world);
		}
		else if (EDriftPlatformRoadMoveType.SingleStop == MoveType)
		{
			Stop(_world);
		}
		else if (EDriftPlatformRoadMoveType.AutoPingpong == MoveType)
		{
			mState = EMoveRoadTargetState.NormalRunning;
		}
	}

	public MoveRoadTargetData GetFromRoadTargetData()
	{
		return RoadTargetList[mFromIndex];
	}

	public MoveRoadTargetData GetToRoadTargetData()
	{
		return RoadTargetList[mToIndex];
	}

	public float3 GetTargetPos()
	{
		return GetToRoadTargetData().Position;
	}

	public float3 GetCurVel()
	{
		return mCurVel;
	}

	public bool CheckState(EMoveRoadTargetState _state)
	{
		return _state == mState;
	}

	public float3 GetResetPos()
	{
		return GetFromRoadTargetData().Position;
	}
}
