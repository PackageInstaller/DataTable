using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public class BattleTriggerController : TController
{
	private BetterLinkedList<BattleTrigger>[] trigger = new BetterLinkedList<BattleTrigger>[26];

	private Dictionary<int, BetterLinkedListNode<BattleTrigger>> nodeDict = new Dictionary<int, BetterLinkedListNode<BattleTrigger>>();

	private int nodeID;

	private List<BattleTrigger> BeginBroadcast(EBattleTriggerType eventType)
	{
		BetterLinkedList<BattleTrigger> betterLinkedList = trigger[(int)eventType];
		if (betterLinkedList == null)
		{
			return null;
		}
		List<BattleTrigger> list = ListPool<BattleTrigger>.Get();
		for (BetterLinkedListNode<BattleTrigger> betterLinkedListNode = betterLinkedList.FirstNode; betterLinkedListNode != null; betterLinkedListNode = betterLinkedListNode.next)
		{
			BattleTrigger value = betterLinkedListNode.value;
			value.triggerCount++;
			list.Add(value);
		}
		return list;
	}

	private void EndBroadcast(List<BattleTrigger> rList)
	{
		for (int i = 0; i < rList.Count; i++)
		{
			BattleTrigger battleTrigger = rList.get_Item(i);
			battleTrigger.triggerCount--;
			if (battleTrigger.pendingRemove && battleTrigger.triggerCount == 0)
			{
				ClassPool.Put(battleTrigger);
			}
		}
		ListPool<BattleTrigger>.Put(rList);
	}

	private int Add(BetterLinkedList<BattleTrigger> rList, int priority, BattleTrigger rTrigger)
	{
		int num = ++nodeID;
		nodeDict.Add(num, rList.AddBefore(rList.GetAfterNodeWithPriority(priority), rTrigger));
		rTrigger.listenerId = num;
		return num;
	}

	public int AddListener(EBattleTriggerType eventType, int priority, Action handler)
	{
		if (trigger[(int)eventType] == null)
		{
			trigger[(int)eventType] = new BetterLinkedList<BattleTrigger>();
		}
		BattleTrigger battleTrigger = ClassPool.Get<BattleTrigger>();
		battleTrigger.SetParam(eventType, handler, priority);
		BetterLinkedList<BattleTrigger> rList = trigger[(int)eventType];
		return Add(rList, priority, battleTrigger);
	}

	public int AddListener<T>(EBattleTriggerType eventType, int priority, Action<T> handler)
	{
		if (trigger[(int)eventType] == null)
		{
			trigger[(int)eventType] = new BetterLinkedList<BattleTrigger>();
		}
		BattleTrigger battleTrigger = ClassPool.Get<BattleTrigger>();
		battleTrigger.SetParam(eventType, handler, priority);
		BetterLinkedList<BattleTrigger> rList = trigger[(int)eventType];
		return Add(rList, priority, battleTrigger);
	}

	public int AddListener<T1, T2>(EBattleTriggerType eventType, int priority, Action<T1, T2> handler)
	{
		if (trigger[(int)eventType] == null)
		{
			trigger[(int)eventType] = new BetterLinkedList<BattleTrigger>();
		}
		BattleTrigger battleTrigger = ClassPool.Get<BattleTrigger>();
		battleTrigger.SetParam(eventType, handler, priority);
		BetterLinkedList<BattleTrigger> rList = trigger[(int)eventType];
		return Add(rList, priority, battleTrigger);
	}

	public int AddListener<T1, T2, T3>(EBattleTriggerType eventType, int priority, Action<T1, T2, T3> handler)
	{
		if (trigger[(int)eventType] == null)
		{
			trigger[(int)eventType] = new BetterLinkedList<BattleTrigger>();
		}
		BattleTrigger battleTrigger = ClassPool.Get<BattleTrigger>();
		battleTrigger.SetParam(eventType, handler, priority);
		BetterLinkedList<BattleTrigger> rList = trigger[(int)eventType];
		return Add(rList, priority, battleTrigger);
	}

	public int AddListener<T1, T2, T3, T4>(EBattleTriggerType eventType, int priority, Action<T1, T2, T3, T4> handler)
	{
		if (trigger[(int)eventType] == null)
		{
			trigger[(int)eventType] = new BetterLinkedList<BattleTrigger>();
		}
		BattleTrigger battleTrigger = ClassPool.Get<BattleTrigger>();
		battleTrigger.SetParam(eventType, handler, priority);
		BetterLinkedList<BattleTrigger> rList = trigger[(int)eventType];
		return Add(rList, priority, battleTrigger);
	}

	public int AddListener<T1, T2, T3, T4, T5>(EBattleTriggerType eventType, int priority, Action<T1, T2, T3, T4, T5> handler)
	{
		if (trigger[(int)eventType] == null)
		{
			trigger[(int)eventType] = new BetterLinkedList<BattleTrigger>();
		}
		BattleTrigger battleTrigger = ClassPool.Get<BattleTrigger>();
		battleTrigger.SetParam(eventType, handler, priority);
		BetterLinkedList<BattleTrigger> rList = trigger[(int)eventType];
		return Add(rList, priority, battleTrigger);
	}

	public void RemoveListener(int triggerID)
	{
		if (nodeDict.TryGetValue(triggerID, out var value))
		{
			int eventType = (int)value.value.eventType;
			nodeDict.Remove(triggerID);
			BattleTrigger value2 = value.value;
			if (trigger[eventType] != null)
			{
				trigger[eventType].RemoveNode(value);
			}
			value2.enabled = false;
			value2.pendingRemove = true;
			if (value2.triggerCount == 0)
			{
				ClassPool.Put(value2);
			}
		}
	}

	public void Broadcast(EBattleTriggerType eventType)
	{
		List<BattleTrigger> list = BeginBroadcast(eventType);
		if (list == null)
		{
			return;
		}
		try
		{
			for (int i = 0; i < list.Count; i++)
			{
				BattleTrigger battleTrigger = list.get_Item(i);
				if (battleTrigger.enabled)
				{
					if (!(battleTrigger.mEvent is Action action))
					{
						throw new Exception($"Broadcasting message \"{eventType}\" but listeners have a different signature than the broadcaster.");
					}
					action();
				}
			}
		}
		finally
		{
			EndBroadcast(list);
		}
	}

	public void Broadcast<T>(EBattleTriggerType eventType, T arg1)
	{
		List<BattleTrigger> list = BeginBroadcast(eventType);
		if (list == null)
		{
			return;
		}
		try
		{
			for (int i = 0; i < list.Count; i++)
			{
				BattleTrigger battleTrigger = list.get_Item(i);
				if (battleTrigger.enabled)
				{
					if (!(battleTrigger.mEvent is Action<T> action))
					{
						throw new Exception($"Broadcasting message \"{eventType}\" but listeners have a different signature than the broadcaster.");
					}
					action(arg1);
				}
			}
		}
		finally
		{
			EndBroadcast(list);
		}
	}

	public void Broadcast<T1, T2>(EBattleTriggerType eventType, T1 arg1, T2 arg2)
	{
		List<BattleTrigger> list = BeginBroadcast(eventType);
		if (list == null)
		{
			return;
		}
		try
		{
			for (int i = 0; i < list.Count; i++)
			{
				BattleTrigger battleTrigger = list.get_Item(i);
				if (battleTrigger.enabled)
				{
					if (!(battleTrigger.mEvent is Action<T1, T2> action))
					{
						throw new Exception($"Broadcasting message \"{eventType}\" but listeners have a different signature than the broadcaster.");
					}
					action(arg1, arg2);
				}
			}
		}
		finally
		{
			EndBroadcast(list);
		}
	}

	public void Broadcast<T1, T2, T3>(EBattleTriggerType eventType, T1 arg1, T2 arg2, T3 arg3)
	{
		List<BattleTrigger> list = BeginBroadcast(eventType);
		if (list == null)
		{
			return;
		}
		try
		{
			for (int i = 0; i < list.Count; i++)
			{
				BattleTrigger battleTrigger = list.get_Item(i);
				if (battleTrigger.enabled)
				{
					if (!(battleTrigger.mEvent is Action<T1, T2, T3> action))
					{
						throw new Exception($"Broadcasting message \"{eventType}\" but listeners have a different signature than the broadcaster.");
					}
					action(arg1, arg2, arg3);
				}
			}
		}
		finally
		{
			EndBroadcast(list);
		}
	}

	public void Broadcast<T1, T2, T3, T4>(EBattleTriggerType eventType, T1 arg1, T2 arg2, T3 arg3, T4 arg4)
	{
		List<BattleTrigger> list = BeginBroadcast(eventType);
		if (list == null)
		{
			return;
		}
		try
		{
			for (int i = 0; i < list.Count; i++)
			{
				BattleTrigger battleTrigger = list.get_Item(i);
				if (battleTrigger.enabled)
				{
					if (!(battleTrigger.mEvent is Action<T1, T2, T3, T4> action))
					{
						throw new Exception($"Broadcasting message \"{eventType}\" but listeners have a different signature than the broadcaster.");
					}
					action(arg1, arg2, arg3, arg4);
				}
			}
		}
		finally
		{
			EndBroadcast(list);
		}
	}

	public void Broadcast<T1, T2, T3, T4, T5>(EBattleTriggerType eventType, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5)
	{
		List<BattleTrigger> list = BeginBroadcast(eventType);
		if (list == null)
		{
			return;
		}
		try
		{
			for (int i = 0; i < list.Count; i++)
			{
				BattleTrigger battleTrigger = list.get_Item(i);
				if (battleTrigger.enabled)
				{
					if (!(battleTrigger.mEvent is Action<T1, T2, T3, T4, T5> action))
					{
						throw new Exception($"Broadcasting message \"{eventType}\" but listeners have a different signature than the broadcaster.");
					}
					action(arg1, arg2, arg3, arg4, arg5);
				}
			}
		}
		finally
		{
			EndBroadcast(list);
		}
	}

	protected override void OnDispose()
	{
		for (int i = 0; i < trigger.Length; i++)
		{
			BetterLinkedList<BattleTrigger> betterLinkedList = trigger[i];
			if (betterLinkedList != null)
			{
				BetterLinkedListNode<BattleTrigger> betterLinkedListNode = betterLinkedList.FirstNode;
				while (betterLinkedListNode != null)
				{
					BetterLinkedListNode<BattleTrigger> next = betterLinkedListNode.next;
					RemoveListener(betterLinkedListNode.value.listenerId);
					betterLinkedListNode = next;
				}
			}
		}
		nodeDict.Clear();
		nodeID = 0;
	}
}
