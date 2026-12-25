using System.Collections.Generic;
using System.IO;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using UnityEngine;

namespace BlackJack.ProjectU.Utility;

public static class GameObjectUtility
{
	public static T AddPrefabController<T>(this GameObject p1) where T : class
	{
		if (p1 == null)
		{
			return null;
		}
		return PrefabControllerBase.AddControllerToGameObject(p1, "./", new TypeDNName(typeof(T).FullName), typeof(T).Name, null, p6: true) as T;
	}

	public static T AddControllerToGameObject<T>(GameObject p1) where T : class
	{
		if (p1 == null)
		{
			return null;
		}
		return PrefabControllerBase.AddControllerToGameObject(p1, "./", new TypeDNName(typeof(T).FullName ?? ""), typeof(T).Name, null, p6: true) as T;
	}

	public static T AddControllerToGameObject<T>(GameObject p1, string p2) where T : class
	{
		if (p1 == null)
		{
			return null;
		}
		return PrefabControllerBase.AddControllerToGameObject(p1, p2, new TypeDNName(typeof(T).FullName ?? ""), typeof(T).Name, null, p6: true) as T;
	}

	public static string GetDefaultName(string p1)
	{
		if (string.IsNullOrEmpty(p1))
		{
			return string.Empty;
		}
		return Path.GetFileNameWithoutExtension(p1);
	}

	public static void DestroyChildren(GameObject p1)
	{
		if (!(p1 == null))
		{
			int childCount = p1.transform.childCount;
			for (int i = 0; i < childCount; i++)
			{
				Object.Destroy(p1.transform.GetChild(i).gameObject);
			}
		}
	}

	public static GameObject CloneGameObject(GameObject p1, Transform p2)
	{
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(p1, p2, p3: false);
		gameObject.transform.localPosition = Vector3.zero;
		gameObject.transform.localScale = Vector3.one;
		gameObject.transform.localRotation = Quaternion.identity;
		gameObject.SetActiveSafely(p2: true);
		return gameObject;
	}

	public static GameObject CreateObject(GameObject p1, Transform p2)
	{
		if (p1 == null || p2 == null)
		{
			return null;
		}
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(p1);
		gameObject.name = gameObject.name.Replace("(Clone)", "");
		gameObject.transform.SetParent(p2, worldPositionStays: false);
		gameObject.gameObject.SetActive(value: true);
		gameObject.gameObject.transform.localScale = Vector3.one;
		gameObject.transform.localRotation = Quaternion.identity;
		gameObject.gameObject.transform.localPosition = Vector3.zero;
		return gameObject;
	}

	public static GameObject FindChildGameObject(GameObject p1, string p2, bool p3 = true)
	{
		if (p1 == null)
		{
			return null;
		}
		Transform transform = p1.transform.Find(p2);
		if (transform == null)
		{
			if (p3)
			{
				Debug.LogWarning(p2 + " not found.");
			}
			return null;
		}
		return transform.gameObject;
	}

	public static T FindChildComponent<T>(GameObject p1, string p2, bool p3 = true) where T : Component
	{
		if (p1 == null)
		{
			return null;
		}
		Transform transform = p1.transform.Find(p2);
		if (transform == null)
		{
			if (p3)
			{
				Debug.LogError(p2 + " not found.");
			}
			return null;
		}
		T component = transform.GetComponent<T>();
		if (component == null)
		{
			if (p3)
			{
				Debug.LogError(typeof(T).Name + " componnent not found.");
			}
			return null;
		}
		return component;
	}

	public static GameObject FindChildGameObject_R(GameObject p1, string p2)
	{
		if (p1 == null)
		{
			return null;
		}
		if (p1.name == p2)
		{
			return p1;
		}
		for (int i = 0; i < p1.transform.childCount; i++)
		{
			GameObject gameObject = FindChildGameObject_R(p1.transform.GetChild(i).gameObject, p2);
			if (gameObject != null)
			{
				return gameObject;
			}
		}
		return null;
	}

	public static void DestroyComponentList<T>(List<T> p1) where T : MonoBehaviour
	{
		if (p1 == null)
		{
			return;
		}
		foreach (T item in p1)
		{
			Object.Destroy(item.gameObject);
		}
	}

	public static void SetGameObjectChildrenActiveCount(GameObject p1, int p2)
	{
		if (!(p1 == null))
		{
			int childCount = p1.transform.childCount;
			for (int i = 0; i < childCount; i++)
			{
				p1.transform.GetChild(i).gameObject.SetActive(i < p2);
			}
		}
	}
}
