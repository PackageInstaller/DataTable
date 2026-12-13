using System.Collections.Generic;
using System.IO;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using UnityEngine;

namespace BlackJack.ProjectU.Utility;

public static class GameObjectUtility
{
	public static T AddPrefabController<T>(this GameObject _1) where T : class
	{
		if (_1 == null)
		{
			return null;
		}
		return PrefabControllerBase.AddControllerToGameObject(_1, "./", new TypeDNName(typeof(T).FullName), typeof(T).Name, null, _1: true) as T;
	}

	public static T AddControllerToGameObject<T>(GameObject _1) where T : class
	{
		if (_1 == null)
		{
			return null;
		}
		return PrefabControllerBase.AddControllerToGameObject(_1, "./", new TypeDNName(typeof(T).FullName ?? ""), typeof(T).Name, null, _1: true) as T;
	}

	public static T AddControllerToGameObject<T>(GameObject _1, string _1) where T : class
	{
		if (_1 == null)
		{
			return null;
		}
		return PrefabControllerBase.AddControllerToGameObject(_1, _1, new TypeDNName(typeof(T).FullName ?? ""), typeof(T).Name, null, _1: true) as T;
	}

	public static string GetDefaultName(string _1)
	{
		if (string.IsNullOrEmpty(_1))
		{
			return string.Empty;
		}
		return Path.GetFileNameWithoutExtension(_1);
	}

	public static void DestroyChildren(GameObject _1)
	{
		if (!(_1 == null))
		{
			int childCount = _1.transform.childCount;
			for (int i = 0; i < childCount; i++)
			{
				Object.Destroy(_1.transform.GetChild(i).gameObject);
			}
		}
	}

	public static GameObject CloneGameObject(GameObject _1, Transform _1)
	{
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(_1, _1, _1: false);
		gameObject.transform.localPosition = Vector3.zero;
		gameObject.transform.localScale = Vector3.one;
		gameObject.transform.localRotation = Quaternion.identity;
		gameObject.SetActiveSafely(_1: true);
		return gameObject;
	}

	public static GameObject CreateObject(GameObject _1, Transform _1)
	{
		if (_1 == null || _1 == null)
		{
			return null;
		}
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(_1);
		gameObject.name = gameObject.name.Replace("(Clone)", "");
		gameObject.transform.SetParent(_1, worldPositionStays: false);
		gameObject.gameObject.SetActive(value: true);
		gameObject.gameObject.transform.localScale = Vector3.one;
		gameObject.transform.localRotation = Quaternion.identity;
		gameObject.gameObject.transform.localPosition = Vector3.zero;
		return gameObject;
	}

	public static GameObject FindChildGameObject(GameObject _1, string _1, bool _1 = true)
	{
		if (_1 == null)
		{
			return null;
		}
		Transform transform = _1.transform.Find(_1);
		if (transform == null)
		{
			if (_1)
			{
				Debug.LogWarning(_1 + " not found.");
			}
			return null;
		}
		return transform.gameObject;
	}

	public static T FindChildComponent<T>(GameObject _1, string _1, bool _1 = true) where T : Component
	{
		if (_1 == null)
		{
			return null;
		}
		Transform transform = _1.transform.Find(_1);
		if (transform == null)
		{
			if (_1)
			{
				Debug.LogError(_1 + " not found.");
			}
			return null;
		}
		T component = transform.GetComponent<T>();
		if (component == null)
		{
			if (_1)
			{
				Debug.LogError(typeof(T).Name + " componnent not found.");
			}
			return null;
		}
		return component;
	}

	public static GameObject FindChildGameObject_R(GameObject _1, string _1)
	{
		if (_1 == null)
		{
			return null;
		}
		if (_1.name == _1)
		{
			return _1;
		}
		for (int i = 0; i < _1.transform.childCount; i++)
		{
			GameObject gameObject = FindChildGameObject_R(_1.transform.GetChild(i).gameObject, _1);
			if (gameObject != null)
			{
				return gameObject;
			}
		}
		return null;
	}

	public static void DestroyComponentList<T>(List<T> _1) where T : MonoBehaviour
	{
		if (_1 == null)
		{
			return;
		}
		foreach (T item in _1)
		{
			Object.Destroy(item.gameObject);
		}
	}

	public static void SetGameObjectChildrenActiveCount(GameObject _1, int _1)
	{
		if (!(_1 == null))
		{
			int childCount = _1.transform.childCount;
			for (int i = 0; i < childCount; i++)
			{
				_1.transform.GetChild(i).gameObject.SetActive(i < _1);
			}
		}
	}
}
