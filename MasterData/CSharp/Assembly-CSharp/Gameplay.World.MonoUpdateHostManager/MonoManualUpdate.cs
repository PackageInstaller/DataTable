using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Gameplay.World.MonoUpdateHostManager;

public abstract class MonoManualUpdate : MonoBehaviour, IManualUpdate, IManualUpdateLodTarget
{
	private int _classNameHash;

	private bool _isUpdateOnce = true;

	public virtual string ClassName => "MonoUpdateHostManager";

	public int ClassNameHash
	{
		get
		{
			if (_classNameHash == 0)
			{
				_classNameHash = ClassName.GetHashCode();
			}
			return _classNameHash;
		}
	}

	public virtual bool IsUpdateOnce
	{
		get
		{
			return _isUpdateOnce;
		}
		set
		{
			_isUpdateOnce = value;
		}
	}

	public abstract int UpdateInterval { get; set; }

	public virtual int CheckDirtyInterval => 1;

	public virtual bool ForceUpdateEveryFrame { get; }

	public bool IsNeedUpdate { get; set; }

	public int ManagedIndex { get; set; } = -1;

	public virtual Transform LODAnchor => transform;

	public virtual ManualUpdateLodPreset LODPreset => ManualUpdateLodPreset.None;

	public virtual Entity LODEntity => null;

	public virtual float LODScreenHalfHeight => 0f;

	public virtual float LODScreenLodBias => 1f;

	public virtual int LockMinTier => 0;

	protected virtual void OnEnable()
	{
		RegisterOnUpdate();
	}

	protected virtual void OnDisable()
	{
		UnregisterOnUpdate();
	}

	public void ForceManualUpdateNextFrame()
	{
		IsNeedUpdate = true;
		if (ManagedIndex != -1)
		{
			WorldManager.GetManualUpdateHost()?.RequestForceUpdate(ManagedIndex);
		}
	}

	protected virtual bool CheckDirty()
	{
		return false;
	}

	bool IManualUpdate.CheckDirty()
	{
		return CheckDirty();
	}

	protected void MarkDirty()
	{
		IsNeedUpdate = true;
		if (ManagedIndex != -1)
		{
			WorldManager.GetManualUpdateHost()?.MarkDirty(ManagedIndex);
		}
	}

	protected void ClearDirty()
	{
		IsNeedUpdate = false;
	}

	private static bool ShouldRegisterManualUpdate()
	{
		return Application.isPlaying;
	}

	protected void RegisterOnUpdate()
	{
		if (ShouldRegisterManualUpdate())
		{
			WorldManager.GetManualUpdateHost()?.RegisterManualUpdate(this);
			ForceManualUpdateNextFrame();
		}
	}

	protected void UnregisterOnUpdate()
	{
		if (ManagedIndex != -1)
		{
			WorldManager.GetManualUpdateHost()?.UnregisterManualUpdate(ManagedIndex);
			ManagedIndex = -1;
		}
		ClearDirty();
	}

	protected void RegisterToEveryFrameHost()
	{
		if (Application.isPlaying)
		{
			WorldManager.GetManualUpdateEveryFrameHost()?.RegisterManualUpdate(this);
			IsNeedUpdate = true;
		}
	}

	protected void UnregisterFromEveryFrameHost()
	{
		if (ManagedIndex != -1)
		{
			WorldManager.GetManualUpdateEveryFrameHost()?.UnregisterManualUpdate(ManagedIndex);
			ManagedIndex = -1;
		}
		ClearDirty();
	}

	public abstract void ManualUpdate();
}
