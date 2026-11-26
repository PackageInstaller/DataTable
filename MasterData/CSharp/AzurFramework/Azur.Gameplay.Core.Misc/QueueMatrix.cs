using System.Collections.Generic;
using Azur.Gameplay.Log;

namespace Azur.Gameplay.Core.Misc;

public class QueueMatrix<T>
{
	private Queue<T> m_Queue;

	private HashSet<T> m_Check;

	public int Count => m_Queue.Count;

	public QueueMatrix()
	{
		m_Queue = new Queue<T>();
		m_Check = new HashSet<T>();
	}

	public QueueMatrix(int preset)
	{
		m_Queue = new Queue<T>(preset);
		m_Check = new HashSet<T>(preset);
	}

	public bool Enqueue(T item)
	{
		if (m_Check.Contains(item))
		{
			MJLog.LogError("[对象池回收]按照对象类型:{0} 重复回收了已经存在的对象, 对象已经被回收过了! 请勿重复回收!!!", item.GetType());
			return false;
		}
		m_Check.Add(item);
		m_Queue.Enqueue(item);
		return true;
	}

	public T Dequeue()
	{
		if (CanDequeue())
		{
			T val = m_Queue.Dequeue();
			m_Check.Remove(val);
			return val;
		}
		return default;
	}

	public bool CanDequeue()
	{
		return m_Queue.Count > 0;
	}

	public T Peek()
	{
		if (CanDequeue())
		{
			return m_Queue.Peek();
		}
		return default;
	}

	public bool Contains(T item)
	{
		return m_Check.Contains(item);
	}

	public bool IsEmpty()
	{
		return m_Queue.Count == 0;
	}

	public void Clear()
	{
		m_Queue.Clear();
		m_Check.Clear();
	}
}
