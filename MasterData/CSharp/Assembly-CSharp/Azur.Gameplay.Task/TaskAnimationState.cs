using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Play;
using UnityEngine;

namespace Azur.Gameplay.Task;

public class TaskAnimationState : ChainState
{
	protected TaskAnimState taskAnimState;

	protected TaskAnimType taskAnimType;

	protected TaskChangeStateType taskChangeStateType;

	protected ITaskAnimationHandler taskCell;

	protected Dictionary<int, TaskTargetChangeType> index2TaskDetailState;

	protected List<Animation> oldAnimations = new List<Animation>();

	protected List<Animation> newAnimations = new List<Animation>();

	protected List<int> oldAnimationTimerId = new List<int>();

	protected List<int> newAnimationTimerId = new List<int>();

	protected int animCount;

	protected Action existCallBack;

	protected Action endCallBack;

	public int taskId { get; private set; }

	public int refreshNodeId { get; private set; }

	public void SetExistCallBack(Action existCallBack)
	{
		this.existCallBack = existCallBack;
	}

	public void SetEndCallBack(Action endCallBack)
	{
		this.endCallBack = endCallBack;
	}

	public TaskAnimState GetTaskAnimState()
	{
		return taskAnimState;
	}

	public TaskAnimType GetTaskAnimType()
	{
		return taskAnimType;
	}

	public TaskChangeStateType GetTaskTargetChangeType()
	{
		return taskChangeStateType;
	}

	public ITaskAnimationHandler GetHandler()
	{
		return taskCell;
	}

	public Dictionary<int, TaskTargetChangeType> GetIndex2TaskDetailState()
	{
		return index2TaskDetailState ?? new Dictionary<int, TaskTargetChangeType>();
	}

	public TaskAnimationState GetNextState()
	{
		return nextState as TaskAnimationState;
	}

	public override void UpdateChainData(ITaskAnimationHandler taskCell, Dictionary<int, TaskTargetChangeType> index2TaskDetailState, TaskChangeStateType changeStateType, int taskId, int nodeId)
	{
		this.taskCell = taskCell;
		this.index2TaskDetailState = index2TaskDetailState;
		this.taskId = taskId;
		refreshNodeId = nodeId;
		taskChangeStateType = changeStateType;
		if (nextState != null)
		{
			nextState.UpdateChainData(taskCell, index2TaskDetailState, changeStateType, taskId, nodeId);
		}
	}

	public void CompleteDataUpdate()
	{
		if (existCallBack != null)
		{
			existCallBack();
		}
	}

	protected List<Animation> GetTaskGetOldAnimations()
	{
		oldAnimations.Clear();
		ITaskAnimationHandler handler = GetHandler();
		if (handler == null)
		{
			return oldAnimations;
		}
		List<Animation> list = handler.GetOldAnimations(GetIndex2TaskDetailState(), taskAnimType);
		if (list != null)
		{
			oldAnimations.AddRange(list);
		}
		return oldAnimations;
	}

	protected List<Animation> GetTaskGetNewAnimations()
	{
		newAnimations.Clear();
		ITaskAnimationHandler handler = GetHandler();
		if (handler == null)
		{
			return newAnimations;
		}
		(List<Animation>, int refreshNodeId) tuple = handler.GetNewAnimations(taskId, refreshNodeId, taskAnimType, taskAnimState, taskChangeStateType);
		List<Animation> item = tuple.Item1;
		int item2 = tuple.refreshNodeId;
		refreshNodeId = item2;
		if (item != null)
		{
			newAnimations.AddRange(item);
		}
		return newAnimations;
	}

	protected void RegisterTaskEvent()
	{
		GetHandler()?.RegisterAnimEvent();
	}

	protected void UnregisterTaskEvent()
	{
		GetHandler()?.UnregisterAnimEvent();
	}

	protected virtual List<Animation> UIInitExecuteCallBack()
	{
		oldAnimations.Clear();
		return oldAnimations;
	}

	protected virtual List<Animation> UIShowExecuteCallBack()
	{
		newAnimations.Clear();
		return newAnimations;
	}

	public void UIShowExecuteEndCallBack(int taskTraceChangeType, TaskChangeStateType taskChangeReason)
	{
		GetHandler()?.OnAnimationEnd(taskId, refreshNodeId, taskTraceChangeType, taskChangeReason);
		ForceEndCallBack();
	}

	public void ForceEndCallBack()
	{
		if (endCallBack != null)
		{
			endCallBack();
		}
	}

	protected void PlayAnimation(Animation animation, string animName)
	{
		if (animation != null)
		{
			animation.Stop();
			animation.Play(animName);
		}
	}

	protected void StopAnimation(Animation animation)
	{
		if (animation != null)
		{
			animation.Stop();
		}
	}

	public virtual void StopTaskState()
	{
		for (int i = 0; i < oldAnimations.Count; i++)
		{
			if (oldAnimations.get_Item(i) != null)
			{
				oldAnimations.get_Item(i)?.Stop();
			}
		}
		for (int j = 0; j < newAnimations.Count; j++)
		{
			if (newAnimations.get_Item(j) != null)
			{
				newAnimations.get_Item(j)?.Stop();
			}
		}
		for (int k = 0; k < oldAnimationTimerId.Count; k++)
		{
			TimerMgr.instance.Stop(oldAnimationTimerId.get_Item(k));
		}
		for (int l = 0; l < newAnimationTimerId.Count; l++)
		{
			TimerMgr.instance.Stop(newAnimationTimerId.get_Item(l));
		}
		oldAnimationTimerId.Clear();
		newAnimationTimerId.Clear();
		oldAnimations.Clear();
		newAnimations.Clear();
	}
}
