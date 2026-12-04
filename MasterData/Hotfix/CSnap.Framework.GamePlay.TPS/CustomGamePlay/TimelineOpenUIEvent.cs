using CSnap.Core;
using CustomGamePlay.MessageService;
using Entitas;

namespace CustomGamePlay;

[TimelineEvent(ELogicTimelineEventType.OpenUIEvent, typeof(LogicTimelineOpenUITrack), 10)]
public class TimelineOpenUIEvent : LogicTimelineDurationEventBase
{
	public string ScreenId;

	public bool IsOnlyTarget;

	private uint targetEntityId;

	protected override void OnInit(World world, LogicTimelineDurationEventArgs durationEventArgs)
	{
	}

	protected override LogicTimelineDurationEventBase? OnCopyLogicTimelineEventBase()
	{
		TimelineOpenUIEvent oneObject = CommonObjectPool.Instance().GetOneObject<TimelineOpenUIEvent>();
		oneObject.ScreenId = ScreenId;
		oneObject.IsOnlyTarget = IsOnlyTarget;
		return oneObject;
	}

	protected override void OnTrigger(float curFrameIndex)
	{
		if (!IsOnlyTarget)
		{
			OwnerWorld.GetService<IMessageSystem>("MessageService").DoBroadCast(50001u, ScreenId);
			return;
		}
		Entity entity = OwnerWorld.GetEntity(OwnerEntityID);
		if (entity == null)
		{
			return;
		}
		AIReplicationStateComponent component = entity.GetComponent<AIReplicationStateComponent, Game>();
		if (component != null)
		{
			Entity entity2 = OwnerWorld.GetEntity(component.CurrentTargetEntityId);
			if (entity2 != null && entity2.IsAutonomousEntity(OwnerWorld))
			{
				OwnerWorld.GetService<IMessageSystem>("MessageService").DoBroadCast(50001u, ScreenId);
				targetEntityId = component.CurrentTargetEntityId;
			}
		}
	}

	protected override void OnFinish()
	{
		if (!LevelUtils.ChecKWorldValid(OwnerWorld))
		{
			return;
		}
		if (!IsOnlyTarget)
		{
			OwnerWorld.GetService<IMessageSystem>("MessageService").DoBroadCast(50002u, ScreenId);
			return;
		}
		if (targetEntityId != 0)
		{
			OwnerWorld.GetService<IMessageSystem>("MessageService").DoBroadCast(50002u, ScreenId);
		}
		targetEntityId = 0u;
	}

	public override void OnReset()
	{
		base.OnReset();
		ScreenId = string.Empty;
		IsOnlyTarget = false;
		targetEntityId = 0u;
	}
}
