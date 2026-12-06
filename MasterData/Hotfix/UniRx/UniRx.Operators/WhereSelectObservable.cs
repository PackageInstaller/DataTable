using System;

namespace UniRx.Operators;

internal class WhereSelectObservable<T, TR> : OperatorObservableBase<TR>
{
	private class WhereSelect : OperatorObserverBase<T, TR>
	{
		private readonly WhereSelectObservable<T, TR> parent;

		public WhereSelect(WhereSelectObservable<T, TR> parent, IObserver<TR> observer, IDisposable cancel)
			: base(observer, cancel)
		{
			this.parent = parent;
		}

		public override void OnNext(T value)
		{
			bool flag = false;
			try
			{
				flag = parent.predicate(value);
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
			if (!flag)
			{
				return;
			}
			TR val = default;
			try
			{
				val = parent.selector(value);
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
			observer.OnNext(val);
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

	private readonly Func<T, bool> predicate;

	private readonly Func<T, TR> selector;

	public WhereSelectObservable(IObservable<T> source, Func<T, bool> predicate, Func<T, TR> selector)
		: base(source.IsRequiredSubscribeOnCurrentThread())
	{
		this.source = source;
		this.predicate = predicate;
		this.selector = selector;
	}

	protected override IDisposable SubscribeCore(IObserver<TR> observer, IDisposable cancel)
	{
		return source.Subscribe(new WhereSelect(this, observer, cancel));
	}
}
