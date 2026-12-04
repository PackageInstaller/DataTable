using System;
using System.Collections.Generic;

namespace IQIGame.Onigao.GamePlay;

public class DynParamEffectiveList
{
	public class DynParamEffectiveValue
	{
		private List<BaseEntityDynamicParam> _paramList = new List<BaseEntityDynamicParam>();

		private List<LevelPlayBaseEntity> _entityList = new List<LevelPlayBaseEntity>();

		private DynParamEffectiveList parent;

		private int _updateCount;

		public EntityDynamicParamType paramType { get; }

		public IReadOnlyList<BaseEntityDynamicParam> paramList => _paramList;

		public IReadOnlyList<LevelPlayBaseEntity> entityList => _entityList;

		public int Count => _paramList.Count;

		public DynParamEffectiveValue(EntityDynamicParamType paramType, DynParamEffectiveList parent)
		{
			this.paramType = paramType;
			this.parent = parent;
		}

		public void Clear()
		{
			if (_paramList.Count != 0)
			{
				for (int i = 0; i < _paramList.Count; i++)
				{
					parent.InvokeRemoveParam(_paramList.get_Item(i), _entityList.get_Item(i));
				}
				_paramList.Clear();
				_entityList.Clear();
				parent.InvokeListChanged(this);
			}
		}

		public void RemoveParam(BaseEntityDynamicParam paramValue, LevelPlayBaseEntity entity)
		{
			_paramList.Remove(paramValue);
			_entityList.Remove(entity);
			_updateCount++;
		}

		public void AddParam(BaseEntityDynamicParam paramValue, LevelPlayBaseEntity entity)
		{
			_paramList.Add(paramValue);
			_entityList.Add(entity);
			_updateCount++;
		}

		public void EndUpdate()
		{
			if (_updateCount != 0)
			{
				_updateCount = 0;
				parent.InvokeListChanged(this);
			}
		}
	}

	private List<BaseEntityDynamicParam> _tmpAddList = new List<BaseEntityDynamicParam>();

	private List<BaseEntityDynamicParam> _tmpRemoveList = new List<BaseEntityDynamicParam>();

	public DynParamEffectiveValue[] allParamMapping { get; } = new DynParamEffectiveValue[EntityDynamicParamTypeUtil.EnumLength];

	public event Action<BaseEntityDynamicParam, LevelPlayBaseEntity> onParamEffectAdded;

	public event Action<BaseEntityDynamicParam, LevelPlayBaseEntity> onParamEffectRemoved;

	public event Action<EntityDynamicParamType, IReadOnlyList<BaseEntityDynamicParam>, IReadOnlyList<LevelPlayBaseEntity>> onParamListChanged;

	public DynParamEffectiveList()
	{
		for (int i = 1; i < allParamMapping.Length; i++)
		{
			allParamMapping[i] = new DynParamEffectiveValue((EntityDynamicParamType)i, this);
		}
	}

	public int GetDynParamTypeCount(EntityDynamicParamType paramType)
	{
		return allParamMapping[(int)paramType].Count;
	}

	public DynParamEffectiveValue GetDynParamEffectiveValue(EntityDynamicParamType paramType)
	{
		return allParamMapping[(int)paramType];
	}

	public void Clear()
	{
		for (int i = 1; i < allParamMapping.Length; i++)
		{
			allParamMapping[i].Clear();
		}
	}

	public void UpdateParamEffectives(Dictionary<BaseEntityDynamicParam, LevelPlayBaseEntity> lastMapping, Dictionary<BaseEntityDynamicParam, LevelPlayBaseEntity> updateMapping)
	{
		if (updateMapping.Count == 0)
		{
			Clear();
			return;
		}
		_tmpAddList.Clear();
		_tmpRemoveList.Clear();
		foreach (KeyValuePair<BaseEntityDynamicParam, LevelPlayBaseEntity> item in updateMapping)
		{
			BaseEntityDynamicParam key = item.Key;
			if (!lastMapping.ContainsKey(key))
			{
				_tmpAddList.Add(key);
			}
		}
		foreach (KeyValuePair<BaseEntityDynamicParam, LevelPlayBaseEntity> item2 in lastMapping)
		{
			BaseEntityDynamicParam key2 = item2.Key;
			if (!updateMapping.ContainsKey(key2))
			{
				_tmpRemoveList.Add(key2);
			}
		}
		if (_tmpAddList.Count != 0 || _tmpRemoveList.Count != 0)
		{
			for (int i = 0; i < _tmpRemoveList.Count; i++)
			{
				BaseEntityDynamicParam baseEntityDynamicParam = _tmpRemoveList.get_Item(i);
				LevelPlayBaseEntity entity = lastMapping.get_Item(baseEntityDynamicParam);
				allParamMapping[(int)baseEntityDynamicParam.type].RemoveParam(baseEntityDynamicParam, entity);
				InvokeRemoveParam(baseEntityDynamicParam, entity);
			}
			for (int j = 0; j < _tmpAddList.Count; j++)
			{
				BaseEntityDynamicParam baseEntityDynamicParam2 = _tmpAddList.get_Item(j);
				LevelPlayBaseEntity entity2 = updateMapping.get_Item(baseEntityDynamicParam2);
				allParamMapping[(int)baseEntityDynamicParam2.type].AddParam(baseEntityDynamicParam2, entity2);
				InvokeAddParam(baseEntityDynamicParam2, entity2);
			}
			for (int k = 1; k < allParamMapping.Length; k++)
			{
				allParamMapping[k].EndUpdate();
			}
		}
	}

	private void InvokeAddParam(BaseEntityDynamicParam paramValue, LevelPlayBaseEntity entity)
	{
		onParamEffectAdded?.Invoke(paramValue, entity);
	}

	private void InvokeRemoveParam(BaseEntityDynamicParam paramValue, LevelPlayBaseEntity entity)
	{
		onParamEffectRemoved?.Invoke(paramValue, entity);
	}

	private void InvokeListChanged(DynParamEffectiveValue value)
	{
		onParamListChanged?.Invoke(value.paramType, value.paramList, value.entityList);
	}
}
