using System;
using System.Collections.Generic;
using UnityEngine.Pool;

namespace Lens.Gameplay.Modules.BigWorld;

public abstract class SafeEventListHandler
{
	protected static HashSet<SafeEventListHandler> instances = new HashSet<SafeEventListHandler>(10);

	public static void OnEntityRemove(int entityId)
	{
		foreach (SafeEventListHandler instance in instances)
		{
			instance.OnEntRemove(entityId);
		}
	}

	protected abstract void OnEntRemove(int entityId);
}
public class SafeEventListHandler<T> : SafeEventListHandler
{
	private EventListHandler<T> eventInternal;

	private Dictionary<int, List<Action<T>>> watcher;

	public SafeEventListHandler()
	{
		eventInternal = new EventListHandler<T>();
		watcher = new Dictionary<int, List<Action<T>>>();
	}

	protected override void OnEntRemove(int entityId)
	{
		if (!watcher.Remove(entityId, out var value))
		{
			return;
		}
		foreach (Action<T> item in value)
		{
			eventInternal.Remove(item);
		}
	}

	public void Add(Action<T> item, int entityId = -1)
	{
		eventInternal.Add(item);
		if (entityId != -1)
		{
			if (!watcher.TryGetValue(entityId, out var value))
			{
				value = CollectionPool<List<Action<T>>, Action<T>>.Get();
				watcher.set_Item(entityId, value);
			}
			value.Add(item);
			SafeEventListHandler.instances.Add(this);
		}
	}

	public void Remove(Action<T> item, int entityId = -1)
	{
		eventInternal.Remove(item);
		if (entityId != -1 && watcher.TryGetValue(entityId, out var value))
		{
			value.Remove(item);
			if (value.Count == 0)
			{
				watcher.Remove(entityId);
				CollectionPool<List<Action<T>>, Action<T>>.Release(value);
			}
		}
		if (watcher.Count == 0)
		{
			SafeEventListHandler.instances.Remove(this);
		}
	}

	public void Clear()
	{
		eventInternal.Clear();
		watcher.Clear();
		SafeEventListHandler.instances.Remove(this);
	}

	public void Invoke(T value)
	{
		eventInternal.Invoke(value);
	}
}
