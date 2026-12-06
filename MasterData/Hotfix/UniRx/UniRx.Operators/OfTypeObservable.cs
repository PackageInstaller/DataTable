using System;

namespace UniRx.Operators;

internal class OfTypeObservable<TSource, TResult> : OperatorObservableBase<TResult>
{
	private class OfType : OperatorObserverBase<TSource, TResult>
	{
		public OfType(IObserver<TResult> observer, IDisposable cancel)
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0004: Stack underflow*/ > /*Error near IL_0004: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0009: Stack underflow*/ <= /*Error near IL_0009: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		public override void OnNext(TSource value)
		{
			if (value is TResult value2)
			{
				observer.OnNext(value2);
			}
		}

		public unsafe override void OnError(Exception error)
		{
			try
			{
				if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = *(int*)(nint)/*Error near IL_0002: Stack underflow*/;
				if (/*Error near IL_000a: Stack underflow*/ < /*Error near IL_000a: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_000a: Unknown opcode: 0xE1*/;
			}
			finally
			{
				if (/*Error near IL_0012: Stack underflow*/ < /*Error near IL_0012: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = -382193612;
				_ = 6;
				/*Error: End of method reached without returning.*/;
			}
		}

		public override void OnCompleted()
		{
			try
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0x24*/;
			}
			finally
			{
				if (/*Error near IL_0011: Stack underflow*/ < /*Error near IL_0011: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0013: Stack underflow*/ == 0)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0014: Stack underflow*/ == 0)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0015: Stack underflow*/ < /*Error near IL_0015: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0015: Unknown opcode: 0xEA*/;
			}
		}
	}

	private readonly IObservable<TSource> source;

	public OfTypeObservable(IObservable<TSource> source)
		: base(source.IsRequiredSubscribeOnCurrentThread())
	{
		this.source = source;
	}

	protected override IDisposable SubscribeCore(IObserver<TResult> observer, IDisposable cancel)
	{
		return source.Subscribe(new OfType(observer, cancel));
	}
}
