#define LOG_WARNING
#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;

namespace CustomGamePlay;

[Singleton]
[DontSerialize]
public class GameLevelDynamicDataCacheComponent : BaseComponent
{
	private Dictionary<EModuleCfgType, LevelModuleDataImplBase> mModuleImplDic = new Dictionary<EModuleCfgType, LevelModuleDataImplBase>();

	private Dictionary<ETeam, List<int>> mGlobalPassiveDic = new Dictionary<ETeam, List<int>>();

	public void AddSubModuleImpl(LevelModuleDataImplBase _impl)
	{
		EModuleCfgType moduleType = _impl.GetModuleType();
		if (mModuleImplDic.TryGetValue(moduleType, out LevelModuleDataImplBase value))
		{
			value.Reset();
			CommonObjectPool.Instance().RecycleToPool(ref value);
			mModuleImplDic.Remove(moduleType);
			Log.Warning($"[LevelProcess][DataProcess][DynamicData]GameLevelDynamicDataCacheComponent AddSubModuleImpl Error!!! Already Has Impl Of Module : {moduleType}!!!");
		}
		mModuleImplDic.Add(moduleType, _impl);
		Log.Publish($"[LevelProcess][DataProcess][DynamicData]GameLevelDynamicDataCacheComponent AddSubModuleImpl Success!!! Module : 【{moduleType}】!!!");
	}

	public T GetSubModuleImpl<T>(EModuleCfgType _moduleType) where T : LevelModuleDataImplBase
	{
		if (mModuleImplDic.TryGetValue(_moduleType, out LevelModuleDataImplBase value))
		{
			if (value is T result)
			{
				return result;
			}
			return null;
		}
		return null;
	}

	public void AddGlobalPassive(ETeam _team, List<int> _newPassive)
	{
		if (!mGlobalPassiveDic.TryGetValue(_team, out List<int> value))
		{
			value = CollectionPool<List<int>, int>.Get();
			mGlobalPassiveDic.Add(_team, value);
		}
		value.AddRange(_newPassive);
	}

	public void GetGlobalPassive(ETeam _team, List<int> _recvList)
	{
		if (mGlobalPassiveDic.TryGetValue(_team, out List<int> value))
		{
			_recvList.AddRange(value);
		}
	}

	public List<int> GetGlobalPassiveUnsafe(ETeam _team)
	{
		if (!mGlobalPassiveDic.TryGetValue(_team, out List<int> value))
		{
			return null;
		}
		return value;
	}

	public void RemoveGlobalPassive(ETeam _team, List<int> _removePassive)
	{
		if (!mGlobalPassiveDic.TryGetValue(_team, out List<int> value))
		{
			return;
		}
		for (int i = 0; i < _removePassive.Count; i++)
		{
			for (int j = value.Count; j >= 0; j++)
			{
				if (value[j] == _removePassive[i])
				{
					value.RemoveAt(j);
				}
			}
		}
	}

	public void ClearGlobalPassive(ETeam _team)
	{
		if (mGlobalPassiveDic.TryGetValue(_team, out List<int> value))
		{
			value.Clear();
		}
	}

	public override void OnReset()
	{
		Log.Publish("[LevelProcess]GameLevelDynamicDataCacheComponent OnReset");
		foreach (LevelModuleDataImplBase value in mModuleImplDic.Values)
		{
			value.Reset();
			LevelModuleDataImplBase obj = value;
			CommonObjectPool.Instance().RecycleToPool(ref obj);
		}
		mModuleImplDic.Clear();
		foreach (List<int> value2 in mGlobalPassiveDic.Values)
		{
			CollectionPool<List<int>, int>.Release(value2);
		}
		mGlobalPassiveDic.Clear();
	}
}
