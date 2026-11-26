using System;
using System.Collections.Generic;
using Gameplay.Utility;

namespace Lens.Gameplay.Modules.BigWorld;

public class EventListHandler
{
	private List<Action> eventList;

	public EventListHandler()
	{
		eventList = new List<Action>(10);
	}

	public void Add(Action item)
	{
		if (item != null && !eventList.Contains(item))
		{
			eventList.Add(item);
		}
	}

	public void Remove(Action item)
	{
		if (item != null && eventList.Contains(item))
		{
			eventList.Remove(item);
		}
	}

	public void Clear()
	{
		eventList.Clear();
	}

	public void Invoke()
	{
		List<Action> list = EventHandlerListPool<Action>.Get(eventList.Count);
		list.AddRange(eventList);
		foreach (Action item in list)
		{
			item();
		}
		EventHandlerListPool<Action>.Release(list);
	}
}
public class EventListHandler<T>
{
	private List<Action<T>> eventList;

	public EventListHandler()
	{
		eventList = new List<Action<T>>(10);
	}

	~EventListHandler()
	{
		eventList.Clear();
		eventList = null;
	}

	public void Add(Action<T> item)
	{
		if (item != null && !eventList.Contains(item))
		{
			eventList.Add(item);
		}
	}

	public void Remove(Action<T> item)
	{
		if (item != null && eventList.Contains(item))
		{
			eventList.Remove(item);
		}
	}

	public void Clear()
	{
		eventList.Clear();
	}

	public void Invoke(T value)
	{
		using (new ProfilerScopeName("EventListHandler.Invoke"))
		{
			List<Action<T>> list = EventHandlerListPool<Action<T>>.Get(eventList.Count);
			list.AddRange(eventList);
			foreach (Action<T> item in list)
			{
				item(value);
			}
			EventHandlerListPool<Action<T>>.Release(list);
		}
	}
}
public class EventListHandler<T, U>
{
	private List<Action<T, U>> eventList;

	public int count => eventList.Count;

	public EventListHandler()
	{
		eventList = new List<Action<T, U>>(10);
	}

	~EventListHandler()
	{
		eventList.Clear();
		eventList = null;
	}

	public void Add(Action<T, U> item)
	{
		if (item != null && !eventList.Contains(item))
		{
			eventList.Add(item);
		}
	}

	public void Remove(Action<T, U> item)
	{
		if (item != null && eventList.Contains(item))
		{
			eventList.Remove(item);
		}
	}

	public void Clear()
	{
		eventList.Clear();
	}

	public void Invoke(T value, U parameter)
	{
		List<Action<T, U>> list = EventHandlerListPool<Action<T, U>>.Get(eventList.Count);
		list.AddRange(eventList);
		foreach (Action<T, U> item in list)
		{
			item(value, parameter);
		}
		EventHandlerListPool<Action<T, U>>.Release(list);
	}
}
public class EventListHandler<T, K, U>
{
	private List<Action<T, K, U>> eventList;

	public EventListHandler()
	{
		eventList = new List<Action<T, K, U>>(10);
	}

	~EventListHandler()
	{
		eventList.Clear();
		eventList = null;
	}

	public void Add(Action<T, K, U> item)
	{
		if (item != null && !eventList.Contains(item))
		{
			eventList.Add(item);
		}
	}

	public void Remove(Action<T, K, U> item)
	{
		if (item != null && eventList.Contains(item))
		{
			eventList.Remove(item);
		}
	}

	public void Clear()
	{
		eventList.Clear();
	}

	public void Invoke(T value, K parameter1, U parameter2)
	{
		List<Action<T, K, U>> list = EventHandlerListPool<Action<T, K, U>>.Get(eventList.Count);
		list.AddRange(eventList);
		foreach (Action<T, K, U> item in list)
		{
			item(value, parameter1, parameter2);
		}
		EventHandlerListPool<Action<T, K, U>>.Release(list);
	}
}
public class EventListHandler<T, K, U, V>
{
	private List<Action<T, K, U, V>> eventList;

	public EventListHandler()
	{
		eventList = new List<Action<T, K, U, V>>(10);
	}

	~EventListHandler()
	{
		eventList.Clear();
		eventList = null;
	}

	public void Add(Action<T, K, U, V> item)
	{
		if (item != null && !eventList.Contains(item))
		{
			eventList.Add(item);
		}
	}

	public void Remove(Action<T, K, U, V> item)
	{
		if (item != null && eventList.Contains(item))
		{
			eventList.Remove(item);
		}
	}

	public void Clear()
	{
		eventList.Clear();
	}

	public void Invoke(T value, K parameter1, U parameter2, V parameter3)
	{
		List<Action<T, K, U, V>> list = EventHandlerListPool<Action<T, K, U, V>>.Get(eventList.Count);
		list.AddRange(eventList);
		foreach (Action<T, K, U, V> item in list)
		{
			item(value, parameter1, parameter2, parameter3);
		}
		EventHandlerListPool<Action<T, K, U, V>>.Release(list);
	}
}
