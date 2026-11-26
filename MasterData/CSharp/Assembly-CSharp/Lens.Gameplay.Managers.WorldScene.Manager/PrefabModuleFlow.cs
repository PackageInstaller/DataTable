using Lens.Gameplay.Managers.WorldScene.Culling;
using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene.Manager;

public class PrefabModuleFlow : IModuleLoadingFlow
{
	private ObjectInstanceStreaming _module;

	public PrefabModuleFlow(ObjectInstanceStreaming module)
	{
		_module = module;
		ModuleName = "Prefab";
	}

	protected override void Prepare()
	{
		IsBlocking = true;
		Enable = false;
	}

	protected override void Start()
	{
	}

	protected override void UpdateModule()
	{
		if (Enable && IsVisible)
		{
			_module.Update(MainCam.transform);
			if (Status == ModuleStatus.Loading)
			{
				CheckFlowEnded();
			}
		}
	}

	protected override bool CheckFlowEnded()
	{
		if (_module?.PrefabStreaming != null)
		{
			PrefabStreaming prefabStreaming = _module?.PrefabStreaming;
			if (prefabStreaming.IsStartTileReady())
			{
				_ = Time.realtimeSinceStartup;
				_ = LoadingStartTime;
				Status = ModuleStatus.End;
				NextModule.StartFlow();
				return true;
			}
			int loadingPrefabCount = prefabStreaming.GetLoadingPrefabCount();
			int loadedPrefabCount = prefabStreaming.GetLoadedPrefabCount();
			if (loadingPrefabCount + loadedPrefabCount != loadedPrefabCount)
			{
			}
		}
		return false;
	}

	public override bool TryGetLoadingCounts(out int loadedCount, out int totalCount)
	{
		PrefabStreaming prefabStreaming = _module?.PrefabStreaming;
		if (prefabStreaming == null)
		{
			loadedCount = 0;
			totalCount = 0;
			return true;
		}
		loadedCount = prefabStreaming.GetLoadedPrefabCount();
		totalCount = loadedCount + prefabStreaming.GetLoadingPrefabCount();
		return true;
	}

	protected override void LateUpdateModule()
	{
	}

	public override void Clear()
	{
		Status = ModuleStatus.None;
		_module.Clear();
		_module.SetWPController(null);
	}
}
