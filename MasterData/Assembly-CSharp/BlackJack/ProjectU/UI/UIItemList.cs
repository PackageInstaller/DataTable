using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class UIItemList<T> : IPool where T : UIControllerBase
{
	public LoopScrollRect m_loopRc;

	public string m_poolName;

	public List<T> m_ItemList = new List<T>();

	public EasyObjectPool m_ItemPool;

	public Transform m_ItemListRoot;

	public Action<GameObject, bool> m_onActionCreate;

	public void Create(GameObject _1, Transform _1, GameObject _1, int _1, bool _1 = false, Action<GameObject, bool> _1 = null)
	{
		m_poolName = _1.name;
		if (m_ItemPool == null)
		{
			m_ItemPool = _1.GetComponent<EasyObjectPool>();
			if (m_ItemPool == null)
			{
				m_ItemPool = _1.AddComponent<EasyObjectPool>();
				m_ItemPool.poolInfo = new PoolInfo[1]
				{
					new PoolInfo
					{
						fixedSize = false,
						poolSize = _1,
						poolName = m_poolName,
						prefab = _1
					}
				};
			}
			else if (m_ItemPool.poolInfo.FirstOrDefault((PoolInfo poolInfo) => poolInfo.prefab == _1) == null)
			{
				List<PoolInfo> list = m_ItemPool.poolInfo.ToList();
				PoolInfo item = new PoolInfo
				{
					fixedSize = false,
					poolSize = _1,
					poolName = m_poolName,
					prefab = _1
				};
				list.Add(item);
				m_ItemPool.poolInfo = list.ToArray();
			}
		}
		m_onActionCreate = _1;
		if (m_ItemPool != null)
		{
			m_ItemPool.EventOnPoolObjectCreated -= OnItemCreate;
			m_ItemPool.EventOnPoolObjectCreated += OnItemCreate;
			m_ItemPool.CreatePools();
			if (!_1)
			{
				_1.SetActiveSafely(_1: false);
				_1.SetParent(m_ItemPool.gameObject);
			}
		}
		m_ItemListRoot = _1;
	}

	public void OnItemCreate(string _1, GameObject _1)
	{
		if (!(_1 != m_poolName) && m_onActionCreate != null)
		{
			m_onActionCreate(_1, arg2: true);
		}
	}

	public LoopScrollRect ReplaceByLoopScroll(ScrollRect _1)
	{
		LoopScrollRect orAddComponent;
		if (_1.vertical)
		{
			orAddComponent = _1.gameObject.GetOrAddComponent<LoopVerticalScrollRect>();
			orAddComponent.vertical = true;
			orAddComponent.horizontal = false;
		}
		else
		{
			orAddComponent = _1.gameObject.GetOrAddComponent<LoopHorizontalScrollRect>();
			orAddComponent.vertical = false;
			orAddComponent.horizontal = true;
		}
		orAddComponent.content = _1.content;
		orAddComponent.movementType = (LoopScrollRect.MovementType)_1.movementType;
		orAddComponent.elasticity = _1.elasticity;
		orAddComponent.scrollSensitivity = _1.scrollSensitivity;
		orAddComponent.viewport = _1.viewport;
		orAddComponent.horizontalScrollbar = _1.horizontalScrollbar;
		orAddComponent.horizontalScrollbarVisibility = (LoopScrollRect.ScrollbarVisibility)_1.horizontalScrollbarVisibility;
		orAddComponent.verticalScrollbar = _1.verticalScrollbar;
		orAddComponent.verticalScrollbarVisibility = (LoopScrollRect.ScrollbarVisibility)_1.verticalScrollbarVisibility;
		orAddComponent.IPrefabpool = this;
		m_loopRc = orAddComponent;
		return orAddComponent;
	}

	public void SetLoopScroll(LoopScrollRect _1)
	{
		_1.IPrefabpool = this;
		m_loopRc = _1;
	}

	public void ClearItem()
	{
		if (!(m_ItemPool == null))
		{
			for (int i = 0; i < m_ItemList.Count; i++)
			{
				m_ItemPool.ReturnObjectToPool(m_ItemList.get_Item(i).gameObject);
			}
			m_ItemList.Clear();
		}
	}

	public T CreateItem()
	{
		if (m_ItemPool == null)
		{
			return null;
		}
		GameObject objectFromPool = m_ItemPool.GetObjectFromPool(m_poolName);
		T val = objectFromPool.GetComponent<T>();
		if (val == null)
		{
			val = GameObjectUtility.AddControllerToGameObject<T>(objectFromPool);
		}
		m_ItemList.Add(val);
		objectFromPool.SetParent(m_ItemListRoot.gameObject);
		objectFromPool.transform.SetAsLastSibling();
		objectFromPool.transform.localScale = Vector3.one;
		objectFromPool.transform.localPosition = Vector3.zero;
		return val;
	}

	public GameObject GetObjectFromPool(string _1, Vector3 _1, Quaternion _1)
	{
		GameObject objectFromPool = m_ItemPool.GetObjectFromPool(m_poolName, _1, _1);
		if (objectFromPool.GetComponent<T>() == null)
		{
			GameObjectUtility.AddControllerToGameObject<T>(objectFromPool);
		}
		if (m_onActionCreate != null)
		{
			m_onActionCreate(objectFromPool, arg2: false);
		}
		return objectFromPool;
	}

	public GameObject GetObjectFromPool(string _1)
	{
		GameObject objectFromPool = m_ItemPool.GetObjectFromPool(m_poolName);
		if (objectFromPool.GetComponent<T>() == null)
		{
			GameObjectUtility.AddControllerToGameObject<T>(objectFromPool);
		}
		return objectFromPool;
	}

	public void ReturnObjectToPool(GameObject _1, bool _1 = true)
	{
		m_ItemPool.ReturnObjectToPool(_1, _1);
	}

	public IEnumerable<T> GetShowItemList()
	{
		if (m_loopRc != null)
		{
			int i = 0;
			while (i < m_loopRc.content.childCount)
			{
				T component = m_loopRc.content.GetChild(i).GetComponent<T>();
				if (component != null)
				{
					yield return component;
				}
				int num = i + 1;
				i = num;
			}
		}
		else
		{
			int i = 0;
			while (i < m_ItemList.Count)
			{
				yield return m_ItemList.get_Item(i);
				int num = i + 1;
				i = num;
			}
		}
	}
}
