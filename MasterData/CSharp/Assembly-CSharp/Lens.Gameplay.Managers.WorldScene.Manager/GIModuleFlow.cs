using AzurEngine;
using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene.Manager;

public class GIModuleFlow : IModuleLoadingFlow
{
	private GIStreaming _module;

	public GIModuleFlow(GIStreaming module)
	{
		_module = module;
		ModuleName = "GI";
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
		if (Enable)
		{
			_module.Update(TraceTransform, MainCam);
			if (Status == ModuleStatus.Loading)
			{
				CheckFlowEnded();
			}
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
