using System;

namespace BlackJack.ProjectU2.Pool;

public class LinkedPool<T> : IDisposable, IObjectPool<T> where T : class
{
	internal class LinkedPoolItem
	{
		internal LinkedPoolItem m_poolNext;

		internal T m_value;
	}

	internal LinkedPoolItem m_poolFirst;

	internal LinkedPoolItem m_nextAvailableListItem;

	private readonly Func<T> m_createFunc;

	private readonly Action<T> m_actionOnGet;

	private readonly Action<T> m_actionOnRelease;

	private readonly Action<T> m_actionOnDestroy;

	private readonly int m_maxSize;

	private readonly bool m_collectionCheck;

	public int CountInactive { get; private set; }

	public LinkedPool(Func<T> p1, Action<T> p2 = null, Action<T> p3 = null, Action<T> p4 = null, bool p5 = true, int p6 = 10000)
	{
		if (p1 == null)
		{
			throw new ArgumentNullException("createFunc");
		}
		if (p6 <= 0)
		{
			throw new ArgumentException("Max size must be greater than 0", "maxSize");
		}
		m_createFunc = p1;
		m_actionOnGet = p2;
		m_actionOnRelease = p3;
		m_actionOnDestroy = p4;
		m_maxSize = p6;
		m_collectionCheck = p5;
	}

	public T Get()
	{
		T val;
		if (m_poolFirst == null)
		{
			val = m_createFunc();
		}
		else
		{
			LinkedPoolItem poolFirst = m_poolFirst;
			val = poolFirst.m_value;
			m_poolFirst = poolFirst.m_poolNext;
			poolFirst.m_poolNext = m_nextAvailableListItem;
			m_nextAvailableListItem = poolFirst;
			m_nextAvailableListItem.m_value = null;
			int countInactive = CountInactive - 1;
			CountInactive = countInactive;
		}
		if (m_actionOnGet != null)
		{
			m_actionOnGet(val);
		}
		return val;
	}

	public PooledObject<T> Get(out T p1)
	{
		return new PooledObject<T>(p1 = Get(), this);
	}

	public void Release(T p1)
	{
		if (m_collectionCheck)
		{
			for (LinkedPoolItem linkedPoolItem = m_poolFirst; linkedPoolItem != null; linkedPoolItem = linkedPoolItem.m_poolNext)
			{
				if (linkedPoolItem.m_value == p1)
				{
					throw new InvalidOperationException("Trying to release an object that has already been released to the pool.");
				}
			}
		}
		if (m_actionOnRelease != null)
		{
			m_actionOnRelease(p1);
		}
		if (CountInactive < m_maxSize)
		{
			LinkedPoolItem linkedPoolItem2 = m_nextAvailableListItem;
			if (linkedPoolItem2 == null)
			{
				linkedPoolItem2 = new LinkedPoolItem();
			}
			else
			{
				m_nextAvailableListItem = linkedPoolItem2.m_poolNext;
			}
			linkedPoolItem2.m_value = p1;
			linkedPoolItem2.m_poolNext = m_poolFirst;
			m_poolFirst = linkedPoolItem2;
			int countInactive = CountInactive + 1;
			CountInactive = countInactive;
		}
		else
		{
			m_actionOnDestroy?.Invoke(p1);
		}
	}

	public void Clear()
	{
		if (m_actionOnDestroy != null)
		{
			for (LinkedPoolItem linkedPoolItem = m_poolFirst; linkedPoolItem != null; linkedPoolItem = linkedPoolItem.m_poolNext)
			{
				m_actionOnDestroy(linkedPoolItem.m_value);
			}
		}
		m_poolFirst = null;
		m_nextAvailableListItem = null;
		CountInactive = 0;
	}

	public void Dispose()
	{
		Clear();
	}
}
