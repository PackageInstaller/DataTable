using Lens.Gameplay.Managers.WorldScene.Plant;
using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene.Manager;

public class PlantModuleFlow : IModuleLoadingFlow
{
	private PlantStreaming _module;

	public PlantModuleFlow(PlantStreaming module)
	{
		_module = module;
		ModuleName = "植被（草）";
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
			_module?.Tick(Time.deltaTime);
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
