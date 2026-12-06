using System;

namespace UniRx.Operators;

internal class TakeObservable<T> : OperatorObservableBase<T>
{
	private class Take : OperatorObserverBase<T, T>
	{
		private int rest;

		public Take(TakeObservable<T> parent, IObserver<T> observer, IDisposable cancel)
			: base(observer, cancel)
		{
			rest = parent.count;
		}

		public override void OnNext(T value)
		{
			if (rest <= 0)
			{
				return;
			}
			rest--;
			observer.OnNext(value);
			if (rest == 0)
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

	private class Take_ : OperatorObserverBase<T, T>
	{
		private readonly TakeObservable<T> parent;

		private readonly object gate = new object();

		public Take_(TakeObservable<T> parent, IObserver<T> observer, IDisposable cancel)
			: base(observer, cancel)
		{
			this.parent = parent;
		}

		public IDisposable Run()
		{
			IDisposable disposable = parent.scheduler.Schedule(parent.duration, Tick);
			IDisposable disposable2 = parent.source.Subscribe(this);
			return StableCompositeDisposable.Create(disposable, disposable2);
		}

		private void Tick()
		{
			//Discarded unreachable code: IL_0009, IL_0011
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Invalid comparison between Unknown and I4
			//IL_002d: Invalid comparison between Unknown and I4
			//IL_0020->IL0020: Incompatible stack heights: 1 vs 0
			if ((int)/*Error near IL_0005: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_000a: Stack underflow*/ == 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (0 == 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0019: Stack underflow*/ > /*Error near IL_0019: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = /*Error near IL_001a: Stack underflow*/* /*Error near IL_001a: Stack underflow*/;
			if (4 == 0)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: Could not find block for branch target IL_0020*/;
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
			//Discarded unreachable code: IL_0009, IL_0011
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Invalid comparison between Unknown and I4
			//IL_002d: Invalid comparison between Unknown and I4
			//IL_0020->IL0020: Incompatible stack heights: 1 vs 0
			if ((int)/*Error near IL_0005: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_000a: Stack underflow*/ == 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (0 == 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0019: Stack underflow*/ > /*Error near IL_0019: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = /*Error near IL_001a: Stack underflow*/* /*Error near IL_001a: Stack underflow*/;
			if (4 == 0)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: Could not find block for branch target IL_0020*/;
		}
	}

	private readonly IObservable<T> source;

	private readonly int count;

	private readonly TimeSpan duration;

	internal readonly IScheduler scheduler;

	public TakeObservable(IObservable<T> source, int count)
		: base(source.IsRequiredSubscribeOnCurrentThread())
	{
		this.source = source;
		this.count = count;
	}

	public TakeObservable(IObservable<T> source, TimeSpan duration, IScheduler scheduler)
		: base(scheduler == Scheduler.CurrentThread || source.IsRequiredSubscribeOnCurrentThread())
	{
		this.source = source;
		this.duration = duration;
		this.scheduler = scheduler;
	}

	public IObservable<T> Combine(int count)
	{
		if (this.count > count)
		{
			return new TakeObservable<T>(source, count);
		}
		return this;
	}

	public IObservable<T> Combine(TimeSpan duration)
	{
		if (!(this.duration <= duration))
		{
			return new TakeObservable<T>(source, duration, scheduler);
		}
		return this;
	}

	protected override IDisposable SubscribeCore(IObserver<T> observer, IDisposable cancel)
	{
		if (scheduler == null)
		{
			return source.Subscribe(new Take(this, observer, cancel));
		}
		return new Take_(this, observer, cancel).Run();
	}
}
