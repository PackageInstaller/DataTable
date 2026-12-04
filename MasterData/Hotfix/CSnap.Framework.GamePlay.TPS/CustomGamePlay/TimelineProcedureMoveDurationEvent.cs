using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

[TimelineEvent(ELogicTimelineEventType.ProcedureMoveDurationEvent, typeof(LogicTimelineProcedureMoveDurationTrack), 10)]
public class TimelineProcedureMoveDurationEvent : LogicTimelineDurationEventBase
{
	public int MovementConfig;

	protected override void OnInit(World world, LogicTimelineDurationEventArgs durationEventArgs)
	{
	}

	protected override LogicTimelineDurationEventBase? OnCopyLogicTimelineEventBase()
	{
		TimelineProcedureMoveDurationEvent oneObject = CommonObjectPool.Instance().GetOneObject<TimelineProcedureMoveDurationEvent>();
		oneObject.MovementConfig = MovementConfig;
		return oneObject;
	}

	protected override void OnTrigger(float curFrameIndex)
	{
		MovementConfigBase moveConfigById = MoveUtil.GetMoveConfigById(OwnerWorld, MovementConfig);
		if (!(moveConfigById == null))
		{
			MoveUtil.ChangeMoveState(OwnerWorld, OwnerWorld.GetEntity(OwnerEntityID), OwnerEntityID, moveConfigById);
		}
	}

	protected override void OnFinish()
	{
		MovementConfigBase moveConfigById = MoveUtil.GetMoveConfigById(OwnerWorld, MovementConfig);
		if (moveConfigById == null)
		{
			return;
		}
		Entity entity = OwnerWorld.GetEntity(OwnerEntityID);
		if (entity == null)
		{
			return;
		}
		if (!moveConfigById.isAdditiveMove)
		{
			MovementFSMComponent component = entity.GetComponent<MovementFSMComponent, Game>();
			if (component != null && (uint)component.MoveState == moveConfigById.eMoveState)
			{
				MoveUtil.ChangeMoveState(OwnerWorld, OwnerWorld.GetEntity(OwnerEntityID), EMoveState.Idle);
			}
		}
		else
		{
			AdditiveMovementFSMComponent component2 = entity.GetComponent<AdditiveMovementFSMComponent, Game>();
			if (component2 != null && (uint)component2.MoveState == moveConfigById.eMoveState)
			{
				MoveUtil.ChangeMoveState(OwnerWorld, OwnerWorld.GetEntity(OwnerEntityID), EAdditiveMoveState.Idle);
			}
		}
	}

	public override void OnReset()
	{
		base.OnReset();
		MovementConfig = 0;
	}
}
