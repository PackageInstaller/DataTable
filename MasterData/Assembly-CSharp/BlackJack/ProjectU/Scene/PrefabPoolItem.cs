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

	public void Init(string _1, Transform _1, Transform _1, CharResType _1)
	{
		m_resPath = _1;
		m_poolRoot = _1;
		m_poolPrefab = _1;
		m_charResType = _1;
		m_bundleName = ResourceManager.Instance.GetBundleNameByAssetPath(m_resPath);
	}

	public void UpdatePool(string _1, Transform _1)
	{
		m_resPath = _1;
		m_poolPrefab = _1;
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
		m_spawnedList.RemoveAll((Transform transform) => transform == null);
		if (m_spawnedList.Count == 0)
		{
			return true;
		}
		return false;
	}

	public Transform Spawn(Transform _1)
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
			transform2.SetParent(_1);
			transform2.localPosition = Vector3.zero;
			transform2.localRotation = Quaternion.identity;
		}
		return transform2;
	}

	public void Despawn(Transform _1)
	{
		if (m_spawnedList.Remove(_1))
		{
			m_despawnedList.Add(_1);
			_1.gameObject.SetActive(value: false);
			_1.SetParent(m_poolRoot, worldPositionStays: false);
		}
		else
		{
			UnityEngine.Object.Destroy(_1.gameObject);
		}
	}

	public override string ToString()
	{
		return $"{m_poolPrefab.name}\t {Enum.GetName(m_charResType.GetType(), m_charResType)}\t {m_spawnedList.Count}\t {m_despawnedList.Count}";
	}
}
