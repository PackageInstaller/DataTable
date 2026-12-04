#define LOG_PUBLISH
using CSnap.Core;
using CustomGamePlay.MessageService;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

public class TimelinePlayableSystem : SystemBase, IExecuteSystem, ISystem
{
	public void Execute()
	{
		GetWorld();
		GameFaceDataComponent singletonComponent = GetSingletonComponent<GameFaceDataComponent>();
		if (singletonComponent == null)
		{
			Log.Error("[TimelinePlayableSystem] GameFaceDataComponent is null");
			return;
		}
		CheckTimelineEnd(singletonComponent);
		if (singletonComponent.bNeedPlayTimeline)
		{
			int timelineInstanceId = singletonComponent.TimelineInstanceId;
			singletonComponent.bNeedPlayTimeline = false;
			singletonComponent.TimelineInstanceId = 0;
			TimeLineInstance timeLineInstance = GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbTimeLineInstance.Get(timelineInstanceId);
			if (timeLineInstance == null)
			{
				Log.Error($"[TimelinePlayableSystem] Launch Timeline Error!!! Cannot Find Data In TimeLineInstance!!! id:[{timelineInstanceId}]");
			}
			else
			{
				LaunchTimeline(singletonComponent, timeLineInstance);
			}
		}
	}

	private void LaunchTimeline(GameFaceDataComponent component, TimeLineInstance _timeLineInstance)
	{
		World world = GetWorld();
		if (ReliableMsgManager.Alloc(ReliableEventIndex<TimelineNotifyReliable>.Index) is TimelineNotifyReliable timelineNotifyReliable)
		{
			timelineNotifyReliable.TimelineId = _timeLineInstance.Id;
			ReliableEventUtil.ServerSendReliableEvent(world, timelineNotifyReliable);
			component.TimelineWaitTime = _timeLineInstance.ServerWaitTime;
			component.CurPlayingTimeLineId = _timeLineInstance.Id;
			GetSingletonComponent<GameStateComponent>().SetDisableAI(DisableAIType.Timeline, b: true);
		}
	}

	private void CheckTimelineEnd(GameFaceDataComponent component)
	{
		if (component.TimelineWaitTime > 0f)
		{
			float currentFrameCommandFrameInterval = GetWorld().CurrentFrameCommandFrameInterval;
			component.TimelineWaitTime -= currentFrameCommandFrameInterval;
			if (component.TimelineWaitTime <= 0f)
			{
				component.TimelineWaitTime = 0f;
				OnWaitTimelineEnd(component);
			}
		}
	}

	private void OnWaitTimelineEnd(GameFaceDataComponent component)
	{
		int curPlayingTimeLineId = component.CurPlayingTimeLineId;
		component.CurPlayingTimeLineId = 0;
		GetSingletonComponent<GameStateComponent>().SetDisableAI(DisableAIType.Timeline, b: false);
		GetWorld().GetService<IMessageSystem>("MessageService").DoBroadCast(3304u, curPlayingTimeLineId);
	}
}
