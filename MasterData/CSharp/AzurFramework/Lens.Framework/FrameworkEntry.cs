using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;

namespace Lens.Framework;

public static class FrameworkEntry
{
	private static bool s_IsInit;

	private static readonly List<IManager> s_Managers = new List<IManager>();

	[Manager("[UpdateSource]", 9)]
	private static UpdateSource s_UpdateSource { get; set; }

	[Manager(12)]
	private static ClassManager s_ClassManager { get; set; }

	public static T GetManager<T>() where T : class, IManager
	{
		for (int i = 0; i < s_Managers.Count; i++)
		{
			if (s_Managers.get_Item(i) is T result)
			{
				return result;
			}
		}
		return null;
	}

	public static IManager GetManager(Type type)
	{
		for (int i = 0; i < s_Managers.Count; i++)
		{
			if (s_Managers.get_Item(i).GetType() == type)
			{
				return s_Managers.get_Item(i);
			}
		}
		return null;
	}

	public static void Initialize(Transform root)
	{
		if (!s_IsInit)
		{
			s_IsInit = true;
			InjectManagers(root);
		}
	}

	public static void Shutdown()
	{
		for (int num = s_Managers.Count - 1; num > 0; num--)
		{
			s_Managers.get_Item(num).Shutdown();
		}
		s_Managers.Clear();
		s_IsInit = false;
	}

	private static void RegisterManager(IManager manager)
	{
		if (!s_Managers.Contains(manager))
		{
			s_Managers.Add(manager);
			manager.Initialize();
		}
	}

	private static void InjectManagers(Transform root)
	{
		Type managerAttrType = typeof(ManagerAttribute);
		Type iManagerType = typeof(IManager);
		IOrderedEnumerable<PropertyInfo> orderedEnumerable = from p in typeof(FrameworkEntry).GetProperties(BindingFlags.DeclaredOnly | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)
			where iManagerType.IsAssignableFrom(p.PropertyType)
			where Attribute.IsDefined(p, managerAttrType)
			orderby p.GetCustomAttribute<ManagerAttribute>().Order
			select p;
		Type typeFromHandle = typeof(Component);
		foreach (PropertyInfo item in orderedEnumerable)
		{
			if (!item.CanWrite)
			{
				continue;
			}
			ManagerAttribute customAttribute = item.GetCustomAttribute<ManagerAttribute>();
			IManager manager;
			if (item.PropertyType.IsSubclassOf(typeFromHandle))
			{
				string text = customAttribute.GameObjName;
				if (string.IsNullOrEmpty(text))
				{
					text = item.PropertyType.Name;
				}
				Component componentInChildren = root.GetComponentInChildren(item.PropertyType);
				if (componentInChildren == null)
				{
					GameObject gameObject = new GameObject(text);
					gameObject.transform.SetParent(root, worldPositionStays: false);
					manager = (IManager)gameObject.AddComponent(item.PropertyType);
				}
				else
				{
					manager = (IManager)componentInChildren;
				}
			}
			else
			{
				manager = (IManager)Activator.CreateInstance(item.PropertyType);
			}
			RegisterManager(manager);
			item.SetValue(null, manager);
		}
	}
}
