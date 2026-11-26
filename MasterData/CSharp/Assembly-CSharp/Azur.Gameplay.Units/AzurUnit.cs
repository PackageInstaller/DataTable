using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Log;
using Azur.Gameplay.Units.World;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Units;

public abstract class AzurUnit : IGameplayTagContainerOwner
{
	protected List<AzurUnitComponent> m_Components;

	private const int INVALID_UPDATE_CACHE_FRAME = int.MinValue;

	private float m_UpdateScale;

	private int m_CachedCanUpdateFrame = int.MinValue;

	private int m_CachedCanWorldUpdateFrame = int.MinValue;

	private bool m_CachedCanUpdate;

	private bool m_CachedCanWorldUpdate;

	public virtual string ClassName => "AzurUnit";

	public virtual GameplayTagContainer gameplayTagContainer => null;

	public AzurUnitHUDComponent HUDComponent => GetOrAddComponent<AzurUnitHUDComponent>();

	internal virtual void Create(VarList varList = null)
	{
		m_Components = new List<AzurUnitComponent>();
		m_UpdateScale = 1f;
		ResetUpdateConditionCache();
		OnCreate(varList);
	}

	internal virtual void Dispose(VarList varList = null)
	{
		m_UpdateScale = 1f;
		ResetUpdateConditionCache();
		foreach (AzurUnitComponent component in m_Components)
		{
			DeregisterComponentBucketUpdates(component);
			component.Dispose();
		}
		m_Components.Clear();
		OnDispose(varList);
	}

	public void Update(float deltaTime)
	{
		if (CanUpdate())
		{
			deltaTime *= m_UpdateScale;
			for (int i = 0; i < m_Components.Count; i++)
			{
				m_Components.get_Item(i).Update(deltaTime);
			}
			OnUpdate(deltaTime);
		}
	}

	public void WorldUpdate(float deltaTime)
	{
		if (CanWorldUpdate())
		{
			deltaTime *= m_UpdateScale;
			for (int i = 0; i < m_Components.Count; i++)
			{
				m_Components.get_Item(i).WorldUpdate(deltaTime);
			}
			OnWorldUpdate(deltaTime);
		}
	}

	[Obsolete("SetUpdateScale is deprecated and should no longer be used.", true)]
	public void SetUpdateScale(float scale)
	{
		m_UpdateScale = scale;
	}

	public T GetComponent<T>() where T : AzurUnitComponent
	{
		foreach (AzurUnitComponent component in m_Components)
		{
			if (component is T)
			{
				return component as T;
			}
		}
		return null;
	}

	public bool HasComponent<T>() where T : AzurUnitComponent
	{
		foreach (AzurUnitComponent component in m_Components)
		{
			if (component is T)
			{
				return true;
			}
		}
		return false;
	}

	public virtual bool RemoveComponent<T>() where T : AzurUnitComponent
	{
		for (int num = m_Components.Count - 1; num >= 0; num--)
		{
			if (m_Components.get_Item(num) is T val)
			{
				m_Components.RemoveAt(num);
				DeregisterComponentBucketUpdates(val);
				val.Dispose();
				return true;
			}
		}
		return false;
	}

	public virtual bool RemoveComponent<T>(T component) where T : AzurUnitComponent
	{
		if (component == null)
		{
			return false;
		}
		int num = m_Components.IndexOf(component);
		if (num >= 0)
		{
			m_Components.RemoveAt(num);
			DeregisterComponentBucketUpdates(component);
			component.Dispose();
			return true;
		}
		return false;
	}

	public virtual T AddComponent<T>() where T : AzurUnitComponent
	{
		T component = GetComponent<T>();
		if (component != null)
		{
			return component;
		}
		component = Activator.CreateInstance<T>();
		component.Create(VarList.Get().AddObject(this));
		m_Components.Add(component);
		RegisterComponentBucketUpdates(component);
		return component;
	}

	public T GetOrAddComponent<T>() where T : AzurUnitComponent
	{
		return GetComponent<T>() ?? AddComponent<T>();
	}

	private void RegisterComponentBucketUpdates(AzurUnitComponent component)
	{
		if (!(this is WorldUnit) || component == null)
		{
			return;
		}
		if (component.hasBucketUpdateHandle)
		{
			MJLog.LogError("Component already has Bucket update handles. Type: {0}", component.GetType(), ELogModule.World);
			return;
		}
		WorldUnitMgr worldUnitMgr = AzurWorld.worldUnitMgr;
		if (worldUnitMgr == null)
		{
			MJLog.LogError("WorldUnitMgr is null when registering Component Bucket updates. Type: {0}", component.GetType(), ELogModule.World);
			return;
		}
		bool flag = true;
		EUnitUpdateType arg = EUnitUpdateType.UnitPreUpdate;
		if (component is IUnitPreUpdate updateTarget)
		{
			flag = TryStoreComponentBucketUpdateHandle(worldUnitMgr, component, EUnitUpdateType.UnitComponentPreUpdate, worldUnitMgr.RegisterComponentPreUpdate(updateTarget));
			arg = EUnitUpdateType.UnitComponentPreUpdate;
		}
		if (flag && component is IUnitComponentUpdate updateTarget2)
		{
			flag = TryStoreComponentBucketUpdateHandle(worldUnitMgr, component, EUnitUpdateType.UnitComponentUpdate, worldUnitMgr.RegisterComponentUpdate(updateTarget2));
			arg = EUnitUpdateType.UnitComponentUpdate;
		}
		if (flag && component is IUnitLateUpdate updateTarget3)
		{
			flag = TryStoreComponentBucketUpdateHandle(worldUnitMgr, component, EUnitUpdateType.UnitComponentLateUpdate, worldUnitMgr.RegisterComponentLateUpdate(updateTarget3));
			arg = EUnitUpdateType.UnitComponentLateUpdate;
		}
		if (flag && component is IUnitComponentWorldUpdate updateTarget4)
		{
			flag = TryStoreComponentBucketUpdateHandle(worldUnitMgr, component, EUnitUpdateType.UnitComponentWorldUpdate, worldUnitMgr.RegisterComponentWorldUpdate(updateTarget4));
			arg = EUnitUpdateType.UnitComponentWorldUpdate;
		}
		if (!flag)
		{
			DeregisterComponentBucketUpdates(component);
			MJLog.LogError("Failed to register Component Bucket updates atomically. Type: {0}, UpdateType: {1}", component.GetType(), arg, ELogModule.World);
		}
	}

	private static bool TryStoreComponentBucketUpdateHandle(WorldUnitMgr worldUnitMgr, AzurUnitComponent component, EUnitUpdateType updateType, in UpdateHandle handle)
	{
		if (component.TrySetBucketUpdateHandle(updateType, in handle))
		{
			return true;
		}
		if (handle.isValid)
		{
			worldUnitMgr.DeregisterBucketUpdate(in handle);
		}
		return false;
	}

	private void DeregisterComponentBucketUpdates(AzurUnitComponent component)
	{
		if (component != null && component.hasBucketUpdateHandle)
		{
			WorldUnitMgr worldUnitMgr = AzurWorld.worldUnitMgr;
			DeregisterComponentBucketUpdate(worldUnitMgr, component, EUnitUpdateType.UnitComponentPreUpdate);
			DeregisterComponentBucketUpdate(worldUnitMgr, component, EUnitUpdateType.UnitComponentUpdate);
			DeregisterComponentBucketUpdate(worldUnitMgr, component, EUnitUpdateType.UnitComponentLateUpdate);
			DeregisterComponentBucketUpdate(worldUnitMgr, component, EUnitUpdateType.UnitComponentWorldUpdate);
		}
	}

	private static void DeregisterComponentBucketUpdate(WorldUnitMgr worldUnitMgr, AzurUnitComponent component, EUnitUpdateType updateType)
	{
		UpdateHandle handle = component.TakeBucketUpdateHandle(updateType);
		if (handle.isValid && (worldUnitMgr == null || !worldUnitMgr.DeregisterBucketUpdate(in handle)))
		{
			MJLog.LogError("Failed to deregister Component Bucket update. Type: {0}, UpdateType: {1}, BucketId: {2}", component.GetType(), updateType, handle.bucketId, ELogModule.World);
		}
	}

	protected abstract void OnCreate(VarList varlist = null);

	protected abstract void OnDispose(VarList varlist = null);

	protected abstract void OnUpdate(float deltaTime);

	protected abstract void OnWorldUpdate(float deltaTime);

	internal bool GetCachedCanUpdate(int frameCount)
	{
		if (m_CachedCanUpdateFrame != frameCount)
		{
			m_CachedCanUpdate = CanUpdate();
			m_CachedCanUpdateFrame = frameCount;
		}
		return m_CachedCanUpdate;
	}

	internal bool GetCachedCanWorldUpdate(int frameCount)
	{
		if (m_CachedCanWorldUpdateFrame != frameCount)
		{
			m_CachedCanWorldUpdate = CanWorldUpdate();
			m_CachedCanWorldUpdateFrame = frameCount;
		}
		return m_CachedCanWorldUpdate;
	}

	private void ResetUpdateConditionCache()
	{
		m_CachedCanUpdateFrame = int.MinValue;
		m_CachedCanWorldUpdateFrame = int.MinValue;
		m_CachedCanUpdate = false;
		m_CachedCanWorldUpdate = false;
	}

	protected virtual bool CanUpdate()
	{
		return true;
	}

	protected virtual bool CanWorldUpdate()
	{
		return true;
	}
}
