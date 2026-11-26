using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;

namespace Azur.Gameplay.PlayerModule;

public abstract class PlayerUnit
{
	private Dictionary<EPlayerInternalEvent, PlayerEventListener> m_EventListeners = new Dictionary<EPlayerInternalEvent, PlayerEventListener>(128);

	protected List<PlayerUnitComponent> m_Components;

	internal AzurPlayerData playerData { get; set; }

	internal virtual void Create(VarList varList = null)
	{
		m_Components = new List<PlayerUnitComponent>();
		OnCreate(varList);
	}

	internal virtual void Dispose(VarList varList = null)
	{
		foreach (PlayerUnitComponent component in m_Components)
		{
			component.Dispose();
		}
		m_Components.Clear();
		m_EventListeners.Clear();
		OnDispose(varList);
	}

	public T GetComponent<T>() where T : PlayerUnitComponent
	{
		foreach (PlayerUnitComponent component in m_Components)
		{
			if (component is T)
			{
				return component as T;
			}
		}
		return null;
	}

	public virtual bool RemoveComponent<T>() where T : PlayerUnitComponent
	{
		for (int num = m_Components.Count - 1; num >= 0; num--)
		{
			if (m_Components.get_Item(num) is T val)
			{
				m_Components.RemoveAt(num);
				val.Dispose();
				return true;
			}
		}
		return false;
	}

	public virtual T AddComponent<T>() where T : PlayerUnitComponent
	{
		T component = GetComponent<T>();
		if (component != null)
		{
			return component;
		}
		component = Activator.CreateInstance<T>();
		m_Components.Add(component);
		component.Create(VarList.Get().AddObject(this));
		return component;
	}

	protected virtual void OnCreate(VarList varlist = null)
	{
	}

	protected virtual void OnDispose(VarList varlist = null)
	{
	}

	public void Update(float deltaTime)
	{
		OnUpdate(deltaTime);
	}

	protected virtual void OnUpdate(float deltaTime)
	{
	}

	protected virtual void OnWorldUpdate(float deltaTime)
	{
	}

	public virtual void WorldDispose()
	{
		OnWorldDispose();
	}

	protected virtual void OnWorldDispose()
	{
	}

	protected void StartAllComponent()
	{
		foreach (PlayerUnitComponent component in m_Components)
		{
			component.Start();
		}
	}

	internal virtual void CheckReadyForPlayLogic()
	{
	}

	public virtual bool IsReadyForPlayLogic()
	{
		return true;
	}

	internal void PlayerEntityCreated()
	{
		foreach (PlayerUnitComponent component in m_Components)
		{
			component.PlayerEntityCreated();
		}
	}

	public bool AttachEvent(EPlayerInternalEvent param, PlayerInternalEvent hook)
	{
		if (!m_EventListeners.ContainsKey(param))
		{
			m_EventListeners.set_Item(param, new PlayerEventListener());
		}
		PlayerEventListener playerEventListener = m_EventListeners.get_Item(param);
		if (playerEventListener.hookList.Contains(hook))
		{
			return false;
		}
		playerEventListener.hookList.Add(hook);
		return true;
	}

	public bool RemoveEvent(EPlayerInternalEvent param, PlayerInternalEvent hook)
	{
		if (!m_EventListeners.ContainsKey(param))
		{
			m_EventListeners.set_Item(param, new PlayerEventListener());
		}
		PlayerEventListener playerEventListener = m_EventListeners.get_Item(param);
		if (!playerEventListener.hookList.Contains(hook))
		{
			return false;
		}
		playerEventListener.hookList.Remove(hook);
		return true;
	}

	public void TriggerEvent(EPlayerInternalEvent param, VarList valueList = null)
	{
		if (m_EventListeners.ContainsKey(param))
		{
			List<PlayerInternalEvent> hookList = m_EventListeners.get_Item(param).hookList;
			for (int i = 0; i < hookList.Count; i++)
			{
				hookList.get_Item(i)?.Invoke(playerData.playerId, param, valueList);
			}
		}
	}
}
