using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene.Manager;

public class ColliderModuleFlow : IModuleLoadingFlow
{
	private readonly ColliderStreaming _module;

	private ColliderStreamingState _colliderStreamingState;

	public ColliderModuleFlow(ColliderStreaming colliderStreaming)
	{
		_module = colliderStreaming;
		ModuleName = "碰撞";
	}

	protected override void Prepare()
	{
		IsBlocking = true;
		Enable = false;
		_colliderStreamingState = ColliderStreamingState.None;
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

	public override bool TryGetLoadingCounts(out int loadedCount, out int totalCount)
	{
		_module.TryGetLoadingCounts(out loadedCount, out totalCount);
		return true;
	}

	protected override bool CheckFlowEnded()
	{
		_colliderStreamingState = _module.IsStreamAllLoaded();
		switch (_colliderStreamingState)
		{
		case ColliderStreamingState.Suc:
			Status = ModuleStatus.End;
			NextModule.StartFlow();
			_ = Time.realtimeSinceStartup;
			_ = LoadingStartTime;
			return true;
		default:
			return false;
		}
	}

	protected override void LateUpdateModule()
	{
	}

	public override void Clear()
	{
		Status = ModuleStatus.None;
		_module?.Clear();
		_module?.SetWPController(null);
		_colliderStreamingState = ColliderStreamingState.None;
	}
}
