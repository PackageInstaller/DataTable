using System.Collections.Generic;
using UnityEngine;

namespace BlackJack.ProjectU.Utility;

public sealed class GameObjectPoolIns
{
	public List<GameObject> m_list = new List<GameObject>();

	private GameObject m_prefab;

	private GameObject m_parent;

	public void Setup(GameObject _1, GameObject _1)
	{
		m_prefab = _1;
		m_parent = _1;
	}

	public GameObject Allocate(out bool _1, GameObject _1)
	{
		_1 = false;
		if (m_prefab == null)
		{
			return null;
		}
		foreach (GameObject item in m_list)
		{
			if (!item.activeSelf)
			{
				item.SetActiveSafely(_1: true);
				if (_1 != null)
				{
					item.transform.SetParent(_1.transform, worldPositionStays: false);
				}
				return item;
			}
		}
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(m_prefab);
		if (gameObject != null)
		{
			if (_1 != null)
			{
				gameObject.transform.SetParent(_1.transform, worldPositionStays: false);
			}
			gameObject.gameObject.SetActiveSafely(_1: true);
			m_list.Add(gameObject);
			_1 = true;
			return gameObject;
		}
		return null;
	}

	public GameObject Allocate(out bool _1)
	{
		return Allocate(out _1, m_parent);
	}

	public GameObject Refresh(int _1, out bool _1, GameObject _1 = null)
	{
		_1 = false;
		if (m_prefab == null)
		{
			return null;
		}
		if (_1 < m_list.Count)
		{
			GameObject gameObject = m_list.get_Item(_1);
			if (!gameObject.activeSelf)
			{
				gameObject.SetActiveSafely(_1: true);
			}
			return gameObject;
		}
		GameObject gameObject2 = GameObjectInstanteUtil.Instantiate(m_prefab);
		if (gameObject2 != null)
		{
			GameObject gameObject3 = ((null != _1) ? _1 : m_parent);
			if (gameObject3 != null)
			{
				gameObject2.transform.SetParent(gameObject3.transform, worldPositionStays: false);
			}
			gameObject2.gameObject.SetActiveSafely(_1: true);
			m_list.Add(gameObject2);
			_1 = true;
			return gameObject2;
		}
		return null;
	}

	public void DeactiveFrom(int _1)
	{
		for (int i = _1; i < m_list.Count; i++)
		{
			GameObject gameObject = m_list.get_Item(i);
			if (gameObject.activeSelf)
			{
				gameObject.SetActiveSafely(_1: false);
				if (m_parent != null)
				{
					gameObject.transform.SetParent(m_parent.transform, worldPositionStays: false);
				}
			}
		}
	}

	public void Return(GameObject _1)
	{
		_1.SetActiveSafely(_1: false);
		_1.transform.SetParent(m_parent.transform, worldPositionStays: false);
	}

	public void Deactive()
	{
		foreach (GameObject item in m_list)
		{
			item.SetActiveSafely(_1: false);
		}
	}

	public void Destroy()
	{
		foreach (GameObject item in m_list)
		{
			Object.Destroy(item);
		}
		m_list.Clear();
	}

	public List<GameObject> GetList()
	{
		return m_list;
	}
}
