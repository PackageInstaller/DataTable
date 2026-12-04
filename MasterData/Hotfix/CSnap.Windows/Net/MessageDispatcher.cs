#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using CSnap.Core;

namespace Net;

public class MessageDispatcher
{
	private Dictionary<Type, object> _handlerDict = new Dictionary<Type, object>();

	public void Handle(object obj)
	{
		if (obj != null)
		{
			Type type = obj.GetType();
			if (_handlerDict.TryGetValue(type, out var value))
			{
				value.GetType().GetMethod("Invoke", new Type[1] { type }).Invoke(value, new object[1] { obj });
			}
			else
			{
				CSnapLogInstance.Error("unprocessed message {0}", type.ToString());
			}
		}
	}

	public void RegisterHandler<T>(Action<T> handler)
	{
		Type typeFromHandle = typeof(T);
		if (_handlerDict.TryGetValue(typeFromHandle, out var value))
		{
			Action<T> a = value as Action<T>;
			a = (Action<T>)Delegate.Combine(a, handler);
			_handlerDict.set_Item(typeFromHandle, (object)a);
		}
		else
		{
			_handlerDict.Add(typeFromHandle, handler);
		}
	}

	public void UnregisterHandler<T>(Action<T> handler)
	{
		Type typeFromHandle = typeof(T);
		if (_handlerDict.TryGetValue(typeFromHandle, out var value))
		{
			Action<T> source = value as Action<T>;
			source = (Action<T>)Delegate.Remove(source, handler);
			_handlerDict.set_Item(typeFromHandle, (object)source);
		}
	}

	public void Clear()
	{
		_handlerDict.Clear();
	}
}
