using System;

namespace UniRx.InternalUtil;

public class DisposedObserver<T> : IObserver<T>
{
	public static readonly DisposedObserver<T> Instance = new DisposedObserver<T>();

	private DisposedObserver()
	{
	}

	public void OnCompleted()
	{
		throw new ObjectDisposedException("");
	}

	public void OnError(Exception error)
	{
		throw new ObjectDisposedException("");
	}

	public void OnNext(T value)
	{
		throw new ObjectDisposedException("");
	}
}
