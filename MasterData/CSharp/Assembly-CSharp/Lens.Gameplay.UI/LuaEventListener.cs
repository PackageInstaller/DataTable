using System;
using System.Collections.Generic;
using XLua;

namespace Lens.Gameplay.UI;

public class LuaEventListener
{
	private class Listener
	{
		public LuaFunction Action;

		public LuaTable Self;
	}

	private readonly Dictionary<string, List<Listener>> _eventMap = new Dictionary<string, List<Listener>>();

	public void listenCallFunc(string eventName, LuaFunction action, LuaTable self)
	{
		if (string.IsNullOrEmpty(eventName))
		{
			throw new ArgumentException("eventName 不能为空");
		}
		if (action == null)
		{
			throw new ArgumentNullException("action");
		}
		if (!_eventMap.TryGetValue(eventName, out var value))
		{
			value = new List<Listener>();
			_eventMap.set_Item(eventName, value);
		}
		foreach (Listener item in value)
		{
			if (item.Action == action && item.Self == self)
			{
				return;
			}
		}
		value.Add(new Listener
		{
			Action = action,
			Self = self
		});
	}

	public void unListenCallFunc(string eventName, LuaFunction action, LuaTable self)
	{
		if (string.IsNullOrEmpty(eventName) || !_eventMap.TryGetValue(eventName, out var value))
		{
			return;
		}
		for (int num = value.Count - 1; num >= 0; num--)
		{
			Listener listener = value.get_Item(num);
			if (listener.Action == action && listener.Self == self)
			{
				value.RemoveAt(num);
			}
		}
		if (value.Count == 0)
		{
			_eventMap.Remove(eventName);
		}
	}

	public void dispatch(string eventName, params object[] args)
	{
		if (string.IsNullOrEmpty(eventName) || !_eventMap.TryGetValue(eventName, out var value))
		{
			return;
		}
		foreach (Listener item in new List<Listener>(value))
		{
			try
			{
				if (item.Action == null)
				{
					continue;
				}
				if (item.Self != null)
				{
					object[] array = new object[(args?.Length ?? 0) + 1];
					array[0] = item.Self;
					if (args != null && args.Length != 0)
					{
						Array.Copy(args, 0, array, 1, args.Length);
					}
					item.Action.Call(array);
				}
				else
				{
					item.Action.Call(args);
				}
			}
			catch (Exception arg)
			{
				Console.WriteLine($"dispatch event error, eventName = {eventName}, error = {arg}");
			}
		}
	}

	public void removeAll(string eventName)
	{
		if (!string.IsNullOrEmpty(eventName))
		{
			_eventMap.Remove(eventName);
		}
	}

	public void clear()
	{
		_eventMap.Clear();
	}
}
