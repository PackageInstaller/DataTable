using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;
using UnityEngine;

namespace Azur.Gameplay.UI;

public abstract class UIEntity : IUIEntity, IDestroy
{
	public UIModulesCtrl moduleCtrl;

	private TimerComponent _timerCom;

	public IUIEntity parent { get; set; }

	public Dictionary<Type, UIComponent> components { get; protected set; }

	public Dictionary<int, Dictionary<Type, UIComponent>> multiComponents { get; protected set; }

	public Dictionary<Type, UIEntity> modules { get; protected set; }

	public Dictionary<int, Dictionary<Type, UIEntity>> multiModules { get; protected set; }

	public void Emit<T>(T eve, BaseModuleEventArgs args = null) where T : Enum
	{
		if (parent is IUISystem system)
		{
			system.SystemModuleEvent(this, eve, args);
		}
	}

	public void Emit<T, T1>(T eve, T1 args) where T : Enum where T1 : unmanaged
	{
		if (parent is IUISystem system)
		{
			system.SystemModuleEvent(this, eve, args);
		}
	}

	public void EnsureComponents()
	{
		if (components == null)
		{
			Dictionary<Type, UIComponent> dictionary = (components = new Dictionary<Type, UIComponent>());
		}
	}

	public T AddComponent<T>() where T : UIComponent
	{
		Type typeFromHandle = typeof(T);
		EnsureComponents();
		if (!components.TryGetValue(typeFromHandle, out var value))
		{
			value = UIEntityRegistry.CreateAndAddEntity<T>(this);
			components.Add(typeFromHandle, value);
		}
		return value as T;
	}

	public T AddComponent<T, T1>(T1 p1) where T : UIComponent
	{
		Type typeFromHandle = typeof(T);
		EnsureComponents();
		if (!components.TryGetValue(typeFromHandle, out var value))
		{
			value = UIEntityRegistry.CreateAndAddEntity<T, T1>(p1, this);
			components.Add(typeFromHandle, value);
		}
		return value as T;
	}

	public T AddComponent<T, T1, T2>(T1 p1, T2 p2) where T : UIComponent
	{
		Type typeFromHandle = typeof(T);
		EnsureComponents();
		if (!components.TryGetValue(typeFromHandle, out var value))
		{
			value = UIEntityRegistry.CreateAndAddEntity<T, T1, T2>(p1, p2, this);
			components.Add(typeFromHandle, value);
		}
		return value as T;
	}

	public T GetComponent<T>() where T : UIComponent
	{
		if (components == null)
		{
			return null;
		}
		components.TryGetValue(typeof(T), out var value);
		return value as T;
	}

	public bool RemoveComponent<T>()
	{
		if (components == null)
		{
			return false;
		}
		bool flag = components.TryGetValue(typeof(T), out var value);
		if (flag)
		{
			UIEntityRegistry.ReleaseAndRemoveEntity(value);
			components.Remove(typeof(T));
		}
		return flag;
	}

	public void ClearAllComponents()
	{
		if (components == null)
		{
			return;
		}
		foreach (KeyValuePair<Type, UIComponent> component in components)
		{
			UIEntityRegistry.ReleaseAndRemoveEntity(component.Value);
		}
		components.Clear();
	}

	public void EnsureComponentsMulti()
	{
		if (multiComponents == null)
		{
			Dictionary<int, Dictionary<Type, UIComponent>> dictionary = (multiComponents = new Dictionary<int, Dictionary<Type, UIComponent>>());
		}
	}

	public T AddComponentMulti<T>(int key) where T : UIComponent
	{
		EnsureComponentsMulti();
		Type typeFromHandle = typeof(T);
		if (!multiComponents.TryGetValue(key, out var value))
		{
			value = new Dictionary<Type, UIComponent>();
			multiComponents.Add(key, value);
		}
		if (!value.TryGetValue(typeFromHandle, out var value2))
		{
			value2 = UIEntityRegistry.CreateAndAddEntity<T>(this);
			value.Add(typeFromHandle, value2);
		}
		return value2 as T;
	}

	public T AddComponentMulti<T, P1>(int key, P1 p1) where T : UIComponent
	{
		EnsureComponentsMulti();
		Type typeFromHandle = typeof(T);
		if (!multiComponents.TryGetValue(key, out var value))
		{
			value = new Dictionary<Type, UIComponent>();
			multiComponents.Add(key, value);
		}
		if (!value.TryGetValue(typeFromHandle, out var value2))
		{
			value2 = UIEntityRegistry.CreateAndAddEntity<T, P1>(p1, this);
			value.Add(typeFromHandle, value2);
		}
		return value2 as T;
	}

	public T AddComponentMulti<T, P1, P2>(int key, P1 p1, P2 p2) where T : UIComponent
	{
		EnsureComponentsMulti();
		Type typeFromHandle = typeof(T);
		if (!multiComponents.TryGetValue(key, out var value))
		{
			value = new Dictionary<Type, UIComponent>();
			multiComponents.Add(key, value);
		}
		if (!value.TryGetValue(typeFromHandle, out var value2))
		{
			value2 = UIEntityRegistry.CreateAndAddEntity<T, P1, P2>(p1, p2, this);
			value.Add(typeFromHandle, value2);
		}
		return value2 as T;
	}

	public T GetComponentMulti<T>(int key) where T : UIComponent
	{
		if (multiComponents == null)
		{
			return null;
		}
		if (multiComponents.TryGetValue(key, out var value))
		{
			value.TryGetValue(typeof(T), out var value2);
			return value2 as T;
		}
		return null;
	}

	public bool RemoveComponentMulti<T>(int key) where T : UIComponent
	{
		return RemoveComponentMulti(key, typeof(T));
	}

	public bool RemoveComponentMulti(int key, Type type)
	{
		if (multiComponents == null)
		{
			return false;
		}
		if (multiComponents.TryGetValue(key, out var value) && value.TryGetValue(type, out var value2))
		{
			UIEntityRegistry.ReleaseAndRemoveEntity(value2);
			value.Remove(type);
			return true;
		}
		return false;
	}

	public void ClearAllComponentsMulti()
	{
		if (multiComponents == null)
		{
			return;
		}
		foreach (KeyValuePair<int, Dictionary<Type, UIComponent>> multiComponent in multiComponents)
		{
			foreach (KeyValuePair<Type, UIComponent> item in multiComponent.Value)
			{
				UIEntityRegistry.ReleaseAndRemoveEntity(item.Value);
			}
		}
		multiComponents.Clear();
	}

	public void EnsureModules()
	{
		if (modules == null)
		{
			Dictionary<Type, UIEntity> dictionary = (modules = new Dictionary<Type, UIEntity>());
		}
	}

	public T AddModule<T>(UIEntity parent) where T : UIEntity
	{
		Type typeFromHandle = typeof(T);
		EnsureModules();
		if (!modules.TryGetValue(typeFromHandle, out var value))
		{
			value = UIEntityRegistry.CreateAndAddEntity<T>(parent);
			modules.Add(typeFromHandle, value);
		}
		return value as T;
	}

	public T AddModule<T, P1>(UIEntity parent, P1 p1) where T : UIEntity
	{
		Type typeFromHandle = typeof(T);
		EnsureModules();
		if (!modules.TryGetValue(typeFromHandle, out var value))
		{
			value = UIEntityRegistry.CreateAndAddEntity<T, P1>(p1, parent);
			modules.Add(typeFromHandle, value);
		}
		return value as T;
	}

	public T AddModule<T, P1, P2>(UIEntity parent, P1 p1, P2 p2) where T : UIEntity
	{
		Type typeFromHandle = typeof(T);
		EnsureModules();
		if (!modules.TryGetValue(typeFromHandle, out var value))
		{
			value = UIEntityRegistry.CreateAndAddEntity<T, P1, P2>(p1, p2, parent);
			modules.Add(typeFromHandle, value);
		}
		return value as T;
	}

	public T GetModule<T>() where T : UIEntity
	{
		if (modules == null)
		{
			return null;
		}
		modules.TryGetValue(typeof(T), out var value);
		return value as T;
	}

	public bool RemoveModule<T>() where T : UIEntity
	{
		if (modules == null)
		{
			return false;
		}
		bool flag = modules.TryGetValue(typeof(T), out var value);
		if (flag)
		{
			UIEntityRegistry.ReleaseAndRemoveEntity(value);
		}
		modules.Remove(typeof(T));
		return flag;
	}

	public bool RemoveModule(Type type)
	{
		if (modules == null)
		{
			return false;
		}
		bool flag = modules.TryGetValue(type, out var value);
		if (flag)
		{
			UIEntityRegistry.ReleaseAndRemoveEntity(value);
		}
		modules.Remove(type);
		return flag;
	}

	public void ClearAllModules()
	{
		if (modules == null)
		{
			return;
		}
		foreach (KeyValuePair<Type, UIEntity> module in modules)
		{
			UIEntityRegistry.ReleaseAndRemoveEntity(module.Value);
		}
		modules.Clear();
	}

	public void EnsureModulesMulti()
	{
		if (multiModules == null)
		{
			Dictionary<int, Dictionary<Type, UIEntity>> dictionary = (multiModules = new Dictionary<int, Dictionary<Type, UIEntity>>());
		}
	}

	public T AddModuleMulti<T, P1>(UIEntity parent, P1 p1) where T : UIEntity
	{
		GameObject gameObject = p1 as GameObject;
		if (gameObject == null)
		{
			MJLog.LogError("AddModuleMulti<T, P1> p1 is not a GameObject");
			return null;
		}
		int instanceID = gameObject.GetInstanceID();
		EnsureModulesMulti();
		Type typeFromHandle = typeof(T);
		UIEntity value3;
		if (!multiModules.TryGetValue(instanceID, out var value))
		{
			value = new Dictionary<Type, UIEntity>();
			T value2 = UIEntityRegistry.CreateAndAddEntity<T, P1>(p1, parent);
			value.Add(typeFromHandle, value2);
			multiModules.Add(instanceID, value);
		}
		else if (!value.TryGetValue(typeFromHandle, out value3))
		{
			value3 = UIEntityRegistry.CreateAndAddEntity<T, P1>(p1, parent);
			value.Add(typeFromHandle, value3);
		}
		return value.get_Item(typeFromHandle) as T;
	}

	public T AddModuleMulti<T, P1, P2>(UIEntity parent, P1 p1, P2 p2) where T : UIEntity
	{
		GameObject gameObject = p1 as GameObject;
		if (gameObject == null)
		{
			MJLog.LogError("AddModuleMulti<T, P1, P2> p1 is not a GameObject");
			return null;
		}
		int instanceID = gameObject.GetInstanceID();
		EnsureModulesMulti();
		Type typeFromHandle = typeof(T);
		UIEntity value3;
		if (!multiModules.TryGetValue(instanceID, out var value))
		{
			value = new Dictionary<Type, UIEntity>();
			T value2 = UIEntityRegistry.CreateAndAddEntity<T, P1, P2>(p1, p2, parent);
			value.Add(typeFromHandle, value2);
			multiModules.Add(instanceID, value);
		}
		else if (!value.TryGetValue(typeFromHandle, out value3))
		{
			value3 = UIEntityRegistry.CreateAndAddEntity<T, P1, P2>(p1, p2, parent);
			value.Add(typeFromHandle, value3);
		}
		return value.get_Item(typeFromHandle) as T;
	}

	public T GetModuleMulti<T>(GameObject go) where T : UIEntity
	{
		if (multiModules == null)
		{
			return null;
		}
		if (go != null)
		{
			int instanceID = go.GetInstanceID();
			if (multiModules.TryGetValue(instanceID, out var value))
			{
				value.TryGetValue(typeof(T), out var value2);
				return value2 as T;
			}
		}
		return null;
	}

	public bool RemoveModuleMulti<T>(GameObject go) where T : UIEntity
	{
		if (multiModules == null)
		{
			return false;
		}
		if (go != null)
		{
			int instanceID = go.GetInstanceID();
			if (multiModules.TryGetValue(instanceID, out var value) && value.TryGetValue(typeof(T), out var value2))
			{
				UIEntityRegistry.ReleaseAndRemoveEntity(value2);
				value.Remove(typeof(T));
				return true;
			}
		}
		return false;
	}

	public bool RemoveModuleMulti(GameObject go, Type type)
	{
		if (multiModules == null)
		{
			return false;
		}
		if (go != null)
		{
			int instanceID = go.GetInstanceID();
			if (multiModules.TryGetValue(instanceID, out var value) && value.TryGetValue(type, out var value2))
			{
				UIEntityRegistry.ReleaseAndRemoveEntity(value2);
				value.Remove(type);
				return true;
			}
		}
		return false;
	}

	private void ClearAllModulesMulti()
	{
		if (multiModules == null)
		{
			return;
		}
		foreach (KeyValuePair<int, Dictionary<Type, UIEntity>> multiModule in multiModules)
		{
			foreach (KeyValuePair<Type, UIEntity> item in multiModule.Value)
			{
				UIEntityRegistry.ReleaseAndRemoveEntity(item.Value);
			}
		}
		multiModules.Clear();
	}

	public void InitSubModules()
	{
		moduleCtrl = new UIModulesCtrl(this);
	}

	public virtual void Destroy()
	{
		ClearAllModules();
		ClearAllModulesMulti();
		ClearAllComponents();
		ClearAllComponentsMulti();
		if (moduleCtrl != null)
		{
			moduleCtrl.DestroyAllSubModules();
		}
		DisposeRedDot();
		ClearTimer();
	}

	public void RegisterRedDot(GameObject go, string key)
	{
	}

	public void DisposeRedDot()
	{
	}

	public void NewOrResetTimer(string key, Action<float> callBack, float delayTime = 0f, int loopCount = 1)
	{
		StopTimer(key);
		_timerCom = AddComponent<TimerComponent>();
		if (loopCount < 0)
		{
			_timerCom.AddTimer(key, (float deltaTime) =>
			{
				callBack(deltaTime);
			}, delayTime);
		}
		else
		{
			_timerCom.AddTimerOnce(key, (float deltaTime) =>
			{
				callBack(deltaTime);
			}, delayTime, loopCount);
		}
	}

	public void StopTimer(string key)
	{
		if (_timerCom != null && _timerCom.FindTimer(key))
		{
			_timerCom.RemoveTimer(key);
		}
	}

	public void ClearTimer()
	{
		_timerCom?.ClearTimer();
	}

	public IUIEntity GetSourcePage()
	{
		IUIEntity iUIEntity = this;
		while ((iUIEntity = iUIEntity?.parent) != null && !(iUIEntity is Page))
		{
		}
		return iUIEntity;
	}
}
