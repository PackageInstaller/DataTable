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

	public void Create(GameObject p1, Transform p2, GameObject p3, int p4, bool p5 = false, Action<GameObject, bool> p6 = null)
	{
		m_poolName = p3.name;
		if (m_ItemPool == null)
		{
			m_ItemPool = p1.GetComponent<EasyObjectPool>();
			if (m_ItemPool == null)
			{
				m_ItemPool = p1.AddComponent<EasyObjectPool>();
				m_ItemPool.poolInfo = new PoolInfo[1]
				{
					new PoolInfo
					{
						fixedSize = false,
						poolSize = p4,
						poolName = m_poolName,
						prefab = p3
					}
				};
			}
			else if (m_ItemPool.poolInfo.FirstOrDefault((PoolInfo poolInfo) => poolInfo.prefab == p3) == null)
			{
				List<PoolInfo> list = m_ItemPool.poolInfo.ToList();
				PoolInfo item = new PoolInfo
				{
					fixedSize = false,
					poolSize = p4,
					poolName = m_poolName,
					prefab = p3
				};
				list.Add(item);
				m_ItemPool.poolInfo = list.ToArray();
			}
		}
		m_onActionCreate = p6;
		if (m_ItemPool != null)
		{
			m_ItemPool.EventOnPoolObjectCreated -= OnItemCreate;
			m_ItemPool.EventOnPoolObjectCreated += OnItemCreate;
			m_ItemPool.CreatePools();
			if (!p5)
			{
				p3.SetActiveSafely(p2: false);
				p3.SetParent(m_ItemPool.gameObject);
			}
		}
		m_ItemListRoot = p2;
	}

	public void OnItemCreate(string p1, GameObject p2)
	{
		if (!(p1 != m_poolName) && m_onActionCreate != null)
		{
			m_onActionCreate(p2, arg2: true);
		}
	}

	public LoopScrollRect ReplaceByLoopScroll(ScrollRect p1)
	{
		LoopScrollRect orAddComponent;
		if (p1.vertical)
		{
			orAddComponent = p1.gameObject.GetOrAddComponent<LoopVerticalScrollRect>();
			orAddComponent.vertical = true;
			orAddComponent.horizontal = false;
		}
		else
		{
			orAddComponent = p1.gameObject.GetOrAddComponent<LoopHorizontalScrollRect>();
			orAddComponent.vertical = false;
			orAddComponent.horizontal = true;
		}
		orAddComponent.content = p1.content;
		orAddComponent.movementType = (LoopScrollRect.MovementType)p1.movementType;
		orAddComponent.elasticity = p1.elasticity;
		orAddComponent.scrollSensitivity = p1.scrollSensitivity;
		orAddComponent.viewport = p1.viewport;
		orAddComponent.horizontalScrollbar = p1.horizontalScrollbar;
		orAddComponent.horizontalScrollbarVisibility = (LoopScrollRect.ScrollbarVisibility)p1.horizontalScrollbarVisibility;
		orAddComponent.verticalScrollbar = p1.verticalScrollbar;
		orAddComponent.verticalScrollbarVisibility = (LoopScrollRect.ScrollbarVisibility)p1.verticalScrollbarVisibility;
		orAddComponent.IPrefabpool = this;
		m_loopRc = orAddComponent;
		return orAddComponent;
	}

	public void SetLoopScroll(LoopScrollRect p1)
	{
		p1.IPrefabpool = this;
		m_loopRc = p1;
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

	public GameObject GetObjectFromPool(string p1, Vector3 p2, Quaternion p3)
	{
		GameObject objectFromPool = m_ItemPool.GetObjectFromPool(m_poolName, p2, p3);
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

	public GameObject GetObjectFromPool(string p1)
	{
		GameObject objectFromPool = m_ItemPool.GetObjectFromPool(m_poolName);
		if (objectFromPool.GetComponent<T>() == null)
		{
			GameObjectUtility.AddControllerToGameObject<T>(objectFromPool);
		}
		return objectFromPool;
	}

	public void ReturnObjectToPool(GameObject p1, bool p2 = true)
	{
		m_ItemPool.ReturnObjectToPool(p1, p2);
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
