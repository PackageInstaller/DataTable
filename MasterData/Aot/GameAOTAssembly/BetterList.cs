using System;
using System.Collections.Generic;
using UnityEngine;

public class BetterList<T>
{
	public delegate int custom_compare<_TyParam>(T p1, T p2, _TyParam param);

	public T[] buffer;

	public int size;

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

	public IEnumerator<T> GetEnumerator()
	{
		if (buffer != null)
		{
			int i = 0;
			while (i < size)
			{
				yield return buffer[i];
				int num = i + 1;
				i = num;
			}
		}
	}

	public void PreAllocate(int nSize)
	{
		if (nSize < 0)
		{
			nSize = 0;
		}
		if (buffer == null || buffer.Length < nSize)
		{
			T[] array = new T[nSize];
			if (buffer != null && size > 0)
			{
				buffer.CopyTo(array, 0);
			}
			buffer = array;
		}
	}

	public void CleanPreWrite(int nSize)
	{
		size = 0;
		PreAllocate(nSize);
	}

	public void Reverse()
	{
		int num = size - 1;
		int num2 = 0;
		while (num2 < num)
		{
			T val = buffer[num2];
			buffer[num2] = buffer[num];
			buffer[num] = val;
			num2++;
			num--;
		}
	}

	private void AllocateMore()
	{
		T[] array = ((buffer != null) ? new T[Mathf.Max(buffer.Length << 1, 32)] : new T[32]);
		if (buffer != null && size > 0)
		{
			buffer.CopyTo(array, 0);
		}
		buffer = array;
	}

	private void Trim()
	{
		if (size > 0)
		{
			if (size < buffer.Length)
			{
				T[] array = new T[size];
				for (int i = 0; i < size; i++)
				{
					array[i] = buffer[i];
				}
				buffer = array;
			}
		}
		else
		{
			buffer = null;
		}
	}

	public void Clear()
	{
		size = 0;
	}

	public void ClearAnSetNull()
	{
		int num = size;
		if (num > 0)
		{
			for (int i = 0; i < num; i++)
			{
				buffer[i] = default;
			}
			size = 0;
		}
	}

	public void ClearNullItem()
	{
		int num = 0;
		int i = 0;
		for (int num2 = size; i < num2; i++)
		{
			if (buffer[i] != null)
			{
				if (num != i)
				{
					buffer[num++] = buffer[i];
				}
				else
				{
					num++;
				}
			}
		}
		for (int j = num; j < size; j++)
		{
			buffer[j] = default;
		}
		size = num;
	}

	public void Release()
	{
		size = 0;
		buffer = null;
	}

	public void Add(T item)
	{
		if (buffer == null || size == buffer.Length)
		{
			AllocateMore();
		}
		buffer[size++] = item;
	}

	public void Insert(int index, T item)
	{
		if (buffer == null || size == buffer.Length)
		{
			AllocateMore();
		}
		if (index < size)
		{
			for (int num = size; num > index; num--)
			{
				buffer[num] = buffer[num - 1];
			}
			buffer[index] = item;
			size++;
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
		for (int i = 0; i < size; i++)
		{
			if (buffer[i].Equals(item))
			{
				return true;
			}
		}
		return false;
	}

	public bool Remove(T item)
	{
		if (buffer != null)
		{
			EqualityComparer<T> equalityComparer = EqualityComparer<T>.Default;
			for (int i = 0; i < size; i++)
			{
				if (equalityComparer.Equals(buffer[i], item))
				{
					size--;
					buffer[i] = default;
					for (int j = i; j < size; j++)
					{
						buffer[j] = buffer[j + 1];
					}
					buffer[size] = default;
					return true;
				}
			}
		}
		return false;
	}

	public void RemoveAt(int index)
	{
		if (buffer != null && index < size)
		{
			size--;
			buffer[index] = default;
			for (int i = index; i < size; i++)
			{
				buffer[i] = buffer[i + 1];
			}
			buffer[size] = default;
		}
	}

	public void RemoveAt(int index, int nCount)
	{
		if (buffer != null && index < size)
		{
			if (index + nCount > size)
			{
				nCount = size - index;
			}
			int num = size;
			size -= nCount;
			int i;
			for (i = index; i < size; i++)
			{
				buffer[i] = buffer[i + nCount];
			}
			for (; i < num; i++)
			{
				buffer[i] = default;
			}
		}
	}

	public bool SetItemNull(T item)
	{
		if (buffer != null)
		{
			EqualityComparer<T> equalityComparer = EqualityComparer<T>.Default;
			for (int i = 0; i < size; i++)
			{
				if (equalityComparer.Equals(buffer[i], item))
				{
					buffer[i] = default;
					return true;
				}
			}
		}
		return false;
	}

	public T Pop()
	{
		if (buffer != null && size != 0)
		{
			T result = buffer[--size];
			buffer[size] = default;
			return result;
		}
		return default;
	}

	public T[] ToArray()
	{
		Trim();
		return buffer;
	}

	public bool Sort(Comparison<T> comparer)
	{
		bool result = false;
		int num = size - 1;
		int num2 = 0;
		int num3 = 0;
		while (num > 0)
		{
			num3 = 0;
			for (num2 = 0; num2 < num; num2++)
			{
				if (comparer(buffer[num2 + 1], buffer[num2]) < 0)
				{
					T val = buffer[num2 + 1];
					buffer[num2 + 1] = buffer[num2];
					buffer[num2] = val;
					num3 = num2;
					result = true;
				}
			}
			num = num3;
		}
		return result;
	}

	public bool Sort<_TyParam>(custom_compare<_TyParam> comparer, _TyParam param)
	{
		if (size <= 1)
		{
			return false;
		}
		bool flag = true;
		bool result = false;
		while (flag)
		{
			flag = false;
			for (int i = 1; i < size; i++)
			{
				if (comparer(buffer[i - 1], buffer[i], param) > 0)
				{
					T val = buffer[i];
					buffer[i] = buffer[i - 1];
					buffer[i - 1] = val;
					flag = true;
					result = true;
				}
			}
		}
		return result;
	}
}
