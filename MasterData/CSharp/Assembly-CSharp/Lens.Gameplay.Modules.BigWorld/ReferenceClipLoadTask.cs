using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Log;
using Gameplay.Utility;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using UnityEngine;
using YooAsset;

namespace Lens.Gameplay.Modules.BigWorld;

public class ReferenceClipLoadTask
{
	public int overrideTypeId;

	public string stateName;

	public int version;

	public int clipCount;

	public bool isAsync;

	public int loadIndex;

	public ReferenceClip referenceClip;

	public AssetOperation[] clipHandles;

	public AnimationClip[] clips;

	public List<ClipMotion> clipMotions;

	public ReferenceClipLoadStatus status;

	public LoadPriority loadPriority;

	public int refCount;

	public float freeTime;

	public bool freeMark;

	public Action onComplete;

	public void AddRef()
	{
		refCount++;
	}

	public void RemoveRef()
	{
		refCount--;
		if (refCount <= 0)
		{
			freeTime = Time.time + (freeMark ? 0f : AnimatorControllerManager.CLIP_CACHE_TIME);
			freeMark = false;
		}
	}

	public void SetPreloadTask(string stateName, int overrideTypeId)
	{
		freeTime = float.MaxValue;
		refCount = 0;
		loadIndex = 0;
		this.stateName = stateName;
		this.overrideTypeId = overrideTypeId;
		status = ReferenceClipLoadStatus.Preload;
		onComplete = null;
	}

	public void SetData(ReferenceClip referenceClip, string stateName, List<ClipMotion> clipMotions)
	{
		freeTime = float.MaxValue;
		refCount = 0;
		loadIndex = 0;
		overrideTypeId = referenceClip.overrideTypeId;
		this.stateName = stateName;
		this.referenceClip = referenceClip;
		this.clipMotions = clipMotions;
		clipCount = referenceClip.clipPaths.Count;
		clips = new AnimationClip[clipCount];
		clipHandles = new AssetOperation[clipCount];
		status = ReferenceClipLoadStatus.UnLoad;
		isAsync = false;
	}

	public void Completed()
	{
		onComplete?.Invoke();
		onComplete = null;
	}

	public void SetTask(ReferenceClip referenceClip, string stateName, List<ClipMotion> clipMotions)
	{
		freeTime = float.MaxValue;
		refCount = 0;
		loadIndex = 0;
		overrideTypeId = referenceClip.overrideTypeId;
		this.stateName = stateName;
		this.referenceClip = referenceClip;
		this.clipMotions = clipMotions;
		clipCount = referenceClip.clipPaths.Count;
		clips = new AnimationClip[clipCount];
		clipHandles = new AssetOperation[clipCount];
		status = ReferenceClipLoadStatus.UnLoad;
		isAsync = false;
		onComplete = null;
	}

	public void LoadSync()
	{
		using (new ProfilerScopeName("ReferenceClipLoadTask.LoadSync"))
		{
			isAsync = false;
			status = ReferenceClipLoadStatus.Loading;
			if (loadIndex < clipCount)
			{
				AssetOperation assetOperation = AssetManager.Instance.LoadAssetSync<AnimationClip>(referenceClip.clipPaths.get_Item(loadIndex), EAssetOperationModule.Battle);
				clipHandles[loadIndex] = assetOperation;
				Completed(assetOperation);
			}
		}
	}

	public void LoadSyncEditor()
	{
	}

	public void LoadAsync(LoadPriority priority = LoadPriority.Low)
	{
		using (new ProfilerScopeName("LoadAsync"))
		{
			loadPriority = priority;
			isAsync = true;
			status = ReferenceClipLoadStatus.Loading;
			if (loadIndex < clipCount)
			{
				AssetOperation assetOperation = AssetManager.Instance.LoadAssetAsync<AnimationClip>(referenceClip.clipPaths.get_Item(loadIndex), EAssetOperationModule.Battle, Completed, loadPriority);
				clipHandles[loadIndex] = assetOperation;
			}
		}
	}

	private void Completed(AssetOperation handle)
	{
		if (handle.Success)
		{
			clips[loadIndex] = handle.GetAsset<AnimationClip>();
		}
		else
		{
			MJLog.LogError("[动画片段引用文件加载失败: ]{0}", referenceClip.clipPaths.get_Item(loadIndex));
		}
		if (loadIndex + 1 < clipCount)
		{
			loadIndex++;
			if (isAsync)
			{
				AssetOperation assetOperation = AssetManager.Instance.LoadAssetAsync<AnimationClip>(referenceClip.clipPaths.get_Item(loadIndex), EAssetOperationModule.Battle, Completed, loadPriority);
				clipHandles[loadIndex] = assetOperation;
			}
			else
			{
				AssetOperation assetOperation2 = AssetManager.Instance.LoadAssetSync<AnimationClip>(referenceClip.clipPaths.get_Item(loadIndex), EAssetOperationModule.Battle);
				clipHandles[loadIndex] = assetOperation2;
				Completed(assetOperation2);
			}
		}
		else
		{
			status = ReferenceClipLoadStatus.Completed;
			UpdateClipMotion();
			Completed();
		}
	}

	public void ReleaseHandles()
	{
		if (clipHandles == null)
		{
			return;
		}
		AssetOperation[] array = clipHandles;
		for (int i = 0; i < array.Length; i++)
		{
			AssetOperation assetOperation = array[i];
			if (assetOperation.IsValid)
			{
				using (new ProfilerScopeName("ReferenceClipLoadTask.ReleaseHandles.Dispose"))
				{
					assetOperation.Dispose();
				}
			}
		}
	}

	public void ReleaseAsyncHandles()
	{
		if (loadIndex >= clipHandles.Length)
		{
			return;
		}
		AssetOperation assetOperation = clipHandles[loadIndex];
		if (assetOperation.IsValid)
		{
			using (new ProfilerScopeName("ReferenceClipLoadTask.ReleaseAsyncHandles.Dispose"))
			{
				assetOperation.Dispose();
			}
		}
	}

	public void UpdateClipMotion()
	{
		foreach (ClipMotion clipMotion in clipMotions)
		{
			clipMotion.referenceClip = clips[clipMotion.referenceClipGroup.clipIndex];
		}
	}

	public bool CanAutoFree()
	{
		if (refCount > 0)
		{
			return false;
		}
		if ((status == ReferenceClipLoadStatus.Loading || status == ReferenceClipLoadStatus.Completed) && Time.time > freeTime)
		{
			return true;
		}
		return false;
	}

	public void ManualGC()
	{
		if (status == ReferenceClipLoadStatus.Loading || status == ReferenceClipLoadStatus.Completed)
		{
			ReleaseHandles();
		}
		clips = new AnimationClip[clipCount];
		clipHandles = new AssetOperation[clipCount];
		foreach (ClipMotion clipMotion in clipMotions)
		{
			clipMotion.referenceClip = null;
		}
		status = ReferenceClipLoadStatus.UnLoad;
		loadIndex = 0;
		freeTime = float.MaxValue;
	}

	public void Free()
	{
		loadPriority = LoadPriority.Low;
		refCount = 0;
		freeTime = float.MaxValue;
		referenceClip = null;
		onComplete = null;
		loadIndex = 0;
		overrideTypeId = 0;
		if (status == ReferenceClipLoadStatus.Loading || status == ReferenceClipLoadStatus.Completed)
		{
			ReleaseHandles();
		}
		if (clipMotions != null)
		{
			foreach (ClipMotion clipMotion in clipMotions)
			{
				clipMotion.referenceClip = null;
			}
		}
		status = ReferenceClipLoadStatus.Free;
		clipHandles = null;
		clips = null;
		clipMotions?.Clear();
	}
}
