using System;
using System.Collections.Generic;
using Framework.Signal;

namespace Framework.Helper;

public class GenericPool<T> : IDisposable where T : class
{
	private Dictionary<string, T> _dict = new Dictionary<string, T>();

	public T this[string name]
	{
		get
		{
			_dict.TryGetValue(name, out var value);
			return value;
		}
	}

	public GenericPool()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_GenericPoolAdd<T>>(Callback_AddObject);
		Singleton<SignalManager>.Get().Subscribe<Signal_GenericPoolRemove>(Callback_RemoveObject);
	}

	public void Dispose()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_GenericPoolAdd<T>>(Callback_AddObject);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_GenericPoolRemove>(Callback_RemoveObject);
	}

	private void Callback_AddObject(string name, T obj)
	{
		_dict.Add(name, obj);
	}

	private void Callback_RemoveObject(string name)
	{
		_dict.Remove(name);
	}
}
