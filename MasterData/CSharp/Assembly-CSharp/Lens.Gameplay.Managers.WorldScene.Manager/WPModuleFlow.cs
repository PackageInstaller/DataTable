using UnityEngine;
using WorldPartition;

namespace Lens.Gameplay.Managers.WorldScene.Manager;

public class WPModuleFlow : IModuleLoadingFlow
{
	private WPController _module;

	public WPModuleFlow(WPController module)
	{
		_module = module;
		ModuleName = "World Partition";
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
			_module?.Tick(TraceTransform.position, Time.deltaTime);
			if (Status == ModuleStatus.Loading)
			{
				CheckFlowEnded();
			}
		}
	}

	protected override bool CheckFlowEnded()
	{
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
		if (_module != null)
		{
			_module?.Dispose();
			_module = null;
		}
	}
}
