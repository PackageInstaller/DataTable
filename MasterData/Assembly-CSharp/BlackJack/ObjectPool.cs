using System.Collections.Generic;

namespace BlackJack;

public class ObjectPool<T> where T : new()
{
	private static Stack<T> m_cache;

	public static T Get()
	{
		if (m_cache == null || m_cache.Count == 0)
		{
			return new T();
		}
		return m_cache.Pop();
	}

	public static void Release(T _1)
	{
		if (m_cache == null)
		{
			m_cache = new Stack<T>();
		}
		m_cache.Push(_1);
	}
}
