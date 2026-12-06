using System;

namespace UniRx.InternalUtil;

public class EmptyObserver<T> : IObserver<T>
{
	public static readonly EmptyObserver<T> Instance = new EmptyObserver<T>();

	private EmptyObserver()
	{
	}

	public void OnCompleted()
	{
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}

	public void OnError(Exception error)
	{
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}

	public void OnNext(T value)
	{
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}
}
