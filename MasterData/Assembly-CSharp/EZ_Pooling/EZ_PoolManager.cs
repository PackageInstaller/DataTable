using System.Collections.Generic;
using BlackJack.ProjectU;
using UnityEngine;

namespace EZ_Pooling;

[AddComponentMenu("EZ Pooling/EZ_PoolManager")]
public class EZ_PoolManager : Singleton<EZ_PoolManager>
{
	public List<EZ_PrefabPoolOption> prefabPoolOptions = new List<EZ_PrefabPoolOption>();

	public bool showDebugLog;

	public bool isRootExpanded = true;

	public bool autoAddMissingPrefabPool = true;

	public bool usePoolManager = true;

	private static Dictionary<string, EZ_PrefabPool> m_Pools;

	private static Transform parentTransform;

	private List<EZ_PrefabPoolOption> itemsMarkedForDeletion = new List<EZ_PrefabPoolOption>();

	private static Dictionary<string, EZ_PrefabPool> Pools
	{
		get
		{
			if (m_Pools == null)
			{
				m_Pools = new Dictionary<string, EZ_PrefabPool>(64);
			}
			return m_Pools;
		}
		set
		{
			m_Pools = value;
		}
	}

	public EZ_PoolManager()
	{
		if (parentTransform == null)
		{
			GameObject gameObject = new GameObject(typeof(EZ_PoolManager).Name);
			Object.DontDestroyOnLoad(gameObject);
			parentTransform = gameObject.transform;
		}
	}

	private void Update()
	{
		foreach (KeyValuePair<string, EZ_PrefabPool> pool in Pools)
		{
			Pools.get_Item(pool.Key).Poll();
		}
	}

	private void OnDestroy()
	{
		Debug.Log("EZ_PoolManager OnDestroy");
	}

	private static void CreateMissingPrefabPool(Transform p1, string p2)
	{
		EZ_PrefabPool eZ_PrefabPool = new EZ_PrefabPool();
		eZ_PrefabPool.parentTransform = parentTransform;
		eZ_PrefabPool.poolCanGrow = true;
		Pools.Add(p2, eZ_PrefabPool);
		if (Singleton<EZ_PoolManager>.Instance.showDebugLog)
		{
			Debug.Log("EZ_PoolManager created Pool Item for missing item : " + p2);
		}
	}

	public static Transform Spawn(Transform p1, Transform p2 = null, bool p3 = true)
	{
		Transform transform = Spawn(p1, Vector3.zero, Quaternion.identity);
		if (transform != null)
		{
			transform.SetParent((p2 != null) ? p2 : parentTransform);
			transform.localPosition = Vector3.zero;
			if (p3)
			{
				transform.localScale = Vector3.one;
			}
			transform.localRotation = Quaternion.identity;
		}
		return transform;
	}

	public static Transform Spawn(Transform p1, Vector3 p2, Quaternion p3)
	{
		if (p1 == null)
		{
			Debug.LogWarning("No Transform passed to Spawn() !");
			return null;
		}
		if (!Singleton<EZ_PoolManager>.Instance.usePoolManager)
		{
			Transform transform = GameObjectInstanteUtil.Instantiate(p1, p2, p3);
			transform.name = p1.name;
			transform.SetParent(parentTransform);
			return transform;
		}
		string name = p1.name;
		if (!Pools.ContainsKey(name))
		{
			if (!Singleton<EZ_PoolManager>.Instance.autoAddMissingPrefabPool)
			{
				Debug.LogWarning(name + " passed to Spawn() is not in the Pool Manager.");
				return null;
			}
			CreateMissingPrefabPool(p1, name);
		}
		return Pools.get_Item(name).Spawn(p1, p2, p3);
	}

	public static void Despawn(Transform p1)
	{
		if (p1 == null)
		{
			Debug.LogWarning("No Transform passed to Despawn() !");
			return;
		}
		if (!Singleton<EZ_PoolManager>.Instance.usePoolManager)
		{
			Object.Destroy(p1.gameObject);
			return;
		}
		string name = p1.name;
		if (!Pools.ContainsKey(name))
		{
			Debug.LogWarning(name + " passed to Despawn() is not in the Pool.");
		}
		else
		{
			Pools.get_Item(name).Despawn(p1);
		}
	}

	public static EZ_PrefabPool GetPool(string p1)
	{
		if (string.IsNullOrEmpty(p1))
		{
			return null;
		}
		if (!Pools.ContainsKey(p1))
		{
			return null;
		}
		return Pools.get_Item(p1);
	}

	public void ClearUnusedPool()
	{
		List<string> list = new List<string>();
		foreach (KeyValuePair<string, EZ_PrefabPool> pool in Pools)
		{
			if (pool.Value.IsUnused())
			{
				list.Add(pool.Key);
			}
		}
		foreach (string item in list)
		{
			Pools.get_Item(item).Clear();
			Pools.Remove(item);
		}
		list.Clear();
	}

	protected override void UnInit()
	{
		foreach (KeyValuePair<string, EZ_PrefabPool> pool in Pools)
		{
			pool.Value.Clear();
		}
		Pools.Clear();
		m_Pools = null;
		Object.DestroyObject(parentTransform.gameObject);
		parentTransform = null;
	}
}
