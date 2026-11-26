using System;
using System.Collections.Concurrent;
using System.Threading;

internal static class ProtoArrayPool
{
	private static readonly ConcurrentBag<Action> s_clearActions = new ConcurrentBag<Action>();

	internal static void Register(Action clearAction)
	{
		s_clearActions.Add(clearAction);
	}

	internal static void ClearAll()
	{
		foreach (Action s_clearAction in s_clearActions)
		{
			s_clearAction();
		}
	}
}
internal static class ProtoArrayPool<T>
{
	private sealed class Bucket
	{
		internal readonly ConcurrentStack<T[]> arrays = new ConcurrentStack<T[]>();

		internal int count;
	}

	private const int MaxPooledArrayLength = 256;

	private const int MaxArraysPerLength = 64;

	private static readonly ConcurrentDictionary<int, Bucket> s_buckets;

	static ProtoArrayPool()
	{
		s_buckets = new ConcurrentDictionary<int, Bucket>();
		ProtoArrayPool.Register(s_buckets.Clear);
	}

	internal static T[] RentExact(int length)
	{
		if (length < 0)
		{
			throw new ArgumentOutOfRangeException("length");
		}
		if (length == 0)
		{
			return Array.Empty<T>();
		}
		if (length <= 256 && s_buckets.TryGetValue(length, out var value) && value.arrays.TryPop(out var result))
		{
			Interlocked.Decrement(ref value.count);
			return result;
		}
		return new T[length];
	}

	internal static void Return(T[] array)
	{
		if (array != null && array.Length != 0 && array.Length <= 256)
		{
			Bucket orAdd = s_buckets.GetOrAdd(array.Length, (int _) => new Bucket());
			if (Interlocked.Increment(ref orAdd.count) > 64)
			{
				Interlocked.Decrement(ref orAdd.count);
				return;
			}
			Array.Clear(array, 0, array.Length);
			orAdd.arrays.Push(array);
		}
	}
}
