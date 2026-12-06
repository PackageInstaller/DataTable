using System;

namespace UniRx.Operators;

internal class AsUnitObservableObservable<T> : OperatorObservableBase<Unit>
{
	private class AsUnitObservable : OperatorObserverBase<T, Unit>
	{
		public AsUnitObservable(IObserver<Unit> observer, IDisposable cancel)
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
			observer.OnNext(Unit.Default);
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

	public AsUnitObservableObservable(IObservable<T> source)
		: base(source.IsRequiredSubscribeOnCurrentThread())
	{
		this.source = source;
	}

	protected override IDisposable SubscribeCore(IObserver<Unit> observer, IDisposable cancel)
	{
		return source.Subscribe(new AsUnitObservable(observer, cancel));
	}
}
