using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

[TimelineEvent(ELogicTimelineEventType.AnimationClipMonsterDurationEvent, typeof(LogicTimelineAnimationClipMonsterTrack), 10)]
public class TimelineAnimationClipMonsterEvent : LogicTimelineDurationEventBase
{
	public TimelineAnimationClipMonsterEventParam Param;

	public string AssembledAnimationClipPath;

	protected override void OnInit(World world, LogicTimelineDurationEventArgs durationEventArgs)
	{
		base.OnInit(world, durationEventArgs);
	}

	protected override LogicTimelineDurationEventBase? OnCopyLogicTimelineEventBase()
	{
		TimelineAnimationClipMonsterEvent oneObject = CommonObjectPool.Instance().GetOneObject<TimelineAnimationClipMonsterEvent>();
		oneObject.Param = Param;
		oneObject.AssembledAnimationClipPath = AssembledAnimationClipPath;
		return oneObject;
	}

	protected override void OnTrigger(float curFrameIndex)
	{
		PlayAnimation(curFrameIndex);
	}

	private void PlayAnimation(float curFrameIndex)
	{
		Entity entity = OwnerWorld.GetEntity(OwnerEntityID);
		if (entity != null)
		{
			float timeSinceTrigger = 0f;
			if (curFrameIndex > (float)StartFrame)
			{
				timeSinceTrigger = (curFrameIndex - (float)StartFrame) * 1f / 30f;
			}
			if (entity.GetEntityActor<IEntityActor>() is IAnimatorProxy animatorProxy && !string.IsNullOrEmpty(AssembledAnimationClipPath))
			{
				animatorProxy.PlayMontageThroughLogicSocket(AssembledAnimationClipPath, Param.FadeDuration, Param.Speed, (byte)Param.PlayType, timeSinceTrigger);
			}
		}
	}

	private void StopAnimation()
	{
		Entity entity = OwnerWorld.GetEntity(OwnerEntityID);
		if (entity != null && !PawnUtil.IsDead(entity) && entity.GetEntityActor<IEntityActor>() is IAnimatorProxy animatorProxy && !string.IsNullOrEmpty(AssembledAnimationClipPath))
		{
			animatorProxy.StopMotageThroughLogicSocket((byte)Param.PlayType);
		}
	}

	protected override void OnFinish()
	{
		base.OnFinish();
		if (Param.StopWhenFinish)
		{
			StopAnimation();
		}
	}

	public override void OnReset()
	{
		base.OnReset();
		Param = default;
		AssembledAnimationClipPath = string.Empty;
	}
}
