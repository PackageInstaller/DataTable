using System;

namespace UniRx.Operators;

internal class TakeUntilObservable<T, TOther> : OperatorObservableBase<T>
{
	private class TakeUntil : OperatorObserverBase<T, T>
	{
		private class TakeUntilOther : IObserver<TOther>
		{
			private readonly TakeUntil sourceObserver;

			private readonly IDisposable subscription;

			public TakeUntilOther(TakeUntil sourceObserver, IDisposable subscription)
			{
				this.sourceObserver = sourceObserver;
				this.subscription = subscription;
			}

			public void OnNext(TOther value)
			{
				//Discarded unreachable code: IL_000e, IL_0016
				//IL_0047: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Could not find block for branch target IL_004a*/;
				}
				/*Error near IL_0002: Invalid field token*/;
			}

			public void OnError(Exception error)
			{
				lock (sourceObserver.gate)
				{
					try
					{
						sourceObserver.observer.OnError(error);
					}
					finally
					{
						sourceObserver.Dispose();
						subscription.Dispose();
					}
				}
			}

			public void OnCompleted()
			{
				//Discarded unreachable code: IL_000e, IL_0016
				//IL_0047: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Could not find block for branch target IL_004a*/;
				}
				/*Error near IL_0002: Invalid field token*/;
			}
		}

		private readonly TakeUntilObservable<T, TOther> parent;

		private object gate = new object();

		public TakeUntil(TakeUntilObservable<T, TOther> parent, IObserver<T> observer, IDisposable cancel)
			: base(observer, cancel)
		{
			this.parent = parent;
		}

		public IDisposable Run()
		{
			SingleAssignmentDisposable singleAssignmentDisposable = new SingleAssignmentDisposable();
			TakeUntilOther takeUntilOther = new TakeUntilOther(this, singleAssignmentDisposable);
			singleAssignmentDisposable.Disposable = parent.other.Subscribe(takeUntilOther);
			IDisposable disposable = parent.source.Subscribe(this);
			return StableCompositeDisposable.Create(singleAssignmentDisposable, disposable);
		}

		public override void OnNext(T value)
		{
			lock (gate)
			{
				observer.OnNext(value);
			}
		}

		public override void OnError(Exception error)
		{
			lock (gate)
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

		public override void OnCompleted()
		{
			lock (gate)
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
	}

	private readonly IObservable<T> source;

	private readonly IObservable<TOther> other;

	public TakeUntilObservable(IObservable<T> source, IObservable<TOther> other)
		: base(source.IsRequiredSubscribeOnCurrentThread() || other.IsRequiredSubscribeOnCurrentThread())
	{
		this.source = source;
		this.other = other;
	}

	protected override IDisposable SubscribeCore(IObserver<T> observer, IDisposable cancel)
	{
		return new TakeUntil(this, observer, cancel).Run();
	}
}
