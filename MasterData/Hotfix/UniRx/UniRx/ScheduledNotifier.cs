using System;

namespace UniRx;

public class ScheduledNotifier<T> : IObservable<T>, IProgress<T>
{
	private readonly IScheduler scheduler;

	private readonly Subject<T> trigger = new Subject<T>();

	public ScheduledNotifier()
	{
		scheduler = Scheduler.DefaultSchedulers.ConstantTimeOperations;
	}

	public ScheduledNotifier(IScheduler scheduler)
	{
		if (scheduler == null)
		{
			throw new ArgumentNullException("scheduler");
		}
		this.scheduler = scheduler;
	}

	public void Report(T value)
	{
		scheduler.Schedule(() =>
		{
			trigger.OnNext(value);
		});
	}

	public IDisposable Report(T value, TimeSpan dueTime)
	{
		return scheduler.Schedule(dueTime, () =>
		{
			trigger.OnNext(value);
		});
	}

	public IDisposable Report(T value, DateTimeOffset dueTime)
	{
		return scheduler.Schedule(dueTime, () =>
		{
			trigger.OnNext(value);
		});
	}

	public IDisposable Subscribe(IObserver<T> observer)
	{
		if (observer == null)
		{
			throw new ArgumentNullException("observer");
		}
		return trigger.Subscribe(observer);
	}
}
