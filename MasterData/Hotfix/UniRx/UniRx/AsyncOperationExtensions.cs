using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine;

namespace UniRx;

public static class AsyncOperationExtensions
{
	[CompilerGenerated]
	private sealed class _003CAsObservableCore_003Ed__2<T> : IEnumerator<object>, IEnumerator, IDisposable where T : AsyncOperation
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public IProgress<float> reportProgress;

		public T asyncOperation;

		public IObserver<T> observer;

		public CancellationToken cancel;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*OpCode not supported: DebugBreak*/;
				if (/*Error near IL_0005: Stack underflow*/ <= /*Error near IL_0005: Stack underflow*/)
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
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*OpCode not supported: DebugBreak*/;
				if (/*Error near IL_0005: Stack underflow*/ <= /*Error near IL_0005: Stack underflow*/)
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
		public _003CAsObservableCore_003Ed__2(int _003C_003E1__state)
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
			switch (_003C_003E1__state)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				if (reportProgress != null)
				{
					goto IL_0075;
				}
				if (!asyncOperation.isDone)
				{
					_003C_003E2__current = asyncOperation;
					_003C_003E1__state = 2;
					return true;
				}
				break;
			case 1:
				_003C_003E1__state = -1;
				goto IL_0075;
			case 2:
				{
					_003C_003E1__state = -1;
					break;
				}
				IL_0075:
				if (!asyncOperation.isDone && !cancel.IsCancellationRequested)
				{
					try
					{
						reportProgress.Report(asyncOperation.progress);
					}
					catch (Exception error)
					{
						observer.OnError(error);
						return false;
					}
					_003C_003E2__current = null;
					_003C_003E1__state = 1;
					return true;
				}
				break;
			}
			if (cancel.IsCancellationRequested)
			{
				return false;
			}
			if (reportProgress != null)
			{
				try
				{
					reportProgress.Report(asyncOperation.progress);
				}
				catch (Exception error2)
				{
					observer.OnError(error2);
					return false;
				}
			}
			observer.OnNext(asyncOperation);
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

	public static IObservable<AsyncOperation> AsObservable(this AsyncOperation asyncOperation, IProgress<float> progress = null)
	{
		return Observable.FromCoroutine((IObserver<AsyncOperation> observer, CancellationToken cancellation) => AsObservableCore(asyncOperation, observer, progress, cancellation));
	}

	public static IObservable<T> AsAsyncOperationObservable<T>(this T asyncOperation, IProgress<float> progress = null) where T : AsyncOperation
	{
		return Observable.FromCoroutine((IObserver<T> observer, CancellationToken cancellation) => AsObservableCore(asyncOperation, observer, progress, cancellation));
	}

	[IteratorStateMachine(typeof(_003CAsObservableCore_003Ed__2<>))]
	private static IEnumerator AsObservableCore<T>(T asyncOperation, IObserver<T> observer, IProgress<float> reportProgress, CancellationToken cancel) where T : AsyncOperation
	{
		//yield-return decompiler failed: Could not find currentField
		return new _003CAsObservableCore_003Ed__2<T>(0)
		{
			asyncOperation = asyncOperation,
			observer = observer,
			reportProgress = reportProgress,
			cancel = cancel
		};
	}
}
