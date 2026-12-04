using System;
using CSnap.Core;

namespace CustomGamePlay;

[TimelineEvent(ELogicTimelineEventType.ProcedureMoveInstantEvent, typeof(LogicTimelineProcedureMoveTrack), 10)]
public class TimelineProcedureMoveEvent : LogicTimelineInstantEventBase
{
	public int MovementConfig;

	private Action<MovementConfigBase, object> _afterLoadAssetAction;

	private bool PlayingTimeLine;

	public TimelineProcedureMoveEvent()
	{
		_afterLoadAssetAction = AfterLoadAssetAction;
	}

	protected override void OnInit(World world, LogicTimelineInstantEventArgs instantArgs)
	{
	}

	protected override LogicTimelineInstantEventBase? OnCopyLogicTimelineEventBase()
	{
		TimelineProcedureMoveEvent oneObject = CommonObjectPool.Instance().GetOneObject<TimelineProcedureMoveEvent>();
		oneObject.MovementConfig = MovementConfig;
		return oneObject;
	}

	protected override void OnExecute(float curFrameIndex)
	{
		if (MovementConfig != 0)
		{
			MovementConfigBase moveConfigById = MoveUtil.GetMoveConfigById(OwnerWorld, MovementConfig);
			if (moveConfigById != null)
			{
				PlayingTimeLine = true;
				AfterLoadAssetAction(moveConfigById, null);
			}
		}
	}

	private void AfterLoadAssetAction(MovementConfigBase moveConfigs, object param)
	{
		if (PlayingTimeLine)
		{
			MoveUtil.ChangeMoveState(OwnerWorld, OwnerWorld.GetEntity(OwnerEntityID), OwnerEntityID, moveConfigs);
		}
	}

	public override void OnReset()
	{
		base.OnReset();
		PlayingTimeLine = false;
		MovementConfig = 0;
	}
}
