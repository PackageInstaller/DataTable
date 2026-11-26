using Lens.Gameplay.Managers.WorldScene.Streaming;
using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene.Manager;

public class SoundModuleFlow : IModuleLoadingFlow
{
	private SoundStreaming _module;

	public SoundModuleFlow(SoundStreaming module)
	{
		_module = module;
		ModuleName = "音效";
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
