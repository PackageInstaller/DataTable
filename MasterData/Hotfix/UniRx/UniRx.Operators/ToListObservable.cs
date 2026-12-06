using System;
using System.Collections.Generic;

namespace UniRx.Operators;

internal class ToListObservable<TSource> : OperatorObservableBase<IList<TSource>>
{
	private class ToList(IObserver<IList<TSource>> observer, IDisposable cancel) : OperatorObserverBase<TSource, IList<TSource>>(observer, cancel)
	{
		private readonly List<TSource> list = new List<TSource>();

		public override void OnNext(TSource value)
		{
			try
			{
				list.Add(value);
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
			observer.OnNext(list);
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

	private readonly IObservable<TSource> source;

	public ToListObservable(IObservable<TSource> source)
		: base(source.IsRequiredSubscribeOnCurrentThread())
	{
		this.source = source;
	}

	protected override IDisposable SubscribeCore(IObserver<IList<TSource>> observer, IDisposable cancel)
	{
		return source.Subscribe(new ToList(observer, cancel));
	}
}
