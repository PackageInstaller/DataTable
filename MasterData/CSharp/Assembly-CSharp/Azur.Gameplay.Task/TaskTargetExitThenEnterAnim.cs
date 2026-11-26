using System.Collections.Generic;
using Azur.Gameplay.Core.Play;
using UnityEngine;

namespace Azur.Gameplay.Task;

public class TaskTargetExitThenEnterAnim : TaskAnimationState
{
	private float exitPreAnimTime;

	private float exitAnimTime;

	private float enterAnimTime;

	private string exitPreAnimName = "";

	private string exitAnimName = "";

	private string enterAnimName = "";

	public TaskTargetExitThenEnterAnim(string exitPreAnimName, string exitAnimName, string enterAnimName, float exitPreAnimTime, float exitAnimTime, float enterAnimTime)
	{
		taskAnimType = TaskAnimType.Target;
		taskAnimState = TaskAnimState.ExitThenEnter;
		this.exitPreAnimTime = exitPreAnimTime;
		this.exitAnimTime = exitAnimTime;
		this.enterAnimTime = enterAnimTime;
		this.exitPreAnimName = exitPreAnimName;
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
		if (animations.Count <= 0 || (LastTaskAnimType == TaskAnimType.Target && LastTaskAnimState == TaskAnimState.OnlyExit))
		{
			List<Animation> nextAnimations = UIShowExecuteCallBack();
			if (nextAnimations == null || nextAnimations.Count == 0)
			{
				ForceEndCallBack();
				return;
			}
			CompleteDataUpdate();
			{
				foreach (Animation item2 in nextAnimations)
				{
					PlayAnimation(item2, enterAnimName);
					int item = TimerMgr.instance.Once((float f) =>
					{
						animCount++;
						if (animCount >= nextAnimations.Count)
						{
							UIShowExecuteEndCallBack(2, TaskChangeStateType.TaskTargetChange);
						}
					}, enterAnimTime);
					newAnimationTimerId.Add(item);
				}
				return;
			}
		}
		foreach (Animation item3 in animations)
		{
			PlayAnimation(item3, exitPreAnimName);
			int timerId = TimerMgr.instance.Once((float d) =>
			{
				animCount++;
				if (animCount >= animations.Count)
				{
					animCount = 0;
					foreach (Animation item4 in animations)
					{
						PlayAnimation(item4, exitAnimName);
						timerId = TimerMgr.instance.Once((float num) =>
						{
							animCount++;
							if (animCount >= animations.Count)
							{
								animCount = 0;
								List<Animation> nextAnimations2 = UIShowExecuteCallBack();
								CompleteDataUpdate();
								if (nextAnimations2 != null && nextAnimations2.Count != 0)
								{
									foreach (Animation item5 in nextAnimations2)
									{
										PlayAnimation(item5, enterAnimName);
										timerId = TimerMgr.instance.Once((float f) =>
										{
											animCount++;
											if (animCount >= nextAnimations2.Count)
											{
												UIShowExecuteEndCallBack(2, TaskChangeStateType.TaskTargetChange);
											}
										}, enterAnimTime);
										newAnimationTimerId.Add(timerId);
									}
									return;
								}
								UIShowExecuteEndCallBack(2, TaskChangeStateType.TaskTargetChange);
							}
						}, exitAnimTime);
						oldAnimationTimerId.Add(timerId);
					}
				}
			}, exitPreAnimTime);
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
