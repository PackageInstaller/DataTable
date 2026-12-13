using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Resource;
using UnityEngine;

namespace BlackJack.ProjectU.Battle;

public class LoaderBase
{
	public enum LoaderState
	{
		Init,
		Running,
		End
	}

	private const int mcsCountMax = 20;

	protected Action<LoaderBase> mFinishLoaderCB;

	protected int miResID;

	protected HashSet<string> msResNameList = new HashSet<string>();

	protected Dictionary<string, UnityEngine.Object> mResGameObjects = new Dictionary<string, UnityEngine.Object>();

	public LoaderState LoadState { get; set; }

	public LoaderBase(int _1)
	{
		LoadState = LoaderState.Init;
		miResID = _1;
	}

	public int ID()
	{
		return miResID;
	}

	protected virtual void CollectResource()
	{
	}

	public virtual int StartLoad(Action<LoaderBase> _1, bool _1 = false)
	{
		LoadState = LoaderState.Running;
		CollectResource();
		mFinishLoaderCB = _1;
		return LoadImpl(_1);
	}

	public void Clear()
	{
		mResGameObjects.Clear();
	}

	public Dictionary<string, UnityEngine.Object> GetResObjMap()
	{
		return mResGameObjects;
	}

	protected virtual int LoadImpl(bool _1 = false)
	{
		int num = 0;
		if (msResNameList.Count > 0)
		{
			num = ((msResNameList.Count <= 20) ? 1 : ((msResNameList.Count + 20 - 1) / 20));
			Debug.Log($"[LoaderBase] ID: {miResID}, : Num: {msResNameList.Count}, QueueCount: {num}");
			if (msResNameList.Count > 20)
			{
				Dictionary<int, HashSet<string>> dictionary = new Dictionary<int, HashSet<string>>(10);
				int num2 = 0;
				foreach (string msResName in msResNameList)
				{
					int key = num2 / 20;
					if (!dictionary.ContainsKey(key))
					{
						dictionary.Add(key, new HashSet<string>());
					}
					dictionary.get_Item(key).Add(msResName);
					num2++;
				}
				foreach (HashSet<string> value in dictionary.Values)
				{
					ResourceManager.Instance.StartLoadAssetsCorutineEx(value, mResGameObjects, OnCompleteLoad, _1);
				}
			}
			else
			{
				ResourceManager.Instance.StartLoadAssetsCorutineEx(msResNameList, mResGameObjects, OnCompleteLoad, _1);
				num = 1;
			}
		}
		return num;
	}

	private void OnCompleteLoad()
	{
		if (mFinishLoaderCB != null)
		{
			mFinishLoaderCB(this);
		}
		LoadState = LoaderState.End;
	}

	public void AddResourcePath(string _1)
	{
		if (!string.IsNullOrEmpty(_1))
		{
			msResNameList.Add(_1);
		}
	}
}
