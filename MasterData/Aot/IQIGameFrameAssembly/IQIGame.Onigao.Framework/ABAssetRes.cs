using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.U2D;

namespace IQIGame.Onigao.Framework;

public class ABAssetRes : Res
{
	private string _ownerBundleName = string.Empty;

	private List<IRes> _depBundleList = new List<IRes>();

	private bool _hasRetainDep;

	protected AssetBundleRequest _assetBundleRequest;

	public override ResType ResType => ResType.ABAsset;

	public override uint MaxStore => 60u;

	public string OwnerBundleName
	{
		get
		{
			return _ownerBundleName;
		}
		protected set
		{
			_ownerBundleName = value;
		}
	}

	public override UnityEngine.Object Asset
	{
		get
		{
			return base.Asset;
		}
		protected set
		{
			base.Asset = value;
		}
	}

	public Type AssetType { get; private set; }

	public static ABAssetRes Create(string assetName)
	{
		ABAssetRes aBAssetRes = ClassPool.Get<ABAssetRes>();
		aBAssetRes.AssetName = assetName;
		if (FrameworkEntry.Res.ContainsAsset(aBAssetRes.AssetName))
		{
			aBAssetRes.OwnerBundleName = FrameworkEntry.Res.GetBundleName(aBAssetRes.AssetName);
		}
		return aBAssetRes;
	}

	public override void OnReset()
	{
		_depBundleList.Clear();
		_assetBundleRequest = null;
		OwnerBundleName = string.Empty;
		_hasRetainDep = false;
		AssetType = null;
		base.OnReset();
	}

	public override void Put2Pool()
	{
		ClassPool.Put(this);
	}

	public override List<IRes> GetAndRetainDependResList()
	{
		if (!_hasRetainDep)
		{
			_hasRetainDep = true;
			if (!string.IsNullOrEmpty(OwnerBundleName))
			{
				IRes res = FrameworkEntry.Res.GetRes(OwnerBundleName, ResType.AssetBundle, CreateNew: true);
				res.Retain();
				_depBundleList.Add(res);
			}
		}
		return _depBundleList;
	}

	public override void InitAssetType(Type resType)
	{
		AssetType = resType;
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
		if (_depBundleList.Count <= 0)
		{
			Debug.LogError("Asset has not ab dep:" + AssetName);
			OnResLoadFaild();
			return false;
		}
		if (!(_depBundleList[0] is AssetBundleRes assetBundleRes))
		{
			Debug.LogError("BundleRes is null,Load Asset is:" + AssetName);
			OnResLoadFaild();
			return false;
		}
		State = ResState.Loading;
		string assetNameInBundle = Singleton<FilePathHelper>.Instance.GetAssetNameInBundle(AssetName);
		AssetBundle assetBundle = assetBundleRes.AssetBundle;
		if (assetBundle == null)
		{
			Debug.LogError("Fail Load Asset,AssetBundle is null:" + assetBundleRes.AssetName);
			OnResLoadFaild();
			return false;
		}
		UnityEngine.Object obj = ((!(AssetType != null)) ? assetBundle.LoadAsset(assetNameInBundle) : assetBundle.LoadAsset(assetNameInBundle, AssetType));
		if (obj == null)
		{
			Debug.LogError("Failed Load ABAsset:" + AssetName);
			OnResLoadFaild();
			return false;
		}
		Asset = obj;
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
		if (_depBundleList.Count <= 0)
		{
			Debug.LogError("Asset has not ab dep:" + AssetName);
			OnResLoadFaild();
			finishCallback();
			yield break;
		}
		if (!(_depBundleList[0] is AssetBundleRes assetBundleRes))
		{
			Debug.LogError("BundleRes is null,Load Asset is:" + AssetName);
			OnResLoadFaild();
			finishCallback();
			yield break;
		}
		string assetNameInBundle = Singleton<FilePathHelper>.Instance.GetAssetNameInBundle(AssetName);
		AssetBundle assetBundle = assetBundleRes.AssetBundle;
		if (assetBundle == null)
		{
			Debug.LogError("Fail Load Asset,AssetBundle is null:" + assetBundleRes.AssetName);
			OnResLoadFaild();
			finishCallback();
			yield break;
		}
		AssetBundleRequest assetRequest = (_assetBundleRequest = ((!(AssetType != null)) ? assetBundle.LoadAssetAsync(assetNameInBundle) : assetBundle.LoadAssetAsync(assetNameInBundle, AssetType)));
		yield return assetRequest;
		_assetBundleRequest = null;
		if (!assetRequest.isDone)
		{
			Debug.LogError("AssetRequest Not Done:" + AssetName);
			OnResLoadFaild();
			finishCallback();
			yield break;
		}
		Asset = assetRequest.asset;
		if (Asset == null)
		{
			Debug.LogError("Failed Load ABAsset:" + AssetName);
			OnResLoadFaild();
			finishCallback();
			yield break;
		}
		State = ResState.Ready;
		finishCallback();
		if (RefCount <= 0)
		{
			OnReleaseRes();
			ResManager.NotifyResManagerClear();
		}
	}

	protected override float CalculateProgress()
	{
		if (_assetBundleRequest == null)
		{
			return 0f;
		}
		return _assetBundleRequest.progress;
	}

	protected override void OnReleaseRes()
	{
		if (Asset != null)
		{
			if (!(Asset is GameObject) && !(Asset is SpriteAtlas))
			{
				Resources.UnloadAsset(Asset);
			}
			Asset = null;
		}
		if (_depBundleList.Count > 0)
		{
			for (int i = 0; i < _depBundleList.Count; i++)
			{
				_depBundleList[i].Release();
			}
			_depBundleList.Clear();
		}
		_hasRetainDep = false;
		State = ResState.Waiting;
	}
}
