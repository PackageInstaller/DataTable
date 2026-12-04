using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

[TimelineEvent(ELogicTimelineEventType.AnimationInstantEvent, typeof(LogicTimelineAnimationTrack), 10)]
public class TimelineAnimationEvent : LogicTimelineInstantEventBase
{
	public string AnimationName = "";

	public byte RoleAnimLayer;

	public float PlayRate = 1f;

	protected override void OnInit(World world, LogicTimelineInstantEventArgs instantArgs)
	{
	}

	protected override LogicTimelineInstantEventBase? OnCopyLogicTimelineEventBase()
	{
		TimelineAnimationEvent oneObject = CommonObjectPool.Instance().GetOneObject<TimelineAnimationEvent>();
		oneObject.AnimationName = AnimationName;
		oneObject.RoleAnimLayer = RoleAnimLayer;
		oneObject.PlayRate = PlayRate;
		return oneObject;
	}

	protected override void OnExecute(float curFrameIndex)
	{
		Entity entity = OwnerWorld.GetEntity(OwnerEntityID);
		if (entity != null && entity.GetEntityActor<IEntityActor>() is IAnimatorProxy animatorProxy && AnimationName != "")
		{
			animatorProxy.PlayMontage(AnimationName, RoleAnimLayer, PlayRate);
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
