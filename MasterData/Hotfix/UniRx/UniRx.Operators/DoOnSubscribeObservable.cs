using System;

namespace UniRx.Operators;

internal class DoOnSubscribeObservable<T> : OperatorObservableBase<T>
{
	private class DoOnSubscribe : OperatorObserverBase<T, T>
	{
		private readonly DoOnSubscribeObservable<T> parent;

		public DoOnSubscribe(DoOnSubscribeObservable<T> parent, IObserver<T> observer, IDisposable cancel)
			: base(observer, cancel)
		{
			this.parent = parent;
		}

		public IDisposable Run()
		{
			try
			{
				parent.onSubscribe();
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
				return Disposable.Empty;
			}
			return parent.source.Subscribe(this);
		}

		public override void OnNext(T value)
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0x24*/;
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

	private readonly IObservable<T> source;

	private readonly Action onSubscribe;

	public DoOnSubscribeObservable(IObservable<T> source, Action onSubscribe)
		: base(source.IsRequiredSubscribeOnCurrentThread())
	{
		this.source = source;
		this.onSubscribe = onSubscribe;
	}

	protected override IDisposable SubscribeCore(IObserver<T> observer, IDisposable cancel)
	{
		return new DoOnSubscribe(this, observer, cancel).Run();
	}
}
