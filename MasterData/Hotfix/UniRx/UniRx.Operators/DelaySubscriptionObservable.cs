using System;

namespace UniRx.Operators;

internal class DelaySubscriptionObservable<T> : OperatorObservableBase<T>
{
	private readonly IObservable<T> source;

	private readonly IScheduler scheduler;

	private readonly TimeSpan? dueTimeT;

	private readonly DateTimeOffset? dueTimeD;

	public DelaySubscriptionObservable(IObservable<T> source, TimeSpan dueTime, IScheduler scheduler)
		: base(scheduler == Scheduler.CurrentThread || source.IsRequiredSubscribeOnCurrentThread())
	{
		this.source = source;
		this.scheduler = scheduler;
		dueTimeT = dueTime;
	}

	public DelaySubscriptionObservable(IObservable<T> source, DateTimeOffset dueTime, IScheduler scheduler)
		: base(scheduler == Scheduler.CurrentThread || source.IsRequiredSubscribeOnCurrentThread())
	{
		this.source = source;
		this.scheduler = scheduler;
		dueTimeD = dueTime;
	}

	protected override IDisposable SubscribeCore(IObserver<T> observer, IDisposable cancel)
	{
		if (dueTimeT.HasValue)
		{
			MultipleAssignmentDisposable d = new MultipleAssignmentDisposable();
			TimeSpan dueTime = Scheduler.Normalize(dueTimeT.Value);
			d.Disposable = scheduler.Schedule(dueTime, () =>
			{
				d.Disposable = source.Subscribe(observer);
			});
			return d;
		}
		MultipleAssignmentDisposable d2 = new MultipleAssignmentDisposable();
		d2.Disposable = scheduler.Schedule(dueTimeD.Value, () =>
		{
			d2.Disposable = source.Subscribe(observer);
		});
		return d2;
	}
}
