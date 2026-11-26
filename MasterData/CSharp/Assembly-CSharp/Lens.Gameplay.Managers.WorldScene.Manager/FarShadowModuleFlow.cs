using AzurEngine;
using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene.Manager;

public class FarShadowModuleFlow : IModuleLoadingFlow
{
	private FarShadowStreaming _module;

	public FarShadowModuleFlow(FarShadowStreaming module)
	{
		_module = module;
		ModuleName = "FarShadow";
	}

	protected override void Prepare()
	{
		IsBlocking = false;
		Enable = false;
	}

	protected override void Start()
	{
	}

	protected override void UpdateModule()
	{
		if (Enable && Status == ModuleStatus.Loading)
		{
			CheckFlowEnded();
		}
	}

	protected override bool CheckFlowEnded()
	{
		_ = Time.realtimeSinceStartup;
		_ = LoadingStartTime;
		Status = ModuleStatus.End;
		NextModule.StartFlow();
		return true;
	}

	protected override void LateUpdateModule()
	{
	}

	public override void Clear()
	{
		Status = ModuleStatus.None;
		_module.Clear();
	}
}
