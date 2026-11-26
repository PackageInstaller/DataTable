using Gameplay.World.MonoUpdateHostManager;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.Managers.CostumeChangeManager;

public abstract class AvatarModelBase : IAvatarModel, IAvatarActivable, IManualUpdate
{
	private int _classNameHash;

	private bool _forceNeedUpdate;

	public abstract string modelName { get; }

	public AvatarModelRegistry registry { get; set; }

	public BiologyAvatar avatar => registry.avatar;

	public GameObject target => registry.target;

	protected AvatarSerializeData sData => registry.data;

	public abstract EBiologyOrder order { get; }

	public bool isInit { get; set; }

	public bool isEnable { get; set; }

	public virtual string ClassName => "BiologyAvatar.AvatarModelBase";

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

	public virtual bool IsUpdateOnce => false;

	public virtual bool ForceUpdateEveryFrame => false;

	public virtual int CheckDirtyInterval => 1;

	public bool IsNeedUpdate
	{
		get
		{
			return _forceNeedUpdate;
		}
		set
		{
			_forceNeedUpdate = value;
		}
	}

	public virtual int UpdateInterval => 0;

	public int ManagedIndex { get; set; } = -1;

	public virtual void OnInitialize()
	{
	}

	public virtual void OnEnable()
	{
		if (UpdateInterval > 0 && Application.isPlaying)
		{
			RegisterOnUpdate();
		}
	}

	public virtual void OnDisable()
	{
		if (UpdateInterval > 0 && Application.isPlaying)
		{
			UnregisterOnUpdate();
		}
	}

	public virtual void OnDestroy()
	{
	}

	public virtual void OnMessage(EAvatarEvent eve, AvatarMessage message = null)
	{
	}

	protected void SendMessage(EAvatarEvent eve, AvatarMessage message = null)
	{
		registry?.SendMessage(eve, message);
	}

	public T GetModel<T>() where T : class, IAvatarModel
	{
		return registry.GetModel<T>();
	}

	public virtual void ManualUpdate()
	{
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
	}

	protected void ClearDirty()
	{
		IsNeedUpdate = false;
	}

	private void ForceManualUpdateNextFrame()
	{
		IsNeedUpdate = true;
		if (ManagedIndex != -1)
		{
			WorldManager.GetManualUpdateHost()?.RequestForceUpdate(ManagedIndex);
		}
	}

	private static bool ShouldRegisterManualUpdate()
	{
		return Application.isPlaying;
	}

	private void RegisterOnUpdate()
	{
		if (ShouldRegisterManualUpdate())
		{
			WorldManager.GetManualUpdateHost()?.RegisterManualUpdate(this);
			ForceManualUpdateNextFrame();
		}
	}

	private void UnregisterOnUpdate()
	{
		if (ManagedIndex != -1)
		{
			WorldManager.GetManualUpdateHost()?.UnregisterManualUpdate(ManagedIndex);
			ManagedIndex = -1;
		}
		ClearDirty();
	}
}
