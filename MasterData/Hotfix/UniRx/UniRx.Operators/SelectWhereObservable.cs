using System;

namespace UniRx.Operators;

internal class SelectWhereObservable<T, TR> : OperatorObservableBase<TR>
{
	private class SelectWhere : OperatorObserverBase<T, TR>
	{
		private readonly SelectWhereObservable<T, TR> parent;

		public SelectWhere(SelectWhereObservable<T, TR> parent, IObserver<TR> observer, IDisposable cancel)
			: base(observer, cancel)
		{
			this.parent = parent;
		}

		public override void OnNext(T value)
		{
			TR val = default;
			try
			{
				val = parent.selector(value);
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
			bool flag = false;
			try
			{
				flag = parent.predicate(val);
			}
			catch (Exception error2)
			{
				try
				{
					observer.OnError(error2);
					return;
				}
				finally
				{
					Dispose();
				}
			}
			if (flag)
			{
				observer.OnNext(val);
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

	private readonly IObservable<T> source;

	private readonly Func<T, TR> selector;

	private readonly Func<TR, bool> predicate;

	public SelectWhereObservable(IObservable<T> source, Func<T, TR> selector, Func<TR, bool> predicate)
		: base(source.IsRequiredSubscribeOnCurrentThread())
	{
		this.source = source;
		this.selector = selector;
		this.predicate = predicate;
	}

	protected override IDisposable SubscribeCore(IObserver<TR> observer, IDisposable cancel)
	{
		return source.Subscribe(new SelectWhere(this, observer, cancel));
	}
}
