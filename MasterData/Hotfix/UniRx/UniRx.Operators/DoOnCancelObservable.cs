using System;

namespace UniRx.Operators;

internal class DoOnCancelObservable<T> : OperatorObservableBase<T>
{
	private class DoOnCancel : OperatorObserverBase<T, T>
	{
		private readonly DoOnCancelObservable<T> parent;

		private bool isCompletedCall;

		public DoOnCancel(DoOnCancelObservable<T> parent, IObserver<T> observer, IDisposable cancel)
			: base(observer, cancel)
		{
			this.parent = parent;
		}

		public IDisposable Run()
		{
			return StableCompositeDisposable.Create(parent.source.Subscribe(this), Disposable.Create(() =>
			{
				if (!isCompletedCall)
				{
					parent.onCancel();
				}
			}));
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
			isCompletedCall = true;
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
			isCompletedCall = true;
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

	private readonly Action onCancel;

	public DoOnCancelObservable(IObservable<T> source, Action onCancel)
		: base(source.IsRequiredSubscribeOnCurrentThread())
	{
		this.source = source;
		this.onCancel = onCancel;
	}

	protected override IDisposable SubscribeCore(IObserver<T> observer, IDisposable cancel)
	{
		return new DoOnCancel(this, observer, cancel).Run();
	}
}
