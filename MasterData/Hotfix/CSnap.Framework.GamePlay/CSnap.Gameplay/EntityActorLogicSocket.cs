using CSnap.Core;
using Entitas;
using UnityEngine;

namespace CSnap.Gameplay;

public abstract class EntityActorLogicSocket : BaseMonoBehaviour
{
	[SerializeField]
	protected bool m_Tickabled = true;

	private bool _isExecute;

	public World World { get; private set; }

	public Entity Entity { get; private set; }

	public EntityActor EntityActor { get; private set; }

	public virtual bool Tickabled
	{
		get
		{
			if (m_Tickabled)
			{
				return enabled;
			}
			return false;
		}
	}

	public bool IsExecute
	{
		get
		{
			return _isExecute;
		}
		set
		{
			_isExecute = value;
		}
	}

	public void Init(World world, Entity entity, EntityActor entityActor)
	{
		World = world;
		Entity = entity;
		EntityActor = entityActor;
		EntityActor.RegisterLogicSocket(this);
		OnInit();
	}

	public void SetVisual(bool active)
	{
		OnVisual(active);
	}

	public void ShutDown()
	{
		OnShutDown();
		World = null;
		Entity = null;
		EntityActor = null;
	}

	public virtual void BeforeEntityActorShutDown()
	{
	}

	public void SetLogicSocketEnabled(bool enabled)
	{
		base.enabled = enabled;
	}

	public void PreNetExecute()
	{
		OnPreNetExecute();
	}

	public void NetExecute()
	{
		OnNetExecute();
	}

	public void PostNetExecute()
	{
		OnPostNetExecute();
	}

	public void Execute()
	{
		OnExecute();
	}

	public void MonoUpdate(float dt)
	{
		OnMonoUpdate(dt);
	}

	public void Reset()
	{
		OnReset();
	}

	protected void RegisterComponentAddEvent<T1, T2>(ComponentEvent onAdd) where T1 : ContextAttribute where T2 : BaseComponent
	{
		EntityActor.ComponentEventHandler.RegisterComponentAddEvent(ComponentIndex<T1, T2>.value, onAdd);
	}

	protected void RegisterComponentModifyEvent<T1, T2>(ComponentEvent onModify) where T1 : ContextAttribute where T2 : BaseComponent
	{
		EntityActor.ComponentEventHandler.RegisterComponentModifyEvent(ComponentIndex<T1, T2>.value, onModify);
	}

	protected void RegisterComponentRemoveEvent<T1, T2>(ComponentEvent onRemove) where T1 : ContextAttribute where T2 : BaseComponent
	{
		EntityActor.ComponentEventHandler.RegisterComponentRemoveEvent(ComponentIndex<T1, T2>.value, onRemove);
	}

	protected void UnRegisterComponentAddEvent<T1, T2>(ComponentEvent onAdd) where T1 : ContextAttribute where T2 : BaseComponent
	{
		EntityActor.ComponentEventHandler.UnRegisterComponentAddEvent(ComponentIndex<T1, T2>.value, onAdd);
	}

	protected void UnRegisterComponentModifyEvent<T1, T2>(ComponentEvent onModify) where T1 : ContextAttribute where T2 : BaseComponent
	{
		EntityActor.ComponentEventHandler.UnRegisterComponentModifyEvent(ComponentIndex<T1, T2>.value, onModify);
	}

	protected void UnRegisterComponentRemoveEvent<T1, T2>(ComponentEvent onRemove) where T1 : ContextAttribute where T2 : BaseComponent
	{
		EntityActor.ComponentEventHandler.UnRegisterComponentRemoveEvent(ComponentIndex<T1, T2>.value, onRemove);
	}

	protected T GetService<T>(EServiceType serviceType) where T : class, IService
	{
		if (World != null)
		{
			return World.GetService<T>(serviceType);
		}
		return null;
	}

	protected abstract void OnInit();

	public virtual void AfterEntityActorInit()
	{
	}

	protected abstract void OnShutDown();

	protected virtual void OnVisual(bool active)
	{
	}

	protected virtual void OnPreNetExecute()
	{
	}

	protected virtual void OnNetExecute()
	{
	}

	protected virtual void OnPostNetExecute()
	{
	}

	protected virtual void OnExecute()
	{
	}

	protected virtual void OnMonoUpdate(float dt)
	{
	}

	protected virtual void OnReset()
	{
	}
}
