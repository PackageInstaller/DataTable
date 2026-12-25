using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Resource;
using Unity.Collections;
using UnityEngine;

namespace BlackJack.ProjectU.Scene;

[Serializable]
public class PrefabPoolItem : MonoBehaviour
{
	private Transform m_poolRoot;

	private Transform m_poolPrefab;

	private CharResType m_charResType;

	[ReadOnly]
	public string m_resPath;

	[ReadOnly]
	public string m_bundleName;

	[ReadOnly]
	[SerializeField]
	public List<Transform> m_spawnedList = new List<Transform>();

	[ReadOnly]
	[SerializeField]
	public List<Transform> m_despawnedList = new List<Transform>();

	public CharResType CharResType => m_charResType;

	public void Init(string p1, Transform p2, Transform p3, CharResType p4)
	{
		m_resPath = p1;
		m_poolRoot = p2;
		m_poolPrefab = p3;
		m_charResType = p4;
		m_bundleName = ResourceManager.Instance.GetBundleNameByAssetPath(m_resPath);
	}

	public void UpdatePool(string p1, Transform p2)
	{
		m_resPath = p1;
		m_poolPrefab = p2;
		m_bundleName = ResourceManager.Instance.GetBundleNameByAssetPath(m_resPath);
	}

	public void Release()
	{
		m_charResType = CharResType.None;
		foreach (Transform despawned in m_despawnedList)
		{
			if (despawned != null)
			{
				UnityEngine.Object.Destroy(despawned.gameObject);
			}
		}
		_ = m_spawnedList.Count;
		_ = 0;
		m_despawnedList.Clear();
		m_spawnedList.Clear();
		m_poolRoot = null;
		m_poolPrefab = null;
		m_resPath = null;
		m_bundleName = null;
	}

	public bool IsUnusedPoolItem()
	{
		m_spawnedList.RemoveAll((Transform p1) => p1 == null);
		if (m_spawnedList.Count == 0)
		{
			return true;
		}
		return false;
	}

	public Transform Spawn(Transform p1)
	{
		m_despawnedList.RemoveAll((Transform transform3) => transform3 == null);
		if (m_despawnedList.Count == 0)
		{
			Transform transform = GameObjectInstanteUtil.Instantiate(m_poolPrefab, Vector3.zero, Quaternion.identity);
			transform.name = m_poolPrefab.name;
			m_despawnedList.Add(transform);
		}
		Transform transform2 = m_despawnedList.get_Item(0);
		if (transform2 != null)
		{
			transform2.gameObject.SetActive(value: true);
			m_despawnedList.Remove(transform2);
			m_spawnedList.Add(transform2);
			transform2.SetParent(p1);
			transform2.localPosition = Vector3.zero;
			transform2.localRotation = Quaternion.identity;
		}
		return transform2;
	}

	public void Despawn(Transform p1)
	{
		if (m_spawnedList.Remove(p1))
		{
			m_despawnedList.Add(p1);
			p1.gameObject.SetActive(value: false);
			p1.SetParent(m_poolRoot, worldPositionStays: false);
		}
		else
		{
			UnityEngine.Object.Destroy(p1.gameObject);
		}
	}

	public override string ToString()
	{
		return $"{m_poolPrefab.name}\t {Enum.GetName(m_charResType.GetType(), m_charResType)}\t {m_spawnedList.Count}\t {m_despawnedList.Count}";
	}
}
