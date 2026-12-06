using System;
using System.Collections.Generic;
using UnityEngine;

public static class HotGameObjectExt
{
	public static T RequireHotComponent<T>(this GameObject go) where T : HotBehaviour
	{
		T val = (T)go.GetHotComponent(typeof(T));
		if (val == null)
		{
			val = go.AddHotComponent<T>();
		}
		return val;
	}

	public static T GetHotComponent<T>(this GameObject go) where T : HotBehaviour
	{
		return (T)go.GetHotComponent(typeof(T));
	}

	public static HotBehaviour GetHotComponent(this GameObject go, string type)
	{
		return go.GetHotComponent(Type.GetType(type));
	}

	public static HotBehaviour GetHotComponent(this GameObject go, Type type)
	{
		HotBehaviourRef[] components = go.GetComponents<HotBehaviourRef>();
		for (int i = 0; i < components.Length; i++)
		{
			if (IsEqualOrSubClass(components[i], type))
			{
				return (HotBehaviour)components[i].hotBehaviourHotObj;
			}
		}
		return null;
	}

	public static T[] GetHotComponents<T>(this GameObject go) where T : HotBehaviour
	{
		return (T[])go.GetHotComponents(typeof(T));
	}

	public static HotBehaviour[] GetHotComponents(this GameObject go, Type type)
	{
		HotBehaviourRef[] components = go.GetComponents<HotBehaviourRef>();
		List<HotBehaviour> list = new List<HotBehaviour>();
		for (int i = 0; i < components.Length; i++)
		{
			if (IsEqualOrSubClass(components[i], type))
			{
				list.Add((HotBehaviour)components[i].hotBehaviourHotObj);
			}
		}
		return list.ToArray();
	}

	private static bool IsEqualOrSubClass(HotBehaviourRef hotRef, Type searchType)
	{
		object hotBehaviourHotObj = hotRef.hotBehaviourHotObj;
		if (hotBehaviourHotObj == null)
		{
			return false;
		}
		Type type = hotBehaviourHotObj.GetType();
		return type == searchType || type.IsSubclassOf(searchType);
	}

	public static T GetHotComponentInChildren<T>(this GameObject go, bool includeInActive = false) where T : HotBehaviour
	{
		HotBehaviourRef[] componentsInChildren = go.GetComponentsInChildren<HotBehaviourRef>(includeInActive);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			if (IsEqualOrSubClass(componentsInChildren[i], typeof(T)))
			{
				return (T)componentsInChildren[i].hotBehaviourHotObj;
			}
		}
		return (T)null;
	}

	public static T[] GetHotComponentsInChildren<T>(this GameObject go, bool includeInActive = false) where T : HotBehaviour
	{
		HotBehaviourRef[] componentsInChildren = go.GetComponentsInChildren<HotBehaviourRef>(includeInActive);
		List<T> list = new List<T>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			if (IsEqualOrSubClass(componentsInChildren[i], typeof(T)))
			{
				list.Add((T)componentsInChildren[i].hotBehaviourHotObj);
			}
		}
		return list.ToArray();
	}

	public static T GetHotComponentInParent<T>(this GameObject go, bool includeInActive = false) where T : HotBehaviour
	{
		HotBehaviourRef[] componentsInParent = go.GetComponentsInParent<HotBehaviourRef>(includeInActive);
		Type typeFromHandle = typeof(T);
		for (int i = 0; i < componentsInParent.Length; i++)
		{
			if (IsEqualOrSubClass(componentsInParent[i], typeFromHandle))
			{
				return (T)componentsInParent[i].hotBehaviourHotObj;
			}
		}
		return (T)null;
	}

	public static T[] GetHotComponentsInParent<T>(this GameObject go, bool includeInActive = false) where T : HotBehaviour
	{
		HotBehaviourRef[] componentsInParent = go.GetComponentsInParent<HotBehaviourRef>(includeInActive);
		List<T> list = new List<T>();
		for (int i = 0; i < componentsInParent.Length; i++)
		{
			if (IsEqualOrSubClass(componentsInParent[i], typeof(T)))
			{
				list.Add((T)componentsInParent[i].hotBehaviourHotObj);
			}
		}
		return list.ToArray();
	}

	public static T AddHotComponent<T>(this GameObject go) where T : HotBehaviour
	{
		return (T)go.AddHotComponent(typeof(T));
	}

	public static HotBehaviour AddHotComponent(this GameObject go, Type type)
	{
		string fullName = type.FullName;
		object obj = HotBehaviourRef.AddHotBehaviour(go, fullName);
		if (obj == null)
		{
			throw new Exception("add hot component failed: " + fullName);
		}
		return (HotBehaviour)obj;
	}
}
