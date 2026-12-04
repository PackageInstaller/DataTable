#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

[Singleton]
[Replication(EReplicationComponentType.AutonomousState, EReplicationCondition.AlwaysRep, true)]
[ComponentTypeQualifiers(EComponentTypeQualifiers.UseDirtyInfoFromEntityManager)]
public class LevelUnitBindComponent : BaseComponent
{
	[DontSerialize]
	private LevelUnitBindComponent_BindInfoList_OnRepNotify _OnRep_BindInfoList;

	[ValueChangeNotify]
	public VersionList<int> BindInfoList = new VersionList<int>();

	[DontSerialize]
	private Dictionary<int, Dictionary<int, List<LevelUnitBranchNodeData>>> mLogicDicOfInstanceId = new Dictionary<int, Dictionary<int, List<LevelUnitBranchNodeData>>>();

	[DontSerialize]
	private Dictionary<int, Dictionary<int, List<ILevelUnitBindRendBranchData>>> mRendGroupDicOfInstanceId = new Dictionary<int, Dictionary<int, List<ILevelUnitBindRendBranchData>>>();

	public LevelUnitBindComponent_BindInfoList_OnRepNotify OnRep_BindInfoList
	{
		get
		{
			if (_OnRep_BindInfoList == null)
			{
				_OnRep_BindInfoList = new LevelUnitBindComponent_BindInfoList_OnRepNotify();
			}
			return _OnRep_BindInfoList;
		}
	}

	public bool Has_OnRep_BindInfoList => _OnRep_BindInfoList != null;

	public Dictionary<int, Dictionary<int, List<ILevelUnitBindRendBranchData>>> GetAllRendDic => mRendGroupDicOfInstanceId;

	public Dictionary<int, Dictionary<int, List<LevelUnitBranchNodeData>>> LogicDic => mLogicDicOfInstanceId;

	public void SetAndSimulateOnRepBindInfoList(World world, VersionList<int> newValue)
	{
		OnRep_BindInfoList.SaveOldValueParam(BindInfoList);
		OnRep_BindInfoList.SaveNewValueParam(newValue);
		BindInfoList = newValue;
		world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(OnRep_BindInfoList);
	}

	protected override void OnPartialReset()
	{
		_OnRep_BindInfoList?.Reset();
	}

	public bool AddUnitLogic(World _world, int _instanceId, int _groupId, int _indexInGroup, uint _entityId)
	{
		if (_world == null)
		{
			return false;
		}
		if (!mLogicDicOfInstanceId.TryGetValue(_instanceId, out Dictionary<int, List<LevelUnitBranchNodeData>> value))
		{
			value = new Dictionary<int, List<LevelUnitBranchNodeData>>();
			mLogicDicOfInstanceId.Add(_instanceId, value);
		}
		if (!value.TryGetValue(_groupId, out var value2))
		{
			value2 = CollectionPool<List<LevelUnitBranchNodeData>, LevelUnitBranchNodeData>.Get();
			value.Add(_groupId, value2);
		}
		foreach (LevelUnitBranchNodeData item2 in value2)
		{
			if (item2.EntityId == _entityId)
			{
				return false;
			}
		}
		LevelUnitBranchNodeData item = new LevelUnitBranchNodeData
		{
			EntityId = _entityId,
			Index = _indexInGroup
		};
		value2.Add(item);
		BindInfoList.Add(_instanceId);
		BindInfoList.Add(_groupId);
		BindInfoList.Add(_indexInGroup);
		BindInfoList.Add((int)_entityId);
		return true;
	}

	public bool RemoveUnitLogic(World _world, int _instanceId, int _groupId, uint _entityId)
	{
		if (_world == null)
		{
			return false;
		}
		if (!mLogicDicOfInstanceId.TryGetValue(_instanceId, out Dictionary<int, List<LevelUnitBranchNodeData>> value))
		{
			return false;
		}
		if (!value.TryGetValue(_groupId, out var value2))
		{
			return false;
		}
		bool flag = false;
		for (int i = 0; i < value2.Count; i++)
		{
			if (value2[i].EntityId == _entityId)
			{
				flag = true;
				value2.RemoveAt(i);
				break;
			}
		}
		if (!flag)
		{
			return false;
		}
		if (value2.Count == 0)
		{
			CollectionPool<List<LevelUnitBranchNodeData>, LevelUnitBranchNodeData>.Release(value2);
			value.Remove(_groupId);
		}
		for (int num = BindInfoList.Count - 1; num > 0; num -= 4)
		{
			if (BindInfoList.get_Item(num) == _entityId && BindInfoList.get_Item(num - 2) == _groupId && BindInfoList.get_Item(num - 3) == _instanceId)
			{
				BindInfoList.RemoveAt(num);
				BindInfoList.RemoveAt(num - 1);
				BindInfoList.RemoveAt(num - 2);
				BindInfoList.RemoveAt(num - 3);
			}
		}
		return true;
	}

	public bool HasLogicBindOfUnit(World world, int instanceId, int groupId, uint entityId)
	{
		if (!mLogicDicOfInstanceId.TryGetValue(instanceId, out Dictionary<int, List<LevelUnitBranchNodeData>> value))
		{
			return false;
		}
		if (!value.TryGetValue(groupId, out var value2))
		{
			return false;
		}
		foreach (LevelUnitBranchNodeData item in value2)
		{
			if (item.EntityId == entityId)
			{
				return true;
			}
		}
		return false;
	}

	public void CollectAllLogicBindOfUnit(World _world, uint _entityId, List<int> _receiveList)
	{
		if (_receiveList == null)
		{
			return;
		}
		foreach (KeyValuePair<int, Dictionary<int, List<LevelUnitBranchNodeData>>> item in mLogicDicOfInstanceId)
		{
			int key = item.Key;
			foreach (KeyValuePair<int, List<LevelUnitBranchNodeData>> item2 in item.Value)
			{
				int key2 = item2.Key;
				foreach (LevelUnitBranchNodeData item3 in item2.Value)
				{
					if (item3.EntityId == _entityId)
					{
						_receiveList.Add(key);
						_receiveList.Add(key2);
					}
				}
			}
		}
	}

	private Dictionary<int, List<ILevelUnitBindRendBranchData>> ForceGetDicOfAllGroupsInInstanceId(int _instanceId)
	{
		if (!mRendGroupDicOfInstanceId.TryGetValue(_instanceId, out Dictionary<int, List<ILevelUnitBindRendBranchData>> value))
		{
			value = new Dictionary<int, List<ILevelUnitBindRendBranchData>>();
			mRendGroupDicOfInstanceId.Add(_instanceId, value);
		}
		return value;
	}

	private List<ILevelUnitBindRendBranchData> ForceGetListOfAllBranchDataInGroup(Dictionary<int, List<ILevelUnitBindRendBranchData>> _groupDic, int _groupId)
	{
		if (!_groupDic.TryGetValue(_groupId, out List<ILevelUnitBindRendBranchData> value))
		{
			value = CollectionPool<List<ILevelUnitBindRendBranchData>, ILevelUnitBindRendBranchData>.Get();
			_groupDic.Add(_groupId, value);
		}
		return value;
	}

	public void FormatAllRendData<T>(World _world) where T : ILevelUnitBindRendBranchData, IResetable
	{
		ReleaseAllRendData();
		TbLevelUnitBindInstance tbLevelUnitBindInstance = _world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbLevelUnitBindInstance;
		for (int i = 0; i < BindInfoList.Count; i += 4)
		{
			int num = BindInfoList.get_Item(i);
			LevelUnitBindInstance levelUnitBindInstance = tbLevelUnitBindInstance.Get(num);
			if (levelUnitBindInstance == null)
			{
				Log.Error($"[LevelUnitBind]FormatLevelUnitBind InstanceId 【{num}】 Not Find In LevelUnitBindInstance!!!");
			}
			else
			{
				AddUnitRend<T>(_world, num, BindInfoList.get_Item(i + 1), BindInfoList.get_Item(i + 2), (uint)BindInfoList.get_Item(i + 3));
			}
		}
	}

	public void AddUnitRend<T>(World _world, int _instanceId, int _groupId, int _indexInGroup, uint _entityId) where T : ILevelUnitBindRendBranchData, IResetable
	{
		if (_world != null && _world.IsRunningClient())
		{
			Dictionary<int, List<ILevelUnitBindRendBranchData>> groupDic = ForceGetDicOfAllGroupsInInstanceId(_instanceId);
			List<ILevelUnitBindRendBranchData> list = ForceGetListOfAllBranchDataInGroup(groupDic, _groupId);
			int num = list.Count;
			if (num == 0)
			{
				T oneObject = CommonObjectPool.Instance().GetOneObject<T>();
				oneObject.OnInit(_world, _instanceId, _groupId);
				list.Add(oneObject);
				num++;
			}
			for (int i = 0; i < num; i++)
			{
				list[i].Insert(_world, _indexInGroup, _entityId);
			}
		}
	}

	private void InsertBranchData<T>(T _branchData) where T : ILevelUnitBindRendBranchData
	{
		Dictionary<int, List<ILevelUnitBindRendBranchData>> groupDic = ForceGetDicOfAllGroupsInInstanceId(_branchData.GetInstanceId());
		ForceGetListOfAllBranchDataInGroup(groupDic, _branchData.GetGroupId()).Add(_branchData);
	}

	public void SplitBranchData<T>(World _world, T _source, int _pos, int _index, uint _entityId) where T : ILevelUnitBindRendBranchData, IResetable
	{
		List<LevelUnitBranchNodeData> nodeList = _source.GetNodeList();
		if (nodeList != null && _pos < nodeList.Count)
		{
			T oneObject = CommonObjectPool.Instance().GetOneObject<T>();
			oneObject.OnInit(_world, _source.GetInstanceId(), _source.GetGroupId());
			oneObject.OnSplit(nodeList, _pos, _index, _entityId);
			InsertBranchData(oneObject);
		}
	}

	public void ResetGroup<T>(World _world, int _instanceId, int _groupId) where T : ILevelUnitBindRendBranchData, IResetable
	{
		if (_world == null || !_world.IsRunningClient())
		{
			return;
		}
		Dictionary<int, List<ILevelUnitBindRendBranchData>> groupDic = ForceGetDicOfAllGroupsInInstanceId(_instanceId);
		List<ILevelUnitBindRendBranchData> list = ForceGetListOfAllBranchDataInGroup(groupDic, _groupId);
		ReleaseAllDataInGroupList(list, _recycleList: false);
		for (int i = 0; i < BindInfoList.Count && BindInfoList.get_Item(i) == _instanceId; i += 4)
		{
			int num = BindInfoList.get_Item(i + 1);
			if (_groupId == num)
			{
				AddUnitRend<T>(_world, _instanceId, _groupId, BindInfoList.get_Item(i + 2), (uint)BindInfoList.get_Item(i + 3));
			}
		}
	}

	private void ReleaseAllLogicData()
	{
		foreach (Dictionary<int, List<LevelUnitBranchNodeData>> value in mLogicDicOfInstanceId.Values)
		{
			foreach (List<LevelUnitBranchNodeData> value2 in value.Values)
			{
				CollectionPool<List<LevelUnitBranchNodeData>, LevelUnitBranchNodeData>.Release(value2);
			}
			value.Clear();
		}
	}

	private void ReleaseAllRendData()
	{
		foreach (Dictionary<int, List<ILevelUnitBindRendBranchData>> value in mRendGroupDicOfInstanceId.Values)
		{
			foreach (List<ILevelUnitBindRendBranchData> value2 in value.Values)
			{
				ReleaseAllDataInGroupList(value2, _recycleList: true);
			}
			value.Clear();
		}
	}

	private void ReleaseAllDataInGroupList(List<ILevelUnitBindRendBranchData> _list, bool _recycleList)
	{
		if (_list != null)
		{
			for (int num = _list.Count - 1; num >= 0; num--)
			{
				IResetable obj = _list[num] as IResetable;
				CommonObjectPool.Instance().RecycleToPool(ref obj);
			}
			if (_recycleList)
			{
				CollectionPool<List<ILevelUnitBindRendBranchData>, ILevelUnitBindRendBranchData>.Release(_list);
			}
			else
			{
				_list.Clear();
			}
		}
	}

	public override void OnReset()
	{
		ReleaseAllRendData();
		ReleaseAllLogicData();
		BindInfoList.Clear();
	}
}
