using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine;

public abstract class ProtoPoolBase
{
	public readonly struct RetainScope : IDisposable
	{
		private readonly ProtoPoolBase _obj;

		public RetainScope(ProtoPoolBase obj)
		{
			_obj = obj;
			_obj?.Retain();
		}

		public void Dispose()
		{
			_obj?.Release();
		}
	}

	private int _recycleFlag;

	private int _refCount;

	public bool isRecycled => Volatile.Read(ref _recycleFlag) == 1;

	public int refCount => Volatile.Read(ref _refCount);

	internal void MarkInUse()
	{
		Volatile.Write(ref _recycleFlag, 0);
		Volatile.Write(ref _refCount, 0);
	}

	internal bool TryMarkRecycled()
	{
		return Interlocked.Exchange(ref _recycleFlag, 1) == 0;
	}

	public void Retain()
	{
		Interlocked.Increment(ref _refCount);
	}

	public void Release()
	{
		if (Interlocked.Decrement(ref _refCount) <= 0)
		{
			ProtoFactory.Recycle(this);
		}
	}

	public abstract void Reset();

	[Conditional("UNITY_EDITOR")]
	protected void CheckRecycled()
	{
		if (isRecycled)
		{
			UnityEngine.Debug.LogError("正在访问已回收的协议 " + GetType().Name + " !!! 有疑问请联系`@如果`");
		}
	}

	[MethodImpl((MethodImplOptions)256)]
	protected static bool CheckDefault<T>(T x) where T : struct, IEquatable<T>
	{
		return x.Equals(default);
	}

	[MethodImpl((MethodImplOptions)256)]
	protected static bool CheckDefault(string s)
	{
		return string.IsNullOrEmpty(s);
	}

	[MethodImpl((MethodImplOptions)256)]
	protected static bool CheckDefault(byte[] bytes)
	{
		if (bytes != null)
		{
			return bytes.Length == 0;
		}
		return true;
	}

	[MethodImpl((MethodImplOptions)256)]
	protected static bool CheckDefault<TEnum>(in TEnum x) where TEnum : struct, Enum
	{
		return EqualityComparer<TEnum>.Default.Equals(x, default);
	}

	internal virtual void OnBeforeRecycle()
	{
	}

	public RetainScope AutoScope()
	{
		return new RetainScope(this);
	}
}
