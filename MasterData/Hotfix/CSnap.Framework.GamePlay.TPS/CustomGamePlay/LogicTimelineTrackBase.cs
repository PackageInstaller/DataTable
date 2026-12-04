using System.Collections.Generic;
using CSnap.Core;
using Entitas;
using Newtonsoft.Json;

namespace CustomGamePlay;

public abstract class LogicTimelineTrackBase : IResetable
{
	[JsonIgnore]
	private LogicTimeLineBase _timeLine;

	public List<LogicTimelineEventBase> TrackEventList = new List<LogicTimelineEventBase>();

	private int _endFrameIndex;

	[JsonIgnore]
	public LogicTimeLineBase TimeLine => _timeLine;

	[JsonIgnore]
	public abstract ELogicTimelineExecuteType LogicTimelineExecuteType { get; }

	internal void SetTimeLine(LogicTimeLineBase timeLine)
	{
		_timeLine = timeLine;
	}

	public LogicTimelineTrackBase CopyLogicTimelineTrackBase()
	{
		LogicTimelineTrackBase logicTimelineTrackBase = CommonObjectPool.Instance().GetOneObject(GetType()) as LogicTimelineTrackBase;
		logicTimelineTrackBase._endFrameIndex = _endFrameIndex;
		for (int i = 0; i < TrackEventList.Count; i++)
		{
			LogicTimelineEventBase logicTimelineEventBase = TrackEventList.get_Item(i).CopyLogicTimelineEventBase();
			if (logicTimelineEventBase != null)
			{
				logicTimelineTrackBase.AddLogicTimelineEvent(logicTimelineEventBase);
			}
		}
		return logicTimelineTrackBase;
	}

	public void ResetPlayState()
	{
		OnResetPlayState();
		for (int i = 0; i < TrackEventList.Count; i++)
		{
			TrackEventList.get_Item(i).ResetPlayState();
		}
	}

	public virtual void OnResetPlayState()
	{
	}

	public virtual void BindingContext(World world, FTimelineContext timelineContext)
	{
		for (int i = 0; i < TrackEventList.Count; i++)
		{
			TrackEventList.get_Item(i).BindingContext(world, timelineContext);
		}
	}

	public void AddLogicTimelineEvent(LogicTimelineEventBase logicTimelineEventBase)
	{
		TrackEventList.Add(logicTimelineEventBase);
		logicTimelineEventBase.SetTrack(this);
		RefreshEndFrameIndex();
	}

	public void RemoveLogicTimelineEvent(LogicTimelineEventBase logicTimelineEventBase)
	{
		if (TrackEventList.Remove(logicTimelineEventBase))
		{
			logicTimelineEventBase.SetTrack(null);
			RefreshEndFrameIndex();
		}
	}

	public void DoExecute(float curFrameIndex)
	{
		for (int i = 0; i < TrackEventList.Count; i++)
		{
			if (TrackEventList.get_Item(i).ShouldDoExecute(curFrameIndex))
			{
				TrackEventList.get_Item(i).Execute(curFrameIndex);
			}
			else if (TrackEventList.get_Item(i) is LogicTimelineDurationEventBase { HasTriggered: not false, HasFinished: false } logicTimelineDurationEventBase)
			{
				logicTimelineDurationEventBase.Finish();
			}
		}
	}

	public int GetEndFrameIndex()
	{
		return _endFrameIndex;
	}

	public void RefreshEndFrameIndex()
	{
		_endFrameIndex = 0;
		for (int i = 0; i < TrackEventList.Count; i++)
		{
			if (TrackEventList.get_Item(i).GetEndFrameIndex() > _endFrameIndex)
			{
				_endFrameIndex = TrackEventList.get_Item(i).GetEndFrameIndex();
			}
		}
	}

	public void SetEventRunnerContext(EventRunnerContext context)
	{
		for (int i = 0; i < TrackEventList.Count; i++)
		{
			TrackEventList.get_Item(i).SetEventRunnerContext(context);
		}
	}

	public void Reset()
	{
		_endFrameIndex = 0;
		SetTimeLine(null);
		CommonObjectPool.Instance().RecycleContainerAllToPool(TrackEventList);
		TrackEventList.Clear();
	}

	public void DoFinish()
	{
		for (int i = 0; i < TrackEventList.Count; i++)
		{
			if (TrackEventList.get_Item(i) is LogicTimelineDurationEventBase { HasTriggered: not false, HasFinished: false } logicTimelineDurationEventBase)
			{
				logicTimelineDurationEventBase.Finish();
			}
		}
	}
}
