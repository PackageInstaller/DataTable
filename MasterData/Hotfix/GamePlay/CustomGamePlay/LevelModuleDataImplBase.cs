#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class LevelModuleDataImplBase : IResetable
{
	protected World mWorld;

	protected EModuleCfgType mModuleType;

	protected List<Entity> mAllEntityList;

	protected HashSet<uint> mEntityIdSet;

	protected Dictionary<string, List<Entity>> mEventNameToEntityListDic;

	private List<Entity> mDefaultList;

	public EModuleCfgType GetModuleType()
	{
		return mModuleType;
	}

	public void Init(World _world, EModuleCfgType _moduleType)
	{
		mWorld = _world;
		mModuleType = _moduleType;
		ReGetListPool();
		OnInit();
	}

	protected virtual void OnInit()
	{
	}

	public void ReGetListPool()
	{
		mDefaultList = CollectionPool<List<Entity>, Entity>.Get();
		mAllEntityList = CollectionPool<List<Entity>, Entity>.Get();
		mEntityIdSet = CollectionPool<HashSet<uint>, uint>.Get();
		mEventNameToEntityListDic = CollectionPool<Dictionary<string, List<Entity>>, KeyValuePair<string, List<Entity>>>.Get();
	}

	public void Reset()
	{
		OnReset();
		ResetBaseContainer();
	}

	private void ResetBaseContainer()
	{
		if (mDefaultList != null)
		{
			CollectionPool<List<Entity>, Entity>.Release(mDefaultList);
			mDefaultList = null;
		}
		if (mAllEntityList != null)
		{
			CollectionPool<List<Entity>, Entity>.Release(mAllEntityList);
			mAllEntityList = null;
		}
		if (mEntityIdSet != null)
		{
			CollectionPool<HashSet<uint>, uint>.Release(mEntityIdSet);
			mEntityIdSet = null;
		}
		if (mEventNameToEntityListDic == null)
		{
			return;
		}
		foreach (List<Entity> value in mEventNameToEntityListDic.Values)
		{
			CollectionPool<List<Entity>, Entity>.Release(value);
		}
		CollectionPool<Dictionary<string, List<Entity>>, KeyValuePair<string, List<Entity>>>.Release(mEventNameToEntityListDic);
		mEventNameToEntityListDic = null;
	}

	protected virtual void OnReset()
	{
	}

	public bool IsInitialized()
	{
		if (mDefaultList != null && mAllEntityList != null && mEntityIdSet != null)
		{
			return mEventNameToEntityListDic != null;
		}
		return false;
	}

	public void EnsureInitialized()
	{
		if (!IsInitialized())
		{
			Log.Error($"[DataProcess][DynamicData]EnsureInitialized Error!!!  Module : {mModuleType} ResetBaseContainer && ReGetListPool");
			ResetBaseContainer();
			ReGetListPool();
		}
	}

	public void RegisterEntity(Entity _entity)
	{
		EnsureInitialized();
		if (_entity == null)
		{
			Log.Error($"[DataProcess][DynamicData]RegisterEntity Error!!! Entity Is Null!!! Module : {mModuleType}");
		}
		else if (mEntityIdSet.Add(_entity.ID))
		{
			mAllEntityList.Add(_entity);
			if (TryGetEventName(_entity, out string _eventName))
			{
				AddToEventNameDic(_eventName, _entity);
			}
			OnRegisterEntity(_entity);
		}
	}

	protected virtual void OnRegisterEntity(Entity _entity)
	{
	}

	public void UnRegisterEntity(Entity _entity)
	{
		if (_entity != null && mEntityIdSet.Remove(_entity.ID))
		{
			mAllEntityList.Remove(_entity);
			if (TryGetEventName(_entity, out string _eventName))
			{
				RemoveFromEventNameDic(_eventName, _entity);
			}
			OnUnRegisterEntity(_entity);
		}
	}

	protected virtual void OnUnRegisterEntity(Entity _entity)
	{
	}

	protected virtual bool TryGetEventName(Entity _entity, out string _eventName)
	{
		_eventName = string.Empty;
		return false;
	}

	protected void AddToEventNameDic(string _eventName, Entity _entity)
	{
		if (string.IsNullOrEmpty(_eventName))
		{
			Log.Error($"[DataProcess][DynamicData]AddToEventNameDic Error!!! EventName IsNullOrEmpty!!! Module : {mModuleType}");
			return;
		}
		if (_entity == null)
		{
			Log.Error($"[DataProcess][DynamicData]AddToEventNameDic Error!!! Entity Is Null!!! Module : {mModuleType}");
			return;
		}
		if (mEventNameToEntityListDic == null)
		{
			Log.Error($"[DataProcess][DynamicData]AddToEventNameDic Error!!! mEventNameToEntityListDic Is Null!!! Module : {mModuleType}");
			return;
		}
		if (!mEventNameToEntityListDic.TryGetValue(_eventName, out List<Entity> value))
		{
			value = CollectionPool<List<Entity>, Entity>.Get();
			mEventNameToEntityListDic.Add(_eventName, value);
		}
		value.Add(_entity);
	}

	protected void RemoveFromEventNameDic(string _eventName, Entity _entity)
	{
		List<Entity> value;
		if (string.IsNullOrEmpty(_eventName))
		{
			Log.Error($"[DataProcess][DynamicData]RemoveFromEventNameDic Error!!! EventName IsNullOrEmpty!!! Module : {mModuleType}");
		}
		else if (_entity == null)
		{
			Log.Error($"[DataProcess][DynamicData]RemoveFromEventNameDic Error!!! Entity Is Null!!! Module : {mModuleType}");
		}
		else if (mEventNameToEntityListDic != null && mEventNameToEntityListDic.TryGetValue(_eventName, out value))
		{
			value.Remove(_entity);
		}
	}

	public void GetAllEntityIdSafe(List<uint> _receiveList)
	{
		if (_receiveList == null)
		{
			Log.Error($"[DataProcess][DynamicData]GetAllEntityId Error!!! ReceiveList Is Null!!! Module : {mModuleType}");
		}
		else
		{
			if (mEntityIdSet == null)
			{
				return;
			}
			foreach (uint item in mEntityIdSet)
			{
				_receiveList.Add(item);
			}
		}
	}

	public HashSet<uint> GetAllEntityId()
	{
		return mEntityIdSet;
	}

	public List<Entity> GetEntityListByEventName(string _eventName)
	{
		if (string.IsNullOrEmpty(_eventName))
		{
			Log.Error($"[DataProcess][DynamicData]GetAllEntityByEventName Error!!! EventName Is Null!!! Module : {mModuleType}");
			return mDefaultList;
		}
		if (mEventNameToEntityListDic == null)
		{
			if (mDefaultList == null)
			{
				mDefaultList = CollectionPool<List<Entity>, Entity>.Get();
			}
			return mDefaultList;
		}
		if (!mEventNameToEntityListDic.TryGetValue(_eventName, out List<Entity> value))
		{
			return mDefaultList;
		}
		return value;
	}

	public void GetEntityIdListByEventName(string _eventName, List<uint> _receiveList)
	{
		if (string.IsNullOrEmpty(_eventName))
		{
			Log.Error($"[DataProcess][DynamicData]GetAllEntityIdByEventName Error!!! EventName Is Null!!! Module : {mModuleType}");
		}
		else if (_receiveList == null)
		{
			Log.Error($"[DataProcess][DynamicData]GetAllEntityIdByEventName Error!!! ReceiveList Is Null!!! Module : {mModuleType} EventName : {_eventName}");
		}
		else
		{
			if (mEventNameToEntityListDic == null || !mEventNameToEntityListDic.TryGetValue(_eventName, out List<Entity> value))
			{
				return;
			}
			foreach (Entity item in value)
			{
				_receiveList.Add(item.ID);
			}
		}
	}

	public Entity GetEntityByEventName(string _eventName, int _index = 0)
	{
		List<Entity> entityListByEventName = GetEntityListByEventName(_eventName);
		if (entityListByEventName == null)
		{
			return null;
		}
		if (_index >= 0 && _index < entityListByEventName.Count)
		{
			return entityListByEventName[_index];
		}
		return null;
	}
}
