#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CSnap.Core;
using CSnap.Framework.PrefabPool;
using Entitas;
using UnityEngine;

namespace CSnap.Gameplay;

public class EntityActor : BaseMonoBehaviour, IEntityActor
{
	private Entity _ownerEntiy;

	private uint _ownerEntiyCacheDebug;

	private bool _isVisual = true;

	private ComponentEventContainer _componentEventContainer;

	protected bool _ActorEnabled = true;

	private bool _isExecute = true;

	protected uint TickInterval = 1u;

	private uint TickedFrameCount;

	[SerializeField]
	protected List<EntityActorLogicSocket> ActorLogicSocketList = new List<EntityActorLogicSocket>();

	private Dictionary<Type, EntityActorLogicSocket> ActorLogicSocketDic = new Dictionary<Type, EntityActorLogicSocket>();

	public bool IsInitialized { get; protected set; }

	public bool IsShutDowned { get; protected set; }

	public Entity OwnerEntity
	{
		get
		{
			return _ownerEntiy;
		}
		set
		{
			if (value == null)
			{
				_ownerEntiyCacheDebug = 0u;
			}
			else
			{
				_ownerEntiyCacheDebug = value.ID;
			}
			_ownerEntiy = value;
		}
	}

	public virtual bool IsVisual
	{
		get
		{
			return _isVisual;
		}
		set
		{
			_isVisual = value;
		}
	}

	public ComponentEventContainer ComponentEventHandler
	{
		get
		{
			if (_componentEventContainer == null)
			{
				_componentEventContainer = CommonObjectPool.Instance().GetOneObject<ComponentEventContainer>();
			}
			return _componentEventContainer;
		}
	}

	public ComponentEventContainer ComponentEventHandlerForShutDown
	{
		get
		{
			_ = _componentEventContainer;
			return _componentEventContainer;
		}
	}

	public World World { get; private set; }

	public virtual bool ActorEnabled
	{
		get
		{
			return _ActorEnabled;
		}
		set
		{
			_ActorEnabled = value;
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

	public void Init(World world, Entity ownerEntity)
	{
		ActorLogicSocketDic.Clear();
		World = world;
		OwnerEntity = ownerEntity;
		foreach (EntityActorLogicSocket actorLogicSocket in ActorLogicSocketList)
		{
			if (actorLogicSocket != null)
			{
				Type type = actorLogicSocket.GetType();
				if (!ActorLogicSocketDic.ContainsKey(type))
				{
					ActorLogicSocketDic.Add(type, actorLogicSocket);
				}
			}
		}
		foreach (EntityActorLogicSocket actorLogicSocket2 in ActorLogicSocketList)
		{
			if (actorLogicSocket2 != null)
			{
				actorLogicSocket2.Init(world, ownerEntity, this);
			}
		}
		OnInit(world, ownerEntity);
		foreach (EntityActorLogicSocket actorLogicSocket3 in ActorLogicSocketList)
		{
			if (actorLogicSocket3 != null)
			{
				actorLogicSocket3.AfterEntityActorInit();
			}
		}
	}

	protected virtual void OnInit(World world, Entity ownerEntity)
	{
		IsInitialized = true;
		IsShutDowned = false;
	}

	public void RegisterLogicSocket(EntityActorLogicSocket socket)
	{
		if (!(socket == null))
		{
			if (!ActorLogicSocketList.Contains(socket))
			{
				ActorLogicSocketList.Add(socket);
			}
			Type type = socket.GetType();
			if (!ActorLogicSocketDic.ContainsKey(type))
			{
				ActorLogicSocketDic.Add(type, socket);
			}
			else if (ActorLogicSocketDic.get_Item(type) != socket)
			{
				ActorLogicSocketDic.set_Item(type, socket);
			}
		}
	}

	[MethodImpl((MethodImplOptions)256)]
	public T FindLogicSocket<T>() where T : EntityActorLogicSocket
	{
		if (ActorLogicSocketDic.TryGetValue(typeof(T), out var value))
		{
			return (T)value;
		}
		return null;
	}

	public T FindLogicSocketWithInheritor<T>() where T : EntityActorLogicSocket
	{
		if (ActorLogicSocketDic.TryGetValue(typeof(T), out var value))
		{
			return (T)value;
		}
		foreach (EntityActorLogicSocket actorLogicSocket in ActorLogicSocketList)
		{
			if (actorLogicSocket is T result)
			{
				return result;
			}
		}
		return null;
	}

	[MethodImpl((MethodImplOptions)256)]
	public virtual void PreNetExecute()
	{
		foreach (EntityActorLogicSocket actorLogicSocket in ActorLogicSocketList)
		{
			if (actorLogicSocket.Tickabled)
			{
				actorLogicSocket.PreNetExecute();
			}
		}
	}

	[MethodImpl((MethodImplOptions)256)]
	public virtual void NetExecute()
	{
		foreach (EntityActorLogicSocket actorLogicSocket in ActorLogicSocketList)
		{
			if (actorLogicSocket.IsExecute)
			{
				actorLogicSocket.NetExecute();
			}
		}
	}

	[MethodImpl((MethodImplOptions)256)]
	public virtual void PostNetExecute()
	{
		foreach (EntityActorLogicSocket actorLogicSocket in ActorLogicSocketList)
		{
			if (actorLogicSocket.IsExecute)
			{
				actorLogicSocket.PostNetExecute();
			}
		}
	}

	[MethodImpl((MethodImplOptions)256)]
	public virtual void Execute()
	{
		foreach (EntityActorLogicSocket actorLogicSocket in ActorLogicSocketList)
		{
			if (actorLogicSocket.IsExecute)
			{
				actorLogicSocket.Execute();
			}
		}
	}

	[MethodImpl((MethodImplOptions)256)]
	public virtual void MonoUpdate(float dt)
	{
		foreach (EntityActorLogicSocket actorLogicSocket in ActorLogicSocketList)
		{
			if (actorLogicSocket.Tickabled)
			{
				actorLogicSocket.MonoUpdate(dt);
			}
		}
	}

	public bool CanTick()
	{
		TickedFrameCount++;
		if (TickedFrameCount >= TickInterval)
		{
			TickedFrameCount = 0u;
			return true;
		}
		return false;
	}

	public void Shutdown()
	{
		try
		{
			foreach (EntityActorLogicSocket actorLogicSocket in ActorLogicSocketList)
			{
				actorLogicSocket.BeforeEntityActorShutDown();
			}
			if (World.GetService<IService>("NewPoolService") is PoolService poolService)
			{
				poolService.GetDefault().Release(gameObject);
			}
			else
			{
				UnityEngine.Object.Destroy(gameObject);
			}
			OnShutdown();
			CommonObjectPool.Instance().RecycleToPool(ref _componentEventContainer);
			_componentEventContainer = null;
			ActorLogicSocketDic.Clear();
		}
		catch (Exception)
		{
		}
	}

	protected virtual void OnShutdown()
	{
		IsInitialized = false;
		IsShutDowned = true;
	}

	public void OnDestroy()
	{
		if (OwnerEntity != null && OwnerEntity.isEnabled)
		{
			Log.Error($"Destory entity actor {gameObject.name},but owner entity {_ownerEntiy?.ID} not shutdown ,please check ");
		}
		_componentEventContainer = null;
		ActorLogicSocketDic.Clear();
	}

	public virtual void DestroyEntityActor()
	{
		foreach (EntityActorLogicSocket actorLogicSocket in ActorLogicSocketList)
		{
			actorLogicSocket.ShutDown();
		}
		ActorLogicSocketDic.Clear();
		_ownerEntiy = null;
	}

	public virtual void Reset()
	{
		foreach (EntityActorLogicSocket actorLogicSocket in ActorLogicSocketList)
		{
			actorLogicSocket.Reset();
		}
		_componentEventContainer?.Clear();
	}

	public virtual void OnEnable()
	{
		ActorEnabled = true;
	}

	public virtual void OnDisable()
	{
		ActorEnabled = false;
	}

	public virtual void Reinit()
	{
	}

	public virtual void BeginRelevant()
	{
	}

	public virtual void BeginIrrelevant()
	{
	}

	public virtual void ForceCorrectComponent(BaseComponent comp)
	{
		if (comp is TransformPositionComponent)
		{
			CachedTransform.position = (comp as TransformPositionComponent).LogicPosition.ToVector3();
		}
	}
}
