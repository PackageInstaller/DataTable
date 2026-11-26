using System;
using System.Collections.Generic;

namespace Azur.Gameplay.Core;

public class RapidList<T>
{
	public delegate int CompareFunc(T left, T right);

	private int m_Count;

	public T[] buffer;

	public int count => m_Count;

	public int capacity
	{
		get
		{
			if (buffer == null)
			{
				return 0;
			}
			return buffer.Length;
		}
		set
		{
			if (value <= capacity)
			{
				return;
			}
			int num = Math.Max(capacity, 32);
			for (int i = 0; i < 32; i++)
			{
				if (num >= value)
				{
					break;
				}
				num <<= 1;
			}
			if (num > 0)
			{
				T[] array = new T[num];
				if (buffer != null && m_Count > 0)
				{
					buffer.CopyTo(array, 0);
				}
				buffer = array;
			}
		}
	}

	public T this[int i]
	{
		get
		{
			return buffer[i];
		}
		set
		{
			buffer[i] = value;
		}
	}

	public void Clear()
	{
		m_Count = 0;
	}

	public void Add(T item)
	{
		if (buffer == null || m_Count == buffer.Length)
		{
			AllocateMore();
		}
		buffer[m_Count++] = item;
	}

	public void Insert(int index, T item)
	{
		if (buffer == null || m_Count == buffer.Length)
		{
			AllocateMore();
		}
		if (index > -1 && index < m_Count)
		{
			Array.Copy(buffer, index, buffer, index + 1, m_Count - index);
			buffer[index] = item;
			m_Count++;
		}
		else
		{
			Add(item);
		}
	}

	public bool Contains(T item)
	{
		if (buffer == null)
		{
			return false;
		}
		for (int i = 0; i < m_Count; i++)
		{
			if (buffer[i].Equals(item))
			{
				return true;
			}
		}
		return false;
	}

	public int IndexOf(T item)
	{
		if (buffer == null)
		{
			return -1;
		}
		for (int i = 0; i < m_Count; i++)
		{
			if (buffer[i].Equals(item))
			{
				return i;
			}
		}
		return -1;
	}

	public bool Remove(T item)
	{
		if (buffer != null)
		{
			EqualityComparer<T> equalityComparer = EqualityComparer<T>.Default;
			for (int i = 0; i < m_Count; i++)
			{
				if (equalityComparer.Equals(buffer[i], item))
				{
					m_Count--;
					buffer[i] = default;
					for (int j = i; j < m_Count; j++)
					{
						buffer[j] = buffer[j + 1];
					}
					buffer[m_Count] = default;
					return true;
				}
			}
		}
		return false;
	}

	public void RemoveAt(int index)
	{
		if (buffer != null && index > -1 && index < m_Count)
		{
			m_Count--;
			if (m_Count > index)
			{
				Array.Copy(buffer, index + 1, buffer, index, m_Count - index);
			}
		}
	}

	public T Pop()
	{
		if (buffer != null && m_Count != 0)
		{
			return buffer[--m_Count];
		}
		return default;
	}

	public T[] ToArray()
	{
		T[] array = new T[m_Count];
		for (int i = 0; i < m_Count; i++)
		{
			array[i] = buffer[i];
		}
		return array;
	}

	public void Sort(CompareFunc comparer)
	{
		int num = 0;
		int num2 = m_Count - 1;
		bool flag = true;
		while (flag)
		{
			flag = false;
			for (int i = num; i < num2; i++)
			{
				if (comparer(buffer[i], buffer[i + 1]) > 0)
				{
					T val = buffer[i];
					buffer[i] = buffer[i + 1];
					buffer[i + 1] = val;
					flag = true;
				}
				else if (!flag)
				{
					num = ((i != 0) ? (i - 1) : 0);
				}
			}
		}
	}

	private void AllocateMore()
	{
		T[] array = ((buffer != null) ? new T[Math.Max(buffer.Length << 1, 32)] : new T[32]);
		if (buffer != null && m_Count > 0)
		{
			buffer.CopyTo(array, 0);
		}
		buffer = array;
	}
}
