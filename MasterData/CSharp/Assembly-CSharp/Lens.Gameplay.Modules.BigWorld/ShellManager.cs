using System.Collections.Generic;
using Lens.Framework.Core;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class ShellManager : Singleton<ShellManager>
{
	public static Transform shellRoot;

	public static Transform activeRoot;

	private int m_getCount;

	private int m_freeCount;

	private int m_storeCount;

	private List<GameObject> m_freeList = new List<GameObject>(500);

	private List<GameObject> m_allList = new List<GameObject>(500);

	public override void Initialize(Options options = null)
	{
		shellRoot = new GameObject("[ShellManager]").transform;
		shellRoot.gameObject.SetActive(value: false);
	}

	public override void Reset()
	{
	}

	public override void Dispose()
	{
		for (int i = 0; i < m_allList.Count; i++)
		{
			ExternalManager.Destroy(m_allList.get_Item(i));
		}
		m_allList.Clear();
		if (shellRoot != null)
		{
			ExternalManager.Destroy(shellRoot.gameObject);
		}
		shellRoot = null;
		Singleton<ShellManager>.p_instance = null;
	}

	public static void Store(int count)
	{
		Singleton<ShellManager>.p_instance.m_storeCount += count;
		for (int i = 0; i < count; i++)
		{
			GameObject gameObject = new GameObject();
			gameObject.transform.SetParent(shellRoot);
			Singleton<ShellManager>.p_instance.m_freeList.Add(gameObject);
			Singleton<ShellManager>.p_instance.m_allList.Add(gameObject);
		}
	}

	public static GameObject Get()
	{
		Singleton<ShellManager>.p_instance.m_getCount++;
		if (Singleton<ShellManager>.p_instance.m_freeList.Count > 0)
		{
			GameObject gameObject = Singleton<ShellManager>.p_instance.m_freeList.get_Item(0);
			Singleton<ShellManager>.p_instance.m_freeList.RemoveAt(0);
			gameObject.transform.parent = null;
			return gameObject;
		}
		GameObject gameObject2 = new GameObject();
		Singleton<ShellManager>.p_instance.m_allList.Add(gameObject2);
		return gameObject2;
	}

	public static GameObject Get(Transform parent)
	{
		GameObject gameObject = Get();
		gameObject.transform.SetParent(parent);
		gameObject.transform.localPosition = Vector3.zero;
		gameObject.transform.localRotation = Quaternion.identity;
		return gameObject;
	}

	public static GameObject Get(Transform parent, Vector3 position, Quaternion rotation)
	{
		GameObject gameObject = Get();
		gameObject.transform.SetParent(parent);
		gameObject.transform.localPosition = position;
		gameObject.transform.localRotation = rotation;
		return gameObject;
	}

	public static GameObject Get(Vector3 position, Quaternion rotation, Transform parent)
	{
		GameObject gameObject = Get();
		gameObject.transform.position = position;
		gameObject.transform.rotation = rotation;
		gameObject.transform.SetParent(parent);
		return gameObject;
	}

	public static void Free(GameObject obj)
	{
		Singleton<ShellManager>.p_instance.m_freeCount++;
		Singleton<ShellManager>.p_instance.m_freeList.Add(obj);
		obj.transform.SetParent(shellRoot);
		obj.transform.localScale = Vector3.one;
	}

	private void PrintShell()
	{
	}
}
