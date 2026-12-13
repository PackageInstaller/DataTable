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

	public ObjectPool(Func<T> _1, Action<T> _1 = null, Action<T> _1 = null, Action<T> _1 = null, bool _1 = true, int _1 = 10, int _1 = 10000)
	{
		if (_1 == null)
		{
			throw new ArgumentNullException("createFunc");
		}
		if (_1 <= 0)
		{
			throw new ArgumentException("max size error");
		}
		m_stack = new Stack<T>(_1);
		m_createFunc = _1;
		m_actionOnGet = _1;
		m_actionOnRelease = _1;
		m_actionOnDestroy = _1;
		m_collectionCheck = _1;
		m_maxSize = _1;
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

	public void Release(T _1)
	{
		if (m_collectionCheck && m_stack.Count > 0 && m_stack.Contains(_1))
		{
			throw new InvalidOperationException("already in pool");
		}
		if (m_actionOnRelease != null)
		{
			m_actionOnRelease(_1);
		}
		if (CountInactive < m_maxSize)
		{
			m_stack.Push(_1);
			return;
		}
		if (m_actionOnDestroy != null)
		{
			m_actionOnDestroy(_1);
		}
		CountAll--;
	}

	public PooledObject<T> Get(out T _1)
	{
		return new PooledObject<T>(_1 = Get(), this);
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
