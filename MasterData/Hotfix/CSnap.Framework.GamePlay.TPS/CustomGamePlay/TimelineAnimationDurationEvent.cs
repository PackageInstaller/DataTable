using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

[TimelineEvent(ELogicTimelineEventType.AnimationDurationEvent, typeof(LogicTimelineAnimationDurationTrack), 20)]
public class TimelineAnimationDurationEvent : LogicTimelineDurationEventBase
{
	public string AnimationName = "";

	public byte RoleAnimLayer;

	public float PlayRate = 1f;

	protected override void OnInit(World world, LogicTimelineDurationEventArgs durationEventArgs)
	{
	}

	protected override LogicTimelineDurationEventBase? OnCopyLogicTimelineEventBase()
	{
		TimelineAnimationDurationEvent oneObject = CommonObjectPool.Instance().GetOneObject<TimelineAnimationDurationEvent>();
		oneObject.AnimationName = AnimationName;
		oneObject.RoleAnimLayer = RoleAnimLayer;
		oneObject.PlayRate = PlayRate;
		return oneObject;
	}

	protected override void OnTrigger(float curFrameIndex)
	{
		Entity entity = OwnerWorld.GetEntity(OwnerEntityID);
		if (entity != null && entity.GetEntityActor<IEntityActor>() is IAnimatorProxy animatorProxy && AnimationName != "")
		{
			RoleAnimLayer = animatorProxy.PlayMontage(AnimationName, RoleAnimLayer, PlayRate);
		}
	}

	protected override void OnFinish()
	{
		Entity entity = OwnerWorld.GetEntity(OwnerEntityID);
		if (entity != null && entity.GetEntityActor<IEntityActor>() is IAnimatorProxy animatorProxy && AnimationName != "" && animatorProxy.GetCurrentMontageNameByLayer(RoleAnimLayer) == AnimationName)
		{
			animatorProxy.PlayMontage(string.Empty, RoleAnimLayer, PlayRate);
		}
	}

	public override void OnReset()
	{
		base.OnReset();
		AnimationName = string.Empty;
		RoleAnimLayer = 0;
		PlayRate = 1f;
	}
}
