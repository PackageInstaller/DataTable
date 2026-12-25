using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU2.Pool;

public class ObjectPool<T> : IDisposable, IObjectPool<T> where T : class
{
	internal readonly Stack<T> m_stack;

	internal bool m_collectionCheck;

	private readonly Func<T> m_createFunc;

	private readonly Action<T> m_actionOnGet;

	private readonly Action<T> m_actionOnRelease;

	private readonly Action<T> m_actionOnDestroy;

	private readonly int m_maxSize;

	public int CountAll { get; private set; }

	public int CountInactive => m_stack.Count;

	public int CountActive => CountAll - CountInactive;

	public ObjectPool(Func<T> p1, Action<T> p2 = null, Action<T> p3 = null, Action<T> p4 = null, bool p5 = true, int p6 = 10, int p7 = 10000)
	{
		if (p1 == null)
		{
			throw new ArgumentNullException("createFunc");
		}
		if (p7 <= 0)
		{
			throw new ArgumentException("max size error");
		}
		m_stack = new Stack<T>(p6);
		m_createFunc = p1;
		m_actionOnGet = p2;
		m_actionOnRelease = p3;
		m_actionOnDestroy = p4;
		m_collectionCheck = p5;
		m_maxSize = p7;
	}

	public T Get()
	{
		T val;
		if (m_stack.Count == 0)
		{
			val = m_createFunc();
			int countAll = CountAll + 1;
			CountAll = countAll;
		}
		else
		{
			val = m_stack.Pop();
		}
		if (m_actionOnGet != null)
		{
			m_actionOnGet(val);
		}
		return val;
	}

	public void Release(T p1)
	{
		if (m_collectionCheck && m_stack.Count > 0 && m_stack.Contains(p1))
		{
			throw new InvalidOperationException("already in pool");
		}
		if (m_actionOnRelease != null)
		{
			m_actionOnRelease(p1);
		}
		if (CountInactive < m_maxSize)
		{
			m_stack.Push(p1);
			return;
		}
		if (m_actionOnDestroy != null)
		{
			m_actionOnDestroy(p1);
		}
		CountAll--;
	}

	public PooledObject<T> Get(out T p1)
	{
		return new PooledObject<T>(p1 = Get(), this);
	}

	public void Dispose()
	{
		Clear();
	}

	public void Clear()
	{
		if (m_actionOnDestroy != null)
		{
			foreach (T item in m_stack)
			{
				m_actionOnDestroy(item);
			}
		}
		m_stack.Clear();
		CountAll = 0;
	}
}
