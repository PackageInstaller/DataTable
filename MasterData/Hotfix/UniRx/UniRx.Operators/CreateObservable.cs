using System;

namespace UniRx.Operators;

internal class CreateObservable<T> : OperatorObservableBase<T>
{
	private class Create : OperatorObserverBase<T, T>
	{
		public Create(IObserver<T> observer, IDisposable cancel)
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
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0x24*/;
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

	private readonly Func<IObserver<T>, IDisposable> subscribe;

	public CreateObservable(Func<IObserver<T>, IDisposable> subscribe)
		: base(true)
	{
		this.subscribe = subscribe;
	}

	public CreateObservable(Func<IObserver<T>, IDisposable> subscribe, bool isRequiredSubscribeOnCurrentThread)
		: base(isRequiredSubscribeOnCurrentThread)
	{
		this.subscribe = subscribe;
	}

	protected override IDisposable SubscribeCore(IObserver<T> observer, IDisposable cancel)
	{
		observer = new Create(observer, cancel);
		return subscribe(observer) ?? Disposable.Empty;
	}
}
internal class CreateObservable<T, TState> : OperatorObservableBase<T>
{
	private class Create : OperatorObserverBase<T, T>
	{
		public Create(IObserver<T> observer, IDisposable cancel)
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
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0x24*/;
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

	private readonly TState state;

	private readonly Func<TState, IObserver<T>, IDisposable> subscribe;

	public CreateObservable(TState state, Func<TState, IObserver<T>, IDisposable> subscribe)
		: base(true)
	{
		this.state = state;
		this.subscribe = subscribe;
	}

	public CreateObservable(TState state, Func<TState, IObserver<T>, IDisposable> subscribe, bool isRequiredSubscribeOnCurrentThread)
		: base(isRequiredSubscribeOnCurrentThread)
	{
		this.state = state;
		this.subscribe = subscribe;
	}

	protected override IDisposable SubscribeCore(IObserver<T> observer, IDisposable cancel)
	{
		observer = new Create(observer, cancel);
		return subscribe(state, observer) ?? Disposable.Empty;
	}
}
