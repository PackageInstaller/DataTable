using System.Collections.Generic;
using CSnap.Core;

namespace CustomGamePlay;

[Game]
[Singleton]
[DontSerialize]
public class LevelMissionGroupComponent : BaseComponent
{
	private Dictionary<int, HashSet<uint>> mGroupMissionDic = new Dictionary<int, HashSet<uint>>();

	private Dictionary<int, ELevelMissionGroupState> mGroupNextStateDic = new Dictionary<int, ELevelMissionGroupState>();

	private Dictionary<int, ELevelMissionGroupState> mGroupStateDic = new Dictionary<int, ELevelMissionGroupState>();

	public Dictionary<int, ELevelMissionGroupState> GetNextStateDic()
	{
		return mGroupNextStateDic;
	}

	public HashSet<uint> GetGroupMissionIndexSet(int _groupId)
	{
		mGroupMissionDic.TryGetValue(_groupId, out HashSet<uint> value);
		return value;
	}

	public void AddLevelMission(LevelMissionData _levelMissionData)
	{
		if (_levelMissionData != null)
		{
			int groupId = _levelMissionData.LevelMissionXls.GroupId;
			if (!mGroupMissionDic.TryGetValue(groupId, out HashSet<uint> value))
			{
				value = new HashSet<uint>();
				mGroupMissionDic.Add(groupId, value);
			}
			value.Add(_levelMissionData.Index);
		}
	}

	public void RemoveLeveLMission(LevelMissionData _levelMissionData)
	{
		if (_levelMissionData != null)
		{
			int groupId = _levelMissionData.LevelMissionXls.GroupId;
			if (mGroupMissionDic.TryGetValue(groupId, out HashSet<uint> value))
			{
				value.Remove(_levelMissionData.Index);
			}
		}
	}

	public void ChangeLevelMissionGroupState(int _groupId, ELevelMissionGroupState _newState)
	{
		if (_groupId != 0 && !CheckLevelMissionGroupState(_groupId, ELevelMissionGroupState.Finished))
		{
			if (!mGroupNextStateDic.TryGetValue(_groupId, out var value))
			{
				mGroupNextStateDic.Add(_groupId, _newState);
			}
			else if (ELevelMissionGroupState.Finished != value)
			{
				mGroupNextStateDic[_groupId] = _newState;
			}
		}
	}

	public void RealDoGroupStateChange(List<int> _dirtyIdReceiver)
	{
		foreach (KeyValuePair<int, ELevelMissionGroupState> item in mGroupNextStateDic)
		{
			int key = item.Key;
			_dirtyIdReceiver.Add(key);
			if (!mGroupStateDic.ContainsKey(key))
			{
				mGroupStateDic.Add(key, item.Value);
			}
			else
			{
				mGroupStateDic[key] = item.Value;
			}
		}
		mGroupNextStateDic.Clear();
	}

	public ELevelMissionGroupState GetLevelMissionGroupCurState(int _groupId)
	{
		if (_groupId == 0)
		{
			return ELevelMissionGroupState.Open;
		}
		if (!mGroupStateDic.TryGetValue(_groupId, out var value))
		{
			mGroupStateDic.Add(_groupId, ELevelMissionGroupState.CloseNotClear);
			return ELevelMissionGroupState.CloseNotClear;
		}
		return value;
	}

	public bool CheckLevelMissionGroupState(int _groupId, ELevelMissionGroupState _checkState)
	{
		return GetLevelMissionGroupCurState(_groupId) == _checkState;
	}

	public bool CheckLevelMissionGroupUnOpen(int _groupId)
	{
		return !CheckLevelMissionGroupState(_groupId, ELevelMissionGroupState.Open);
	}

	public bool CheckLevelMissionGroupClosed(int _groupId)
	{
		if (!CheckLevelMissionGroupState(_groupId, ELevelMissionGroupState.CloseAndClear))
		{
			return CheckLevelMissionGroupState(_groupId, ELevelMissionGroupState.CloseNotClear);
		}
		return true;
	}

	public override void OnReset()
	{
		mGroupMissionDic.Clear();
		mGroupStateDic.Clear();
		mGroupNextStateDic.Clear();
	}
}
