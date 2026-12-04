using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.Logic;

public static class ExtendBattleTrigger
{
	public static BetterLinkedListNode<BattleTrigger> GetAfterNodeWithPriority(this BetterLinkedList<BattleTrigger> rList, int nPriority)
	{
		for (BetterLinkedListNode<BattleTrigger> betterLinkedListNode = rList.FirstNode; betterLinkedListNode != null; betterLinkedListNode = betterLinkedListNode.next)
		{
			if (betterLinkedListNode.value.priority > nPriority)
			{
				return betterLinkedListNode;
			}
		}
		return null;
	}

	public static BetterLinkedListNode<BattleTrigger> GetFirstTriggerWithPriority(this BetterLinkedList<BattleTrigger> rList, int nPriority)
	{
		for (BetterLinkedListNode<BattleTrigger> betterLinkedListNode = rList.LastNode; betterLinkedListNode != null; betterLinkedListNode = betterLinkedListNode.prev)
		{
			if (betterLinkedListNode.value.priority < nPriority)
			{
				return betterLinkedListNode.next;
			}
		}
		return null;
	}
}
