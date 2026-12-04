using System.Collections.Generic;
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

[Game]
[Replication(EReplicationComponentType.AuthorityState, EReplicationCondition.AlwaysRep, true)]
[ComponentTypeQualifiers(EComponentTypeQualifiers.UseDirtyInfoFromEntityManager)]
public class HandlingInteractComponent : BaseComponent
{
	[DontSerialize]
	private uint mIndexCnt;

	public uint CurInStrongHoldId;

	[DontSerialize]
	public List<CombatActorInteract> FrameEnterInteract = new List<CombatActorInteract>();

	[DontSerialize]
	public List<CombatActorInteract> FrameExitInteract = new List<CombatActorInteract>();

	[DontSerialize]
	public HashSet<uint> BoundaryInteractSet = new HashSet<uint>();

	[DontSerialize]
	public Entity? InputHandlingInteract;

	[DontSerialize]
	public Entity? InputCancelInteract;

	[DontSerialize]
	private Dictionary<ulong, HandlingRecordData> mHandlingRecordDataDic = new Dictionary<ulong, HandlingRecordData>();

	public uint IndexCnt
	{
		get
		{
			return mIndexCnt;
		}
		set
		{
			mIndexCnt = value;
		}
	}

	public Dictionary<ulong, HandlingRecordData> GetAllRecordData => mHandlingRecordDataDic;

	public HandlingRecordData GetHandlingRecordData(uint _index)
	{
		if (!mHandlingRecordDataDic.TryGetValue(_index, out HandlingRecordData value))
		{
			return null;
		}
		return value;
	}

	public void AddHandlingRecord(uint _targetInteractId, int _stateId, float _startTime, float _recordedHandlingTime)
	{
		HandlingRecordData handlingRecordData = InteractUtils.PopHandlingRecordData();
		mIndexCnt++;
		handlingRecordData.Init(mIndexCnt, _targetInteractId, _stateId, _startTime, _recordedHandlingTime);
		mHandlingRecordDataDic.Add(mIndexCnt, handlingRecordData);
	}

	public void RemoveHandlingRecord(HandlingRecordData _handlingRecordData)
	{
		if (_handlingRecordData != null && mHandlingRecordDataDic.ContainsKey(_handlingRecordData.Index))
		{
			mHandlingRecordDataDic.Remove(_handlingRecordData.Index);
			InteractUtils.PushHandlingRecordData(_handlingRecordData);
		}
	}

	public override void OnReset()
	{
		FrameEnterInteract.Clear();
		FrameExitInteract.Clear();
		BoundaryInteractSet.Clear();
		foreach (HandlingRecordData value in mHandlingRecordDataDic.Values)
		{
			InteractUtils.PushHandlingRecordData(value);
		}
		mHandlingRecordDataDic.Clear();
		InputHandlingInteract = null;
		InputCancelInteract = null;
	}
}
