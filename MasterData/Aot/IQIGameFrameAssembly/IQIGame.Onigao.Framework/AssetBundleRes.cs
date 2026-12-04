using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace IQIGame.Onigao.Framework;

public class AssetBundleRes : Res
{
	private static readonly ListPoolImpl<string> _listPool = new ListPoolImpl<string>();

	private List<IRes> _depBundleList = new List<IRes>();

	private bool _hasRetainDep;

	private AssetBundleCreateRequest _assetBundleCreateRequest;

	public override ResType ResType => ResType.AssetBundle;

	public AssetBundle AssetBundle
	{
		get
		{
			return Asset as AssetBundle;
		}
		private set
		{
			Asset = value;
		}
	}

	public override List<IRes> GetAndRetainDependResList()
	{
		if (_hasRetainDep)
		{
			return _depBundleList;
		}
		_hasRetainDep = true;
		if (FrameworkEntry.Res.ContainsBundle(AssetName))
		{
			List<string> list = _listPool.Get();
			FrameworkEntry.Res.GetBundleDependences(AssetName, list);
			for (int i = 0; i < list.Count; i++)
			{
				string text = list[i];
				if (!string.IsNullOrEmpty(text))
				{
					IRes res = FrameworkEntry.Res.GetRes(text, ResType.AssetBundle, CreateNew: true);
					res.Retain();
					_depBundleList.Add(res);
				}
			}
			_listPool.Put(list);
		}
		return _depBundleList;
	}

	public static AssetBundleRes Create(string assetName)
	{
		AssetBundleRes assetBundleRes = ClassPool.Get<AssetBundleRes>();
		assetBundleRes.AssetName = assetName;
		return assetBundleRes;
	}

	public override void OnReset()
	{
		_depBundleList.Clear();
		_assetBundleCreateRequest = null;
		_hasRetainDep = false;
		base.OnReset();
	}

	public override void Put2Pool()
	{
		ClassPool.Put(this);
	}

	public override bool Load()
	{
		if (!CheckLoadAble())
		{
			WarnCancelSyncLoad();
			return false;
		}
		if (string.IsNullOrEmpty(AssetName))
		{
			return false;
		}
		if (!FrameworkEntry.Res.ContainsBundle(AssetName))
		{
			Debug.LogError("AssetBundle Load Fail,can't find name:" + AssetName);
			OnResLoadFaild();
			return false;
		}
		State = ResState.Loading;
		AssetBundle assetBundle = AssetBundle.LoadFromFile(Singleton<FilePathHelper>.Instance.GetBundlePath(AssetName, out var _), 0u, 16uL);
		if (assetBundle == null)
		{
			Debug.LogError("Load AssetBundle is null:" + AssetName);
			OnResLoadFaild();
			return false;
		}
		Asset = assetBundle;
		State = ResState.Ready;
		return true;
	}

	public override void LoadAsync()
	{
		if (CheckLoadAble())
		{
			if (string.IsNullOrEmpty(AssetName))
			{
				OnResLoadFaild();
				return;
			}
			State = ResState.Loading;
			FrameworkEntry.Res.PushIEnumeratorTask(this);
		}
	}

	public override IEnumerator DoIEnumeratorTask(Action finishCallback)
	{
		if (RefCount <= 0)
		{
			OnResLoadFaild();
			finishCallback();
			yield break;
		}
		if (!FrameworkEntry.Res.ContainsBundle(AssetName))
		{
			Debug.LogError("AssetBundle Load Fail,can't find name:" + AssetName);
			OnResLoadFaild();
			finishCallback();
			yield break;
		}
		string bundlePath = Singleton<FilePathHelper>.Instance.GetBundlePath(AssetName, out var _);
		AssetBundleCreateRequest abCreateRequest = (_assetBundleCreateRequest = AssetBundle.LoadFromFileAsync(bundlePath, 0u, 16uL));
		yield return abCreateRequest;
		_assetBundleCreateRequest = null;
		if (!abCreateRequest.isDone)
		{
			Debug.LogError("AssetBundleCreateRequest Not Done:" + AssetName);
			OnResLoadFaild();
			finishCallback();
			yield break;
		}
		AssetBundle = abCreateRequest.assetBundle;
		if (AssetBundle == null)
		{
			Debug.LogWarning("AssetBundleRes Load Finish with null:" + AssetName);
			OnResLoadFaild();
			finishCallback();
			yield break;
		}
		State = ResState.Ready;
		finishCallback();
		if (RefCount <= 0)
		{
			ResManager.NotifyResManagerClear();
		}
	}

	protected override float CalculateProgress()
	{
		if (_assetBundleCreateRequest == null)
		{
			return 0f;
		}
		return _assetBundleCreateRequest.progress;
	}

	protected override void OnZeroRef()
	{
	}

	protected override void OnReleaseRes()
	{
		if (AssetBundle != null)
		{
			AssetBundle.Unload(unloadAllLoadedObjects: true);
			AssetBundle = null;
		}
		if (_depBundleList.Count > 0)
		{
			for (int i = 0; i < _depBundleList.Count; i++)
			{
				_depBundleList[i].Release();
			}
			_depBundleList.Clear();
			ResManager.NotifyResManagerClear();
		}
		_hasRetainDep = false;
		State = ResState.Waiting;
	}
}
