using System;
using Framework.Helper;

namespace Framework.Signal;

public class Signal<T>
{
	private object _handler;

	public static T Instance => Singleton<SignalManager>.Get().Find<T>();

	public Delegate Func => _handler as Delegate;

	public T Handler
	{
		get
		{
			if (_handler != null)
			{
				return (T)_handler;
			}
			return default;
		}
	}

	public void Subscribe(T listener)
	{
		if (listener is Delegate obj)
		{
			if (!(_handler is Delegate obj2))
			{
				_handler = listener;
			}
			else if (!obj2.GetInvocationList().ArrayContains(obj))
			{
				_handler = Delegate.Combine(obj2, obj);
			}
		}
	}

	public void Unsubscribe(T listener)
	{
		if (listener is Delegate value && _handler is Delegate source)
		{
			_handler = Delegate.RemoveAll(source, value);
		}
	}
}
