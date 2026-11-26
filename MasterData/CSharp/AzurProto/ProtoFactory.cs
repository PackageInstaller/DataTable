using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

public static class ProtoFactory
{
	private sealed class PoolBin
	{
		public readonly ConcurrentQueue<ProtoPoolBase> q = new ConcurrentQueue<ProtoPoolBase>();

		public int count;

		public int cap = 100;
	}

	private static readonly ConcurrentDictionary<Type, PoolBin> s_bins = new ConcurrentDictionary<Type, PoolBin>();

	private const int DefaultCap = 100;

	private static readonly Type ProtoPoolBaseType = typeof(ProtoPoolBase);

	private static readonly HashSet<int> s_whiteList = new HashSet<int>
	{
		9170, 10793, 11074, 11201, 11203, 11205, 11207, 11211, 11213, 11215,
		11222, 11050, 11113, 11131, 9201, 11057, 11109, 11111, 10732, 10797,
		10010, 11117, 11119, 11129, 11137, 10800, 11101, 11103, 11217, 11219,
		10706, 11708, 11815
	};

	private static PoolBin Bin(Type t)
	{
		return s_bins.GetOrAdd(t, (Type _) => new PoolBin());
	}

	public static void SetTypeCap<T>(int cap) where T : ProtoPoolBase
	{
		Bin(typeof(T)).cap = Math.Max(0, cap);
	}

	public static T Get<T>() where T : ProtoPoolBase, new()
	{
		Type typeFromHandle = typeof(T);
		if (s_bins.TryGetValue(typeFromHandle, out var value) && value.q.TryDequeue(out var result))
		{
			Interlocked.Decrement(ref value.count);
			result.MarkInUse();
			return (T)result;
		}
		return new T();
	}

	public static object Get(Type protoType)
	{
		if (!protoType.IsSubclassOf(ProtoPoolBaseType))
		{
			return null;
		}
		if (s_bins.TryGetValue(protoType, out var value) && value.q.TryDequeue(out var result))
		{
			Interlocked.Decrement(ref value.count);
			result.MarkInUse();
			return result;
		}
		return Activator.CreateInstance(protoType);
	}

	public static void Recycle(ProtoPoolBase obj)
	{
		if (obj == null || obj.refCount > 0)
		{
			return;
		}
		Type type = obj.GetType();
		PoolBin poolBin = Bin(type);
		if (!obj.TryMarkRecycled())
		{
			Debug.LogWarning("重复回收协议 " + type.Name);
			return;
		}
		obj.OnBeforeRecycle();
		obj.Reset();
		if (Interlocked.Increment(ref poolBin.count) <= poolBin.cap)
		{
			poolBin.q.Enqueue(obj);
		}
		else
		{
			Interlocked.Decrement(ref poolBin.count);
		}
	}

	public static void Recycle(ProtoPoolBase obj, int messageId)
	{
		if (messageId <= 0 || s_whiteList.Contains(messageId))
		{
			Recycle(obj);
		}
	}

	public static void Clear()
	{
		s_bins.Clear();
		ProtoArrayPool.ClearAll();
	}
}
