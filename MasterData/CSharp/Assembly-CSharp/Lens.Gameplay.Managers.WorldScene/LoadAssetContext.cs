using System;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine.Rendering.Azur;
using YooAsset;

namespace Lens.Gameplay.Managers.WorldScene;

public class LoadAssetContext : PoolClassNoLock<LoadAssetContext>
{
	public AssetHandle originalHandle;

	public EPriority priority;

	public Action<AssetHandle, AssetHandle> callback;

	public uint loaderVersionIndex;

	static LoadAssetContext()
	{
		if (Macro.isLoadingSceneBlockFrames)
		{
			PoolClassNoLock<LoadAssetContext>.p_capacity = 5000;
		}
		else
		{
			PoolClassNoLock<LoadAssetContext>.p_capacity = 500;
		}
	}

	public void Init(AssetHandle originalHandle, EPriority priority, Action<AssetHandle, AssetHandle> callback, uint loaderVersionIndex)
	{
		this.originalHandle = originalHandle;
		this.priority = priority;
		this.callback = callback;
		this.loaderVersionIndex = loaderVersionIndex;
	}

	protected override void OnRelease()
	{
		originalHandle = null;
		priority = EPriority.DontCare;
		callback = null;
		loaderVersionIndex = 0u;
	}
}
