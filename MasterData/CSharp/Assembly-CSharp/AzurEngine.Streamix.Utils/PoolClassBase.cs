using System.Collections.Generic;

namespace AzurEngine.Streamix.Utils;

public class PoolClassBase<T> where T : PoolClassBase<T>, new()
{
	private static readonly Stack<T> m_pool = new Stack<T>();

	public static int Count => m_pool.Count;

	public static void Warmup(int count)
	{
		for (int i = 0; i < count; i++)
		{
			T val = new T();
			val.OnNew();
			val.OnInit();
			m_pool.Push(val);
		}
	}

	public static T Get()
	{
		T val;
		if (m_pool.Count > 0)
		{
			val = m_pool.Pop();
		}
		else
		{
			val = new T();
			val.OnNew();
		}
		val.OnInit();
		return val;
	}

	public static void Release(T _obj)
	{
		_obj.OnRelease();
		m_pool.Push(_obj);
	}

	public static void Clear()
	{
		while (m_pool.Count > 0)
		{
			m_pool.Pop().OnDestroy();
		}
		m_pool.Clear();
	}

	protected virtual void OnRelease()
	{
	}

	protected virtual void OnInit()
	{
	}

	protected virtual void OnNew()
	{
	}

	protected virtual void OnDestroy()
	{
	}
}
