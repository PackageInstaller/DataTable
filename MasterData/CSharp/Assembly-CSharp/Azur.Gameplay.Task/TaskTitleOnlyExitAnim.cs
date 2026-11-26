using System.Collections.Generic;
using Azur.Gameplay.Core.Play;
using UnityEngine;

namespace Azur.Gameplay.Task;

public class TaskTitleOnlyExitAnim : TaskAnimationState
{
	private float exitAnimTime;

	private string exitAnimName = "";

	public TaskTitleOnlyExitAnim(string exitAnimName, float exitAnimTime)
	{
		taskAnimType = TaskAnimType.Title;
		taskAnimState = TaskAnimState.OnlyExit;
		this.exitAnimTime = exitAnimTime;
		this.exitAnimName = exitAnimName;
	}

	public override void OnEnter()
	{
		base.OnEnter();
	}

	public override void OnExit()
	{
		base.OnExit();
	}

	public override void OnExecute(TaskAnimType LastTaskAnimType = TaskAnimType.None, TaskAnimState LastTaskAnimState = TaskAnimState.None)
	{
		base.OnExecute();
		List<Animation> animations = UIInitExecuteCallBack();
		CompleteDataUpdate();
		animCount = 0;
		if (animations == null || animations.Count == 0)
		{
			ForceEndCallBack();
			return;
		}
		foreach (Animation item2 in animations)
		{
			PlayAnimation(item2, exitAnimName);
			int item = TimerMgr.instance.Once((float d) =>
			{
				animCount++;
				if (animCount >= animations.Count)
				{
					UIShowExecuteEndCallBack(1, TaskChangeStateType.TaskTraceEnd);
				}
			}, exitAnimTime);
			oldAnimationTimerId.Add(item);
		}
	}

	protected override List<Animation> UIInitExecuteCallBack()
	{
		UnregisterTaskEvent();
		return GetTaskGetOldAnimations();
	}

	public override void StopTaskState()
	{
		for (int i = 0; i < oldAnimationTimerId.Count; i++)
		{
			TimerMgr.instance.Stop(oldAnimationTimerId.get_Item(i));
		}
		for (int j = 0; j < newAnimationTimerId.Count; j++)
		{
			TimerMgr.instance.Stop(newAnimationTimerId.get_Item(j));
		}
		oldAnimationTimerId.Clear();
		newAnimationTimerId.Clear();
		oldAnimations.Clear();
		newAnimations.Clear();
	}
}
