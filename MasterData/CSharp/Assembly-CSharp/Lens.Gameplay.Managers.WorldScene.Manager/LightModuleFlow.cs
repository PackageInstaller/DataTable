using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene.Manager;

public class LightModuleFlow : IModuleLoadingFlow
{
	private LightStreaming _module;

	public LightModuleFlow(LightStreaming module)
	{
		_module = module;
		ModuleName = "灯光";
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
		if (Enable && IsVisible)
		{
			_module.Update(TraceTransform);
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
		_module.SetWPController(null);
	}
}
