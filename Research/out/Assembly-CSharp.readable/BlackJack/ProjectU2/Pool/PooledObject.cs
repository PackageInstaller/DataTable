using System;

namespace BlackJack.ProjectU2.Pool;

public struct PooledObject<T> : IDisposable where T : class
{
	private readonly T m_toReturn;

	private readonly IObjectPool<T> m_pool;

	internal PooledObject(T p1, IObjectPool<T> p2)
	{
		m_toReturn = p1;
		m_pool = p2;
	}

	void IDisposable.Dispose()
	{
		m_pool.Release(m_toReturn);
	}
}
