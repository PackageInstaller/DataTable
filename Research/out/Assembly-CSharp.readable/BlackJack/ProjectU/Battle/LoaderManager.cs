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

	public bool AddLoader(LoaderBase p1)
	{
		int num = p1.ID();
		if (!LoaderDict.ContainsKey(num) && !MonoSingleton<CharacterResourceManager>.Instance.ContainCharacter(num))
		{
			LoaderDict.Add(num, p1);
			return true;
		}
		return false;
	}

	public void StartLoad(Action p1, bool p2 = false)
	{
		meState = E_STATE.E_LOADING;
		if (p1 != null)
		{
			mFinishLoaderCBList.Add(p1);
		}
		miLoadCount = 0;
		miLoadTick = 0;
		foreach (LoaderBase value in LoaderDict.Values)
		{
			if (value.LoadState != LoaderBase.LoaderState.Running && value.LoadState != LoaderBase.LoaderState.End)
			{
				miLoadCount += value.StartLoad(OnCompleteLoadAll, p2);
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

	public UnityEngine.Object GetResource(string p1, bool p2 = true)
	{
		return GetResource<UnityEngine.Object>(p1);
	}

	public T GetResource<T>(string p1) where T : UnityEngine.Object
	{
		if (!TryGetResource<T>(p1, out var p2))
		{
			bool hasInstance = Singleton<BattleResourceScheduler>.HasInstance;
			if (hasInstance)
			{
				Singleton<BattleResourceScheduler>.Instance.LogSyncFallback(p1, "LoaderManager.GetResource");
			}
			p2 = ResourceManager.Instance.LoadAssetSync<T>(p1);
			if (hasInstance)
			{
				Singleton<BattleResourceScheduler>.Instance.RegisterSyncResource(p1, p2);
			}
		}
		return p2;
	}

	public bool TryGetResource<T>(string p1, out T p2) where T : UnityEngine.Object
	{
		p2 = MonoSingleton<CharacterResourceManager>.Instance.GetResource<T>(p1);
		bool flag = p2 != null;
		if (!flag && Singleton<BattleResourceScheduler>.HasInstance)
		{
			flag = Singleton<BattleResourceScheduler>.Instance.TryGetResource<T>(p1, out p2);
		}
		return flag;
	}

	private void OnCompleteLoadAll(LoaderBase p1)
	{
		MonoSingleton<CharacterResourceManager>.Instance.AddCharacter(p1.ID(), p1.GetResObjMap());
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
