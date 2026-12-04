using CSnap.Core;
using FluxEnum;

namespace CustomGamePlay;

[TimelineEvent(ELogicTimelineEventType.ActionEventInstantEvent, typeof(LogicTimelineActionEventTrack), 10)]
public class TimelineActionEvent : LogicTimelineInstantEventBase
{
	public EActionType ActionType;

	protected override void OnInit(World world, LogicTimelineInstantEventArgs instantArgs)
	{
		base.OnInit(world, instantArgs);
	}

	protected override LogicTimelineInstantEventBase? OnCopyLogicTimelineEventBase()
	{
		TimelineActionEvent oneObject = CommonObjectPool.Instance().GetOneObject<TimelineActionEvent>();
		oneObject.ActionType = ActionType;
		return oneObject;
	}

	protected override void OnExecute(float curFrameIndex)
	{
		base.OnExecute(curFrameIndex);
		if (ActionType == EActionType.Suicide && (OwnerWorld.IsRunningDedicatedServer() || OwnerWorld.IsStandalone))
		{
			OwnerWorld.GetEntity(OwnerEntityID).GetComponent<BaseCombatActorComponent, Game>().BaseCombatActor.KillActorImmediately();
		}
	}

	public override void OnReset()
	{
		base.OnReset();
		ActionType = EActionType.None;
	}
}
