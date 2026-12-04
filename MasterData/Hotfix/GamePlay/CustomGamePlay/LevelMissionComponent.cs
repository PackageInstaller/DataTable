using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using Entitas;

namespace CustomGamePlay;

[Singleton]
[Replication(EReplicationComponentType.AuthorityState, EReplicationCondition.AlwaysRep, true)]
[ComponentTypeQualifiers(EComponentTypeQualifiers.UseDirtyInfoFromEntityManager)]
public class LevelMissionComponent : BaseComponent
{
	[DontSerialize]
	private LevelMissionComponent_LevelMissionNotifyDataList_OnRepNotify _OnRep_LevelMissionNotifyDataList;

	[DontSerialize]
	private LevelMissionComponent_LevelMissionConditionNotifyDataList_OnRepNotify _OnRep_LevelMissionConditionNotifyDataList;

	[ValueChangeNotify]
	public VersionList<LevelMissionNotifyData> LevelMissionNotifyDataList = new VersionList<LevelMissionNotifyData>();

	[ValueChangeNotify]
	public VersionList<LevelMissionConditionNotifyData> LevelMissionConditionNotifyDataList = new VersionList<LevelMissionConditionNotifyData>();

	[DontSerialize]
	private Dictionary<uint, LevelMissionData> mLevelMissionDataDic = new Dictionary<uint, LevelMissionData>();

	[DontSerialize]
	private Dictionary<uint, LevelMissionConditionBase> mLevelMissionConditionDataDic = new Dictionary<uint, LevelMissionConditionBase>();

	[DontSerialize]
	private List<LevelMissionData> mQueuedMissionList = new List<LevelMissionData>();

	[DontSerialize]
	private List<LevelMissionData> mQueuedInsertMissionList = new List<LevelMissionData>();

	[DontSerialize]
	public bool ClientDirty;

	[DontSerialize]
	public bool IsFirstOpen = true;

	[DontSerialize]
	private List<LevelMissionSpawnData> mWaitSpawnMissionList = new List<LevelMissionSpawnData>();

	[DontSerialize]
	private Dictionary<long, List<int>> mMissionProgressListenedData = new Dictionary<long, List<int>>();

	[DontSerialize]
	private Dictionary<long, LevelMissionData> mConflictDic = new Dictionary<long, LevelMissionData>();

	public LevelMissionComponent_LevelMissionNotifyDataList_OnRepNotify OnRep_LevelMissionNotifyDataList
	{
		get
		{
			if (_OnRep_LevelMissionNotifyDataList == null)
			{
				_OnRep_LevelMissionNotifyDataList = new LevelMissionComponent_LevelMissionNotifyDataList_OnRepNotify();
			}
			return _OnRep_LevelMissionNotifyDataList;
		}
	}

	public bool Has_OnRep_LevelMissionNotifyDataList => _OnRep_LevelMissionNotifyDataList != null;

	public LevelMissionComponent_LevelMissionConditionNotifyDataList_OnRepNotify OnRep_LevelMissionConditionNotifyDataList
	{
		get
		{
			if (_OnRep_LevelMissionConditionNotifyDataList == null)
			{
				_OnRep_LevelMissionConditionNotifyDataList = new LevelMissionComponent_LevelMissionConditionNotifyDataList_OnRepNotify();
			}
			return _OnRep_LevelMissionConditionNotifyDataList;
		}
	}

	public bool Has_OnRep_LevelMissionConditionNotifyDataList => _OnRep_LevelMissionConditionNotifyDataList != null;

	public void SetAndSimulateOnRepLevelMissionNotifyDataList(World world, VersionList<LevelMissionNotifyData> newValue)
	{
		OnRep_LevelMissionNotifyDataList.SaveOldValueParam(LevelMissionNotifyDataList);
		OnRep_LevelMissionNotifyDataList.SaveNewValueParam(newValue);
		LevelMissionNotifyDataList = newValue;
		world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(OnRep_LevelMissionNotifyDataList);
	}

	public void SetAndSimulateOnRepLevelMissionConditionNotifyDataList(World world, VersionList<LevelMissionConditionNotifyData> newValue)
	{
		OnRep_LevelMissionConditionNotifyDataList.SaveOldValueParam(LevelMissionConditionNotifyDataList);
		OnRep_LevelMissionConditionNotifyDataList.SaveNewValueParam(newValue);
		LevelMissionConditionNotifyDataList = newValue;
		world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(OnRep_LevelMissionConditionNotifyDataList);
	}

	protected override void OnPartialReset()
	{
		_OnRep_LevelMissionNotifyDataList?.Reset();
		_OnRep_LevelMissionConditionNotifyDataList?.Reset();
	}

	public bool AddLevelMission(LevelMissionData _levelMissionData)
	{
		if (mLevelMissionDataDic.ContainsKey(_levelMissionData.Index))
		{
			return false;
		}
		mLevelMissionDataDic.Add(_levelMissionData.Index, _levelMissionData);
		LevelMissionNotifyDataList.Add(new LevelMissionNotifyData(_levelMissionData));
		foreach (LevelMissionConditionBaseGroup successCondition in _levelMissionData.SuccessConditionList)
		{
			foreach (LevelMissionConditionBase conditionBase in successCondition.ConditionBaseList)
			{
				LevelMissionConditionNotifyDataList.Add(new LevelMissionConditionNotifyData(conditionBase));
				mLevelMissionConditionDataDic.Add(conditionBase.Index, conditionBase);
			}
		}
		foreach (LevelMissionConditionBaseGroup failureCondition in _levelMissionData.FailureConditionList)
		{
			foreach (LevelMissionConditionBase conditionBase2 in failureCondition.ConditionBaseList)
			{
				LevelMissionConditionNotifyDataList.Add(new LevelMissionConditionNotifyData(conditionBase2));
				mLevelMissionConditionDataDic.Add(conditionBase2.Index, conditionBase2);
			}
		}
		if (_levelMissionData.LevelMissionXls.ConflictType != 0L)
		{
			if (mConflictDic.ContainsKey(_levelMissionData.LevelMissionXls.ConflictType))
			{
				mConflictDic[_levelMissionData.LevelMissionXls.ConflictType] = _levelMissionData;
			}
			else
			{
				mConflictDic.Add(_levelMissionData.LevelMissionXls.ConflictType, _levelMissionData);
			}
		}
		if (mMissionProgressListenedData.TryGetValue(_levelMissionData.Id, out List<int> value))
		{
			_levelMissionData.NeedNotifyProgressList = value;
		}
		return true;
	}

	public void ModifyLevelMission(LevelMissionData _levelMissionData)
	{
		for (int i = 0; i < LevelMissionNotifyDataList.Count; i++)
		{
			if (LevelMissionNotifyDataList.get_Item(i).Index == _levelMissionData.Index)
			{
				LevelMissionNotifyDataList.set_Item(i, new LevelMissionNotifyData(_levelMissionData));
				break;
			}
		}
	}

	public void ModifyLevelMission(LevelMissionNotifyData _levelMissionNotifyData)
	{
		LevelMissionData levelMissionData = GetLevelMissionData(_levelMissionNotifyData.Index);
		if (levelMissionData == null)
		{
			return;
		}
		levelMissionData.Modify(_levelMissionNotifyData);
		for (int i = 0; i < LevelMissionNotifyDataList.Count; i++)
		{
			if (LevelMissionNotifyDataList.get_Item(i).Index == levelMissionData.Index)
			{
				LevelMissionNotifyDataList.set_Item(i, _levelMissionNotifyData);
				break;
			}
		}
	}

	public void ModifyLevelMissionCondition(LevelMissionConditionBase _conditionBase)
	{
		if (!mLevelMissionConditionDataDic.ContainsKey(_conditionBase.Index))
		{
			return;
		}
		for (int i = 0; i < LevelMissionConditionNotifyDataList.Count; i++)
		{
			if (LevelMissionConditionNotifyDataList.get_Item(i).Index == _conditionBase.Index)
			{
				LevelMissionConditionNotifyDataList.set_Item(i, new LevelMissionConditionNotifyData(_conditionBase));
			}
		}
	}

	public void ModifyLevelMissionCondition(LevelMissionConditionNotifyData _conditionNotifyData)
	{
		if (!mLevelMissionConditionDataDic.ContainsKey(_conditionNotifyData.Index))
		{
			return;
		}
		LevelMissionData levelMissionData = GetLevelMissionData(_conditionNotifyData.LevelMissionIndex);
		if (levelMissionData == null)
		{
			return;
		}
		LevelMissionConditionBase leveLMissionCondition = levelMissionData.GetLeveLMissionCondition(_conditionNotifyData.GroupIndex, _conditionNotifyData.Index);
		if (leveLMissionCondition == null)
		{
			return;
		}
		leveLMissionCondition.Modify(_conditionNotifyData);
		for (int i = 0; i < LevelMissionConditionNotifyDataList.Count; i++)
		{
			if (LevelMissionConditionNotifyDataList.get_Item(i).Index == _conditionNotifyData.Index)
			{
				LevelMissionConditionNotifyDataList.set_Item(i, _conditionNotifyData);
				break;
			}
		}
	}

	public void RemoveLevelMission(uint _index)
	{
		LevelMissionData levelMissionData = GetLevelMissionData(_index);
		if (levelMissionData == null)
		{
			return;
		}
		mLevelMissionDataDic.Remove(_index);
		mQueuedMissionList.Remove(levelMissionData);
		mQueuedInsertMissionList.Remove(levelMissionData);
		for (int i = 0; i < LevelMissionNotifyDataList.Count; i++)
		{
			if (LevelMissionNotifyDataList.get_Item(i).Index == _index)
			{
				LevelMissionNotifyDataList.RemoveAt(i);
				break;
			}
		}
		for (int num = LevelMissionConditionNotifyDataList.Count - 1; num >= 0; num--)
		{
			if (LevelMissionConditionNotifyDataList.get_Item(num).LevelMissionIndex == _index)
			{
				mLevelMissionConditionDataDic.Remove(LevelMissionConditionNotifyDataList.get_Item(num).Index);
				LevelMissionConditionNotifyDataList.RemoveAt(num);
			}
		}
		if (mConflictDic.TryGetValue(levelMissionData.LevelMissionXls.ConflictType, out LevelMissionData value) && _index == value.Index)
		{
			mConflictDic.Remove(levelMissionData.LevelMissionXls.ConflictType);
		}
	}

	public List<LevelMissionSpawnData> GetWaitSpawnList()
	{
		return mWaitSpawnMissionList;
	}

	public Dictionary<uint, LevelMissionData> GetAllLevelMissionDataDic()
	{
		return mLevelMissionDataDic;
	}

	public Dictionary<uint, LevelMissionConditionBase> GetAllLeveLMissionConditionDataDic()
	{
		return mLevelMissionConditionDataDic;
	}

	public LevelMissionData GetConflictLevelMission(long _conflictType)
	{
		if (!mConflictDic.TryGetValue(_conflictType, out LevelMissionData value))
		{
			return null;
		}
		return value;
	}

	public LevelMissionData PopQueuedLevelMissionData(World _world, Entity _entity)
	{
		int count = mQueuedMissionList.Count;
		if (count == 0)
		{
			return null;
		}
		for (int num = count - 1; num >= 0; num--)
		{
			LevelMissionData levelMissionData = mQueuedMissionList[num];
			if (!levelMissionData.LevelMissionXls.IsMissionDescHiding && CheckLevelMissionPopState(levelMissionData) && CheckLevelMissionGroup(_world, _entity, levelMissionData))
			{
				return levelMissionData;
			}
		}
		return null;
	}

	public LevelMissionData PopQueuedInsertLevelMissionData(World _world, Entity _entity)
	{
		int count = mQueuedInsertMissionList.Count;
		if (count == 0)
		{
			return null;
		}
		for (int num = count - 1; num >= 0; num--)
		{
			LevelMissionData levelMissionData = mQueuedInsertMissionList[num];
			if (!levelMissionData.LevelMissionXls.IsMissionDescHiding && CheckLevelMissionPopState(levelMissionData) && CheckLevelMissionGroup(_world, _entity, levelMissionData))
			{
				return levelMissionData;
			}
		}
		return null;
	}

	private bool CheckLevelMissionPopState(LevelMissionData _levelMissionData)
	{
		if (_levelMissionData.State != ELevelMissionState.Active && _levelMissionData.State != ELevelMissionState.Failure)
		{
			return _levelMissionData.State == ELevelMissionState.Success;
		}
		return true;
	}

	private bool CheckLevelMissionGroup(World _world, Entity _entity, LevelMissionData _levelMissionData)
	{
		int groupId = _levelMissionData.LevelMissionXls.GroupId;
		if (groupId == 0)
		{
			return true;
		}
		uint curInStrongHoldId = _entity.GetComponent<HandlingInteractComponent, Game>().CurInStrongHoldId;
		if (curInStrongHoldId == 0)
		{
			return false;
		}
		Entity entity = _world.GetEntity(curInStrongHoldId);
		if (entity == null)
		{
			return false;
		}
		StrongHoldStateComponent component = entity.GetComponent<StrongHoldStateComponent, Game>();
		if (component == null)
		{
			return false;
		}
		if (EStrongHoldStateEnum.Active != component.CurState)
		{
			return false;
		}
		return PawnUtil.GetCombatActor<CombatActorInteract>(entity)?.GetStrongHoldInstance().LevelMissionGroups.Contains(groupId) ?? false;
	}

	public void InsertQueuedLevelMissionData(LevelMissionData _levelMissionData, float3 _fromPos)
	{
		if (ELevelMissionState.Clear != _levelMissionData.State)
		{
			if (_levelMissionData.IsInsertMission)
			{
				InsertQueuedMission_InsertMission(_levelMissionData, _fromPos);
			}
			else
			{
				InsertQueuedMission_NormalMission(_levelMissionData, _fromPos);
			}
		}
	}

	public void RemoveQueuedLevelMissionData(LevelMissionData _levelMissionData)
	{
		if (_levelMissionData.IsInsertMission)
		{
			mQueuedInsertMissionList.Remove(_levelMissionData);
		}
		else
		{
			mQueuedMissionList.Remove(_levelMissionData);
		}
	}

	private void InsertQueuedMission_NormalMission(LevelMissionData _levelMissionData, float3 _fromPos)
	{
		List<LevelMissionData> list = mQueuedMissionList;
		int count = list.Count;
		if (count == 0)
		{
			list.Add(_levelMissionData);
			return;
		}
		for (int num = count - 1; num >= 0; num--)
		{
			LevelMissionData levelMissionData = list[num];
			if (_levelMissionData.Depth >= levelMissionData.Depth)
			{
				if (_levelMissionData.Depth > levelMissionData.Depth)
				{
					list.Insert(num + 1, _levelMissionData);
					return;
				}
				if (_levelMissionData.Priority >= levelMissionData.Priority)
				{
					if (_levelMissionData.Priority > levelMissionData.Priority)
					{
						list.Insert(num + 1, _levelMissionData);
						return;
					}
					if (LevelMissionUtils.GetMissionSqrDis(_levelMissionData, _fromPos) < LevelMissionUtils.GetMissionSqrDis(levelMissionData, _fromPos))
					{
						list.Insert(num + 1, _levelMissionData);
						return;
					}
				}
			}
		}
		list.Insert(0, _levelMissionData);
	}

	private void InsertQueuedMission_InsertMission(LevelMissionData _levelMissionData, float3 _fromPos)
	{
		List<LevelMissionData> list = mQueuedInsertMissionList;
		int count = list.Count;
		if (count == 0)
		{
			list.Add(_levelMissionData);
			return;
		}
		if (_levelMissionData.LevelMissionXls.MissionInsert == 0)
		{
			list.Add(_levelMissionData);
			return;
		}
		for (int num = count - 1; num >= 0; num--)
		{
			LevelMissionData levelMissionData = list[num];
			if (levelMissionData.LevelMissionXls.MissionInsert != 0)
			{
				list.Insert(num + 1, _levelMissionData);
				return;
			}
		}
		list.Insert(0, _levelMissionData);
	}

	public LevelMissionData GetLevelMissionData(uint _index)
	{
		if (!mLevelMissionDataDic.TryGetValue(_index, out LevelMissionData value))
		{
			return null;
		}
		return value;
	}

	public LevelMissionData GetLevelMissionDataByMissionId(long _missionId)
	{
		foreach (LevelMissionData value in mLevelMissionDataDic.Values)
		{
			if (value.Id == _missionId)
			{
				return value;
			}
		}
		return null;
	}

	public LevelMissionConditionBase GetLeveLMissionConditionData(uint _index)
	{
		if (!mLevelMissionConditionDataDic.TryGetValue(_index, out LevelMissionConditionBase value))
		{
			return null;
		}
		return value;
	}

	public void AddProgressListenedId(long _missionId, int missionProgress)
	{
		if (!mMissionProgressListenedData.TryGetValue(_missionId, out List<int> value))
		{
			value = new List<int>();
		}
		value.Add(missionProgress);
		mMissionProgressListenedData[_missionId] = value;
	}

	public bool CheckProgressListened(long _missionId)
	{
		return mMissionProgressListenedData.ContainsKey(_missionId);
	}

	public void ClearAllRuntimeData()
	{
		foreach (LevelMissionData value in mLevelMissionDataDic.Values)
		{
			LevelMissionUtils.PushLevelMissionData(value);
		}
		mLevelMissionDataDic.Clear();
		mLevelMissionConditionDataDic.Clear();
		mQueuedMissionList.Clear();
		mQueuedInsertMissionList.Clear();
		mConflictDic.Clear();
		mWaitSpawnMissionList.Clear();
	}

	public override void OnReset()
	{
		ClientDirty = false;
		IsFirstOpen = true;
		mMissionProgressListenedData.Clear();
		LevelMissionNotifyDataList.Clear();
		LevelMissionConditionNotifyDataList.Clear();
		ClearAllRuntimeData();
	}
}
