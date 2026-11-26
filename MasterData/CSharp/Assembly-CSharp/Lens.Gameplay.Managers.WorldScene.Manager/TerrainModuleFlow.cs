using Lens.Framework.Core;
using UnityEngine;
using UnityEngine.Rendering.Azur.GPUDrivenTerrain;

namespace Lens.Gameplay.Managers.WorldScene.Manager;

public class TerrainModuleFlow : IModuleLoadingFlow
{
	public TerrainModuleFlow(string sceneName, string platform)
	{
		bool flag = SystemInfo.supportsComputeShaders && SystemInfo.maxComputeWorkGroupSize >= 256 && SystemInfo.maxComputeBufferInputsVertex >= 1 && SystemInfo.maxComputeBufferInputsCompute >= 4;
		if (GPUTerrainManagerBase.UsedOldGPUScene || !flag)
		{
			GPUTerrainManagerBase.InitInstance(new GPUTerrainMono());
		}
		else
		{
			GPUTerrainManagerBase.InitInstance(new GPUDrivenTerrainManager());
		}
		GPUTerrainManagerBase.GPUTerrainManagerInstance?.Initialize(sceneName, platform);
		ModuleName = "地形";
	}

	protected override void Prepare()
	{
		IsBlocking = true;
		Enable = false;
		GPUTerrainManagerBase.TerrainVisible = true;
	}

	protected override void Start()
	{
	}

	protected override void UpdateModule()
	{
		GPUTerrainManagerBase.TerrainVisible = Enable && IsVisible;
		if (Enable && IsVisible)
		{
			GPUTerrainManagerBase.GPUTerrainManagerInstance?.PrepareNodeData(MainCam);
			if (Status == ModuleStatus.Loading)
			{
				CheckFlowEnded();
			}
		}
	}

	protected override bool CheckFlowEnded()
	{
		if (GPUTerrainManagerBase.GPUTerrainManagerInstance != null && GPUTerrainManagerBase.GPUTerrainManagerInstance.IsLoadingComplete())
		{
			_ = Time.realtimeSinceStartup;
			_ = LoadingStartTime;
			Status = ModuleStatus.End;
			NextModule.StartFlow();
			return true;
		}
		return false;
	}

	protected override void LateUpdateModule()
	{
		_ = Enable;
	}

	public override void Clear()
	{
		GPUTerrainManagerBase.GPUTerrainManagerInstance?.Clear();
	}
}
