using System;

namespace BlackJack.ProjectU2.Pool;

public struct PooledObject<T> : IDisposable where T : class
{
	private readonly T m_toReturn;

	private readonly IObjectPool<T> m_pool;

	internal PooledObject(T _1, IObjectPool<T> _1)
	{
		m_toReturn = _1;
		m_pool = _1;
	}

	void IDisposable.Dispose()
	{
		m_pool.Release(m_toReturn);
	}
}
