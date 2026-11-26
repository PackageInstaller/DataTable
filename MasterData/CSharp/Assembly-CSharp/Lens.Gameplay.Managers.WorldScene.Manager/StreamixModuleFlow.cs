using AzurEngine.Streamix;
using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene.Manager;

public class StreamixModuleFlow : IModuleLoadingFlow
{
	private StreamixManager _module;

	public StreamixModuleFlow(StreamixManager module)
	{
		_module = module;
		ModuleName = "Streamix";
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
			_module?.Update();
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
		if (NextModule != null)
		{
			NextModule.StartFlow();
		}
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

	public override void Dispose()
	{
		_module?.Dispose();
	}
}
