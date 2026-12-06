using System;

namespace UniRx.Operators;

internal class NeverObservable<T> : OperatorObservableBase<T>
{
	public NeverObservable()
		: base(false)
	{
	}

	protected unsafe override IDisposable SubscribeCore(IObserver<T> observer, IDisposable cancel)
	{
		_ = *(double*)(nint)/*Error near IL_0001: Stack underflow*/;
		/*Error near IL_0001: Read out of bounds.*/;
	}
}
