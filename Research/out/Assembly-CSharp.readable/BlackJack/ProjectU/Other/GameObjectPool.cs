using System.Collections.Generic;
using UnityEngine;

namespace BlackJack.ProjectU.Other;

public class GameObjectPool : MonoBehaviour
{
	public delegate void ActionObjHolder(PoolObjHolder p1);

	public delegate void ActionObjFuncInt(PoolObjHolder p1, int p2);

	public class PoolObjHolder
	{
		private GameObject m_obj;

		private List<Component> m_componentList = new List<Component>();

		private bool m_isUsed;

		private bool m_isReleasing;

		public bool isUsed => m_isUsed;

		public bool isReleasing => m_isReleasing;

		public GameObject obj
		{
			get
			{
				return m_obj;
			}
			set
			{
				m_obj = value;
				CollectComponents();
			}
		}

		public void CollectComponents()
		{
			m_componentList.Clear();
			m_obj.GetComponents(m_componentList);
		}

		public T GetComponent<T>() where T : Component
		{
			int num = 0;
			T result = null;
			for (int i = 0; i < m_componentList.Count; i++)
			{
				if (m_componentList.get_Item(i) is T)
				{
					result = m_componentList.get_Item(i) as T;
					num++;
				}
			}
			if (num > 1)
			{
				UnityEngine.Debug.LogError("Error: Component geted is not unique");
			}
			return result;
		}

		public T AddComponent<T>() where T : Component
		{
			T val = m_obj.AddComponent<T>();
			AddComponent(val);
			return val;
		}

		public void AddComponent(Component p1)
		{
			if (!m_componentList.Contains(p1))
			{
				m_componentList.Add(p1);
			}
		}

		public void FetchTo(GameObject p1)
		{
			m_isReleasing = false;
			m_isUsed = true;
			m_obj.SetParent(p1);
			m_obj.SetActiveSafely(p2: true);
		}

		public void ReleaseTo(GameObject p1, bool p2)
		{
			if (p2)
			{
				m_isReleasing = false;
				m_isUsed = false;
				m_obj.SetActiveSafely(p2: false);
				m_obj.SetParent(p1);
			}
			else
			{
				m_isReleasing = true;
				m_isUsed = false;
			}
		}
	}

	[SerializeField]
	private GameObject m_dynamicObj;

	[SerializeField]
	private GameObject m_apearRoot;

	[SerializeField]
	private int m_capacity;

	private List<PoolObjHolder> m_holderList = new List<PoolObjHolder>();

	private ActionObjHolder m_actionOnInit;

	private ActionObjHolder m_actionOnFetch;

	private ActionObjHolder m_actionOnRelease;

	public int capacity
	{
		get
		{
			return m_capacity;
		}
		set
		{
			if (value > m_holderList.Count)
			{
				for (int i = m_holderList.Count; i < value; i++)
				{
					CreatHolder();
				}
				m_capacity = value;
			}
		}
	}

	public void Init(GameObject p1, ActionObjHolder p2 = null)
	{
		m_dynamicObj = p1;
		Init(p2);
	}

	public void Init(GameObject p1, ActionObjHolder p2, ActionObjHolder p3, ActionObjHolder p4)
	{
		m_dynamicObj = p1;
		Init(p2, p3, p4);
	}

	public void Init(ActionObjHolder p1 = null)
	{
		if (m_dynamicObj != null && transform != m_dynamicObj.transform.parent)
		{
			m_dynamicObj = GameObjectInstanteUtil.Instantiate(m_dynamicObj, transform);
		}
		m_dynamicObj.SetActiveSafely(p2: false);
		m_actionOnInit = p1;
		capacity = m_capacity;
	}

	public void Init(ActionObjHolder p1, ActionObjHolder p2, ActionObjHolder p3)
	{
		Init(p1);
		m_actionOnFetch = p2;
		m_actionOnRelease = p3;
	}

	public PoolObjHolder Fetch(GameObject p1 = null)
	{
		PoolObjHolder holder = GetHolder();
		if (holder != null)
		{
			GameObject p2;
			if (p1 != null)
			{
				p2 = p1;
			}
			else
			{
				p2 = ((m_apearRoot != null) ? m_apearRoot : gameObject);
			}
			holder.FetchTo(p2);
			if (m_actionOnFetch != null)
			{
				m_actionOnFetch(holder);
			}
			return holder;
		}
		return null;
	}

	public T FetchComponent<T>(GameObject p1 = null) where T : Component
	{
		PoolObjHolder poolObjHolder = Fetch(p1);
		if (poolObjHolder != null)
		{
			return poolObjHolder.GetComponent<T>();
		}
		return null;
	}

	public void Release(GameObject p1, bool p2 = false, bool p3 = false)
	{
		if (p1 == null)
		{
			return;
		}
		for (int i = 0; i < m_holderList.Count; i++)
		{
			if (m_holderList.get_Item(i).obj == p1)
			{
				if (m_actionOnRelease != null)
				{
					m_actionOnRelease(m_holderList.get_Item(i));
				}
				m_holderList.get_Item(i).ReleaseTo(gameObject, p2);
				return;
			}
		}
		if (!p3)
		{
			UnityEngine.Debug.LogError(p1.name + "is Not in Pool, But Trying Release this");
		}
	}

	public void ReleaseAll(bool p1 = false)
	{
		for (int i = 0; i < m_holderList.Count; i++)
		{
			if (m_actionOnRelease != null)
			{
				m_actionOnRelease(m_holderList.get_Item(i));
			}
			m_holderList.get_Item(i).ReleaseTo(gameObject, p1);
		}
	}

	public void HandleFunc(ActionObjFuncInt p1, int p2)
	{
		for (int i = 0; i < m_holderList.Count; i++)
		{
			p1?.Invoke(m_holderList.get_Item(i), p2);
		}
	}

	private PoolObjHolder GetHolder()
	{
		for (int i = 0; i < m_holderList.Count; i++)
		{
			if (m_holderList.get_Item(i).isReleasing)
			{
				return m_holderList.get_Item(i);
			}
		}
		for (int j = 0; j < m_holderList.Count; j++)
		{
			if (!m_holderList.get_Item(j).isUsed)
			{
				return m_holderList.get_Item(j);
			}
		}
		return CreatHolder();
	}

	private PoolObjHolder CreatHolder()
	{
		PoolObjHolder poolObjHolder = null;
		if (m_dynamicObj != null)
		{
			GameObject obj = GameObjectInstanteUtil.Instantiate(m_dynamicObj, transform);
			poolObjHolder = new PoolObjHolder();
			poolObjHolder.obj = obj;
			if (m_actionOnInit != null)
			{
				m_actionOnInit(poolObjHolder);
			}
			m_holderList.Add(poolObjHolder);
		}
		return poolObjHolder;
	}

	private void Update()
	{
		for (int i = 0; i < m_holderList.Count; i++)
		{
			if (m_holderList.get_Item(i).isReleasing)
			{
				m_holderList.get_Item(i).ReleaseTo(gameObject, p2: true);
			}
		}
	}
}
