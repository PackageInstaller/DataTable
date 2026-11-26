using System;
using System.Collections.Generic;
using Gameplay.Utility;
using Unity.Profiling;

namespace Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

public class PlayableEventListHandler
{
	private Dictionary<int, int> eventListIndexs;

	private List<EventHandler> eventList;

	private int nextIndex;

	private int count;

	private int activeCount;

	private static ProfilerMarker PlayableEventListHandler_Invoke = new ProfilerMarker("PlayableEventListHandler_Invoke");

	private static ProfilerMarker PlayableEventListHandler_Callback_Invoke = new ProfilerMarker("PlayableEventListHandler_Callback_Invoke");

	public PlayableEventListHandler()
	{
		nextIndex = 0;
		eventListIndexs = new Dictionary<int, int>(3);
		eventList = new List<EventHandler>(3);
	}

	public int Add(Action callback, bool isActive = false)
	{
		EventHandler eventHandler = new EventHandler
		{
			id = nextIndex++,
			callback = callback,
			isActive = isActive
		};
		if (!isActive)
		{
			eventHandler.listIndex = eventList.Count;
			eventList.Add(eventHandler);
			eventListIndexs.set_Item(eventHandler.id, eventHandler.listIndex);
			count++;
			return eventHandler.id;
		}
		if (count == activeCount)
		{
			eventHandler.listIndex = eventList.Count;
			eventList.Add(eventHandler);
			eventListIndexs.set_Item(eventHandler.id, eventHandler.listIndex);
			count++;
			activeCount++;
			return eventHandler.id;
		}
		EventHandler item = eventList.get_Item(activeCount);
		item.listIndex = eventList.Count;
		eventListIndexs.set_Item(item.id, item.listIndex);
		eventList.Add(item);
		eventHandler.listIndex = activeCount;
		eventList.set_Item(activeCount, eventHandler);
		eventListIndexs.set_Item(eventHandler.id, eventHandler.listIndex);
		count++;
		activeCount++;
		return eventHandler.id;
	}

	public void SetActive(int id, bool isActive)
	{
		int num = eventListIndexs.get_Item(id);
		EventHandler value = eventList.get_Item(num);
		if (value.isActive != isActive)
		{
			if (isActive)
			{
				EventHandler value2 = eventList.get_Item(activeCount);
				value2.listIndex = num;
				eventListIndexs.set_Item(value2.id, num);
				eventList.set_Item(num, value2);
				value.listIndex = activeCount;
				value.isActive = true;
				eventListIndexs.set_Item(id, activeCount);
				eventList.set_Item(activeCount, value);
				activeCount++;
			}
			else
			{
				int num2 = activeCount - 1;
				EventHandler value3 = eventList.get_Item(num2);
				value3.listIndex = num;
				eventListIndexs.set_Item(value3.id, num);
				eventList.set_Item(num, value3);
				value.listIndex = num2;
				value.isActive = false;
				eventListIndexs.set_Item(id, num2);
				eventList.set_Item(num2, value);
				activeCount--;
			}
		}
	}

	public void Remove(int id)
	{
		if (!eventListIndexs.ContainsKey(id))
		{
			return;
		}
		int num = eventListIndexs.get_Item(id);
		if (!eventList.get_Item(num).isActive)
		{
			int num2 = count - 1;
			if (num != num2)
			{
				EventHandler value = eventList.get_Item(num2);
				value.listIndex = num;
				eventList.set_Item(num, value);
				eventListIndexs.set_Item(value.id, num);
			}
			eventList.RemoveAt(num2);
			eventListIndexs.Remove(id);
			count--;
			return;
		}
		int num3 = activeCount - 1;
		int num4 = count - 1;
		if (num == num3 || num4 == num3)
		{
			EventHandler value2 = eventList.get_Item(num4);
			value2.listIndex = num;
			eventList.set_Item(num, value2);
			eventListIndexs.set_Item(value2.id, num);
		}
		else
		{
			EventHandler value3 = eventList.get_Item(num3);
			value3.listIndex = num;
			eventList.set_Item(num, value3);
			eventListIndexs.set_Item(value3.id, num);
			EventHandler value4 = eventList.get_Item(num4);
			value4.listIndex = num3;
			eventList.set_Item(num3, value4);
			eventListIndexs.set_Item(value4.id, num3);
		}
		eventList.RemoveAt(num4);
		eventListIndexs.Remove(id);
		count--;
		activeCount--;
	}

	public void Clear()
	{
		eventListIndexs.Clear();
		eventList.Clear();
		activeCount = 0;
		count = 0;
		nextIndex = 0;
	}

	public void Invoke()
	{
		using (new ProfilerScope(PlayableEventListHandler_Invoke))
		{
			for (int i = 0; i < activeCount; i++)
			{
				using (new ProfilerScope(PlayableEventListHandler_Callback_Invoke))
				{
					eventList.get_Item(i).callback();
				}
			}
		}
	}
}
public class PlayableEventListHandler<T>
{
	private Dictionary<int, int> eventListIndexs;

	private List<EventHandler<T>> eventList;

	private int nextIndex;

	private int count;

	private int activeCount;

	private static ProfilerMarker PlayableEventListHandler_T_Invoke = new ProfilerMarker("PlayableEventListHandler_T_Invoke");

	private static ProfilerMarker PlayableEventListHandler_T_Callback_Invoke = new ProfilerMarker("PlayableEventListHandler_T_Callback_Invoke");

	public PlayableEventListHandler()
	{
		nextIndex = 0;
		eventListIndexs = new Dictionary<int, int>(3);
		eventList = new List<EventHandler<T>>(3);
	}

	public int Add(Action<T> callback, bool isActive = false)
	{
		EventHandler<T> eventHandler = new EventHandler<T>
		{
			id = nextIndex++,
			callback = callback,
			isActive = isActive
		};
		if (!isActive)
		{
			eventHandler.listIndex = eventList.Count;
			eventList.Add(eventHandler);
			eventListIndexs.set_Item(eventHandler.id, eventHandler.listIndex);
			count++;
			return eventHandler.id;
		}
		if (count == activeCount)
		{
			eventHandler.listIndex = eventList.Count;
			eventList.Add(eventHandler);
			eventListIndexs.set_Item(eventHandler.id, eventHandler.listIndex);
			count++;
			activeCount++;
			return eventHandler.id;
		}
		EventHandler<T> item = eventList.get_Item(activeCount);
		item.listIndex = eventList.Count;
		eventListIndexs.set_Item(item.id, item.listIndex);
		eventList.Add(item);
		eventHandler.listIndex = activeCount;
		eventList.set_Item(activeCount, eventHandler);
		eventListIndexs.set_Item(eventHandler.id, eventHandler.listIndex);
		count++;
		activeCount++;
		return eventHandler.id;
	}

	public void SetActive(int id, bool isActive)
	{
		int num = eventListIndexs.get_Item(id);
		EventHandler<T> value = eventList.get_Item(num);
		if (value.isActive != isActive)
		{
			if (isActive)
			{
				EventHandler<T> value2 = eventList.get_Item(activeCount);
				value2.listIndex = num;
				eventListIndexs.set_Item(value2.id, num);
				eventList.set_Item(num, value2);
				value.listIndex = activeCount;
				value.isActive = true;
				eventListIndexs.set_Item(id, activeCount);
				eventList.set_Item(activeCount, value);
				activeCount++;
			}
			else
			{
				int num2 = activeCount - 1;
				EventHandler<T> value3 = eventList.get_Item(num2);
				value3.listIndex = num;
				eventListIndexs.set_Item(value3.id, num);
				eventList.set_Item(num, value3);
				value.listIndex = num2;
				value.isActive = false;
				eventListIndexs.set_Item(id, num2);
				eventList.set_Item(num2, value);
				activeCount--;
			}
		}
	}

	public void Remove(int id)
	{
		if (!eventListIndexs.ContainsKey(id))
		{
			return;
		}
		int num = eventListIndexs.get_Item(id);
		if (!eventList.get_Item(num).isActive)
		{
			int num2 = count - 1;
			if (num != num2)
			{
				EventHandler<T> value = eventList.get_Item(num2);
				value.listIndex = num;
				eventList.set_Item(num, value);
				eventListIndexs.set_Item(value.id, num);
			}
			eventList.RemoveAt(num2);
			eventListIndexs.Remove(id);
			count--;
			return;
		}
		int num3 = activeCount - 1;
		int num4 = count - 1;
		if (num == num3 || num4 == num3)
		{
			EventHandler<T> value2 = eventList.get_Item(num4);
			value2.listIndex = num;
			eventList.set_Item(num, value2);
			eventListIndexs.set_Item(value2.id, num);
		}
		else
		{
			EventHandler<T> value3 = eventList.get_Item(num3);
			value3.listIndex = num;
			eventList.set_Item(num, value3);
			eventListIndexs.set_Item(value3.id, num);
			EventHandler<T> value4 = eventList.get_Item(num4);
			value4.listIndex = num3;
			eventList.set_Item(num3, value4);
			eventListIndexs.set_Item(value4.id, num3);
		}
		eventList.RemoveAt(num4);
		eventListIndexs.Remove(id);
		count--;
		activeCount--;
	}

	public void Clear()
	{
		eventListIndexs.Clear();
		eventList.Clear();
		activeCount = 0;
		count = 0;
		nextIndex = 0;
	}

	public void Invoke(T value)
	{
		using (new ProfilerScope(PlayableEventListHandler_T_Invoke))
		{
			for (int i = 0; i < activeCount; i++)
			{
				using (new ProfilerScope(PlayableEventListHandler_T_Callback_Invoke))
				{
					eventList.get_Item(i).callback(value);
				}
			}
		}
	}
}
