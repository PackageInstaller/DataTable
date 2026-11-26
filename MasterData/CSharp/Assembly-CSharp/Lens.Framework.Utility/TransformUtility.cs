using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Framework.Utility;

public static class TransformUtility
{
	public static string GetPath(Transform root, Transform t)
	{
		if (t == null)
		{
			return string.Empty;
		}
		List<string> list = new List<string>();
		Transform transform = t;
		while (transform != null && transform != root)
		{
			list.Add($"{transform.name}#{transform.GetSiblingIndex()}");
			transform = transform.parent;
		}
		if (transform == root)
		{
			list.Add(root.name + "#0");
		}
		list.Reverse();
		return string.Join("/", list);
	}

	[Obsolete]
	public static Transform FindByPath(Transform root, string path)
	{
		if (string.IsNullOrEmpty(path))
		{
			return null;
		}
		string[] array = path.Split('/');
		if (array.Length == 0)
		{
			return null;
		}
		array[0] = root.name;
		Transform transform = root;
		for (int i = 1; i < array.Length; i++)
		{
			if (!TryParseNameIndex(array[i], out var name, out var index))
			{
				return null;
			}
			if (index < 0 || index >= transform.childCount)
			{
				return null;
			}
			Transform child = transform.GetChild(index);
			if (child.name != name)
			{
				return null;
			}
			transform = child;
		}
		return transform;
	}

	public static IEnumerable<Transform> EnumerateHierarchy(Transform root)
	{
		Stack<Transform> stack = new Stack<Transform>();
		stack.Push(root);
		while (stack.Count > 0)
		{
			Transform t = stack.Pop();
			yield return t;
			for (int num = t.childCount - 1; num >= 0; num--)
			{
				stack.Push(t.GetChild(num));
			}
		}
	}

	private static bool IsChildMultiPlatformRoot(Transform t)
	{
		return false;
	}

	public static bool IsInSubPrefab(Transform root, Transform target)
	{
		return false;
	}

	private static bool TryParseNameIndex(string token, out string name, out int index)
	{
		name = token;
		index = 0;
		int num = token.LastIndexOf('#');
		if (num >= 0)
		{
			name = token.Substring(0, num);
			if (!int.TryParse(token.Substring(num + 1), out index))
			{
				return false;
			}
		}
		return true;
	}
}
