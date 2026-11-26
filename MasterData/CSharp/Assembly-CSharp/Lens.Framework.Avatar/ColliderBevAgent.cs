using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.BigWorld;
using Runtime.Collision;
using UnityEngine;

namespace Lens.Framework.Avatar;

public class ColliderBevAgent : IBevAgent, IAvatarAgent, IClass
{
	public bool collisionSeparation;

	public List<TriggerCallback> triggerCallbacks;

	public List<string> triggerNames;

	public IAvatar avatar { get; private set; }

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnInit(IAvatar avatar)
	{
		this.avatar = avatar;
		if (avatar is ModelControl modelControl)
		{
			collisionSeparation = modelControl.collisionSeparation;
			triggerCallbacks = modelControl.triggerCallbacks;
			triggerNames = modelControl.triggerNames;
		}
	}

	public void OnReset()
	{
		avatar = null;
		triggerCallbacks = null;
		triggerNames = null;
	}

	public Collider GetCollider(string name)
	{
		int num = triggerNames.IndexOf(name);
		if (num >= 0)
		{
			return triggerCallbacks.get_Item(num).collider;
		}
		if (name == null && triggerCallbacks.Count > 0)
		{
			return triggerCallbacks.get_Item(0).collider;
		}
		return null;
	}

	public Collider GetCollider(int colliderIndex)
	{
		if (triggerCallbacks.Count > colliderIndex)
		{
			return triggerCallbacks.get_Item(colliderIndex).collider;
		}
		return null;
	}

	public bool HasCollider()
	{
		foreach (TriggerCallback triggerCallback in triggerCallbacks)
		{
			if (!triggerCallback.collider.isTrigger)
			{
				return true;
			}
		}
		return false;
	}

	public T AddCollider<T>(string name, bool isTrigger) where T : Collider
	{
		int num = triggerNames.IndexOf(name);
		if (num >= 0)
		{
			TriggerCallback triggerCallback = triggerCallbacks.get_Item(num);
			if (triggerCallback.collider.GetType() != typeof(T))
			{
				ExternalManager.Destroy(triggerCallback.collider);
				triggerCallback.collider = triggerCallback.gameObject.AddComponent<T>();
				triggerCallback.collider.isTrigger = isTrigger;
			}
			return (T)triggerCallback.collider;
		}
		Transform transform = (string.IsNullOrEmpty(name) ? avatar.transform : avatar.transform.Find(name));
		if (transform == null)
		{
			MJLog.LogError("AddCollider name does not exist: {0}", name);
			return null;
		}
		triggerNames.Add(string.IsNullOrEmpty(name) ? null : transform.name);
		TriggerCallback triggerCallback2 = transform.gameObject.GetComponent<TriggerCallback>();
		if (triggerCallback2 == null)
		{
			triggerCallback2 = transform.gameObject.AddComponent<TriggerCallback>();
			T val = transform.gameObject.GetComponent<T>();
			if (val == null)
			{
				Collider component = transform.gameObject.GetComponent<Collider>();
				if (component != null)
				{
					ExternalManager.Destroy(component);
				}
				val = transform.gameObject.AddComponent<T>();
				val.isTrigger = isTrigger;
			}
			triggerCallback2.collider = val;
		}
		triggerCallbacks.Add(triggerCallback2);
		return (T)triggerCallback2.collider;
	}

	public void RemoveCollider(string name)
	{
		int num = triggerNames.IndexOf(name);
		if (num >= 0)
		{
			ExternalManager.Destroy(triggerCallbacks.get_Item(num).collider);
			triggerNames.RemoveAt(num);
			triggerCallbacks.RemoveAt(num);
		}
	}

	public void ActiveCollider(string name, bool isActive)
	{
		int index = triggerNames.IndexOf(name);
		TriggerCallback triggerCallback = triggerCallbacks.get_Item(index);
		if (triggerCallback != null)
		{
			triggerCallback.enabled = isActive;
		}
	}

	public void ActiveAllCollider(bool isActive)
	{
		try
		{
			for (int i = 0; i < triggerCallbacks.Count; i++)
			{
				triggerCallbacks.get_Item(i).enabled = isActive;
				triggerCallbacks.get_Item(i).collider.enabled = isActive;
			}
		}
		catch (Exception)
		{
			MJLog.LogError("{0} ModelControl 存在空的 TriggerCallback", avatar.gameObject.name);
		}
	}

	public void GetAllCollider(Action<Collider, int> callback)
	{
		for (int i = 0; i < triggerCallbacks.Count; i++)
		{
			if (triggerCallbacks.get_Item(i) == null)
			{
				MJLog.LogError("[{0}] ModelControl 存在空的 TriggerCallback", avatar.gameObject.name, ELogModule.WorldItem);
			}
			else if (triggerCallbacks.get_Item(i).collider == null)
			{
				MJLog.LogError("TriggerCallback 存在空引用. GameObject: {0}", avatar.gameObject.name, ELogModule.WorldItem);
			}
			else
			{
				callback(triggerCallbacks.get_Item(i).collider, i);
			}
		}
	}

	public void GetAllCollider(Action<Collider> callback)
	{
		for (int i = 0; i < triggerCallbacks.Count; i++)
		{
			if (triggerCallbacks.get_Item(i) == null)
			{
				MJLog.LogError("[{0}] ModelControl 存在空的 TriggerCallback", avatar.gameObject.name);
			}
			else
			{
				callback(triggerCallbacks.get_Item(i).collider);
			}
		}
	}

	public void GetAllColliders(List<Collider> colliders)
	{
		for (int i = 0; i < triggerCallbacks.Count; i++)
		{
			if (triggerCallbacks.get_Item(i) == null)
			{
				MJLog.LogError("[{0}] ModelControl 存在空的 TriggerCallback", avatar.gameObject.name);
			}
			else
			{
				colliders?.Add(triggerCallbacks.get_Item(i).collider);
			}
		}
	}

	public Collider GetContainsPointCollider(Vector3 targetPos)
	{
		for (int i = 0; i < triggerCallbacks.Count; i++)
		{
			if (triggerCallbacks.get_Item(i) == null)
			{
				MJLog.LogError("[{0}] ModelControl 存在空的 TriggerCallback", avatar.gameObject.name);
				continue;
			}
			Collider collider = triggerCallbacks.get_Item(i).collider;
			if (collider != null && collider.bounds.Contains(targetPos))
			{
				return collider;
			}
		}
		return null;
	}

	public void FreeAllColliders()
	{
		for (int i = 0; i < triggerCallbacks.Count; i++)
		{
			if (triggerCallbacks.get_Item(i) == null)
			{
				MJLog.LogError("[{0}] ModelControl 存在空的 TriggerCallback", avatar.gameObject.name);
			}
			else
			{
				triggerCallbacks.get_Item(i).OnFree();
			}
		}
	}

	public bool AddModelCallBack()
	{
		bool result = false;
		Collider[] componentsInChildren = avatar.gameObject.GetComponentsInChildren<Collider>();
		if (componentsInChildren.Length > 1)
		{
			result = true;
		}
		Collider[] array = componentsInChildren;
		foreach (Collider collider in array)
		{
			if (!HasTriggerCallback(collider))
			{
				TriggerCallback triggerCallback = collider.gameObject.AddComponent<TriggerCallback>();
				triggerCallback.collider = collider;
				if (triggerCallback.collider.isTrigger)
				{
					result = true;
				}
				triggerCallbacks.Add(triggerCallback);
				triggerNames.Add(collider.name);
			}
			if (!collider.isTrigger && collider is CapsuleCollider capsuleCollider)
			{
				capsuleCollider.height = Mathf.Max(capsuleCollider.radius * 2f, capsuleCollider.height);
			}
		}
		return result;
	}

	private bool HasTriggerCallback(Collider collider)
	{
		foreach (TriggerCallback triggerCallback in triggerCallbacks)
		{
			if ((bool)triggerCallback && triggerCallback.collider == collider)
			{
				return true;
			}
		}
		return false;
	}

	private TriggerCallback GetTriggerCallback(string name)
	{
		int num = triggerNames.IndexOf(name);
		if (num >= 0)
		{
			return triggerCallbacks.get_Item(num);
		}
		if (name == null && triggerCallbacks.Count > 0)
		{
			return triggerCallbacks.get_Item(0);
		}
		return null;
	}

	public void AddTriggerEnterHandler(string name, Action<Collider> callback)
	{
		TriggerCallback triggerCallback = GetTriggerCallback(name);
		if (triggerCallback != null)
		{
			triggerCallback.AddTriggerEnter(callback);
		}
	}

	public void AddRangeDetectorEnterHandler(string name, bool isTrigger, ECollisionMask collisionMask, Action<ICollisionProbe> collisionProbeCb)
	{
		TriggerCallback triggerCallback = GetTriggerCallback(name);
		if (triggerCallback != null)
		{
			triggerCallback.AddCollisionProbeEnter(collisionMask, isTrigger, collisionProbeCb);
		}
	}

	public void RemoveTriggerEnterHandler(string name, Action<Collider> callback)
	{
		GetTriggerCallback(name)?.RemoveTriggerEnter(callback);
	}

	public void RemoveCollisionProbeEnterHandler(string name, ECollisionMask collisionMask, Action<ICollisionProbe> collisionProbeCb)
	{
		GetTriggerCallback(name)?.RemoveCollisionProbeEnter(collisionMask, collisionProbeCb);
	}

	public void AddTriggerExitHandler(string name, Action<Collider> callback)
	{
		TriggerCallback triggerCallback = GetTriggerCallback(name);
		if (triggerCallback != null)
		{
			triggerCallback.AddTriggerExit(callback);
		}
	}

	public void AddCollisionProbeExitHandler(string name, bool isTrigger, ECollisionMask collisionMask, Action<ICollisionProbe> collisionProbeCb)
	{
		TriggerCallback triggerCallback = GetTriggerCallback(name);
		if (triggerCallback != null)
		{
			triggerCallback.AddCollisionProbeExit(collisionMask, isTrigger, collisionProbeCb);
		}
	}

	public void RemoveTriggerExitHandler(string name, Action<Collider> callback)
	{
		GetTriggerCallback(name)?.RemoveTriggerExit(callback);
	}

	public void RemoveCollisionProbeExitHandler(string name, ECollisionMask collisionMask, Action<ICollisionProbe> collisionProbeCb)
	{
		GetTriggerCallback(name)?.RemoveCollisionProbeExit(collisionMask, collisionProbeCb);
	}

	public void AddTriggerStayHandler(string name, Action<Collider> callback)
	{
		TriggerCallback triggerCallback = GetTriggerCallback(name);
		if (triggerCallback != null)
		{
			triggerCallback.AddTriggerStay(callback);
		}
	}

	public void AddCollisionProbeStayHandler(string name, bool isTrigger, ECollisionMask collisionMask, Action<ICollisionProbe> collisionProbeCb)
	{
		TriggerCallback triggerCallback = GetTriggerCallback(name);
		if (triggerCallback != null)
		{
			triggerCallback.AddCollisionProbeStay(collisionMask, isTrigger, collisionProbeCb);
		}
	}

	public void RemoveTriggerStayHandler(string name, Action<Collider> callback)
	{
		GetTriggerCallback(name)?.RemoveTriggerStay(callback);
	}

	public void RemoveCollisionProbeStayHandler(string name, ECollisionMask collisionMask, Action<ICollisionProbe> collisionProbeCb)
	{
		GetTriggerCallback(name)?.RemoveCollisionProbeStay(collisionMask, collisionProbeCb);
	}

	public void AddCollisionEnterHandler(string name, Action<Collision> callback)
	{
		GetTriggerCallback(name)?.AddCollisionEnter(callback);
	}

	public void RemoveCollisionEnterHandler(string name, Action<Collision> callback)
	{
		GetTriggerCallback(name)?.RemoveCollisionEnter(callback);
	}

	public void AddCollisionExitHandler(string name, Action<Collision> callback)
	{
		GetTriggerCallback(name)?.AddCollisionExit(callback);
	}

	public void RemoveCollisionExitHandler(string name, Action<Collision> callback)
	{
		GetTriggerCallback(name)?.RemoveCollisionExit(callback);
	}

	public void AddCollisionStayHandler(string name, Action<Collision> callback)
	{
		GetTriggerCallback(name)?.AddCollisionStay(callback);
	}

	public void RemoveCollisionStayHandler(string name, Action<Collision> callback)
	{
		GetTriggerCallback(name)?.RemoveCollisionStay(callback);
	}
}
