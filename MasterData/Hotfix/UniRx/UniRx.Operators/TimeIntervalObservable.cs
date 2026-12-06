using System;

namespace UniRx.Operators;

internal class TimeIntervalObservable<T> : OperatorObservableBase<TimeInterval<T>>
{
	private class TimeInterval : OperatorObserverBase<T, TimeInterval<T>>
	{
		private readonly TimeIntervalObservable<T> parent;

		private DateTimeOffset lastTime;

		public TimeInterval(TimeIntervalObservable<T> parent, IObserver<TimeInterval<T>> observer, IDisposable cancel)
			: base(observer, cancel)
		{
			this.parent = parent;
			lastTime = parent.scheduler.Now;
		}

		public override void OnNext(T value)
		{
			DateTimeOffset now = parent.scheduler.Now;
			TimeSpan interval = now.Subtract(lastTime);
			lastTime = now;
			observer.OnNext(new TimeInterval<T>(value, interval));
		}

		public unsafe override void OnError(Exception error)
		{
			//IL_0005: Invalid comparison between Unknown and I4
			try
			{
				if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0007: Stack underflow*/ != checked((ushort)(*unchecked((int*)(nint)/*Error near IL_0002: Stack underflow*/))))
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_000c: Stack underflow*/ == 0)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_000e: Stack underflow*/ < /*Error near IL_000e: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_000e: Unknown opcode: 0xE8*/;
			}
			finally
			{
				if (/*Error near IL_0012: Stack underflow*/ < /*Error near IL_0012: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0012: Unknown opcode: 0xB2*/;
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
				/*Error near IL_0011: Unknown opcode: 0xBE*/;
			}
		}
	}

	private readonly IObservable<T> source;

	private readonly IScheduler scheduler;

	public TimeIntervalObservable(IObservable<T> source, IScheduler scheduler)
		: base(scheduler == Scheduler.CurrentThread || source.IsRequiredSubscribeOnCurrentThread())
	{
		this.source = source;
		this.scheduler = scheduler;
	}

	protected override IDisposable SubscribeCore(IObserver<TimeInterval<T>> observer, IDisposable cancel)
	{
		return source.Subscribe(new TimeInterval(this, observer, cancel));
	}
}
