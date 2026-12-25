using System.Collections.Generic;
using UnityEngine;

public static class TransformUtil
{
	public static Transform FindFirstChild(this Transform p1, string p2)
	{
		Transform transform = p1.Find(p2);
		if (transform != null)
		{
			return transform;
		}
		List<Transform> list = new List<Transform>();
		int i = 0;
		for (int childCount = p1.childCount; i < childCount; i++)
		{
			list.Add(p1.GetChild(i));
		}
		while (list.Count > 0)
		{
			transform = list.get_Item(0);
			list.RemoveAt(0);
			if (transform.name == p2)
			{
				return transform;
			}
			int j = 0;
			for (int childCount2 = transform.childCount; j < childCount2; j++)
			{
				list.Add(transform.GetChild(j));
			}
		}
		return null;
	}

	public static List<Transform> FindAllChilds(this Transform p1, string p2)
	{
		List<Transform> list = new List<Transform>();
		if (p1 == null)
		{
			return list;
		}
		List<Transform> list2 = new List<Transform> { p1 };
		while (list2.Count > 0)
		{
			Transform transform = list2.get_Item(0);
			list2.RemoveAt(0);
			if (transform.name == p2)
			{
				list.Add(transform);
			}
			int i = 0;
			for (int childCount = transform.childCount; i < childCount; i++)
			{
				list2.Add(transform.GetChild(i));
			}
		}
		return list;
	}

	public static List<Transform> FindAllChilds(this Transform p1)
	{
		List<Transform> list = new List<Transform>();
		List<Transform> list2 = new List<Transform> { p1 };
		while (list2.Count > 0)
		{
			Transform transform = list2.get_Item(0);
			list2.RemoveAt(0);
			list.Add(transform);
			int i = 0;
			for (int childCount = transform.childCount; i < childCount; i++)
			{
				list2.Add(transform.GetChild(i));
			}
		}
		return list;
	}

	public static List<T> FindAllComponents<T>(this Transform p1) where T : Component
	{
		List<T> list = new List<T>();
		List<Transform> list2 = new List<Transform> { p1 };
		while (list2.Count > 0)
		{
			Transform transform = list2.get_Item(0);
			list2.RemoveAt(0);
			T component = transform.GetComponent<T>();
			if (component != null)
			{
				list.Add(component);
			}
			int i = 0;
			for (int childCount = transform.childCount; i < childCount; i++)
			{
				list2.Add(transform.GetChild(i));
			}
		}
		return list;
	}

	public static void SetChildrenVisible(this Transform p1, bool p2)
	{
		int i = 0;
		for (int childCount = p1.childCount; i < childCount; i++)
		{
			p1.GetChild(i).gameObject.SetActive(p2);
		}
	}

	public static void SetChildExclusiveVisible(this Transform p1, string p2, bool p3 = false)
	{
		if (p1 == null)
		{
			Debug.LogError("[TransformUtil][SetChildExclusiveVisible]null parent");
			return;
		}
		bool flag = false;
		int i = 0;
		for (int childCount = p1.childCount; i < childCount; i++)
		{
			if (p1.GetChild(i).name == p2 && (p3 || !flag))
			{
				flag = true;
				p1.GetChild(i).gameObject.SetActive(value: true);
			}
			else
			{
				p1.GetChild(i).gameObject.SetActive(value: false);
			}
		}
		if (!flag)
		{
			Debug.LogError("SetChildExclusiveVisible " + p1.name + " 找不到子节点 " + p2);
		}
	}

	public static bool IsChild(this Transform p1, Transform p2, bool p3 = false)
	{
		if (p3 && p1 == p2)
		{
			return true;
		}
		Transform parent = p1.parent;
		while (parent != null)
		{
			if (parent == p2)
			{
				return true;
			}
			parent = parent.parent;
		}
		return false;
	}

	public static void SetChildExclusiveVisibleInTurn(this Transform p1)
	{
		if (p1.childCount == 0)
		{
			return;
		}
		int num = -1;
		int i = 0;
		for (int childCount = p1.childCount; i < childCount; i++)
		{
			if (p1.GetChild(i).gameObject.activeInHierarchy)
			{
				num = i;
				break;
			}
		}
		num = (num + 1) % p1.childCount;
		int j = 0;
		for (int childCount2 = p1.childCount; j < childCount2; j++)
		{
			p1.GetChild(j).gameObject.SetActive(j == num);
		}
	}

	public static void SetLayerRecursively(this Transform p1, int p2)
	{
		List<Transform> list = p1.FindAllChilds();
		int i = 0;
		for (int count = list.Count; i < count; i++)
		{
			list.get_Item(i).gameObject.layer = p2;
		}
	}

	public static Transform FindTransformUpwards(this Transform p1, string p2)
	{
		Transform transform = p1;
		while (p1 != null)
		{
			if (p1.name == p2)
			{
				return p1;
			}
			p1 = p1.parent;
		}
		Debug.LogErrorFormat("FindTransformUpwards fail from {0} to {1}", transform.name, p2);
		return null;
	}

	public static string GetPathUpwards(this Transform p1, Transform p2 = null)
	{
		if (p1 == p2)
		{
			return "";
		}
		Transform transform = p1;
		string text = p1.name;
		p1 = p1.parent;
		while (p1 != null && p1 != p2)
		{
			text = p1.name + "/" + text;
			p1 = p1.parent;
		}
		if (p1 != null || p2 == null)
		{
			return text;
		}
		Debug.LogError("GetPathUpwards fail from " + transform.name + " to " + p2.name);
		return "";
	}

	public static T FindComponentUpwards<T>(this Transform p1) where T : Component
	{
		while (p1 != null)
		{
			T component = p1.GetComponent<T>();
			if ((bool)component)
			{
				return component;
			}
			p1 = p1.parent;
		}
		return null;
	}
}
