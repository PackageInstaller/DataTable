using System;
using System.Runtime.CompilerServices;

namespace UniRx.Operators;

internal class StartObservable<T> : OperatorObservableBase<T>
{
	private class StartObserver : OperatorObserverBase<T, T>
	{
		private readonly StartObservable<T> parent;

		public StartObserver(StartObservable<T> parent, IObserver<T> observer, IDisposable cancel)
			: base(observer, cancel)
		{
			this.parent = parent;
		}

		public void Run()
		{
			T value = default;
			try
			{
				if (parent.function != null)
				{
					value = parent.function();
				}
				else
				{
					parent.action();
				}
			}
			catch (Exception error)
			{
				try
				{
					observer.OnError(error);
					return;
				}
				finally
				{
					Dispose();
				}
			}
			OnNext(value);
			try
			{
				observer.OnCompleted();
			}
			finally
			{
				Dispose();
			}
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

	private readonly Action action;

	private readonly Func<T> function;

	private readonly IScheduler scheduler;

	private readonly TimeSpan? startAfter;

	public StartObservable(Func<T> function, TimeSpan? startAfter, IScheduler scheduler)
		: base(scheduler == Scheduler.CurrentThread)
	{
		this.function = function;
		this.startAfter = startAfter;
		this.scheduler = scheduler;
	}

	public StartObservable(Action action, TimeSpan? startAfter, IScheduler scheduler)
		: base(scheduler == Scheduler.CurrentThread)
	{
		this.action = action;
		this.startAfter = startAfter;
		this.scheduler = scheduler;
	}

	protected override IDisposable SubscribeCore(IObserver<T> observer, IDisposable cancel)
	{
		if (startAfter.HasValue)
		{
			return scheduler.Schedule(startAfter.Value, new StartObserver(this, observer, cancel).Run);
		}
		return scheduler.Schedule(new StartObserver(this, observer, cancel).Run);
	}
}
