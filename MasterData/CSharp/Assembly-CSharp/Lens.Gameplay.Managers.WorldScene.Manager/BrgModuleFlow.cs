using AzurEngine.States;
using AzurEngine.Streaming.AssetsLoader;
using AzurEngine.Streaming.BRG;
using AzurEngine.Streaming.BRG.FillAll;
using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene.Manager;

public class BrgModuleFlow : IModuleLoadingFlow
{
	private readonly BrgManager _module;

	private bool _prepareFeatureLockHeld;

	public BrgModuleFlow(BrgManager module)
	{
		_module = Singleton<BrgManager>.Get();
		ModuleName = "BRG";
	}

	protected override void Prepare()
	{
		IsBlocking = true;
		Enable = false;
		EngineFeatureManager.DisableFeature(EngineFeature.BrgAssetUpdate);
		_prepareFeatureLockHeld = true;
	}

	protected override void Start()
	{
		if (!EngineFeatureManager.IsEnabled(EngineFeature.BrgAssetUpdate))
		{
			EngineFeatureManager.EnableFeature(EngineFeature.BrgAssetUpdate);
		}
		_prepareFeatureLockHeld = false;
	}

	protected override void UpdateModule()
	{
		if (Enable)
		{
			Singleton<BrgManager>.Get().Update();
		}
	}

	protected override bool CheckFlowEnded()
	{
		if (Singleton<AssetsLoader>.Get().LoadingCompleted())
		{
			_ = Time.realtimeSinceStartup;
			_ = LoadingStartTime;
			Status = ModuleStatus.End;
			NextModule.StartFlow();
			return true;
		}
		return false;
	}

	public override bool TryGetLoadingCounts(out int loadedCount, out int totalCount)
	{
		AssetsLoader assetsLoader = Singleton<AssetsLoader>.Get();
		loadedCount = assetsLoader.LoadedCount();
		totalCount = assetsLoader.LoadingCount();
		return true;
	}

	protected override void LateUpdateModule()
	{
		Singleton<BrgManager>.Get().LateUpdate();
		if (Enable && Status == ModuleStatus.Loading)
		{
			CheckFlowEnded();
		}
	}

	public override void Clear()
	{
		Status = ModuleStatus.None;
		if (_prepareFeatureLockHeld)
		{
			EngineFeatureManager.EnableFeature(EngineFeature.BrgAssetUpdate);
			_prepareFeatureLockHeld = false;
		}
		_module?.Reset();
		_module?.SetWPController(null);
	}
}
