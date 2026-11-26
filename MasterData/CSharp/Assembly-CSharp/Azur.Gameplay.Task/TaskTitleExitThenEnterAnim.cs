using System.Collections.Generic;
using Azur.Gameplay.Core.Play;
using UnityEngine;

namespace Azur.Gameplay.Task;

public class TaskTitleExitThenEnterAnim : TaskAnimationState
{
	private float exitAnimTime;

	private float enterAnimTime;

	private string exitAnimName = "";

	private string enterAnimName = "";

	public TaskTitleExitThenEnterAnim(string exitAnimName, string enterAnimName, float exitAnimTime, float enterAnimTime)
	{
		taskAnimType = TaskAnimType.Title;
		taskAnimState = TaskAnimState.ExitThenEnter;
		this.exitAnimTime = exitAnimTime;
		this.enterAnimTime = enterAnimTime;
		this.exitAnimName = exitAnimName;
		this.enterAnimName = enterAnimName;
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
		animCount = 0;
		List<Animation> animations = UIInitExecuteCallBack();
		if (animations == null || animations.Count == 0)
		{
			ForceEndCallBack();
			return;
		}
		foreach (Animation item in animations)
		{
			PlayAnimation(item, exitAnimName);
			int timerId = TimerMgr.instance.Once((float d) =>
			{
				animCount++;
				if (animCount >= animations.Count)
				{
					animCount = 0;
					List<Animation> nextAnimations = UIShowExecuteCallBack();
					CompleteDataUpdate();
					foreach (Animation item2 in nextAnimations)
					{
						PlayAnimation(item2, enterAnimName);
						timerId = TimerMgr.instance.Once((float f) =>
						{
							animCount++;
							if (animCount >= nextAnimations.Count)
							{
								UIShowExecuteEndCallBack(1, TaskChangeStateType.TaskTraceChange);
							}
						}, enterAnimTime);
						newAnimationTimerId.Add(timerId);
					}
				}
			}, exitAnimTime);
			oldAnimationTimerId.Add(timerId);
		}
	}

	protected override List<Animation> UIInitExecuteCallBack()
	{
		UnregisterTaskEvent();
		return GetTaskGetOldAnimations();
	}

	protected override List<Animation> UIShowExecuteCallBack()
	{
		RegisterTaskEvent();
		return GetTaskGetNewAnimations();
	}
}
