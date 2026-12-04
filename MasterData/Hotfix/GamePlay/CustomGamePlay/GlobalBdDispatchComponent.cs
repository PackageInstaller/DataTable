using System.Collections.Generic;
using CSnap.Core;

namespace CustomGamePlay;

[Singleton]
[DontSerialize]
public class GlobalBdDispatchComponent : BaseComponent
{
	private Dictionary<float, List<int>> mTimeToPassiveGroupsDic = new Dictionary<float, List<int>>();

	private List<float> mTmpList = new List<float>();

	public void Init(World _world)
	{
		int levelDifficultId = LevelUtils.GetLevelDifficultId(_world);
		foreach (KeyValuePair<int, float[]> item in GameConfigManager.GetTables(_world).TbPVEPOIStageConfig.Get(levelDifficultId).DifficultyAddBuff)
		{
			RegisterGlobalPassiveGroupTime(_world, item.Key, item.Value);
		}
	}

	private void RegisterGlobalPassiveGroupTime(World _world, int _passiveGroupId, float[] _secs)
	{
		foreach (float key in _secs)
		{
			if (!mTimeToPassiveGroupsDic.TryGetValue(key, out List<int> value))
			{
				value = CollectionPool<List<int>, int>.Get();
				mTimeToPassiveGroupsDic.Add(key, value);
			}
			value.Add(_passiveGroupId);
		}
	}

	public void PopPassiveGroupIdListByTime(float _time, List<int> _recvList)
	{
		mTmpList.Clear();
		foreach (float key in mTimeToPassiveGroupsDic.Keys)
		{
			if (!(_time < key))
			{
				mTmpList.Add(key);
			}
		}
		foreach (float mTmp in mTmpList)
		{
			List<int> list = mTimeToPassiveGroupsDic[mTmp];
			_recvList.AddRange(list);
			CollectionPool<List<int>, int>.Release(list);
			mTimeToPassiveGroupsDic.Remove(mTmp);
		}
	}

	public override void OnReset()
	{
		foreach (List<int> value in mTimeToPassiveGroupsDic.Values)
		{
			CollectionPool<List<int>, int>.Release(value);
		}
		mTimeToPassiveGroupsDic.Clear();
	}
}
