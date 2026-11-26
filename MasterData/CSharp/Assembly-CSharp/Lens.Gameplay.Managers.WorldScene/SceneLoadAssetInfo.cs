using System;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine.Rendering.Azur;
using YooAsset;

namespace Lens.Gameplay.Managers.WorldScene;

public class SceneLoadAssetInfo : PoolClassNoLock<SceneLoadAssetInfo>
{
	public string filePath;

	public EPriority priority;

	public Action<AssetHandle, AssetHandle> callback;

	static SceneLoadAssetInfo()
	{
		if (Macro.isLoadingSceneBlockFrames)
		{
			PoolClassNoLock<SceneLoadAssetInfo>.p_capacity = 5000;
		}
		else
		{
			PoolClassNoLock<SceneLoadAssetInfo>.p_capacity = 200;
		}
	}

	public void Init(string filePath, EPriority priority, Action<AssetHandle, AssetHandle> callback)
	{
		this.filePath = filePath;
		this.priority = priority;
		this.callback = callback;
	}

	protected override void OnRelease()
	{
		filePath = string.Empty;
		priority = EPriority.DontCare;
		callback = null;
	}
}
