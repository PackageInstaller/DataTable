using System.Collections.Generic;
using Azur.Gameplay.Core.Play;
using UnityEngine;

namespace Azur.Gameplay.Task;

public class TaskTargetOnlyExitAnim : TaskAnimationState
{
	private float preExitAnimTime;

	private float exitAnimTime;

	private string preExitAnimName = "";

	private string exitAnimName = "";

	public TaskTargetOnlyExitAnim(string preExitAnimName, string exitAnimName, float preExitAnimTime, float exitAnimTime)
	{
		taskAnimType = TaskAnimType.Target;
		taskAnimState = TaskAnimState.OnlyExit;
		this.preExitAnimTime = preExitAnimTime;
		this.exitAnimTime = exitAnimTime;
		this.preExitAnimName = preExitAnimName;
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
		animCount = 0;
		List<Animation> animations = UIInitExecuteCallBack();
		CompleteDataUpdate();
		if (animations == null || animations.Count == 0)
		{
			ForceEndCallBack();
			return;
		}
		foreach (Animation animation in animations)
		{
			PlayAnimation(animation, preExitAnimName);
			int item = TimerMgr.instance.Once((float d) =>
			{
				StopAnimation(animation);
				animCount++;
				if (animCount >= animations.Count)
				{
					animCount = 0;
					foreach (Animation item3 in animations)
					{
						PlayAnimation(item3, exitAnimName);
						int item2 = TimerMgr.instance.Once((float f) =>
						{
							animCount++;
							if (animCount >= animations.Count)
							{
								UIShowExecuteEndCallBack(2, TaskChangeStateType.TaskTargetChange);
							}
						}, exitAnimTime);
						oldAnimationTimerId.Add(item2);
					}
				}
			}, preExitAnimTime);
			oldAnimationTimerId.Add(item);
		}
	}

	protected override List<Animation> UIInitExecuteCallBack()
	{
		UnregisterTaskEvent();
		return GetTaskGetOldAnimations();
	}
}
