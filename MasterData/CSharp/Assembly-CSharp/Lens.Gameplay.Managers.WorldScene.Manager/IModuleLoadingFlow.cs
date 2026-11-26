using System;
using Unity.Profiling;
using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene.Manager;

public abstract class IModuleLoadingFlow
{
	public IModuleLoadingFlow PreviousModule;

	public IModuleLoadingFlow NextModule;

	public Transform TraceTransform;

	public bool IsVisible;

	protected string CurScene;

	protected string ModuleName;

	protected float LoadingStartTime;

	public Camera MainCam;

	private Action<float> _progressCallback;

	public ModuleStatus Status;

	public FailureAction FailureAction;

	protected ProfilerMarker UpdateProfilerMarker = new ProfilerMarker("[World] [] Update");

	protected ProfilerMarker LateUpdateProfilerMarker = new ProfilerMarker("[World] [] LateUpdate");

	protected bool IsBlocking;

	protected bool Enable;

	public string Name => ModuleName;

	public void PrepareFlow()
	{
		UpdateProfilerMarker = new ProfilerMarker("[World] [" + ModuleName + "] Update");
		LateUpdateProfilerMarker = new ProfilerMarker("[World] [" + ModuleName + "] LateUpdate");
		Prepare();
		Status = ModuleStatus.Prepared;
	}

	protected abstract void Prepare();

	public void StartFlow()
	{
		if (PreviousModule == null || PreviousModule.Status == ModuleStatus.End || !PreviousModule.IsBlocking)
		{
			LoadingStartTime = Time.realtimeSinceStartup;
			Enable = true;
			Status = ModuleStatus.Loading;
			Start();
		}
	}

	protected abstract void Start();

	protected abstract void UpdateModule();

	public void Update()
	{
		UpdateModule();
	}

	protected abstract bool CheckFlowEnded();

	protected abstract void LateUpdateModule();

	public virtual void LateUpdate()
	{
		LateUpdateModule();
	}

	public abstract void Clear();

	public virtual bool TryGetLoadingCounts(out int loadedCount, out int totalCount)
	{
		loadedCount = 0;
		totalCount = 0;
		return false;
	}

	public void UpdateModuleInPrepare()
	{
		Enable = true;
		try
		{
			Update();
		}
		finally
		{
			Enable = false;
		}
	}

	public virtual void Dispose()
	{
	}
}
