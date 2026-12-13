using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.ProjectU.Scene;
using UnityEngine;

namespace BlackJack.ProjectU.Battle;

public class LoaderManager : Singleton<LoaderManager>
{
	public enum E_STATE
	{
		E_IDLE,
		E_LOADING,
		E_LOADEND
	}

	protected List<Action> mFinishLoaderCBList = new List<Action>();

	protected Dictionary<int, LoaderBase> mLoaderDict = new Dictionary<int, LoaderBase>(64);

	private int miLoadCount;

	private int miLoadTick;

	private E_STATE meState;

	protected Dictionary<int, LoaderBase> LoaderDict
	{
		get
		{
			if (mLoaderDict == null)
			{
				mLoaderDict = new Dictionary<int, LoaderBase>(64);
			}
			return mLoaderDict;
		}
	}

	public bool AddLoader(LoaderBase _1)
	{
		int num = _1.ID();
		if (!LoaderDict.ContainsKey(num) && !MonoSingleton<CharacterResourceManager>.Instance.ContainCharacter(num))
		{
			LoaderDict.Add(num, _1);
			return true;
		}
		return false;
	}

	public void StartLoad(Action _1, bool _1 = false)
	{
		meState = E_STATE.E_LOADING;
		if (_1 != null)
		{
			mFinishLoaderCBList.Add(_1);
		}
		miLoadCount = 0;
		miLoadTick = 0;
		foreach (LoaderBase value in LoaderDict.Values)
		{
			if (value.LoadState != LoaderBase.LoaderState.Running && value.LoadState != LoaderBase.LoaderState.End)
			{
				miLoadCount += value.StartLoad(OnCompleteLoadAll, _1);
			}
		}
		if (miLoadCount == 0)
		{
			CallFinishLoaderCB();
			LoaderDict.Clear();
			meState = E_STATE.E_LOADEND;
		}
	}

	public bool IsLoadEnd()
	{
		return meState == E_STATE.E_LOADEND;
	}

	public void Clear()
	{
		foreach (LoaderBase value in LoaderDict.Values)
		{
			value.Clear();
		}
		if (mLoaderDict != null)
		{
			mLoaderDict.Clear();
			mLoaderDict = null;
		}
	}

	public UnityEngine.Object GetResource(string _1, bool _1 = true)
	{
		return GetResource<UnityEngine.Object>(_1);
	}

	public T GetResource<T>(string _1) where T : UnityEngine.Object
	{
		if (!TryGetResource<T>(_1, out var _2))
		{
			bool hasInstance = Singleton<BattleResourceScheduler>.HasInstance;
			if (hasInstance)
			{
				Singleton<BattleResourceScheduler>.Instance.LogSyncFallback(_1, "LoaderManager.GetResource");
			}
			_2 = ResourceManager.Instance.LoadAssetSync<T>(_1);
			if (hasInstance)
			{
				Singleton<BattleResourceScheduler>.Instance.RegisterSyncResource(_1, _2);
			}
		}
		return _2;
	}

	public bool TryGetResource<T>(string _1, out T _1) where T : UnityEngine.Object
	{
		_1 = MonoSingleton<CharacterResourceManager>.Instance.GetResource<T>(_1);
		bool flag = _1 != null;
		if (!flag && Singleton<BattleResourceScheduler>.HasInstance)
		{
			flag = Singleton<BattleResourceScheduler>.Instance.TryGetResource<T>(_1, out _1);
		}
		return flag;
	}

	private void OnCompleteLoadAll(LoaderBase _1)
	{
		MonoSingleton<CharacterResourceManager>.Instance.AddCharacter(_1.ID(), _1.GetResObjMap());
		miLoadTick++;
		if (miLoadTick == miLoadCount)
		{
			CallFinishLoaderCB();
			LoaderDict.Clear();
			meState = E_STATE.E_LOADEND;
		}
	}

	private void CallFinishLoaderCB()
	{
		List<Action> list = new List<Action>(mFinishLoaderCBList);
		mFinishLoaderCBList.Clear();
		foreach (Action item in list)
		{
			item?.Invoke();
		}
	}
}
