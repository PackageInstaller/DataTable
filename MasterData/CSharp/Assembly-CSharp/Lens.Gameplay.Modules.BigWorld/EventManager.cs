using System.Collections.Generic;
using Lens.Framework.Core;

namespace Lens.Gameplay.Modules.BigWorld;

public class EventManager : Singleton<EventManager>
{
	private Dictionary<int, List<EventHandler>> m_eventListener = new Dictionary<int, List<EventHandler>>(4);

	public static void AddEvent(EEventType eventType, EventHandler handler)
	{
		AddEvent((int)eventType, handler);
	}

	public static void AddEvent(int eventType, EventHandler handler)
	{
		if (Singleton<EventManager>.p_instance.m_eventListener.ContainsKey(eventType))
		{
			if (!Singleton<EventManager>.p_instance.m_eventListener.get_Item(eventType).Contains(handler))
			{
				Singleton<EventManager>.p_instance.m_eventListener.get_Item(eventType).Add(handler);
			}
		}
		else
		{
			List<EventHandler> list = new List<EventHandler>();
			list.Add(handler);
			Singleton<EventManager>.p_instance.m_eventListener.Add(eventType, list);
		}
	}

	public static void RemoveEvent(EEventType eventType, EventHandler handler)
	{
		RemoveEvent((int)eventType, handler);
	}

	public static void RemoveEvent(int eventType, EventHandler handler)
	{
		if (Singleton<EventManager>.p_instance != null && Singleton<EventManager>.p_instance.m_eventListener.ContainsKey(eventType) && Singleton<EventManager>.p_instance.m_eventListener.get_Item(eventType).Contains(handler))
		{
			Singleton<EventManager>.p_instance.m_eventListener.get_Item(eventType).Remove(handler);
		}
	}

	public static void Dispatch(EEventType type, BaseEventArgs args)
	{
		if (Singleton<EventManager>.p_instance.m_eventListener.ContainsKey((int)type))
		{
			List<EventHandler> list = Singleton<EventManager>.p_instance.m_eventListener.get_Item((int)type);
			for (int num = list.Count - 1; num >= 0; num--)
			{
				list.get_Item(num)?.Invoke(type, args);
			}
		}
	}

	public override void ExitGame()
	{
		m_eventListener.Clear();
		base.ExitGame();
	}
}
