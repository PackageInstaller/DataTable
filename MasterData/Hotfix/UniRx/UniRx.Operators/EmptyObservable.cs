using System;
using System.Runtime.CompilerServices;

namespace UniRx.Operators;

internal class EmptyObservable<T> : OperatorObservableBase<T>
{
	private class Empty : OperatorObserverBase<T, T>
	{
		public Empty(IObserver<T> observer, IDisposable cancel)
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

	private readonly IScheduler scheduler;

	public EmptyObservable(IScheduler scheduler)
		: base(false)
	{
		this.scheduler = scheduler;
	}

	protected override IDisposable SubscribeCore(IObserver<T> observer, IDisposable cancel)
	{
		observer = new Empty(observer, cancel);
		if (scheduler == Scheduler.Immediate)
		{
			observer.OnCompleted();
			return Disposable.Empty;
		}
		return scheduler.Schedule(observer.OnCompleted);
	}
}
