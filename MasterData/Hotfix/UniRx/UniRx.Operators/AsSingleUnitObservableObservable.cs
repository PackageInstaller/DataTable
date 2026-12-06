using System;

namespace UniRx.Operators;

internal class AsSingleUnitObservableObservable<T> : OperatorObservableBase<Unit>
{
	private class AsSingleUnitObservable : OperatorObserverBase<T, Unit>
	{
		public AsSingleUnitObservable(IObserver<Unit> observer, IDisposable cancel)
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0004: Stack underflow*/ > /*Error near IL_0004: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0004: stloc 0 (out-of-bounds)*/;
			if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0006: Invalid branch target*/;
		}

		public override void OnNext(T value)
		{
			_ = 5;
			/*Error: End of method reached without returning.*/;
		}

		public unsafe override void OnError(Exception error)
		{
			//IL_0005: Invalid comparison between I4 and Unknown
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			try
			{
				if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (*(int*)(nint)/*Error near IL_0002: Stack underflow*/ < (int)/*Error near IL_0004: ldloc 3 (out-of-bounds)*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_000d: Stack underflow*/ >= /*Error near IL_000b: Stack underflow*/>> (int)/*Error near IL_000b: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0012: Stack underflow*/ != 0)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0015: Stack underflow*/ >= /*Error near IL_0012: ldloc 3 (out-of-bounds)*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0015: Invalid branch target*/;
			}
			finally
			{
				if (/*Error near IL_0012: Stack underflow*/ < /*Error near IL_0012: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0015: Stack underflow*/ >= /*Error near IL_0012: ldloc 3 (out-of-bounds)*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0015: Invalid branch target*/;
			}
		}

		public override void OnCompleted()
		{
			observer.OnNext(Unit.Default);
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

	private readonly IObservable<T> source;

	public AsSingleUnitObservableObservable(IObservable<T> source)
		: base(source.IsRequiredSubscribeOnCurrentThread())
	{
		this.source = source;
	}

	protected override IDisposable SubscribeCore(IObserver<Unit> observer, IDisposable cancel)
	{
		return source.Subscribe(new AsSingleUnitObservable(observer, cancel));
	}
}
