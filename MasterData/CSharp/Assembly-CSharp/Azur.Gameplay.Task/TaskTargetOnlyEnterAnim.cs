using System.Collections.Generic;
using Azur.Gameplay.Core.Play;
using UnityEngine;

namespace Azur.Gameplay.Task;

public class TaskTargetOnlyEnterAnim : TaskAnimationState
{
	private float enterAnimTime;

	private string enterAnimName = "";

	public TaskTargetOnlyEnterAnim(string enterAnimName, float enterAnimTime)
	{
		taskAnimType = TaskAnimType.Target;
		taskAnimState = TaskAnimState.OnlyEnter;
		this.enterAnimTime = enterAnimTime;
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
		CompleteDataUpdate();
		if (animations == null || animations.Count == 0)
		{
			ForceEndCallBack();
			return;
		}
		foreach (Animation item2 in animations)
		{
			PlayAnimation(item2, enterAnimName);
			int item = TimerMgr.instance.Once((float d) =>
			{
				animCount++;
				if (animCount >= animations.Count)
				{
					UIShowExecuteEndCallBack(2, TaskChangeStateType.TaskNodeStart);
				}
			}, enterAnimTime);
			newAnimationTimerId.Add(item);
		}
	}

	protected override List<Animation> UIInitExecuteCallBack()
	{
		RegisterTaskEvent();
		return GetTaskGetNewAnimations();
	}
}
