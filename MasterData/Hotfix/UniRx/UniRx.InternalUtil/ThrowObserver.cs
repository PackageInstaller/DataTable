using System;

namespace UniRx.InternalUtil;

public class ThrowObserver<T> : IObserver<T>
{
	public static readonly ThrowObserver<T> Instance = new ThrowObserver<T>();

	private ThrowObserver()
	{
	}

	public void OnCompleted()
	{
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}

	public void OnError(Exception error)
	{
		error.Throw();
	}

	public void OnNext(T value)
	{
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}
}
