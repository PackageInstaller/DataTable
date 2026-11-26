using System;
using System.Collections.Generic;
using Lens.Framework;

namespace Lens.Gameplay.PriorityQueue;

public class PriorityQueue
{
	private List<PriorityItem> queue;

	private bool sortDirty;

	private IEnqueueCheckProvider pushCheckProvider;

	private IDequeueCheckProvider playCheckProvider;

	private IPlayProvider playProvider;

	private ISortProvider sortProvider;

	private ILifeCycle lifeCycle;

	private Action<PriorityItem, string> cancelCallback;

	public int QueueCount => queue.Count;

	public PriorityQueue SetCancelCallback(Action<PriorityItem, string> callback)
	{
		cancelCallback = callback;
		return this;
	}

	public PriorityQueue()
	{
		queue = new List<PriorityItem>();
		sortDirty = false;
	}

	public PriorityQueue SetPushCheckProvider(IEnqueueCheckProvider pushCheckProvider)
	{
		this.pushCheckProvider = pushCheckProvider;
		return this;
	}

	public PriorityQueue SetPlayCheckProvider(IDequeueCheckProvider playCheckProvider)
	{
		this.playCheckProvider = playCheckProvider;
		return this;
	}

	public PriorityQueue SetPlayProvider(IPlayProvider playProvider)
	{
		this.playProvider = playProvider;
		return this;
	}

	public PriorityQueue SetSortProvider(ISortProvider sortProvider)
	{
		this.sortProvider = sortProvider;
		return this;
	}

	public PriorityQueue SetLifeCycle(ILifeCycle lifeCycle)
	{
		this.lifeCycle = lifeCycle;
		lifeCycle?.Initial();
		return this;
	}

	public bool Contains(string name)
	{
		if (queue == null)
		{
			return false;
		}
		for (int i = 0; i < queue.Count; i++)
		{
			if (queue.get_Item(i).name == name)
			{
				return true;
			}
		}
		return false;
	}

	public void Play()
	{
		if (queue.Count == 0)
		{
			return;
		}
		if (sortDirty && sortProvider != null)
		{
			queue.Sort(sortProvider.Compare);
		}
		bool flag = false;
		bool flag2 = false;
		for (int i = 0; i < queue.Count; i++)
		{
			PriorityItem priorityItem = queue.get_Item(i);
			if (priorityItem.lifeCheckProvider != null && !priorityItem.lifeCheckProvider.CheckLife(priorityItem))
			{
				queue.RemoveAt(i--);
				cancelCallback?.Invoke(priorityItem, "LifeExpired");
				priorityItem.FreeWithArgs();
				continue;
			}
			if (playCheckProvider == null || playCheckProvider.CheckDequeueable(this, priorityItem))
			{
				queue.RemoveAt(i--);
				playProvider?.Play(priorityItem);
				flag = true;
			}
			flag2 |= priorityItem.eventProvider != null;
		}
		if (flag & flag2)
		{
			for (int num = queue.Count - 1; num >= 0; num--)
			{
				PriorityItem priorityItem2 = queue.get_Item(num);
				priorityItem2.eventProvider?.OnDequeue(priorityItem2);
			}
		}
	}

	public PriorityItem Pop(string name)
	{
		if (queue.Count == 0)
		{
			return null;
		}
		for (int i = 0; i < queue.Count; i++)
		{
			PriorityItem priorityItem = queue.get_Item(i);
			if (priorityItem.name == name)
			{
				queue.RemoveAt(i--);
				return priorityItem;
			}
		}
		return null;
	}

	public void Remove(PriorityItem item)
	{
		for (int i = 0; i < queue.Count; i++)
		{
			if (queue.get_Item(i) == item)
			{
				queue.RemoveAt(i--);
				break;
			}
		}
	}

	public void FreeAllItems()
	{
		PriorityItem[] array = queue.ToArray();
		queue.Clear();
		PriorityItem[] array2 = array;
		foreach (PriorityItem priorityItem in array2)
		{
			cancelCallback?.Invoke(priorityItem, "QueueClear");
			priorityItem.FreeWithArgs();
		}
	}

	public void Clear()
	{
		FreeAllItems();
	}

	public void Dispose()
	{
		lifeCycle?.Dispose();
		FreeAllItems();
	}

	public static void FreeItemOnly(PriorityItem item)
	{
		ClassManager.Free(item);
	}

	public bool EnQueue(string name, object args, bool isChangeSceneClear = false)
	{
		PriorityItem priorityItem = ClassManager.Get<PriorityItem>();
		priorityItem.Initialize(name, args);
		priorityItem.SetChangeSceneClear(isChangeSceneClear);
		if (EnQueue(priorityItem))
		{
			return true;
		}
		FreeItemOnly(priorityItem);
		return false;
	}

	public bool EnQueue(int uuid, string name, object args, bool isChangeSceneClear = false)
	{
		PriorityItem priorityItem = ClassManager.Get<PriorityItem>();
		priorityItem.Initialize(uuid, name, args);
		priorityItem.SetChangeSceneClear(isChangeSceneClear);
		if (EnQueue(priorityItem))
		{
			return true;
		}
		FreeItemOnly(priorityItem);
		return false;
	}

	public bool EnQueue(PriorityItem item)
	{
		if (pushCheckProvider != null && !pushCheckProvider.CheckEnqueueable(this, item.name))
		{
			return false;
		}
		queue.Add(item);
		sortDirty = true;
		return true;
	}

	public void CheckChangeClearFlymsg()
	{
		if (queue.Count == 0)
		{
			return;
		}
		for (int num = queue.Count - 1; num >= 0; num--)
		{
			if (queue.get_Item(num).isChangeSceneClear)
			{
				PriorityItem priorityItem = queue.get_Item(num);
				queue.RemoveAt(num);
				cancelCallback?.Invoke(priorityItem, "SceneChange");
				priorityItem.FreeWithArgs();
			}
		}
	}
}
