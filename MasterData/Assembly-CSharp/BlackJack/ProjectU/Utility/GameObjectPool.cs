using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using UnityEngine;

namespace BlackJack.ProjectU.Utility;

public class GameObjectPool<T> where T : MonoBehaviour
{
	private List<T> m_list = new List<T>();

	private GameObject m_prefab;

	private GameObject m_parent;

	public void Setup(GameObject p1, GameObject p2)
	{
		m_prefab = p1;
		m_parent = p2;
	}

	public T Allocate()
	{
		bool p;
		return Allocate(out p);
	}

	public T Allocate(out bool p1)
	{
		return Allocate(out p1, m_parent);
	}

	public T Allocate(out bool p1, GameObject p2)
	{
		p1 = false;
		if (m_prefab == null)
		{
			return null;
		}
		foreach (T item in m_list)
		{
			if (!item.gameObject.activeSelf)
			{
				item.gameObject.SetActiveSafely(p2: true);
				if (p2 != null)
				{
					item.gameObject.transform.SetParent(p2.transform, worldPositionStays: false);
				}
				return item;
			}
		}
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(m_prefab);
		if (gameObject != null)
		{
			gameObject.SetActiveSafely(p2: true);
			T val = null;
			val = ((!typeof(T).IsSubclassOf(typeof(PrefabControllerBase))) ? gameObject.GetOrAddComponent<T>() : GameObjectUtility.AddControllerToGameObject<T>(gameObject));
			if (val != null)
			{
				if (p2 != null)
				{
					gameObject.transform.SetParent(p2.transform, worldPositionStays: false);
				}
				m_list.Add(val);
				p1 = true;
				return val;
			}
		}
		return null;
	}

	public T Refresh(int p1, out bool p2, GameObject p3 = null)
	{
		p2 = false;
		if (m_prefab == null)
		{
			return null;
		}
		if (p1 < m_list.Count)
		{
			T val = m_list.get_Item(p1);
			if (!val.gameObject.activeSelf)
			{
				val.gameObject.SetActiveSafely(p2: true);
			}
			return val;
		}
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(m_prefab);
		if (gameObject != null)
		{
			gameObject.SetActiveSafely(p2: true);
			T val2 = null;
			val2 = ((!typeof(T).IsSubclassOf(typeof(PrefabControllerBase))) ? gameObject.GetOrAddComponent<T>() : GameObjectUtility.AddControllerToGameObject<T>(gameObject));
			if (val2 != null)
			{
				GameObject gameObject2 = ((p3 != null) ? p3 : m_parent);
				gameObject.transform.SetParent(gameObject2.transform, worldPositionStays: false);
				m_list.Add(val2);
				p2 = true;
				return val2;
			}
		}
		return null;
	}

	public void DeactiveFrom(int p1)
	{
		for (int i = p1; i < m_list.Count; i++)
		{
			T val = m_list.get_Item(i);
			if (val.gameObject.activeSelf)
			{
				val.gameObject.SetActiveSafely(p2: false);
				if (m_parent != null)
				{
					val.gameObject.transform.SetParent(m_parent.transform, worldPositionStays: false);
				}
			}
		}
	}

	public void DeactiveGoByComp(T p1)
	{
		foreach (T item in m_list)
		{
			if (item == p1 && item.gameObject.activeSelf)
			{
				item.gameObject.SetActiveSafely(p2: false);
				if (m_parent != null)
				{
					item.gameObject.transform.SetParent(m_parent.transform, worldPositionStays: false);
				}
				break;
			}
		}
	}

	public void Deactive(bool p1 = true)
	{
		foreach (T item in m_list)
		{
			if (item.gameObject.activeSelf)
			{
				item.gameObject.SetActiveSafely(p2: false);
				if ((m_parent != null) & p1)
				{
					item.gameObject.transform.SetParent(m_parent.transform, worldPositionStays: false);
				}
			}
		}
	}

	public void Destroy()
	{
		foreach (T item in m_list)
		{
			Object.Destroy(item.gameObject);
		}
		m_list.Clear();
	}

	public List<T> GetList()
	{
		return m_list;
	}
}
