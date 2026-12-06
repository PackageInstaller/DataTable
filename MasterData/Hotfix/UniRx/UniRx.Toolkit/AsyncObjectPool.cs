using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine;

namespace UniRx.Toolkit;

public abstract class AsyncObjectPool<T> : IDisposable where T : Component
{
	[CompilerGenerated]
	private sealed class _003CPreloadCore_003Ed__16 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public int preloadCount;

		public AsyncObjectPool<T> _003C_003E4__this;

		public int threshold;

		public CancellationToken cancellationToken;

		public IObserver<Unit> observer;

		private ObservableYieldInstruction<Unit> _003Cawaiter_003E5__2;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0005: Stack underflow*/ >= checked(/*Error near IL_0003: Stack underflow*/ - /*Error near IL_0003: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error: End of method reached without returning.*/;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0005: Stack underflow*/ >= checked(/*Error near IL_0003: Stack underflow*/ - /*Error near IL_0003: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error: End of method reached without returning.*/;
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
			AsyncObjectPool<T> CS_0024_003C_003E8__locals4 = _003C_003E4__this;
			if (num != 0)
			{
				if (num != 1)
				{
					return false;
				}
				_003C_003E1__state = -1;
				goto IL_00b2;
			}
			_003C_003E1__state = -1;
			goto IL_0114;
			IL_00b2:
			if (!_003Cawaiter_003E5__2.HasResult && !_003Cawaiter_003E5__2.IsCanceled && !_003Cawaiter_003E5__2.HasError)
			{
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			}
			if (_003Cawaiter_003E5__2.HasError)
			{
				observer.OnError(_003Cawaiter_003E5__2.Error);
				return false;
			}
			if (_003Cawaiter_003E5__2.IsCanceled)
			{
				return false;
			}
			_003Cawaiter_003E5__2 = null;
			goto IL_0114;
			IL_0114:
			if (CS_0024_003C_003E8__locals4.Count < preloadCount && !cancellationToken.IsCancellationRequested)
			{
				int num2 = preloadCount - CS_0024_003C_003E8__locals4.Count;
				if (num2 > 0)
				{
					int num3 = Math.Min(num2, threshold);
					IObservable<Unit>[] array = new IObservable<Unit>[num3];
					for (int i = 0; i < num3; i++)
					{
						IObservable<T> source = CS_0024_003C_003E8__locals4.CreateInstanceAsync();
						array[i] = source.ForEachAsync((T x) =>
						{
							CS_0024_003C_003E8__locals4.Return(x);
						});
					}
					_003Cawaiter_003E5__2 = Observable.WhenAll(array).ToYieldInstruction(throwOnError: false, cancellationToken);
					goto IL_00b2;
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

	protected abstract IObservable<T> CreateInstanceAsync();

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

	public IObservable<T> RentAsync()
	{
		if (isDisposed)
		{
			throw new ObjectDisposedException("ObjectPool was already disposed.");
		}
		if (q == null)
		{
			q = new Queue<T>();
		}
		if (q.Count > 0)
		{
			T val = q.Dequeue();
			OnBeforeRent(val);
			return Observable.Return(val);
		}
		return CreateInstanceAsync().Do((T x) =>
		{
			OnBeforeRent(x);
		});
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

	public IObservable<Unit> PreloadAsync(int preloadCount, int threshold)
	{
		if (q == null)
		{
			q = new Queue<T>(preloadCount);
		}
		return Observable.FromMicroCoroutine((IObserver<Unit> observer, CancellationToken cancel) => PreloadCore(preloadCount, threshold, observer, cancel));
	}

	[IteratorStateMachine(typeof(AsyncObjectPool<>._003CPreloadCore_003Ed__16))]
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
