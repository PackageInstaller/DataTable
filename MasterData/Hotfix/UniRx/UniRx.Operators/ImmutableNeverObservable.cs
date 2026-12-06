using System;

namespace UniRx.Operators;

internal class ImmutableNeverObservable<T> : IObservable<T>, IOptimizedObservable<T>
{
	internal static ImmutableNeverObservable<T> Instance = new ImmutableNeverObservable<T>();

	public bool IsRequiredSubscribeOnCurrentThread()
	{
		return false;
	}

	public unsafe IDisposable Subscribe(IObserver<T> observer)
	{
		_ = *(double*)(nint)/*Error near IL_0001: Stack underflow*/;
		/*Error near IL_0001: Read out of bounds.*/;
	}
}
