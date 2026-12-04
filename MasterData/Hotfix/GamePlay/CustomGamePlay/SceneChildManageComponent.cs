using System.Collections.Generic;
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

[Game]
[DontSerialize]
public class SceneChildManageComponent : BaseComponent
{
	private Dictionary<int, CompositeOrganChildConfig> mOriginalChildConfigDic = new Dictionary<int, CompositeOrganChildConfig>();

	private Dictionary<uint, int> mAllChildDic = new Dictionary<uint, int>();

	private HashSet<uint> mAutoDestroyChildIdSet = new HashSet<uint>();

	public Dictionary<uint, int> AllChildDic => mAllChildDic;

	public HashSet<uint> AutoDestroyChildIdSet => mAutoDestroyChildIdSet;

	public void InitOriginalChildConfigDic(List<CompositeOrganChildConfig> _list)
	{
		foreach (CompositeOrganChildConfig item in _list)
		{
			int childIndex = item.ChildIndex;
			if (mOriginalChildConfigDic.ContainsKey(childIndex))
			{
				break;
			}
			mOriginalChildConfigDic.Add(childIndex, item);
		}
	}

	public CompositeOrganChildConfig GetOriginalChildConfig(int _index)
	{
		if (!mOriginalChildConfigDic.TryGetValue(_index, out CompositeOrganChildConfig value))
		{
			return null;
		}
		return value;
	}

	public void AddChild(uint _entityId, CompositeOrganChildConfig _config)
	{
		if (!mAllChildDic.ContainsKey(_entityId))
		{
			mAllChildDic.Add(_entityId, _config.ChildIndex);
			if (_config.DestroyWithOrgan)
			{
				mAutoDestroyChildIdSet.Add(_entityId);
			}
		}
	}

	public void RemoveChild(uint _entityId)
	{
		if (mAllChildDic.ContainsKey(_entityId))
		{
			mAllChildDic.Remove(_entityId);
			mAutoDestroyChildIdSet.Remove(_entityId);
		}
	}

	public void RemoveChildByIndex(int _index)
	{
		uint num = 0u;
		foreach (KeyValuePair<uint, int> item in AllChildDic)
		{
			if (item.Value == _index)
			{
				num = item.Key;
				break;
			}
		}
		if (num != 0)
		{
			RemoveChild(num);
		}
	}

	public bool CheckIsChild(Entity _entity)
	{
		if (_entity == null)
		{
			return false;
		}
		return mAllChildDic.ContainsKey(_entity.ID);
	}

	public bool TryGetChildIndex(Entity _entity, out int _index)
	{
		_index = -1;
		if (_entity == null)
		{
			return false;
		}
		return TryGetChildIndex(_entity.ID, out _index);
	}

	public bool TryGetChildIndex(uint _entityId, out int _index)
	{
		return mAllChildDic.TryGetValue(_entityId, out _index);
	}

	public Entity GetEntityByChildIndex(World _world, int _childIndex)
	{
		if (_world == null)
		{
			return null;
		}
		foreach (KeyValuePair<uint, int> item in mAllChildDic)
		{
			if (item.Value == _childIndex)
			{
				return _world.GetEntity(item.Key);
			}
		}
		return null;
	}

	public override void OnReset()
	{
		mAllChildDic.Clear();
		mAutoDestroyChildIdSet.Clear();
		mOriginalChildConfigDic.Clear();
	}
}
