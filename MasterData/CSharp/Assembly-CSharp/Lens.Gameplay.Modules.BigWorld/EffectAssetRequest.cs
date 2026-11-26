using System;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Log;
using Lens.Framework;
using UnityEngine;
using YooAsset;

namespace Lens.Gameplay.Modules.BigWorld;

public class EffectAssetRequest : IClass, IComparable<EffectAssetRequest>
{
	public enum ERequestState
	{
		None,
		Loading,
		Complete,
		Failed
	}

	public EStreamLoadPriority streamLoadPriority { get; private set; }

	public EStreamLoadSubPriority streamLoadSubPriority { get; private set; }

	public string assetPath { get; private set; }

	public int requestHandle { get; private set; }

	public GameObject obj { get; private set; }

	public int assetCount { get; private set; }

	public ERequestState requestState { get; private set; }

	protected AssetOperation assetHandle { get; private set; }

	protected Action<GameObject, ERequestState> onComplete { get; private set; }

	protected LoadPriority loadPriority { get; private set; }

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void SetLoadPriority(LoadPriority loadPriority)
	{
		this.loadPriority = loadPriority;
	}

	public void RegisterComplete(Action<GameObject, ERequestState> _onComplete)
	{
		onComplete = (Action<GameObject, ERequestState>)Delegate.Combine(onComplete, _onComplete);
	}

	public void StartStreamLoadAsync()
	{
		if (requestState == ERequestState.None)
		{
			requestState = ERequestState.Loading;
			assetHandle = ExternalManager.GLoadAssetNew(assetPath, OnLoadHandler, ExternalManager.ELoadMode.Async, loadPriority);
		}
	}

	public void StartStreamLoadSync()
	{
		if (requestState != ERequestState.Complete && requestState != ERequestState.Failed)
		{
			if (!assetHandle.IsValid)
			{
				assetHandle = ExternalManager.GLoadAssetNew(assetPath, OnLoadHandler, ExternalManager.ELoadMode.Sync, loadPriority);
				return;
			}
			assetHandle.Dispose();
			assetHandle = ExternalManager.GLoadAssetNew(assetPath, OnLoadHandler, ExternalManager.ELoadMode.Sync, loadPriority);
		}
	}

	public void ReleaseHandle()
	{
		onComplete = null;
		if (assetHandle.IsValid)
		{
			assetHandle.Dispose();
			requestState = ERequestState.None;
		}
	}

	private void OnLoadHandler(object o, AssetOperation _assetHandle)
	{
		assetHandle = _assetHandle;
		if (assetHandle.Success)
		{
			requestState = ERequestState.Complete;
			obj = o as GameObject;
			onComplete?.Invoke(obj, requestState);
		}
		else
		{
			requestState = ERequestState.Failed;
			MJLog.LogError("{0}:特效加载失败!!!!!!!", assetPath, ELogModule.Effect);
			onComplete?.Invoke(null, requestState);
		}
	}

	public void SetStreamLoadPriority(EStreamLoadPriority _streamLoadPriority)
	{
		streamLoadPriority = _streamLoadPriority;
	}

	public void SetStreamLoadSubPriority(EStreamLoadSubPriority _streamLoadSubPriority)
	{
		streamLoadSubPriority = _streamLoadSubPriority;
	}

	public void SetRequestHandle(int _requestHandle)
	{
		requestHandle = _requestHandle;
	}

	public void SetAssetPath(string _assetPath)
	{
		assetPath = _assetPath;
	}

	public void SetAssetCount(int _assetCount)
	{
		assetCount = _assetCount;
	}

	public void OnReset()
	{
		assetPath = null;
		requestState = ERequestState.None;
		assetCount = 0;
		streamLoadPriority = EStreamLoadPriority.PriorityLow;
		onComplete = null;
		assetHandle.Dispose();
	}

	public int CompareTo(EffectAssetRequest other)
	{
		if (streamLoadSubPriority != other.streamLoadSubPriority)
		{
			return streamLoadPriority.CompareTo(other.streamLoadPriority);
		}
		return requestHandle.CompareTo(other.requestHandle);
	}
}
