using System.Collections.Generic;
using UnityEngine;

namespace CSnap.Client;

public static class UIComponentTable
{
	private static Dictionary<string, Transform[]> _dcCompArry = new Dictionary<string, Transform[]>();

	private static List<string> _lstTemplate = new List<string>();

	private static List<string> _lstExisted = new List<string>();

	public static void GenData(Transform trans)
	{
		_lstTemplate.Clear();
		_lstExisted.Clear();
		if (_dcCompArry.ContainsKey(trans.name))
		{
			_dcCompArry.Remove(trans.name);
		}
		Component[] componentsInChildren = trans.GetComponentsInChildren(typeof(UIList), includeInactive: true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			UIList uIList = (UIList)componentsInChildren[i];
			if (uIList.TemplateItem != null)
			{
				_lstTemplate.Add(GetTranPath(uIList.TemplateItem.transform));
			}
			if (uIList.MultiTemplateItem != null)
			{
				GameObject[] multiTemplateItem = uIList.MultiTemplateItem;
				foreach (GameObject gameObject in multiTemplateItem)
				{
					_lstTemplate.Add(GetTranPath(gameObject.transform));
				}
			}
		}
		componentsInChildren = trans.GetComponentsInChildren(typeof(UIScrollView), includeInactive: true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			UIScrollView uIScrollView = (UIScrollView)componentsInChildren[i];
			if (uIScrollView.itemTemplate != null)
			{
				_lstTemplate.Add(GetTranPath(uIScrollView.itemTemplate.transform));
			}
		}
		List<Transform> result = new List<Transform>();
		GetTransByName("#", ref result, trans, checkStatic: false);
		new List<string>();
		if (_dcCompArry.TryGetValue(trans.name, out var value))
		{
			value = result.ToArray();
		}
		_dcCompArry.Add(trans.name, result.ToArray());
	}

	public static Transform[] GetCompArry(string transName)
	{
		if (_dcCompArry.TryGetValue(transName, out var value))
		{
			return value;
		}
		return null;
	}

	public static void GetTransByName(string strStartName, ref List<Transform> result, Transform trans, bool checkStatic)
	{
		int i = 0;
		for (int childCount = trans.childCount; i < childCount; i++)
		{
			Transform child = trans.GetChild(i);
			if (child.name.StartsWith(strStartName))
			{
				bool flag = false;
				if (_lstExisted.Contains(child.name))
				{
					flag = true;
					Debug.LogError($"组件命名冲突：index={i};name={child.name}");
				}
				else if (checkStatic && child.gameObject.isStatic)
				{
					flag = true;
				}
				string tranPath = GetTranPath(child.transform);
				foreach (string item in _lstTemplate)
				{
					if (tranPath.Contains(item))
					{
						flag = true;
					}
				}
				if (!flag)
				{
					_lstExisted.Add(child.name);
					if (!result.Contains(child.transform))
					{
						result.Add(child.transform);
					}
				}
			}
			bool flag2 = child.TryGetComponent<UIDropDown>(out var _) || child.TryGetComponent<UIToggleEx>(out var _);
			if (child.childCount > 0 && !flag2)
			{
				GetTransByName(strStartName, ref result, child, checkStatic);
			}
		}
	}

	private static string GetTranPath(Transform tran)
	{
		string text = tran.name;
		while (tran.parent != null && tran.parent.parent != null)
		{
			text = tran.parent.name + "/" + text;
			tran = tran.parent;
		}
		return text;
	}

	public static Transform GetCompByIndex(string transName, int index)
	{
		if (_dcCompArry.TryGetValue(transName, out var value))
		{
			if (value != null && index >= 0 && index < value.Length)
			{
				return value[index];
			}
			return null;
		}
		return null;
	}

	public static void ClearData(Transform trans)
	{
		_dcCompArry.Remove(trans.name);
		_lstTemplate.Clear();
		_lstExisted.Clear();
	}
}
