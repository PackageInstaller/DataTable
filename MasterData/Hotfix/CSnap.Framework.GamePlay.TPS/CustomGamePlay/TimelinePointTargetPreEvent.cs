using CSnap.Core;
using CSnap.Math;

namespace CustomGamePlay;

[TimelineEvent(ELogicTimelineEventType.PointTargetPreDurationEvent, typeof(TimelinePointTargetPreTrack), 10)]
public class TimelinePointTargetPreEvent : LogicTimelineDurationEventBase
{
	public AbilityPointTargetPreEventParam Param;

	protected override void OnInit(World world, LogicTimelineDurationEventArgs durationEventArgs)
	{
	}

	protected override LogicTimelineDurationEventBase? OnCopyLogicTimelineEventBase()
	{
		TimelinePointTargetPreEvent oneObject = CommonObjectPool.Instance().GetOneObject<TimelinePointTargetPreEvent>();
		oneObject.Param = Param;
		return oneObject;
	}

	protected override void OnTrigger(float curFrameIndex)
	{
		if (OwnerWorld.GetEntity(OwnerEntityID) != null && OwnerWorld.GetEntity(OwnerEntityID).IsAutonomousEntity(OwnerWorld))
		{
			LocalAbilityTargetPreSingletonComponent singletonComponent = OwnerWorld.GetSingletonComponent<LocalAbilityTargetPreSingletonComponent>();
			if (singletonComponent != null)
			{
				singletonComponent.Request = new LocalAbilityTargetPreRequest
				{
					AbilityTargetType = EAbilityTargetChooseType.Point,
					Param = Param
				};
			}
		}
	}

	protected override void OnFinish()
	{
		if (OwnerWorld.GetEntity(OwnerEntityID) != null && OwnerWorld.GetEntity(OwnerEntityID).IsAutonomousEntity(OwnerWorld))
		{
			LocalAbilityTargetPreSingletonComponent singletonComponent = OwnerWorld.GetSingletonComponent<LocalAbilityTargetPreSingletonComponent>();
			PlayerAimViewComponent playerAimViewComponent = OwnerWorld.GetEntity(OwnerEntityID)?.GetComponent<PlayerAimViewComponent, Game>();
			if (playerAimViewComponent != null && singletonComponent != null)
			{
				playerAimViewComponent.AbilityTargetPosition = singletonComponent.Position;
				playerAimViewComponent.AbilityTargetRotation = math.degrees(singletonComponent.Rotation.ToEular());
				singletonComponent.OnReset();
			}
		}
	}

	public override void OnReset()
	{
		base.OnReset();
		Param = default;
	}
}
