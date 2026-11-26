using System;
using Azur.Gameplay.Core.Asset;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using YooAsset;

namespace Azur.Gameplay.WorldPlayable;

public abstract class AzurUnitInstanceComponentBase : AzurUnitComponentBase
{
	public virtual EPlayableObjInstanceCreateState createState { get; protected set; }

	public virtual bool supportPreload => false;

	internal event Action<AzurUnitInstanceComponentBase> InternalOnInstanceCreated;

	internal event Action<AzurUnitInstanceComponentBase> InternalOnInstanceDestroy;

	internal event Action<AzurUnitInstanceComponentBase, EPlayableObjInstanceCreateState, EPlayableObjInstanceCreateState> InternalOnInstanceStateChanged;

	public event Action<AzurUnitInstanceComponentBase> EventOnInstanceCreated;

	public event Action<AzurUnitInstanceComponentBase> EventOnInstanceDestroy;

	public event Action<AzurUnitInstanceComponentBase, EPlayableObjInstanceCreateState, EPlayableObjInstanceCreateState> OnInstanceStateChanged;

	protected virtual void OnInstanceCreated()
	{
		InternalOnInstanceCreated?.Invoke(this);
		EventOnInstanceCreated?.Invoke(this);
	}

	protected virtual void OnInstanceDestroy()
	{
		InternalOnInstanceDestroy?.Invoke(this);
		EventOnInstanceDestroy?.Invoke(this);
	}

	protected virtual void SetInstanceCreateState(EPlayableObjInstanceCreateState newState)
	{
		if (createState != newState)
		{
			EPlayableObjInstanceCreateState arg = createState;
			createState = newState;
			InternalOnInstanceStateChanged?.Invoke(this, arg, newState);
			if (newState == EPlayableObjInstanceCreateState.Created)
			{
				OnInstanceCreated();
			}
			if (newState == EPlayableObjInstanceCreateState.Destroy)
			{
				OnInstanceDestroy();
			}
			OnInstanceStateChanged?.Invoke(this, arg, newState);
		}
	}

	protected override void OnDispose()
	{
		DestroyInstance();
		createState = EPlayableObjInstanceCreateState.Idle;
		InternalOnInstanceCreated = null;
		InternalOnInstanceDestroy = null;
		InternalOnInstanceStateChanged = null;
		EventOnInstanceCreated = null;
		EventOnInstanceDestroy = null;
		OnInstanceStateChanged = null;
		base.OnDispose();
	}

	internal override void OnStart()
	{
		PlayableObjectConfig playableObjectConfig = belongObject?.Cfg;
		if (playableObjectConfig != null && playableObjectConfig.autoGenerate)
		{
			CreateInstance();
		}
	}

	protected virtual (bool, LoadPriority) GetDynamicLoadPriority()
	{
		if (belongObject?.belongUnit == null)
		{
			return (false, LoadPriority.Low);
		}
		return (AzurWorld.PlayableUnitMgr.IsPlayableRunning(belongObject.belongUnit.id), AssetLoadPriority.GetPriority("World_PlayableObject_Running"));
	}

	public void CreateInstance()
	{
		TryCreateInstance();
	}

	private void TryCreateInstance()
	{
		PlayableObjectCreateDependencyComponent playableObjectCreateDependencyComponent = belongObject?.GetComponent<PlayableObjectCreateDependencyComponent>();
		if (playableObjectCreateDependencyComponent == null || !playableObjectCreateDependencyComponent.TryBlockCreate(CreateInstanceInternal))
		{
			CreateInstanceInternal();
		}
	}

	public void DestroyInstance()
	{
		belongObject?.GetComponent<PlayableObjectCreateDependencyComponent>()?.CancelCreateRequest();
		DestroyInstanceInternal();
	}

	internal bool IsInstanceCreatingOrCreated()
	{
		if (createState != EPlayableObjInstanceCreateState.Idle)
		{
			return createState != EPlayableObjInstanceCreateState.Destroy;
		}
		return false;
	}

	internal void DestroyByDependency()
	{
		DestroyInstanceInternal();
	}

	internal void RecreateByDependency()
	{
		TryCreateInstance();
	}

	protected abstract void CreateInstanceInternal();

	protected abstract void DestroyInstanceInternal();

	public virtual void PreloadInstance()
	{
	}

	public abstract bool TryGetWorldPosition(out Vector3 pos);

	public abstract bool TryGetWorldRotation(out Quaternion rot);

	public virtual void RefreshIgnoreAoi()
	{
		if (belongObject?.belongUnit != null)
		{
			bool ignoreAOI = belongObject.ignoreAOI;
			SetInstanceIgnoreAoi(ignoreAOI);
		}
	}

	protected abstract void SetInstanceIgnoreAoi(bool isIgnore);
}
