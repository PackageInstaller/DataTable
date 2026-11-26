using System.Collections.Generic;
using Azur.Gameplay.Core.Misc;
using UnityEngine;

namespace Azur.Gameplay.Core.Extension;

public static class TransformExtension
{
	public static Transform FindChildRecursive(this Transform parent, string childName, int maxDepth = -1, int curDepth = 0)
	{
		if (parent.name.MEquals(childName, ignoreCase: true))
		{
			return parent;
		}
		if (maxDepth > 0 && curDepth >= maxDepth)
		{
			return null;
		}
		for (int i = 0; i < parent.childCount; i++)
		{
			Transform transform = parent.GetChild(i).FindChildRecursive(childName, maxDepth, curDepth + 1);
			if (transform != null)
			{
				return transform;
			}
		}
		return null;
	}

	public static IEnumerable<Transform> GetChildren(this Transform t)
	{
		int i = 0;
		while (i < t.childCount)
		{
			yield return t.GetChild(i);
			int num = i + 1;
			i = num;
		}
	}

	public static void ResetLocal(this Transform t)
	{
		t.localPosition = Vector3.zero;
		t.localRotation = Quaternion.identity;
		t.localScale = Vector3.one;
	}

	public static GameObject CreateChild(this Transform t, string name)
	{
		GameObject gameObject = new GameObject(name);
		gameObject.transform.parent = t;
		gameObject.transform.ResetLocal();
		gameObject.gameObject.layer = t.gameObject.layer;
		return gameObject;
	}

	public static void SetParentMaintainLocals(this Transform t, Transform parent)
	{
		t.SetParent(parent, worldPositionStays: false);
	}

	public static void SetLocals(this Transform t, Transform from)
	{
		t.localPosition = from.localPosition;
		t.localRotation = from.localRotation;
		t.localScale = from.localScale;
	}

	public static void Match(this Transform t, Transform from)
	{
		t.position = from.position;
		t.rotation = from.rotation;
	}

	public static void DestroyChildren(this Transform t)
	{
		foreach (Transform item in t)
		{
			Object.Destroy(item.gameObject);
		}
	}
}
