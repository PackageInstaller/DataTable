using System.Collections.Generic;
using UnityEngine;

namespace CSnap.Client;

public class UIMonoBase : MonoBehaviour
{
	[SerializeField]
	private Dictionary<Transform, Dictionary<int, Transform>> m_dicChild = new Dictionary<Transform, Dictionary<int, Transform>>();

	public Transform FindChild(Transform trans, string name)
	{
		int length = name.Length;
		int num = -1;
		for (int i = 0; i < length; i++)
		{
			num = 31 * num + name.get_Chars(i).GetHashCode();
		}
		if (m_dicChild.TryGetValue(trans, out var value))
		{
			if (value.TryGetValue(num, out var value2))
			{
				return value2;
			}
			value2 = FindObject(trans, name, bRecursive: true);
			if (value2 != null)
			{
				value.set_Item(num, value2);
			}
			return value2;
		}
		m_dicChild.set_Item(trans, new Dictionary<int, Transform>());
		Transform transform = FindObject(trans, name, bRecursive: true);
		if (transform != null)
		{
			m_dicChild.get_Item(trans).set_Item(num, transform);
		}
		return transform;
	}

	public T FindChild<T>(Transform trans, string name)
	{
		Transform transform = FindChild(trans, name);
		if (transform != null)
		{
			return transform.GetComponent<T>();
		}
		return default;
	}

	public T GetUIObjectByIndex<T>(int index) where T : Component
	{
		Transform compByIndex = UIComponentTable.GetCompByIndex(name, index);
		if (compByIndex == null)
		{
			return null;
		}
		if (TryGetComponent<T>(compByIndex, out var cpt))
		{
			return cpt;
		}
		return null;
	}

	public static Transform FindUIObjectPath(Transform root, string path)
	{
		string[] array = path.Split('/');
		Transform transform = root;
		for (int i = 0; i < array.Length; i++)
		{
			transform = FindObject(transform, array[i], bRecursive: false);
			if (transform == null)
			{
				return null;
			}
		}
		if (transform != null)
		{
			return transform;
		}
		return null;
	}

	public static T FindUIObjectPath<T>(Transform root, string path)
	{
		Transform transform = FindUIObjectPath(root, path);
		if (transform != null)
		{
			return transform.GetComponent<T>();
		}
		return default;
	}

	public static Transform FindObject(Transform root, string name, bool bRecursive)
	{
		Transform transform = root.Find(name);
		if (transform != null)
		{
			return transform;
		}
		for (int i = 0; i < root.childCount; i++)
		{
			if (bRecursive)
			{
				transform = FindObject(root.GetChild(i), name, bRecursive);
				if (transform != null)
				{
					return transform;
				}
			}
		}
		return null;
	}

	public bool TryGetComponent<T>(Transform trans, out T cpt) where T : Component
	{
		cpt = null;
		T[] components = trans.GetComponents<T>();
		foreach (T val in components)
		{
			if ((object)val != null)
			{
				cpt = val;
				return true;
			}
		}
		return false;
	}

	public virtual void RegisterUI()
	{
	}
}
