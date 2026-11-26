using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene.Manager;

public class PathModuleFlow : IModuleLoadingFlow
{
	private PathFinder _module;

	private float _navmeshWaitStartTime = -1f;

	private bool _navmeshWaitBypassed;

	private const float NAVMESH_LOADING_TIMEOUT_SEC = 3f;

	public bool NavigationWaitTimedOut => _navmeshWaitBypassed;

	public override bool TryGetLoadingCounts(out int loadedCount, out int totalCount)
	{
		loadedCount = (totalCount = 0);
		if (TraceTransform != null)
		{
			return PathFinder.TryGetSceneNavigationLoadingCounts(TraceTransform.localPosition, out loadedCount, out totalCount);
		}
		return false;
	}

	public PathModuleFlow(PathFinder module)
	{
		_module = module;
		ModuleName = "寻路";
	}

	protected override void Prepare()
	{
		IsBlocking = false;
		Enable = false;
		_navmeshWaitStartTime = -1f;
		_navmeshWaitBypassed = false;
	}

	protected override void Start()
	{
		NextModule?.StartFlow();
	}

	protected override void UpdateModule()
	{
		if (Enable)
		{
			PathFinder.Update(TraceTransform.localPosition);
			if (Status == ModuleStatus.Loading)
			{
				CheckFlowEnded();
			}
		}
	}

	protected override bool CheckFlowEnded()
	{
		if (!_navmeshWaitBypassed && !PathFinder.IsSceneNavigationReady(TraceTransform.localPosition))
		{
			if (_navmeshWaitStartTime < 0f)
			{
				_navmeshWaitStartTime = Time.realtimeSinceStartup;
			}
			if (Time.realtimeSinceStartup - _navmeshWaitStartTime < 3f)
			{
				return false;
			}
			_navmeshWaitBypassed = true;
		}
		_ = Time.realtimeSinceStartup;
		_ = LoadingStartTime;
		Status = ModuleStatus.End;
		return true;
	}

	protected override void LateUpdateModule()
	{
	}

	public override void Clear()
	{
		Status = ModuleStatus.None;
		PathFinder.Clear();
		PathFinder.SetWPModule(null);
	}
}
