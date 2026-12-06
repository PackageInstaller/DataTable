using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Threading;

namespace UniRx.Operators;

internal class FromMicroCoroutineObservable<T> : OperatorObservableBase<T>
{
	private class FromMicroCoroutine : OperatorObserverBase<T, T>
	{
		public FromMicroCoroutine(IObserver<T> observer, IDisposable cancel)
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

	private readonly Func<IObserver<T>, CancellationToken, IEnumerator> coroutine;

	private readonly FrameCountType frameCountType;

	public FromMicroCoroutineObservable(Func<IObserver<T>, CancellationToken, IEnumerator> coroutine, FrameCountType frameCountType)
		: base(false)
	{
		this.coroutine = coroutine;
		this.frameCountType = frameCountType;
	}

	protected override IDisposable SubscribeCore(IObserver<T> observer, IDisposable cancel)
	{
		FromMicroCoroutine arg = new FromMicroCoroutine(observer, cancel);
		CancellationDisposable cancellationDisposable = new CancellationDisposable();
		CancellationToken token = cancellationDisposable.Token;
		switch (frameCountType)
		{
		case FrameCountType.Update:
			MainThreadDispatcher.StartUpdateMicroCoroutine(coroutine(arg, token));
			break;
		case FrameCountType.FixedUpdate:
			MainThreadDispatcher.StartFixedUpdateMicroCoroutine(coroutine(arg, token));
			break;
		case FrameCountType.EndOfFrame:
			MainThreadDispatcher.StartEndOfFrameMicroCoroutine(coroutine(arg, token));
			break;
		default:
			throw new ArgumentException("Invalid FrameCountType:" + frameCountType);
		}
		return cancellationDisposable;
	}
}
