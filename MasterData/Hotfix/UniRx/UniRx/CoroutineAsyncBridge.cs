using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace UniRx;

public class CoroutineAsyncBridge : INotifyCompletion
{
	[CompilerGenerated]
	private sealed class _003CRun_003Ed__7<T> : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public T target;

		public CoroutineAsyncBridge _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: stloc 0 (out-of-bounds)*/;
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
				/*Error near IL_0002: stloc 0 (out-of-bounds)*/;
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
		public _003CRun_003Ed__7(int _003C_003E1__state)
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
			CoroutineAsyncBridge coroutineAsyncBridge = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003C_003E2__current = target;
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				coroutineAsyncBridge.IsCompleted = true;
				coroutineAsyncBridge.continuation();
				return false;
			}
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

	private Action continuation;

	public bool IsCompleted { get; private set; }

	private CoroutineAsyncBridge()
	{
		IsCompleted = false;
	}

	public static CoroutineAsyncBridge Start<T>(T awaitTarget)
	{
		CoroutineAsyncBridge coroutineAsyncBridge = new CoroutineAsyncBridge();
		MainThreadDispatcher.StartCoroutine(coroutineAsyncBridge.Run(awaitTarget));
		return coroutineAsyncBridge;
	}

	[IteratorStateMachine(typeof(_003CRun_003Ed__7<>))]
	private IEnumerator Run<T>(T target)
	{
		//yield-return decompiler failed: Could not find currentField
		return new _003CRun_003Ed__7<T>(0)
		{
			_003C_003E4__this = this,
			target = target
		};
	}

	public void OnCompleted(Action continuation)
	{
		this.continuation = continuation;
	}

	public void GetResult()
	{
		if (!IsCompleted)
		{
			throw new InvalidOperationException("coroutine not yet completed");
		}
	}
}
public class CoroutineAsyncBridge<T> : INotifyCompletion
{
	[CompilerGenerated]
	private sealed class _003CRun_003Ed__8 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public T target;

		public CoroutineAsyncBridge<T> _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0003: Invalid comparison between Unknown and F8
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((double)/*Error near IL_0005: Stack underflow*/ <= (double)/*Error near IL_0003: Stack underflow*/)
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
				//IL_0003: Invalid comparison between Unknown and F8
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((double)/*Error near IL_0005: Stack underflow*/ <= (double)/*Error near IL_0003: Stack underflow*/)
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
		public _003CRun_003Ed__8(int _003C_003E1__state)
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
			CoroutineAsyncBridge<T> coroutineAsyncBridge = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003C_003E2__current = target;
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				coroutineAsyncBridge.IsCompleted = true;
				coroutineAsyncBridge.continuation();
				return false;
			}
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

	private readonly T result;

	private Action continuation;

	public bool IsCompleted { get; private set; }

	private CoroutineAsyncBridge(T result)
	{
		IsCompleted = false;
		this.result = result;
	}

	public static CoroutineAsyncBridge<T> Start(T awaitTarget)
	{
		CoroutineAsyncBridge<T> coroutineAsyncBridge = new CoroutineAsyncBridge<T>(awaitTarget);
		MainThreadDispatcher.StartCoroutine(coroutineAsyncBridge.Run(awaitTarget));
		return coroutineAsyncBridge;
	}

	[IteratorStateMachine(typeof(CoroutineAsyncBridge<>._003CRun_003Ed__8))]
	private IEnumerator Run(T target)
	{
		//yield-return decompiler failed: Could not find currentField
		return new _003CRun_003Ed__8(0)
		{
			_003C_003E4__this = this,
			target = target
		};
	}

	public void OnCompleted(Action continuation)
	{
		this.continuation = continuation;
	}

	public T GetResult()
	{
		if (!IsCompleted)
		{
			throw new InvalidOperationException("coroutine not yet completed");
		}
		return result;
	}
}
