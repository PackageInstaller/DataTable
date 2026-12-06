using System;

namespace UniRx.Operators;

internal class ForEachAsyncObservable<T> : OperatorObservableBase<Unit>
{
	private class ForEachAsync : OperatorObserverBase<T, Unit>
	{
		private readonly ForEachAsyncObservable<T> parent;

		public ForEachAsync(ForEachAsyncObservable<T> parent, IObserver<Unit> observer, IDisposable cancel)
			: base(observer, cancel)
		{
			this.parent = parent;
		}

		public override void OnNext(T value)
		{
			try
			{
				parent.onNext(value);
			}
			catch (Exception error)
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

	private class ForEachAsync_ : OperatorObserverBase<T, Unit>
	{
		private readonly ForEachAsyncObservable<T> parent;

		private int index;

		public ForEachAsync_(ForEachAsyncObservable<T> parent, IObserver<Unit> observer, IDisposable cancel)
			: base(observer, cancel)
		{
			this.parent = parent;
		}

		public override void OnNext(T value)
		{
			try
			{
				parent.onNextWithIndex(value, index++);
			}
			catch (Exception error)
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

	private readonly Action<T> onNext;

	private readonly Action<T, int> onNextWithIndex;

	public ForEachAsyncObservable(IObservable<T> source, Action<T> onNext)
		: base(source.IsRequiredSubscribeOnCurrentThread())
	{
		this.source = source;
		this.onNext = onNext;
	}

	public ForEachAsyncObservable(IObservable<T> source, Action<T, int> onNext)
		: base(source.IsRequiredSubscribeOnCurrentThread())
	{
		this.source = source;
		onNextWithIndex = onNext;
	}

	protected override IDisposable SubscribeCore(IObserver<Unit> observer, IDisposable cancel)
	{
		if (onNext != null)
		{
			return source.Subscribe(new ForEachAsync(this, observer, cancel));
		}
		return source.Subscribe(new ForEachAsync_(this, observer, cancel));
	}
}
