using System;
using System.Collections;
using System.Collections.Generic;

namespace Model;

public class DamageRingBuffer<T> : IEnumerable<T>, IEnumerable
{
	private T[] buffer;

	private int capacity;

	private int head;

	private int count;

	public int Count => count;

	public DamageRingBuffer(int capacity)
	{
		this.capacity = capacity;
		buffer = new T[capacity];
		head = 0;
		count = 0;
	}

	public void Add(T item)
	{
		buffer[head] = item;
		head = (head + 1) % capacity;
		if (count < capacity)
		{
			count++;
		}
	}

	public IEnumerator<T> GetEnumerator()
	{
		for (int i = 0; i < count; i++)
		{
			int num = (head - count + i + capacity) % capacity;
			yield return buffer[num];
		}
	}

	public IEnumerable<T> GetReverseEnumerator()
	{
		for (int i = 0; i < count; i++)
		{
			int num = (head - 1 - i + capacity) % capacity;
			yield return buffer[num];
		}
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	public void Clear()
	{
		Array.Clear(buffer, 0, buffer.Length);
		head = 0;
		count = 0;
	}
}
