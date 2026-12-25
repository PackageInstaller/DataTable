using System.Collections.Generic;
using UnityEngine;

namespace BlackJack.ProjectU.Utility;

public sealed class GameObjectPoolIns
{
	public List<GameObject> m_list = new List<GameObject>();

	private GameObject m_prefab;

	private GameObject m_parent;

	public void Setup(GameObject p1, GameObject p2)
	{
		m_prefab = p1;
		m_parent = p2;
	}

	public GameObject Allocate(out bool p1, GameObject p2)
	{
		p1 = false;
		if (m_prefab == null)
		{
			return null;
		}
		foreach (GameObject item in m_list)
		{
			if (!item.activeSelf)
			{
				item.SetActiveSafely(p2: true);
				if (p2 != null)
				{
					item.transform.SetParent(p2.transform, worldPositionStays: false);
				}
				return item;
			}
		}
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(m_prefab);
		if (gameObject != null)
		{
			if (p2 != null)
			{
				gameObject.transform.SetParent(p2.transform, worldPositionStays: false);
			}
			gameObject.gameObject.SetActiveSafely(p2: true);
			m_list.Add(gameObject);
			p1 = true;
			return gameObject;
		}
		return null;
	}

	public GameObject Allocate(out bool p1)
	{
		return Allocate(out p1, m_parent);
	}

	public GameObject Refresh(int p1, out bool p2, GameObject p3 = null)
	{
		p2 = false;
		if (m_prefab == null)
		{
			return null;
		}
		if (p1 < m_list.Count)
		{
			GameObject gameObject = m_list.get_Item(p1);
			if (!gameObject.activeSelf)
			{
				gameObject.SetActiveSafely(p2: true);
			}
			return gameObject;
		}
		GameObject gameObject2 = GameObjectInstanteUtil.Instantiate(m_prefab);
		if (gameObject2 != null)
		{
			GameObject gameObject3 = ((null != p3) ? p3 : m_parent);
			if (gameObject3 != null)
			{
				gameObject2.transform.SetParent(gameObject3.transform, worldPositionStays: false);
			}
			gameObject2.gameObject.SetActiveSafely(p2: true);
			m_list.Add(gameObject2);
			p2 = true;
			return gameObject2;
		}
		return null;
	}

	public void DeactiveFrom(int p1)
	{
		for (int i = p1; i < m_list.Count; i++)
		{
			GameObject gameObject = m_list.get_Item(i);
			if (gameObject.activeSelf)
			{
				gameObject.SetActiveSafely(p2: false);
				if (m_parent != null)
				{
					gameObject.transform.SetParent(m_parent.transform, worldPositionStays: false);
				}
			}
		}
	}

	public void Return(GameObject p1)
	{
		p1.SetActiveSafely(p2: false);
		p1.transform.SetParent(m_parent.transform, worldPositionStays: false);
	}

	public void Deactive()
	{
		foreach (GameObject item in m_list)
		{
			item.SetActiveSafely(p2: false);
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
