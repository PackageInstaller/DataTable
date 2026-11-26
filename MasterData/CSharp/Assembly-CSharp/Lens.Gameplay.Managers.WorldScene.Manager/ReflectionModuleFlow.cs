using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene.Manager;

public class ReflectionModuleFlow : IModuleLoadingFlow
{
	private Camera _mainCam;

	private ReflectionStreaming _module;

	public ReflectionModuleFlow(ReflectionStreaming module)
	{
		_module = module;
		ModuleName = "Reflection";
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
