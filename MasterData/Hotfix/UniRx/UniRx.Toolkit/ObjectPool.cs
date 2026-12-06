using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine;

namespace UniRx.Toolkit;

public abstract class ObjectPool<T> : IDisposable where T : Component
{
	[CompilerGenerated]
	private sealed class _003CPreloadCore_003Ed__16 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public int preloadCount;

		public ObjectPool<T> _003C_003E4__this;

		public int threshold;

		public IObserver<Unit> observer;

		public CancellationToken cancellationToken;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xF6*/;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xF6*/;
			}
		}

		[DebuggerHidden]
		public _003CPreloadCore_003Ed__16(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			_ = 5;
			/*Error: End of method reached without returning.*/;
		}

		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			ObjectPool<T> objectPool = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				break;
			case 1:
				_003C_003E1__state = -1;
				break;
			}
			if (objectPool.Count < preloadCount && !cancellationToken.IsCancellationRequested)
			{
				int num2 = preloadCount - objectPool.Count;
				if (num2 > 0)
				{
					int num3 = Math.Min(num2, threshold);
					for (int i = 0; i < num3; i++)
					{
						try
						{
							T instance = objectPool.CreateInstance();
							objectPool.Return(instance);
						}
						catch (Exception error)
						{
							observer.OnError(error);
							return false;
						}
					}
					_003C_003E2__current = null;
					_003C_003E1__state = 1;
					return true;
				}
			}
			observer.OnNext(Unit.Default);
			observer.OnCompleted();
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			if (/*Error near IL_0005: Stack underflow*/ > /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	private bool isDisposed;

	private Queue<T> q;

	protected int MaxPoolCount
	{
		get
		{
			/*Error: ldloc 207 (out-of-bounds)*/;
			/*Error near IL_0002: Unknown opcode: 0xCC*/;
		}
	}

	public int Count
	{
		get
		{
			if (q == null)
			{
				return 0;
			}
			return q.Count;
		}
	}

	protected abstract T CreateInstance();

	protected virtual void OnBeforeRent(T instance)
	{
		//IL_0008: Invalid comparison between Unknown and I4
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((sbyte[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (sbyte)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0007: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000a: Stack underflow*/ > (int)((byte[])/*Error near IL_0008: Stack underflow*/)[/*Error near IL_0008: Stack underflow*/])
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000c: Stack underflow*/ < /*Error near IL_000c: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_000d: Stack underflow*// /*Error near IL_000d: Stack underflow*/;
		/*Error near IL_000d: Unknown opcode: 0xAC*/;
	}

	protected virtual void OnBeforeReturn(T instance)
	{
		//IL_0008: Invalid comparison between Unknown and I4
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((sbyte[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (sbyte)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0007: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000a: Stack underflow*/ > (int)((byte[])/*Error near IL_0008: Stack underflow*/)[/*Error near IL_0008: Stack underflow*/])
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000c: Stack underflow*/ < /*Error near IL_000c: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_000d: Stack underflow*// /*Error near IL_000d: Stack underflow*/;
		/*Error near IL_000d: Unknown opcode: 0xAC*/;
	}

	protected virtual void OnClear(T instance)
	{
		//IL_0009: Invalid comparison between Unknown and I4
		//IL_0012: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000b: Stack underflow*/ <= (int)((sbyte[])/*Error near IL_0009: Stack underflow*/)[/*Error near IL_0009: Stack underflow*/])
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0010: Stack underflow*/ >= /*Error near IL_0010: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0014: Stack underflow*/ <= (int)((short[])/*Error near IL_0012: Stack underflow*/)[checked((long)/*Error near IL_0011: Stack underflow*/)])
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0014: Invalid calli metadata token*/;
	}

	public T Rent()
	{
		if (isDisposed)
		{
			throw new ObjectDisposedException("ObjectPool was already disposed.");
		}
		if (q == null)
		{
			q = new Queue<T>();
		}
		T val = ((q.Count > 0) ? q.Dequeue() : CreateInstance());
		OnBeforeRent(val);
		return val;
	}

	public void Return(T instance)
	{
		if (isDisposed)
		{
			throw new ObjectDisposedException("ObjectPool was already disposed.");
		}
		if (instance == null)
		{
			throw new ArgumentNullException("instance");
		}
		if (q == null)
		{
			q = new Queue<T>();
		}
		if (q.Count + 1 == MaxPoolCount)
		{
			throw new InvalidOperationException("Reached Max PoolSize");
		}
		OnBeforeReturn(instance);
		q.Enqueue(instance);
	}

	public void Clear(bool callOnBeforeRent = false)
	{
		if (q == null)
		{
			return;
		}
		while (q.Count != 0)
		{
			T instance = q.Dequeue();
			if (callOnBeforeRent)
			{
				OnBeforeRent(instance);
			}
			OnClear(instance);
		}
	}

	public void Shrink(float instanceCountRatio, int minSize, bool callOnBeforeRent = false)
	{
		if (q == null)
		{
			return;
		}
		if (instanceCountRatio <= 0f)
		{
			instanceCountRatio = 0f;
		}
		if (instanceCountRatio >= 1f)
		{
			instanceCountRatio = 1f;
		}
		int val = (int)((float)q.Count * instanceCountRatio);
		val = Math.Max(minSize, val);
		while (q.Count > val)
		{
			T instance = q.Dequeue();
			if (callOnBeforeRent)
			{
				OnBeforeRent(instance);
			}
			OnClear(instance);
		}
	}

	public IDisposable StartShrinkTimer(TimeSpan checkInterval, float instanceCountRatio, int minSize, bool callOnBeforeRent = false)
	{
		return Observable.Interval(checkInterval).TakeWhile((long _) => !isDisposed).Subscribe((long _) =>
		{
			Shrink(instanceCountRatio, minSize, callOnBeforeRent);
		});
	}

	public IObservable<Unit> PreloadAsync(int preloadCount, int threshold)
	{
		if (q == null)
		{
			q = new Queue<T>(preloadCount);
		}
		return Observable.FromMicroCoroutine((IObserver<Unit> observer, CancellationToken cancel) => PreloadCore(preloadCount, threshold, observer, cancel));
	}

	[IteratorStateMachine(typeof(ObjectPool<>._003CPreloadCore_003Ed__16))]
	private IEnumerator PreloadCore(int preloadCount, int threshold, IObserver<Unit> observer, CancellationToken cancellationToken)
	{
		//yield-return decompiler failed: Could not find currentField
		return new _003CPreloadCore_003Ed__16(0)
		{
			_003C_003E4__this = this,
			preloadCount = preloadCount,
			threshold = threshold,
			observer = observer,
			cancellationToken = cancellationToken
		};
	}

	protected virtual void Dispose(bool disposing)
	{
		if (!isDisposed)
		{
			if (disposing)
			{
				Clear();
			}
			isDisposed = true;
		}
	}

	public void Dispose()
	{
		Dispose(disposing: true);
	}
}
