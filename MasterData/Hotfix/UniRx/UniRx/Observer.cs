using System;
using System.Runtime.CompilerServices;
using System.Threading;
using UniRx.Operators;

namespace UniRx;

public static class Observer
{
	private class AnonymousObserver<T> : IObserver<T>
	{
		private readonly Action<T> onNext;

		private readonly Action<Exception> onError;

		private readonly Action onCompleted;

		private int isStopped;

		public AnonymousObserver(Action<T> onNext, Action<Exception> onError, Action onCompleted)
		{
			this.onNext = onNext;
			this.onError = onError;
			this.onCompleted = onCompleted;
		}

		public void OnNext(T value)
		{
			if (isStopped == 0)
			{
				onNext(value);
			}
		}

		public void OnError(Exception error)
		{
			if (Interlocked.Increment(ref isStopped) == 1)
			{
				onError(error);
			}
		}

		public void OnCompleted()
		{
			if (Interlocked.Increment(ref isStopped) == 1)
			{
				onCompleted();
			}
		}
	}

	private class EmptyOnNextAnonymousObserver<T> : IObserver<T>
	{
		private readonly Action<Exception> onError;

		private readonly Action onCompleted;

		private int isStopped;

		public EmptyOnNextAnonymousObserver(Action<Exception> onError, Action onCompleted)
		{
			this.onError = onError;
			this.onCompleted = onCompleted;
		}

		public void OnNext(T value)
		{
			_ = 5;
			/*Error: End of method reached without returning.*/;
		}

		public void OnError(Exception error)
		{
			if (Interlocked.Increment(ref isStopped) == 1)
			{
				onError(error);
			}
		}

		public void OnCompleted()
		{
			if (Interlocked.Increment(ref isStopped) == 1)
			{
				onCompleted();
			}
		}
	}

	private class Subscribe<T> : IObserver<T>
	{
		private readonly Action<T> onNext;

		private readonly Action<Exception> onError;

		private readonly Action onCompleted;

		private int isStopped;

		public Subscribe(Action<T> onNext, Action<Exception> onError, Action onCompleted)
		{
			this.onNext = onNext;
			this.onError = onError;
			this.onCompleted = onCompleted;
		}

		public void OnNext(T value)
		{
			if (isStopped == 0)
			{
				onNext(value);
			}
		}

		public void OnError(Exception error)
		{
			if (Interlocked.Increment(ref isStopped) == 1)
			{
				onError(error);
			}
		}

		public void OnCompleted()
		{
			if (Interlocked.Increment(ref isStopped) == 1)
			{
				onCompleted();
			}
		}
	}

	private class Subscribe_<T> : IObserver<T>
	{
		private readonly Action<Exception> onError;

		private readonly Action onCompleted;

		private int isStopped;

		public Subscribe_(Action<Exception> onError, Action onCompleted)
		{
			this.onError = onError;
			this.onCompleted = onCompleted;
		}

		public void OnNext(T value)
		{
			_ = 5;
			/*Error: End of method reached without returning.*/;
		}

		public void OnError(Exception error)
		{
			if (Interlocked.Increment(ref isStopped) == 1)
			{
				onError(error);
			}
		}

		public void OnCompleted()
		{
			if (Interlocked.Increment(ref isStopped) == 1)
			{
				onCompleted();
			}
		}
	}

	private class Subscribe<T, TState> : IObserver<T>
	{
		private readonly TState state;

		private readonly Action<T, TState> onNext;

		private readonly Action<Exception, TState> onError;

		private readonly Action<TState> onCompleted;

		private int isStopped;

		public Subscribe(TState state, Action<T, TState> onNext, Action<Exception, TState> onError, Action<TState> onCompleted)
		{
			this.state = state;
			this.onNext = onNext;
			this.onError = onError;
			this.onCompleted = onCompleted;
		}

		public void OnNext(T value)
		{
			if (isStopped == 0)
			{
				onNext(value, state);
			}
		}

		public void OnError(Exception error)
		{
			if (Interlocked.Increment(ref isStopped) == 1)
			{
				onError(error, state);
			}
		}

		public void OnCompleted()
		{
			if (Interlocked.Increment(ref isStopped) == 1)
			{
				onCompleted(state);
			}
		}
	}

	private class Subscribe<T, TState1, TState2> : IObserver<T>
	{
		private readonly TState1 state1;

		private readonly TState2 state2;

		private readonly Action<T, TState1, TState2> onNext;

		private readonly Action<Exception, TState1, TState2> onError;

		private readonly Action<TState1, TState2> onCompleted;

		private int isStopped;

		public Subscribe(TState1 state1, TState2 state2, Action<T, TState1, TState2> onNext, Action<Exception, TState1, TState2> onError, Action<TState1, TState2> onCompleted)
		{
			this.state1 = state1;
			this.state2 = state2;
			this.onNext = onNext;
			this.onError = onError;
			this.onCompleted = onCompleted;
		}

		public void OnNext(T value)
		{
			if (isStopped == 0)
			{
				onNext(value, state1, state2);
			}
		}

		public void OnError(Exception error)
		{
			if (Interlocked.Increment(ref isStopped) == 1)
			{
				onError(error, state1, state2);
			}
		}

		public void OnCompleted()
		{
			if (Interlocked.Increment(ref isStopped) == 1)
			{
				onCompleted(state1, state2);
			}
		}
	}

	private class Subscribe<T, TState1, TState2, TState3> : IObserver<T>
	{
		private readonly TState1 state1;

		private readonly TState2 state2;

		private readonly TState3 state3;

		private readonly Action<T, TState1, TState2, TState3> onNext;

		private readonly Action<Exception, TState1, TState2, TState3> onError;

		private readonly Action<TState1, TState2, TState3> onCompleted;

		private int isStopped;

		public Subscribe(TState1 state1, TState2 state2, TState3 state3, Action<T, TState1, TState2, TState3> onNext, Action<Exception, TState1, TState2, TState3> onError, Action<TState1, TState2, TState3> onCompleted)
		{
			this.state1 = state1;
			this.state2 = state2;
			this.state3 = state3;
			this.onNext = onNext;
			this.onError = onError;
			this.onCompleted = onCompleted;
		}

		public void OnNext(T value)
		{
			if (isStopped == 0)
			{
				onNext(value, state1, state2, state3);
			}
		}

		public void OnError(Exception error)
		{
			if (Interlocked.Increment(ref isStopped) == 1)
			{
				onError(error, state1, state2, state3);
			}
		}

		public void OnCompleted()
		{
			if (Interlocked.Increment(ref isStopped) == 1)
			{
				onCompleted(state1, state2, state3);
			}
		}
	}

	private class AutoDetachObserver<T> : OperatorObserverBase<T, T>
	{
		public AutoDetachObserver(IObserver<T> observer, IDisposable cancel)
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0004: Stack underflow*/ > /*Error near IL_0004: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ == /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0006: Invalid branch target*/;
		}

		public override void OnNext(T value)
		{
			//IL_0007: Invalid comparison between Unknown and I4
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Invalid comparison between Unknown and Obj
			//IL_0016: Invalid comparison between Unknown and Obj
			try
			{
				if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0009: Stack underflow*/ != 842738504)
				{
					/*Error: Invalid branch target*/;
				}
				if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)(/*Error near IL_000a: Stack underflow*/ / /*Error near IL_000a: Stack underflow*/)) >= System.Runtime.CompilerServices.Unsafe.As<@null, UIntPtr>(ref null))
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_000d: Invalid branch target*/;
			}
			catch (object obj)
			{
				if (uint.MaxValue != 0)
				{
					/*Error: Invalid branch target*/;
				}
				if (System.Runtime.CompilerServices.Unsafe.As<_003F, UIntPtr>(ref /*Error near IL_0017: Stack underflow*/) <= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj))
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0017: Unknown opcode: 0xCA*/;
			}
		}

		public override void OnError(Exception error)
		{
			try
			{
				observer.OnError(error);
			}
			finally
			{
				Dispose();
			}
		}

		public override void OnCompleted()
		{
			try
			{
				observer.OnCompleted();
			}
			finally
			{
				Dispose();
			}
		}
	}

	internal static IObserver<T> CreateSubscribeObserver<T>(Action<T> onNext, Action<Exception> onError, Action onCompleted)
	{
		if (onNext == Stubs<T>.Ignore)
		{
			return new Subscribe_<T>(onError, onCompleted);
		}
		return new Subscribe<T>(onNext, onError, onCompleted);
	}

	internal static IObserver<T> CreateSubscribeWithStateObserver<T, TState>(TState state, Action<T, TState> onNext, Action<Exception, TState> onError, Action<TState> onCompleted)
	{
		return new Subscribe<T, TState>(state, onNext, onError, onCompleted);
	}

	internal static IObserver<T> CreateSubscribeWithState2Observer<T, TState1, TState2>(TState1 state1, TState2 state2, Action<T, TState1, TState2> onNext, Action<Exception, TState1, TState2> onError, Action<TState1, TState2> onCompleted)
	{
		return new Subscribe<T, TState1, TState2>(state1, state2, onNext, onError, onCompleted);
	}

	internal static IObserver<T> CreateSubscribeWithState3Observer<T, TState1, TState2, TState3>(TState1 state1, TState2 state2, TState3 state3, Action<T, TState1, TState2, TState3> onNext, Action<Exception, TState1, TState2, TState3> onError, Action<TState1, TState2, TState3> onCompleted)
	{
		return new Subscribe<T, TState1, TState2, TState3>(state1, state2, state3, onNext, onError, onCompleted);
	}

	public static IObserver<T> Create<T>(Action<T> onNext)
	{
		return Create(onNext, Stubs.Throw, Stubs.Nop);
	}

	public static IObserver<T> Create<T>(Action<T> onNext, Action<Exception> onError)
	{
		return Create(onNext, onError, Stubs.Nop);
	}

	public static IObserver<T> Create<T>(Action<T> onNext, Action onCompleted)
	{
		return Create(onNext, Stubs.Throw, onCompleted);
	}

	public static IObserver<T> Create<T>(Action<T> onNext, Action<Exception> onError, Action onCompleted)
	{
		if (onNext == Stubs<T>.Ignore)
		{
			return new EmptyOnNextAnonymousObserver<T>(onError, onCompleted);
		}
		return new AnonymousObserver<T>(onNext, onError, onCompleted);
	}

	public static IObserver<T> CreateAutoDetachObserver<T>(IObserver<T> observer, IDisposable disposable)
	{
		return new AutoDetachObserver<T>(observer, disposable);
	}
}
