using System;
using System.Collections.Generic;
using Lens.Framework;
using Runtime.Collision;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class TriggerCallback : MonoBehaviour
{
	public Collider collider;

	public bool canAttack = true;

	private List<Action<Collider>> m_triggerEnterHandler = new List<Action<Collider>>();

	private List<Action<Collider>> m_triggerExitHandler = new List<Action<Collider>>();

	private List<Action<Collider>> m_triggerStayHandler = new List<Action<Collider>>();

	public List<Action<Collision>> m_collisionEnterHandler = new List<Action<Collision>>();

	public List<Action<Collision>> m_collisionExitHandler = new List<Action<Collision>>();

	public List<Action<Collision>> m_collisionStayHandler = new List<Action<Collision>>();

	private Dictionary<ECollisionMask, TriggerCallbackCollisionField> m_CollisionFieldDic = new Dictionary<ECollisionMask, TriggerCallbackCollisionField>();

	public EntityHandle hostEntityHandle;

	private void OnCollisionEnter(Collision other)
	{
		for (int i = 0; i < m_collisionEnterHandler.Count; i++)
		{
			m_collisionEnterHandler.get_Item(i)?.Invoke(other);
		}
	}

	private void OnCollisionExit(Collision other)
	{
		for (int i = 0; i < m_collisionExitHandler.Count; i++)
		{
			m_collisionExitHandler.get_Item(i)?.Invoke(other);
		}
	}

	private void OnCollisionStay(Collision other)
	{
		for (int i = 0; i < m_collisionStayHandler.Count; i++)
		{
			m_collisionStayHandler.get_Item(i)?.Invoke(other);
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		for (int i = 0; i < m_triggerEnterHandler.Count; i++)
		{
			m_triggerEnterHandler.get_Item(i)?.Invoke(other);
		}
	}

	private void OnTriggerStay(Collider other)
	{
		for (int i = 0; i < m_triggerStayHandler.Count; i++)
		{
			m_triggerStayHandler.get_Item(i)?.Invoke(other);
		}
	}

	private void OnTriggerExit(Collider other)
	{
		for (int i = 0; i < m_triggerExitHandler.Count; i++)
		{
			m_triggerExitHandler.get_Item(i)?.Invoke(other);
		}
	}

	public void AddTriggerEnter(Action<Collider> callback)
	{
		m_triggerEnterHandler.Add(callback);
	}

	public void RemoveTriggerEnter(Action<Collider> callback)
	{
		m_triggerEnterHandler.Remove(callback);
	}

	public void AddTriggerExit(Action<Collider> callback)
	{
		m_triggerExitHandler.Add(callback);
	}

	public void RemoveTriggerExit(Action<Collider> callback)
	{
		m_triggerExitHandler.Remove(callback);
	}

	public void AddTriggerStay(Action<Collider> callback)
	{
		m_triggerStayHandler.Add(callback);
	}

	public void RemoveTriggerStay(Action<Collider> callback)
	{
		m_triggerStayHandler.Remove(callback);
	}

	public void AddCollisionEnter(Action<Collision> callback)
	{
		m_collisionEnterHandler.Add(callback);
	}

	public void RemoveCollisionEnter(Action<Collision> callback)
	{
		m_collisionEnterHandler.Remove(callback);
	}

	public void AddCollisionExit(Action<Collision> callback)
	{
		m_collisionExitHandler.Add(callback);
	}

	public void RemoveCollisionExit(Action<Collision> callback)
	{
		m_collisionExitHandler.Remove(callback);
	}

	public void AddCollisionStay(Action<Collision> callback)
	{
		m_collisionStayHandler.Add(callback);
	}

	public void RemoveCollisionStay(Action<Collision> callback)
	{
		m_collisionStayHandler.Remove(callback);
	}

	public void AddCollisionProbeEnter(ECollisionMask collisionMask, bool isTrigger, Action<ICollisionProbe> callback)
	{
		if (callback != null && (!isTrigger || collider.isTrigger))
		{
			GetOrCreateField(collisionMask)?.AddEnterCallback(callback);
		}
	}

	public void RemoveCollisionProbeEnter(ECollisionMask collisionMask, Action<ICollisionProbe> callback)
	{
		if (callback != null && m_CollisionFieldDic.TryGetValue(collisionMask, out var value))
		{
			value.RemoveEnterCallback(callback);
			TryRecycleField(collisionMask, value);
		}
	}

	public void AddCollisionProbeExit(ECollisionMask collisionMask, bool isTrigger, Action<ICollisionProbe> callback)
	{
		if (callback != null && (!isTrigger || collider.isTrigger))
		{
			GetOrCreateField(collisionMask)?.AddExitCallback(callback);
		}
	}

	public void RemoveCollisionProbeExit(ECollisionMask collisionMask, Action<ICollisionProbe> callback)
	{
		if (callback != null && m_CollisionFieldDic.TryGetValue(collisionMask, out var value))
		{
			value.RemoveExitCallback(callback);
			TryRecycleField(collisionMask, value);
		}
	}

	public void AddCollisionProbeStay(ECollisionMask collisionMask, bool isTrigger, Action<ICollisionProbe> callback)
	{
		if (callback != null && (!isTrigger || collider.isTrigger))
		{
			GetOrCreateField(collisionMask)?.AddStayCallback(callback);
		}
	}

	public void RemoveCollisionProbeStay(ECollisionMask collisionMask, Action<ICollisionProbe> callback)
	{
		if (callback != null && m_CollisionFieldDic.TryGetValue(collisionMask, out var value))
		{
			value.RemoveStayCallback(callback);
			TryRecycleField(collisionMask, value);
		}
	}

	public void SetCollisionFieldActive(bool isActive)
	{
		if (m_CollisionFieldDic.Count == 0)
		{
			return;
		}
		foreach (TriggerCallbackCollisionField value in m_CollisionFieldDic.Values)
		{
			value.SetActive(isActive);
		}
	}

	private TriggerCallbackCollisionField GetOrCreateField(ECollisionMask collisionMask)
	{
		if (m_CollisionFieldDic.TryGetValue(collisionMask, out var value))
		{
			return value;
		}
		if (collider == null)
		{
			return null;
		}
		value = ClassManager.Get<TriggerCallbackCollisionField>();
		value.Init(collisionMask, collider, transform);
		m_CollisionFieldDic.set_Item(collisionMask, value);
		value.SetActive(enabled);
		return value;
	}

	private void TryRecycleField(ECollisionMask collisionMask, TriggerCallbackCollisionField field)
	{
		if (!field.HasCallbacks)
		{
			ClassManager.Free(field);
			m_CollisionFieldDic.Remove(collisionMask);
		}
	}

	private void RecycleAllCollisionFields()
	{
		foreach (TriggerCallbackCollisionField value in m_CollisionFieldDic.Values)
		{
			ClassManager.Free(value);
		}
		m_CollisionFieldDic.Clear();
	}

	private void OnDestroy()
	{
		RecycleAllCollisionFields();
	}

	public void Reset()
	{
		TryGetComponent<Collider>(out collider);
	}

	private void OnEnable()
	{
		SetCollisionFieldActive(isActive: true);
	}

	private void OnDisable()
	{
		SetCollisionFieldActive(isActive: false);
	}

	public void OnFree()
	{
		RecycleAllCollisionFields();
	}
}
