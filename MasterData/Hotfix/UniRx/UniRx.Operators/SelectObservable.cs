using System;

namespace UniRx.Operators;

internal class SelectObservable<T, TR> : OperatorObservableBase<TR>, ISelect<TR>
{
	private class Select : OperatorObserverBase<T, TR>
	{
		private readonly SelectObservable<T, TR> parent;

		public Select(SelectObservable<T, TR> parent, IObserver<TR> observer, IDisposable cancel)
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

	private class Select_ : OperatorObserverBase<T, TR>
	{
		private readonly SelectObservable<T, TR> parent;

		private int index;

		public Select_(SelectObservable<T, TR> parent, IObserver<TR> observer, IDisposable cancel)
			: base(observer, cancel)
		{
			this.parent = parent;
			index = 0;
		}

		public override void OnNext(T value)
		{
			TR val = default;
			try
			{
				val = parent.selectorWithIndex(value, index++);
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

	private readonly Func<T, TR> selector;

	private readonly Func<T, int, TR> selectorWithIndex;

	public SelectObservable(IObservable<T> source, Func<T, TR> selector)
		: base(source.IsRequiredSubscribeOnCurrentThread())
	{
		this.source = source;
		this.selector = selector;
	}

	public SelectObservable(IObservable<T> source, Func<T, int, TR> selector)
		: base(source.IsRequiredSubscribeOnCurrentThread())
	{
		this.source = source;
		selectorWithIndex = selector;
	}

	public IObservable<TR> CombinePredicate(Func<TR, bool> predicate)
	{
		if (selector != null)
		{
			return new SelectWhereObservable<T, TR>(source, selector, predicate);
		}
		return new WhereObservable<TR>(this, predicate);
	}

	protected override IDisposable SubscribeCore(IObserver<TR> observer, IDisposable cancel)
	{
		if (selector != null)
		{
			return source.Subscribe(new Select(this, observer, cancel));
		}
		return source.Subscribe(new Select_(this, observer, cancel));
	}
}
