using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using UnityEngine;

namespace BlackJack.ProjectU.Utility;

public class GameObjectPool<T> where T : MonoBehaviour
{
	private List<T> m_list = new List<T>();

	private GameObject m_prefab;

	private GameObject m_parent;

	public void Setup(GameObject _1, GameObject _1)
	{
		m_prefab = _1;
		m_parent = _1;
	}

	public T Allocate()
	{
		bool ;
		return Allocate(out );
	}

	public T Allocate(out bool _1)
	{
		return Allocate(out _1, m_parent);
	}

	public T Allocate(out bool _1, GameObject _1)
	{
		_1 = false;
		if (m_prefab == null)
		{
			return null;
		}
		foreach (T item in m_list)
		{
			if (!item.gameObject.activeSelf)
			{
				item.gameObject.SetActiveSafely(_1: true);
				if (_1 != null)
				{
					item.gameObject.transform.SetParent(_1.transform, worldPositionStays: false);
				}
				return item;
			}
		}
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(m_prefab);
		if (gameObject != null)
		{
			gameObject.SetActiveSafely(_1: true);
			T val = null;
			val = ((!typeof(T).IsSubclassOf(typeof(PrefabControllerBase))) ? gameObject.GetOrAddComponent<T>() : GameObjectUtility.AddControllerToGameObject<T>(gameObject));
			if (val != null)
			{
				if (_1 != null)
				{
					gameObject.transform.SetParent(_1.transform, worldPositionStays: false);
				}
				m_list.Add(val);
				_1 = true;
				return val;
			}
		}
		return null;
	}

	public T Refresh(int _1, out bool _1, GameObject _1 = null)
	{
		_1 = false;
		if (m_prefab == null)
		{
			return null;
		}
		if (_1 < m_list.Count)
		{
			T val = m_list.get_Item(_1);
			if (!val.gameObject.activeSelf)
			{
				val.gameObject.SetActiveSafely(_1: true);
			}
			return val;
		}
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(m_prefab);
		if (gameObject != null)
		{
			gameObject.SetActiveSafely(_1: true);
			T val2 = null;
			val2 = ((!typeof(T).IsSubclassOf(typeof(PrefabControllerBase))) ? gameObject.GetOrAddComponent<T>() : GameObjectUtility.AddControllerToGameObject<T>(gameObject));
			if (val2 != null)
			{
				GameObject gameObject2 = ((_1 != null) ? _1 : m_parent);
				gameObject.transform.SetParent(gameObject2.transform, worldPositionStays: false);
				m_list.Add(val2);
				_1 = true;
				return val2;
			}
		}
		return null;
	}

	public void DeactiveFrom(int _1)
	{
		for (int i = _1; i < m_list.Count; i++)
		{
			T val = m_list.get_Item(i);
			if (val.gameObject.activeSelf)
			{
				val.gameObject.SetActiveSafely(_1: false);
				if (m_parent != null)
				{
					val.gameObject.transform.SetParent(m_parent.transform, worldPositionStays: false);
				}
			}
		}
	}

	public void DeactiveGoByComp(T _1)
	{
		foreach (T item in m_list)
		{
			if (item == _1 && item.gameObject.activeSelf)
			{
				item.gameObject.SetActiveSafely(_1: false);
				if (m_parent != null)
				{
					item.gameObject.transform.SetParent(m_parent.transform, worldPositionStays: false);
				}
				break;
			}
		}
	}

	public void Deactive(bool _1 = true)
	{
		foreach (T item in m_list)
		{
			if (item.gameObject.activeSelf)
			{
				item.gameObject.SetActiveSafely(_1: false);
				if ((m_parent != null) & _1)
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
