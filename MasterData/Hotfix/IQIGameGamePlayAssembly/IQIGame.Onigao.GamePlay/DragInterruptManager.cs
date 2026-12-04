using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class DragInterruptManager
{
	private static readonly HashSet<int> draggingNpcIds = new HashSet<int>();

	private static readonly HashSet<int> pausingNpcIds = new HashSet<int>();

	public static void StartDrag(HomeLandNpcEntity npcEntity)
	{
		if (npcEntity != null)
		{
			InterruptibleBehaviorTreeEngine interruptibleEngine = Singleton<NpcBehaviorTreeManager>.Instance.GetInterruptibleEngine(npcEntity.id);
			if (interruptibleEngine != null && interruptibleEngine.IsRunning && !interruptibleEngine.IsPaused)
			{
				draggingNpcIds.Add(npcEntity.id);
				pausingNpcIds.Add(npcEntity.id);
				interruptibleEngine.Pause();
				pausingNpcIds.Remove(npcEntity.id);
			}
		}
	}

	public static void EndDrag(HomeLandNpcEntity npcEntity)
	{
		if (npcEntity == null || pausingNpcIds.Contains(npcEntity.id) || !draggingNpcIds.Remove(npcEntity.id))
		{
			return;
		}
		InterruptibleBehaviorTreeEngine interruptibleEngine = Singleton<NpcBehaviorTreeManager>.Instance.GetInterruptibleEngine(npcEntity.id);
		if (interruptibleEngine != null)
		{
			if (interruptibleEngine.IsPaused)
			{
				interruptibleEngine.Resume();
			}
			else if (!interruptibleEngine.IsRunning)
			{
				interruptibleEngine.Start();
			}
		}
	}

	public static void EndDragAndEnter(HomeLandNpcEntity npcEntity, BehaviorTreeNode newNode)
	{
		if (npcEntity == null || newNode == null)
		{
			return;
		}
		draggingNpcIds.Remove(npcEntity.id);
		pausingNpcIds.Remove(npcEntity.id);
		InterruptibleBehaviorTreeEngine interruptibleEngine = Singleton<NpcBehaviorTreeManager>.Instance.GetInterruptibleEngine(npcEntity.id);
		if (interruptibleEngine != null)
		{
			interruptibleEngine.Stop();
			BehaviorTreeBlackboard blackboard = Singleton<NpcBehaviorTreeManager>.Instance.GetBlackboard(npcEntity.id);
			if (blackboard != null)
			{
				InterruptibleBehaviorTreeEngine interruptibleBehaviorTreeEngine = new InterruptibleBehaviorTreeEngine(newNode, blackboard);
				interruptibleBehaviorTreeEngine.Start();
				Singleton<NpcBehaviorTreeManager>.Instance.SetInterruptibleEngine(npcEntity.id, interruptibleBehaviorTreeEngine);
			}
		}
	}

	public static void EndDragAndInteract(HomeLandNpcEntity npcEntity, int targetEntityId = -1)
	{
		InteractActionNode newNode = new InteractActionNode(targetEntityId, HomeLandInteractType.Interaction, 3f, 1f);
		EndDragAndEnter(npcEntity, newNode);
	}

	public static void EndDragAndMove(HomeLandNpcEntity npcEntity, Vector2Int targetPosition)
	{
		MoveToMapPointNode newNode = new MoveToMapPointNode(targetPosition);
		EndDragAndEnter(npcEntity, newNode);
	}

	public static void EndDragAndPlayAnimation(HomeLandNpcEntity npcEntity, string animationName, float duration = 3f)
	{
		PlayAnimationNode newNode = new PlayAnimationNode(animationName, duration);
		EndDragAndEnter(npcEntity, newNode);
	}

	public static bool IsDragging(HomeLandNpcEntity npcEntity)
	{
		if (npcEntity != null)
		{
			return draggingNpcIds.Contains(npcEntity.id);
		}
		return false;
	}

	public static void ClearDragState(int npcId)
	{
		draggingNpcIds.Remove(npcId);
		pausingNpcIds.Remove(npcId);
	}

	public static void Clear()
	{
		draggingNpcIds.Clear();
		pausingNpcIds.Clear();
	}
}
