using System;

namespace UniRx.Operators;

internal class FirstObservable<T> : OperatorObservableBase<T>
{
	private class First : OperatorObserverBase<T, T>
	{
		private readonly FirstObservable<T> parent;

		private bool notPublished;

		public First(FirstObservable<T> parent, IObserver<T> observer, IDisposable cancel)
			: base(observer, cancel)
		{
			this.parent = parent;
			notPublished = true;
		}

		public override void OnNext(T value)
		{
			if (notPublished)
			{
				notPublished = false;
				observer.OnNext(value);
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
			if (parent.useDefault)
			{
				if (notPublished)
				{
					observer.OnNext(default);
				}
				try
				{
					observer.OnCompleted();
					return;
				}
				finally
				{
					Dispose();
				}
			}
			if (notPublished)
			{
				try
				{
					observer.OnError(new InvalidOperationException("sequence is empty"));
					return;
				}
				finally
				{
					Dispose();
				}
			}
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

	private class First_ : OperatorObserverBase<T, T>
	{
		private readonly FirstObservable<T> parent;

		private bool notPublished;

		public First_(FirstObservable<T> parent, IObserver<T> observer, IDisposable cancel)
			: base(observer, cancel)
		{
			this.parent = parent;
			notPublished = true;
		}

		public override void OnNext(T value)
		{
			if (!notPublished)
			{
				return;
			}
			bool flag;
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
			if (flag)
			{
				notPublished = false;
				observer.OnNext(value);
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
			if (parent.useDefault)
			{
				if (notPublished)
				{
					observer.OnNext(default);
				}
				try
				{
					observer.OnCompleted();
					return;
				}
				finally
				{
					Dispose();
				}
			}
			if (notPublished)
			{
				try
				{
					observer.OnError(new InvalidOperationException("sequence is empty"));
					return;
				}
				finally
				{
					Dispose();
				}
			}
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

	private readonly IObservable<T> source;

	private readonly bool useDefault;

	private readonly Func<T, bool> predicate;

	public FirstObservable(IObservable<T> source, bool useDefault)
		: base(source.IsRequiredSubscribeOnCurrentThread())
	{
		this.source = source;
		this.useDefault = useDefault;
	}

	public FirstObservable(IObservable<T> source, Func<T, bool> predicate, bool useDefault)
		: base(source.IsRequiredSubscribeOnCurrentThread())
	{
		this.source = source;
		this.predicate = predicate;
		this.useDefault = useDefault;
	}

	protected override IDisposable SubscribeCore(IObserver<T> observer, IDisposable cancel)
	{
		if (predicate == null)
		{
			return source.Subscribe(new First(this, observer, cancel));
		}
		return source.Subscribe(new First_(this, observer, cancel));
	}
}
