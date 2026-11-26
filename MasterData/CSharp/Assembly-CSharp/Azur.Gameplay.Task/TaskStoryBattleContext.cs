using System;

namespace Azur.Gameplay.Task;

public sealed class TaskStoryBattleContext
{
	private Action m_PendingPlayAction;

	private Action m_PendingCancelAction;

	public long ContextId { get; }

	public int TaskId { get; }

	public int StoryId { get; }

	public TaskStoryTriggerSource TriggerSource { get; }

	public TaskStoryBattleSnapshot BattleSnapshot { get; }

	public ETaskStoryBattleContextState State { get; private set; }

	public ETaskStoryBattleCancelReason CancelReason { get; private set; }

	internal bool HasPendingPlayAction => m_PendingPlayAction != null;

	internal TaskStoryBattleContext(long contextId, int taskId, int storyId, TaskStoryTriggerSource triggerSource, TaskStoryBattleSnapshot battleSnapshot)
	{
		ContextId = contextId;
		TaskId = taskId;
		StoryId = storyId;
		TriggerSource = triggerSource;
		BattleSnapshot = battleSnapshot;
		State = ETaskStoryBattleContextState.Prepared;
		CancelReason = ETaskStoryBattleCancelReason.None;
	}

	internal void SetCancelReason(ETaskStoryBattleCancelReason cancelReason)
	{
		CancelReason = cancelReason;
	}

	internal bool TryChangeState(ETaskStoryBattleContextState nextState)
	{
		if (!(State switch
		{
			ETaskStoryBattleContextState.Prepared => nextState == ETaskStoryBattleContextState.BreakingBattle || nextState == ETaskStoryBattleContextState.Started || nextState == ETaskStoryBattleContextState.Cancelled, 
			ETaskStoryBattleContextState.BreakingBattle => nextState == ETaskStoryBattleContextState.Started || nextState == ETaskStoryBattleContextState.Cancelled, 
			ETaskStoryBattleContextState.Started => nextState == ETaskStoryBattleContextState.EndReceived, 
			ETaskStoryBattleContextState.EndReceived => nextState == ETaskStoryBattleContextState.Completed, 
			_ => false, 
		}))
		{
			return false;
		}
		State = nextState;
		return true;
	}

	internal bool TrySetPendingPlayAction(Action playAction, Action cancelAction)
	{
		if (playAction == null || m_PendingPlayAction != null)
		{
			return false;
		}
		m_PendingPlayAction = playAction;
		m_PendingCancelAction = cancelAction;
		return true;
	}

	internal Action TakePendingPlayAction()
	{
		Action pendingPlayAction = m_PendingPlayAction;
		m_PendingPlayAction = null;
		return pendingPlayAction;
	}

	internal Action TakePendingCancelAction()
	{
		Action pendingCancelAction = m_PendingCancelAction;
		m_PendingPlayAction = null;
		m_PendingCancelAction = null;
		return pendingCancelAction;
	}

	internal void ClearPendingPlayAction()
	{
		m_PendingPlayAction = null;
		m_PendingCancelAction = null;
	}
}
