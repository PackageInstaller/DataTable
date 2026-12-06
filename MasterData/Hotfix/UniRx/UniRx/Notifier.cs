using System;

namespace UniRx;

public class Notifier<T> : IObservable<T>
{
	private readonly Subject<T> _subject = new Subject<T>();

	private T _vector3Value;

	public T Value
	{
		get
		{
			return _vector3Value;
		}
		set
		{
			_vector3Value = value;
			_subject.OnNext(value);
		}
	}

	public Notifier(T initialValue = default(T))
	{
		Value = initialValue;
	}

	public IDisposable Subscribe(IObserver<T> observer)
	{
		return _subject.Subscribe(observer);
	}

	public IDisposable Subscribe(Action action)
	{
		return _subject.Subscribe((T obj) =>
		{
			action();
		});
	}
}
