using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Other;

public class ClassPool<T> : ClassPool where T : class
{
	public ClassPool()
		: base(typeof(T))
	{
	}

	protected ClassPool(Type _1)
		: base(_1)
	{
	}

	public new T Fetch()
	{
		return base.Fetch() as T;
	}
}
public class ClassPool
{
	public delegate void DelegateObject(object _1);

	protected static int MAX_SPARE_SIZE = 100;

	protected HashSet<object> m_objList = new HashSet<object>();

	protected Type m_classType;

	private HashSet<object> m_spareList = new HashSet<object>();

	private HashSet<object> m_releasingList = new HashSet<object>();

	public virtual Type classType => m_classType;

	public int capacity
	{
		set
		{
			int num = m_objList.Count + m_spareList.Count;
			if (value > num)
			{
				int num2 = value - m_objList.Count;
				for (int i = 0; i < num2; i++)
				{
					m_spareList.Add(CreateObj());
				}
			}
		}
	}

	public event DelegateObject actionOnFetch;

	public event DelegateObject actionOnRelease;

	protected ClassPool()
	{
	}

	public ClassPool(Type _1)
	{
		m_classType = _1;
	}

	public object Fetch()
	{
		object obj = null;
		if (m_spareList.Count > 0)
		{
			using HashSet<object>.Enumerator enumerator = m_spareList.GetEnumerator();
			if (enumerator.MoveNext())
			{
				object current = enumerator.Current;
				obj = current;
				m_spareList.Remove(current);
			}
		}
		if (obj == null)
		{
			obj = CreateObj();
		}
		m_objList.Add(obj);
		if (obj is IClassPoolObj classPoolObj)
		{
			classPoolObj.releaser = null;
			classPoolObj.OnFetch();
		}
		if (actionOnFetch != null)
		{
			actionOnFetch(obj);
		}
		return obj;
	}

	public void Release(object _1, bool _1)
	{
		if (m_objList.Contains(_1) && !IsReleased(_1))
		{
			if (_1)
			{
				ReleaseInternal(_1);
			}
			else
			{
				m_releasingList.Add(_1);
			}
		}
	}

	public void ClearSpareList()
	{
		Tick();
		m_spareList.Clear();
		m_releasingList.Clear();
	}

	public bool IsReleased(object _1)
	{
		if (!m_spareList.Contains(_1))
		{
			return m_releasingList.Contains(_1);
		}
		return true;
	}

	public void Tick()
	{
		if (m_releasingList.Count <= 0)
		{
			return;
		}
		foreach (object releasing in m_releasingList)
		{
			ReleaseInternal(releasing);
		}
		m_releasingList.Clear();
	}

	private void ReleaseInternal(object _1)
	{
		if (_1 is IClassPoolObj classPoolObj)
		{
			classPoolObj.OnRelease();
		}
		if (actionOnRelease != null)
		{
			actionOnRelease(_1);
		}
		m_objList.Remove(_1);
		m_spareList.Add(_1);
	}

	private object CreateObj()
	{
		object obj = Activator.CreateInstance(classType);
		if (obj is IClassPoolObj classPoolObj)
		{
			classPoolObj.creater = this;
		}
		return obj;
	}
}
