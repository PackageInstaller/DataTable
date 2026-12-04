using System;
using System.Collections.Concurrent;
using System.Text;
using CSnap.Math;

namespace CustomGamePlay;

public class StringBuilderPool
{
	private readonly ConcurrentBag<StringBuilder> _pool;

	private readonly int _initialCapacity;

	private readonly int _maxPoolSize;

	private readonly int _maxStringBuilderCapacity;

	public StringBuilderPool(int initialCapacity = 10, int maxPoolSize = 100, int maxStringBuilderCapacity = 1048576)
	{
		_initialCapacity = initialCapacity;
		_maxPoolSize = maxPoolSize;
		_maxStringBuilderCapacity = maxStringBuilderCapacity;
		_pool = new ConcurrentBag<StringBuilder>();
	}

	public StringBuilder Rent()
	{
		if (_pool.TryTake(out StringBuilder result))
		{
			return result;
		}
		return new StringBuilder(_initialCapacity);
	}

	public void Return(StringBuilder sb)
	{
		if (sb == null)
		{
			throw new ArgumentNullException("sb");
		}
		if (sb.Capacity <= _maxStringBuilderCapacity && _pool.Count < _maxPoolSize)
		{
			sb.Clear();
			_pool.Add(sb);
		}
	}

	public string GetStringAndReturn(StringBuilder sb)
	{
		if (sb == null)
		{
			throw new ArgumentNullException("sb");
		}
		string result = sb.ToString();
		Return(sb);
		return result;
	}

	public void EnsureCapacity(StringBuilder sb, int capacity)
	{
		if (sb == null)
		{
			throw new ArgumentNullException("sb");
		}
		if (sb.Capacity < capacity)
		{
			int num;
			for (num = sb.Capacity * 2; num < capacity; num *= 2)
			{
			}
			sb.Capacity = math.min(num, _maxStringBuilderCapacity);
		}
	}
}
