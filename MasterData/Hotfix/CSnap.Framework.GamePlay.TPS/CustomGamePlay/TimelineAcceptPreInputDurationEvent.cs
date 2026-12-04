using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

[TimelineEvent(ELogicTimelineEventType.AcceptPreInputEvent, typeof(TimelineAcceptPreInputDurationTrack), 10)]
public class TimelineAcceptPreInputDurationEvent : LogicTimelineDurationEventBase
{
	protected EventRunnerContext _context;

	protected override void OnInit(World world, LogicTimelineDurationEventArgs durationEventArgs)
	{
	}

	public override void SetEventRunnerContext(EventRunnerContext context)
	{
		_context = context;
	}

	protected override LogicTimelineDurationEventBase? OnCopyLogicTimelineEventBase()
	{
		return CommonObjectPool.Instance().GetOneObject<TimelineAcceptPreInputDurationEvent>();
	}

	protected override void OnTrigger(float curFrameIndex)
	{
		Entity entity = OwnerWorld.GetEntity(OwnerEntityID);
		if (entity != null && _context != null && _context.ParentAbilityPhase != null && entity.IsAutonomousEntity(OwnerWorld))
		{
			_context.ParentAbilityPhase.CanAcceptPreInput = true;
		}
	}

	protected override void OnFinish()
	{
		if (_context != null && _context.ParentAbilityPhase != null)
		{
			_context.ParentAbilityPhase.CanAcceptPreInput = false;
		}
	}

	public override void OnReset()
	{
		base.OnReset();
		_context = null;
	}
}
