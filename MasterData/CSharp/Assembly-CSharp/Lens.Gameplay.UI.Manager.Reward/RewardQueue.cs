using System.Collections.Generic;

namespace Lens.Gameplay.UI.Manager.Reward;

public class RewardQueue
{
	public readonly List<RewardQueueEntry> list = new List<RewardQueueEntry>();

	public void EnQueue(RewardQueueEntry data)
	{
		list.Add(data);
	}

	public void InsertAfterFirst(RewardQueueEntry data)
	{
		list.Insert((list.Count > 0) ? 1 : 0, data);
	}

	public RewardQueueEntry DeQueue()
	{
		if (list.Count == 0)
		{
			return null;
		}
		RewardQueueEntry result = list.get_Item(0);
		list.RemoveAt(0);
		return result;
	}

	public RewardQueueEntry GetFirst()
	{
		if (list.Count <= 0)
		{
			return null;
		}
		return list.get_Item(0);
	}

	public int GetLength()
	{
		return list.Count;
	}

	public void Clean()
	{
		list.Clear();
	}
}
