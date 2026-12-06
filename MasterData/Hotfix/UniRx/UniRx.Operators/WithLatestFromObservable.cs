using System;

namespace UniRx.Operators;

internal class WithLatestFromObservable<TLeft, TRight, TResult> : OperatorObservableBase<TResult>
{
	private class WithLatestFrom : OperatorObserverBase<TResult, TResult>
	{
		private class LeftObserver : IObserver<TLeft>
		{
			private readonly WithLatestFrom parent;

			public LeftObserver(WithLatestFrom parent)
			{
				this.parent = parent;
			}

			public void OnNext(TLeft value)
			{
				if (!parent.hasLatest)
				{
					return;
				}
				TResult val = default;
				try
				{
					val = parent.parent.selector(value, parent.latestValue);
				}
				catch (Exception error)
				{
					lock (parent.gate)
					{
						parent.OnError(error);
						return;
					}
				}
				lock (parent.gate)
				{
					parent.OnNext(val);
				}
			}

			public void OnError(Exception error)
			{
				lock (parent.gate)
				{
					parent.OnError(error);
				}
			}

			public void OnCompleted()
			{
				lock (parent.gate)
				{
					parent.OnCompleted();
				}
			}
		}

		private class RightObserver : IObserver<TRight>
		{
			private readonly WithLatestFrom parent;

			private readonly IDisposable selfSubscription;

			public RightObserver(WithLatestFrom parent, IDisposable subscription)
			{
				this.parent = parent;
				selfSubscription = subscription;
			}

			public void OnNext(TRight value)
			{
				parent.latestValue = value;
				parent.hasLatest = true;
			}

			public void OnError(Exception error)
			{
				lock (parent.gate)
				{
					parent.OnError(error);
				}
			}

			public void OnCompleted()
			{
				selfSubscription.Dispose();
			}
		}

		private readonly WithLatestFromObservable<TLeft, TRight, TResult> parent;

		private readonly object gate = new object();

		private volatile bool hasLatest;

		private TRight latestValue;

		public WithLatestFrom(WithLatestFromObservable<TLeft, TRight, TResult> parent, IObserver<TResult> observer, IDisposable cancel)
			: base(observer, cancel)
		{
			this.parent = parent;
		}

		public IDisposable Run()
		{
			IDisposable disposable = parent.left.Subscribe(new LeftObserver(this));
			SingleAssignmentDisposable singleAssignmentDisposable = new SingleAssignmentDisposable();
			singleAssignmentDisposable.Disposable = parent.right.Subscribe(new RightObserver(this, singleAssignmentDisposable));
			return StableCompositeDisposable.Create(disposable, singleAssignmentDisposable);
		}

		public override void OnNext(TResult value)
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0x24*/;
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
				/*Error near IL_0004: Unknown opcode: 0xF6*/;
			}
			finally
			{
				if (/*Error near IL_0012: Stack underflow*/ < /*Error near IL_0012: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0012: Unknown opcode: 0xF0*/;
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
				/*Error near IL_0011: Unknown opcode: 0xFC*/;
			}
		}
	}

	private readonly IObservable<TLeft> left;

	private readonly IObservable<TRight> right;

	private readonly Func<TLeft, TRight, TResult> selector;

	public WithLatestFromObservable(IObservable<TLeft> left, IObservable<TRight> right, Func<TLeft, TRight, TResult> selector)
		: base(left.IsRequiredSubscribeOnCurrentThread() || right.IsRequiredSubscribeOnCurrentThread())
	{
		this.left = left;
		this.right = right;
		this.selector = selector;
	}

	protected override IDisposable SubscribeCore(IObserver<TResult> observer, IDisposable cancel)
	{
		return new WithLatestFrom(this, observer, cancel).Run();
	}
}
