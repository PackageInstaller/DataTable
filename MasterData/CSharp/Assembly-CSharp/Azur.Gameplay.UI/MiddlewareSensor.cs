using System;
using System.Collections.Generic;

namespace Azur.Gameplay.UI;

public class MiddlewareSensor
{
	public Dictionary<Type, IMiddleware> map = new Dictionary<Type, IMiddleware>();

	public T Add<T>() where T : class, IMiddleware
	{
		Type typeFromHandle = typeof(T);
		if (!map.TryGetValue(typeFromHandle, out var value))
		{
			value = Activator.CreateInstance(typeFromHandle) as IMiddleware;
			value.Initialize();
			map.Add(typeFromHandle, value);
		}
		return value as T;
	}

	public T Get<T>() where T : class, IMiddleware
	{
		Type typeFromHandle = typeof(T);
		map.TryGetValue(typeFromHandle, out var value);
		return value as T;
	}

	public void Add(IMiddleware middleware)
	{
		Type type = middleware.GetType();
		map.Remove(type);
		map.Add(type, middleware);
	}

	public T Remove<T>() where T : class, IMiddleware
	{
		Type typeFromHandle = typeof(T);
		map.TryGetValue(typeFromHandle, out var value);
		return value as T;
	}

	public void PreTrigger(EUIStatus eventName, Page node)
	{
		foreach (KeyValuePair<Type, IMiddleware> item in map)
		{
			item.Value.OnPreTrigger(eventName, node);
		}
	}

	public void PostTrigger(EUIStatus eventName, Page node)
	{
		foreach (KeyValuePair<Type, IMiddleware> item in map)
		{
			item.Value.OnPostTrigger(eventName, node);
		}
	}
}
