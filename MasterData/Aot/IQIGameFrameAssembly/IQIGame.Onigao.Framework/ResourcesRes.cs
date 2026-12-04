using System;
using System.Collections;
using UnityEngine;

namespace IQIGame.Onigao.Framework;

public class ResourcesRes : Res
{
	private ResourceRequest _ResourceRequest;

	public override ResType ResType => ResType.Resource;

	public Type AssetType { get; private set; }

	public static ResourcesRes Create(string assetName)
	{
		ResourcesRes resourcesRes = ClassPool.Get<ResourcesRes>();
		resourcesRes.AssetName = assetName;
		return resourcesRes;
	}

	public override void OnReset()
	{
		_ResourceRequest = null;
		AssetType = null;
		base.OnReset();
	}

	public override void Put2Pool()
	{
		ClassPool.Put(this);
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
		State = ResState.Loading;
		UnityEngine.Object obj = ((!(AssetType != null)) ? Resources.Load(AssetName) : Resources.Load(AssetName, AssetType));
		if (obj == null)
		{
			Debug.LogError("Failed to Load Asset From Resources:" + AssetName);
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
		ResourceRequest resourceRequest = (_ResourceRequest = ((!(AssetType != null)) ? Resources.LoadAsync(AssetName) : Resources.LoadAsync(AssetName, AssetType)));
		yield return resourceRequest;
		_ResourceRequest = null;
		if (!resourceRequest.isDone)
		{
			Debug.LogError("Failed to Load Resources:" + AssetName);
			OnResLoadFaild();
			finishCallback();
			yield break;
		}
		Asset = resourceRequest.asset;
		if (Asset == null)
		{
			Debug.LogError("Failed to Load Asset From Resources:" + AssetName);
			OnResLoadFaild();
			finishCallback();
		}
		else
		{
			State = ResState.Ready;
			finishCallback();
		}
	}

	protected override float CalculateProgress()
	{
		if (_ResourceRequest == null)
		{
			return 0f;
		}
		return _ResourceRequest.progress;
	}
}
