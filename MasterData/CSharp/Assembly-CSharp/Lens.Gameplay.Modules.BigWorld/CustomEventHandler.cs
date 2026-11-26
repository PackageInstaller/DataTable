using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld;

public class CustomEventHandler
{
	private Dictionary<int, object> m_allEvents = new Dictionary<int, object>(16);

	public Action<int, Type> eventTriggeredHandler;

	public void Trigger(int id)
	{
		if (m_allEvents.TryGetValue(id, out var value) && value is EventListHandler eventListHandler)
		{
			eventListHandler.Invoke();
		}
	}

	public void Trigger<T>(int id, T param)
	{
		if (m_allEvents.TryGetValue(id, out var value) && value is EventListHandler<T> eventListHandler)
		{
			eventListHandler.Invoke(param);
		}
	}

	public void AddListener(int eventId, Action handler)
	{
		if (m_allEvents.TryGetValue(eventId, out var value))
		{
			if (value is EventListHandler eventListHandler)
			{
				eventListHandler.Add(handler);
			}
			else
			{
				LogManager.LogError($"自定义事件[{eventId}]已经存在参数类型为:[{value.GetType().GetGenericArguments()[0]}]的监听者，但是传入监听事件[无参数]不匹配");
			}
		}
		else
		{
			EventListHandler eventListHandler2 = new EventListHandler();
			eventListHandler2.Add(handler);
			m_allEvents.Add(eventId, eventListHandler2);
		}
	}

	public void AddListenerWithParam<T>(int eventId, Action<T> handler)
	{
		if (m_allEvents.TryGetValue(eventId, out var value))
		{
			if (value is EventListHandler<T> eventListHandler)
			{
				eventListHandler.Add(handler);
			}
			else if (value is EventListHandler)
			{
				LogManager.LogError($"自定义事件[{eventId}]已经存在参数类型为:[无参数]的监听者，但是传入监听事件参数[{typeof(T)}]不匹配");
			}
			else
			{
				LogManager.LogError($"自定义事件[{eventId}]已经存在参数类型为:[{value.GetType().GetGenericArguments()[0]}]的监听者，但是传入监听事件参数[{typeof(T)}]不匹配");
			}
		}
		else
		{
			EventListHandler<T> eventListHandler2 = new EventListHandler<T>();
			eventListHandler2.Add(handler);
			m_allEvents.Add(eventId, eventListHandler2);
		}
	}

	public void RemoveListener(int eventId, Action handler)
	{
		if (m_allEvents.TryGetValue(eventId, out var value))
		{
			if (value is EventListHandler eventListHandler)
			{
				eventListHandler.Remove(handler);
			}
			else
			{
				LogManager.LogError($"自定义事件[{eventId}]参数类型为:[{value.GetType().GetGenericArguments()[0]}]的监听者，移除监听事件[无参数]不匹配");
			}
		}
	}

	public void RemoveListener<T>(int eventId, Action<T> handler)
	{
		if (m_allEvents.TryGetValue(eventId, out var value))
		{
			if (value is EventListHandler<T> eventListHandler)
			{
				eventListHandler.Remove(handler);
			}
			else if (value is EventListHandler)
			{
				LogManager.LogError($"自定义事件[{eventId}]参数类型为:[无参数]的监听者，移除监听事件参数[{typeof(T)}]不匹配");
			}
			else
			{
				LogManager.LogError($"自定义事件[{eventId}]参数类型为:[{value.GetType().GetGenericArguments()[0]}]的监听者，移除监听事件参数[{typeof(T)}]不匹配");
			}
		}
	}

	public void OnReset()
	{
		m_allEvents.Clear();
	}
}
