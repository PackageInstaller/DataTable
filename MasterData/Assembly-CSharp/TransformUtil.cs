using System.Collections.Generic;
using UnityEngine;

public static class TransformUtil
{
	public static Transform FindFirstChild(this Transform _1, string _1)
	{
		Transform transform = _1.Find(_1);
		if (transform != null)
		{
			return transform;
		}
		List<Transform> list = new List<Transform>();
		int i = 0;
		for (int childCount = _1.childCount; i < childCount; i++)
		{
			list.Add(_1.GetChild(i));
		}
		while (list.Count > 0)
		{
			transform = list.get_Item(0);
			list.RemoveAt(0);
			if (transform.name == _1)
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

	public static List<Transform> FindAllChilds(this Transform _1, string _1)
	{
		List<Transform> list = new List<Transform>();
		if (_1 == null)
		{
			return list;
		}
		List<Transform> list2 = new List<Transform> { _1 };
		while (list2.Count > 0)
		{
			Transform transform = list2.get_Item(0);
			list2.RemoveAt(0);
			if (transform.name == _1)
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

	public static List<Transform> FindAllChilds(this Transform _1)
	{
		List<Transform> list = new List<Transform>();
		List<Transform> list2 = new List<Transform> { _1 };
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

	public static List<T> FindAllComponents<T>(this Transform _1) where T : Component
	{
		List<T> list = new List<T>();
		List<Transform> list2 = new List<Transform> { _1 };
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

	public static void SetChildrenVisible(this Transform _1, bool _1)
	{
		int i = 0;
		for (int childCount = _1.childCount; i < childCount; i++)
		{
			_1.GetChild(i).gameObject.SetActive(_1);
		}
	}

	public static void SetChildExclusiveVisible(this Transform _1, string _1, bool _1 = false)
	{
		if (_1 == null)
		{
			Debug.LogError("[TransformUtil][SetChildExclusiveVisible]null parent");
			return;
		}
		bool flag = false;
		int i = 0;
		for (int childCount = _1.childCount; i < childCount; i++)
		{
			if (_1.GetChild(i).name == _1 && (_1 || !flag))
			{
				flag = true;
				_1.GetChild(i).gameObject.SetActive(value: true);
			}
			else
			{
				_1.GetChild(i).gameObject.SetActive(value: false);
			}
		}
		if (!flag)
		{
			Debug.LogError("SetChildExclusiveVisible " + _1.name + " 找不到子节点 " + _1);
		}
	}

	public static bool IsChild(this Transform _1, Transform _1, bool _1 = false)
	{
		if (_1 && _1 == _1)
		{
			return true;
		}
		Transform parent = _1.parent;
		while (parent != null)
		{
			if (parent == _1)
			{
				return true;
			}
			parent = parent.parent;
		}
		return false;
	}

	public static void SetChildExclusiveVisibleInTurn(this Transform _1)
	{
		if (_1.childCount == 0)
		{
			return;
		}
		int num = -1;
		int i = 0;
		for (int childCount = _1.childCount; i < childCount; i++)
		{
			if (_1.GetChild(i).gameObject.activeInHierarchy)
			{
				num = i;
				break;
			}
		}
		num = (num + 1) % _1.childCount;
		int j = 0;
		for (int childCount2 = _1.childCount; j < childCount2; j++)
		{
			_1.GetChild(j).gameObject.SetActive(j == num);
		}
	}

	public static void SetLayerRecursively(this Transform _1, int _1)
	{
		List<Transform> list = _1.FindAllChilds();
		int i = 0;
		for (int count = list.Count; i < count; i++)
		{
			list.get_Item(i).gameObject.layer = _1;
		}
	}

	public static Transform FindTransformUpwards(this Transform _1, string _1)
	{
		Transform transform = _1;
		while (_1 != null)
		{
			if (_1.name == _1)
			{
				return _1;
			}
			_1 = _1.parent;
		}
		Debug.LogErrorFormat("FindTransformUpwards fail from {0} to {1}", transform.name, _1);
		return null;
	}

	public static string GetPathUpwards(this Transform _1, Transform _1 = null)
	{
		if (_1 == _1)
		{
			return "";
		}
		Transform transform = _1;
		string text = _1.name;
		_1 = _1.parent;
		while (_1 != null && _1 != _1)
		{
			text = _1.name + "/" + text;
			_1 = _1.parent;
		}
		if (_1 != null || _1 == null)
		{
			return text;
		}
		Debug.LogError("GetPathUpwards fail from " + transform.name + " to " + _1.name);
		return "";
	}

	public static T FindComponentUpwards<T>(this Transform _1) where T : Component
	{
		while (_1 != null)
		{
			T component = _1.GetComponent<T>();
			if ((bool)component)
			{
				return component;
			}
			_1 = _1.parent;
		}
		return null;
	}
}
