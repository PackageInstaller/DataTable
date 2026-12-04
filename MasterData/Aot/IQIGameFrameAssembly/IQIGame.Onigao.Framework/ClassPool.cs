using System;
using System.Collections.Generic;
using System.Reflection;

namespace IQIGame.Onigao.Framework;

public class ClassPool<T> : ClassPool where T : class, IReusableClass, new()
{
	private readonly Stack<T> _pool = new Stack<T>();

	private static readonly ClassPool<T> Instance = new ClassPool<T>();

	public static int PoolCount => Instance._pool.Count;

	protected override Type PoolType => typeof(T);

	private ClassPool()
	{
	}

	public static T Get()
	{
		return Instance._Get();
	}

	public static void Put(T data)
	{
		Instance._Put(data);
	}

	public static void Clear()
	{
		Instance.ClearPool();
	}

	private T _Get()
	{
		_pool.TryPop(out var result);
		if (result == null)
		{
			return new T();
		}
		return result;
	}

	private void _Put(T data)
	{
		if (data == null)
		{
			LogGame.LogError($"{typeof(ClassPool<T>)} Put data is null");
			return;
		}
		try
		{
			data.OnReset();
		}
		catch (Exception e)
		{
			LogGame.LogException(e);
			return;
		}
		if ((double)_pool.Count < (double)data.MaxStore * ClassPool.Factor)
		{
			_pool.Push(data);
		}
		else if (data is IDisposable disposable)
		{
			disposable.Dispose();
		}
	}

	protected override void ClearPool()
	{
		_pool.Clear();
	}

	protected override void PutData(IReusableClass data)
	{
		_Put(data as T);
	}
}
public abstract class ClassPool
{
	public static double Factor = 1.0;

	private static readonly Dictionary<Type, ClassPool> _allPools = new Dictionary<Type, ClassPool>();

	protected abstract Type PoolType { get; }

	protected ClassPool()
	{
		_allPools.Add(PoolType, this);
	}

	public static T Get<T>() where T : class, IReusableClass, new()
	{
		return ClassPool<T>.Get();
	}

	public static void Put<T>(T data) where T : class, IReusableClass, new()
	{
		ClassPool<T>.Put(data);
	}

	public static void PutAutoType(IReusableClass data)
	{
		if (data == null)
		{
			LogGame.LogError($"{typeof(ClassPool)} PutAutoType data is null");
			return;
		}
		Type type = data.GetType();
		if (_allPools.TryGetValue(type, out var value))
		{
			value.PutData(data);
			return;
		}
		((ClassPool)typeof(ClassPool<>).MakeGenericType(type).GetField("Instance", BindingFlags.Static | BindingFlags.NonPublic).GetValue(null)).PutData(data);
	}

	public static void ClearAll()
	{
		foreach (ClassPool value in _allPools.Values)
		{
			value.ClearPool();
		}
	}

	protected abstract void ClearPool();

	protected abstract void PutData(IReusableClass data);
}
