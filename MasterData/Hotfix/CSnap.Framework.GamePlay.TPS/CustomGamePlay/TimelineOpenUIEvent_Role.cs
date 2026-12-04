using CSnap.Core;
using CustomGamePlay.MessageService;
using Entitas;

namespace CustomGamePlay;

[TimelineEvent(ELogicTimelineEventType.OpenUIEvent_Role, typeof(LogicTimelineOpenUITrack_Role), 10)]
public class TimelineOpenUIEvent_Role : LogicTimelineDurationEventBase
{
	public string ScreenId;

	protected override void OnInit(World world, LogicTimelineDurationEventArgs durationEventArgs)
	{
	}

	protected override LogicTimelineDurationEventBase? OnCopyLogicTimelineEventBase()
	{
		TimelineOpenUIEvent oneObject = CommonObjectPool.Instance().GetOneObject<TimelineOpenUIEvent>();
		oneObject.ScreenId = ScreenId;
		return oneObject;
	}

	protected override void OnTrigger(float curFrameIndex)
	{
		Entity entity = OwnerWorld.GetEntity(OwnerEntityID);
		if (entity != null && entity.IsAutonomousEntity(OwnerWorld))
		{
			IMessageSystem service = OwnerWorld.GetService<IMessageSystem>("MessageService");
			service.DoBroadCast(50003u, ScreenId);
			FOpenUIParam openUIParam = GetOpenUIParam(curFrameIndex);
			service.DoBroadCast(50005u, openUIParam);
		}
	}

	protected FOpenUIParam GetOpenUIParam(float curFrameIndex)
	{
		float num = 30f;
		if (Track?.TimeLine != null)
		{
			num = Track.TimeLine.FrameRate;
		}
		float remainTime = num * ((float)EndFrame - curFrameIndex);
		return new FOpenUIParam(ScreenId, remainTime);
	}

	protected override void OnFinish()
	{
		if (LevelUtils.ChecKWorldValid(OwnerWorld))
		{
			Entity entity = OwnerWorld.GetEntity(OwnerEntityID);
			if (entity != null && entity.IsAutonomousEntity(OwnerWorld))
			{
				OwnerWorld.GetService<IMessageSystem>("MessageService").DoBroadCast(50004u, ScreenId);
			}
		}
	}

	public override void OnReset()
	{
		base.OnReset();
		ScreenId = string.Empty;
	}
}
