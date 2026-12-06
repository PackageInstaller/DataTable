using System;

namespace UniRx.Operators;

internal class AggregateObservable<TSource> : OperatorObservableBase<TSource>
{
	private class Aggregate : OperatorObserverBase<TSource, TSource>
	{
		private readonly AggregateObservable<TSource> parent;

		private TSource accumulation;

		private bool seenValue;

		public Aggregate(AggregateObservable<TSource> parent, IObserver<TSource> observer, IDisposable cancel)
			: base(observer, cancel)
		{
			this.parent = parent;
			seenValue = false;
		}

		public override void OnNext(TSource value)
		{
			if (!seenValue)
			{
				seenValue = true;
				accumulation = value;
				return;
			}
			try
			{
				accumulation = parent.accumulator(accumulation, value);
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
			if (!seenValue)
			{
				throw new InvalidOperationException("Sequence contains no elements.");
			}
			observer.OnNext(accumulation);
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

	private readonly Func<TSource, TSource, TSource> accumulator;

	public AggregateObservable(IObservable<TSource> source, Func<TSource, TSource, TSource> accumulator)
		: base(source.IsRequiredSubscribeOnCurrentThread())
	{
		this.source = source;
		this.accumulator = accumulator;
	}

	protected override IDisposable SubscribeCore(IObserver<TSource> observer, IDisposable cancel)
	{
		return source.Subscribe(new Aggregate(this, observer, cancel));
	}
}
internal class AggregateObservable<TSource, TAccumulate> : OperatorObservableBase<TAccumulate>
{
	private class Aggregate : OperatorObserverBase<TSource, TAccumulate>
	{
		private readonly AggregateObservable<TSource, TAccumulate> parent;

		private TAccumulate accumulation;

		public Aggregate(AggregateObservable<TSource, TAccumulate> parent, IObserver<TAccumulate> observer, IDisposable cancel)
			: base(observer, cancel)
		{
			this.parent = parent;
			accumulation = parent.seed;
		}

		public override void OnNext(TSource value)
		{
			try
			{
				accumulation = parent.accumulator(accumulation, value);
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
			observer.OnNext(accumulation);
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

	private readonly TAccumulate seed;

	private readonly Func<TAccumulate, TSource, TAccumulate> accumulator;

	public AggregateObservable(IObservable<TSource> source, TAccumulate seed, Func<TAccumulate, TSource, TAccumulate> accumulator)
		: base(source.IsRequiredSubscribeOnCurrentThread())
	{
		this.source = source;
		this.seed = seed;
		this.accumulator = accumulator;
	}

	protected override IDisposable SubscribeCore(IObserver<TAccumulate> observer, IDisposable cancel)
	{
		return source.Subscribe(new Aggregate(this, observer, cancel));
	}
}
internal class AggregateObservable<TSource, TAccumulate, TResult> : OperatorObservableBase<TResult>
{
	private class Aggregate : OperatorObserverBase<TSource, TResult>
	{
		private readonly AggregateObservable<TSource, TAccumulate, TResult> parent;

		private TAccumulate accumulation;

		public Aggregate(AggregateObservable<TSource, TAccumulate, TResult> parent, IObserver<TResult> observer, IDisposable cancel)
			: base(observer, cancel)
		{
			this.parent = parent;
			accumulation = parent.seed;
		}

		public override void OnNext(TSource value)
		{
			try
			{
				accumulation = parent.accumulator(accumulation, value);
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
			TResult value;
			try
			{
				value = parent.resultSelector(accumulation);
			}
			catch (Exception error)
			{
				OnError(error);
				return;
			}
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

	private readonly IObservable<TSource> source;

	private readonly TAccumulate seed;

	private readonly Func<TAccumulate, TSource, TAccumulate> accumulator;

	private readonly Func<TAccumulate, TResult> resultSelector;

	public AggregateObservable(IObservable<TSource> source, TAccumulate seed, Func<TAccumulate, TSource, TAccumulate> accumulator, Func<TAccumulate, TResult> resultSelector)
		: base(source.IsRequiredSubscribeOnCurrentThread())
	{
		this.source = source;
		this.seed = seed;
		this.accumulator = accumulator;
		this.resultSelector = resultSelector;
	}

	protected override IDisposable SubscribeCore(IObserver<TResult> observer, IDisposable cancel)
	{
		return source.Subscribe(new Aggregate(this, observer, cancel));
	}
}
