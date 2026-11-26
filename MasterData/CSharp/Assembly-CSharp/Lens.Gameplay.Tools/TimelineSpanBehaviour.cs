using System;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Lens.Gameplay.Story;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools;

[Serializable]
public abstract class TimelineSpanBehaviour : PlayableBehaviour
{
	protected Playable m_Playable;

	protected object m_Binding;

	protected PlayableDirector m_Director;

	protected EStoryTimelineActionEnd m_ActionEnd;

	private bool ClipStart;

	private bool m_needHold;

	private const float FRAME_TIME_FLOAT_DEVIATION = 0.01f;

	public TimelineSpanBehaviour ClonedBehaviour { get; private set; }

	public TimelineClip Clip { get; set; }

	protected double m_duration
	{
		get
		{
			if (!m_Playable.IsValid())
			{
				return -1.0;
			}
			return m_Playable.GetDuration();
		}
	}

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		if (m_Director == null)
		{
			TryActionStop(EClipStopSource.TimelineDestroy);
			return;
		}
		base.ProcessFrame(playable, info, playerData);
		double time = playable.GetTime();
		if (ClipStart)
		{
			ActionUpdate(time);
		}
	}

	public override void OnBehaviourPlay(Playable playable, FrameData info)
	{
		if (m_Director == null)
		{
			TryActionStop(EClipStopSource.TimelineDestroy);
			return;
		}
		base.OnBehaviourPlay(playable, info);
		TryActionStart();
	}

	public override void OnBehaviourPause(Playable playable, FrameData info)
	{
		if (m_Director == null)
		{
			TryActionStop(EClipStopSource.TimelineDestroy);
			return;
		}
		base.OnBehaviourPause(playable, info);
		if (Math.Abs(m_Playable.GetTime() - m_duration) <= 0.009999999776482582)
		{
			if (m_Director.extrapolationMode == DirectorWrapMode.Hold && m_Director.time >= m_Director.duration)
			{
				TryActionStop(EClipStopSource.TimelineRunToEnd);
			}
			else
			{
				TryActionStop(EClipStopSource.ClipEnd);
			}
		}
	}

	public override void OnPlayableCreate(Playable playable)
	{
		base.OnPlayableCreate(playable);
	}

	public override void OnPlayableDestroy(Playable playable)
	{
		base.OnPlayableDestroy(playable);
		TryActionStop(EClipStopSource.TimelineDestroy);
	}

	public override void OnGraphStart(Playable playable)
	{
		if (m_Director == null)
		{
			TryActionStop(EClipStopSource.TimelineDestroy);
			return;
		}
		base.OnGraphStart(playable);
		if (m_Director.time == 0.0)
		{
			OnTimelineStart();
		}
		else
		{
			OnTimelineResume();
		}
	}

	public override void OnGraphStop(Playable playable)
	{
		if (m_Director == null)
		{
			TryActionStop(EClipStopSource.TimelineDestroy);
			return;
		}
		base.OnGraphStop(playable);
		if (m_Director.time >= m_Director.duration || m_Director.time == 0.0)
		{
			TryActionStop(EClipStopSource.TimelineRunToEnd);
			if (m_Director.extrapolationMode == DirectorWrapMode.Hold)
			{
				OnTimelinePause();
			}
			else
			{
				OnTimelineStop();
			}
		}
		else
		{
			OnTimelinePause();
		}
	}

	public override object Clone()
	{
		object obj = base.Clone();
		ClonedBehaviour = obj as TimelineSpanBehaviour;
		return obj;
	}

	public void Init(Playable playable, object binding, PlayableDirector director, EStoryTimelineActionEnd endTime, bool needHold)
	{
		m_Playable = playable;
		m_Binding = binding;
		m_Director = director;
		m_ActionEnd = endTime;
		m_needHold = needHold;
		if (director.extrapolationMode == DirectorWrapMode.Hold && m_ActionEnd == EStoryTimelineActionEnd.TimelineEnd)
		{
			MJLog.LogError("【Timeline帧事件】 TimelineWrapMode是Hold的情况下，不能使用TimelineEnd的Clip生命周期！！！   {0}", GetType().Name, ELogModule.Story);
		}
	}

	private void TryActionStart()
	{
		if (!ClipStart)
		{
			ClipStart = true;
			OnActionStart();
			ActionUpdate(0.0);
			if (m_ActionEnd == EStoryTimelineActionEnd.StoryEnd && EventAdapter<EStoryEvent>.instance != null)
			{
				EventAdapter<EStoryEvent>.instance.Listen(EStoryEvent.StoryEnd, StoryEndStopAction);
			}
		}
	}

	private void TryActionStop(EClipStopSource source)
	{
		if (ClipStart && Canstop(source))
		{
			ClipStart = false;
			if (source != EClipStopSource.StoryEnd)
			{
				ActionUpdate(m_duration);
			}
			OnActionStop();
		}
	}

	private bool Canstop(EClipStopSource source)
	{
		switch (source)
		{
		case EClipStopSource.ClipEnd:
			if (m_ActionEnd == EStoryTimelineActionEnd.ClipEnd)
			{
				return !m_needHold;
			}
			return false;
		case EClipStopSource.TimelinePause:
			return false;
		case EClipStopSource.TimelineRunToEnd:
			if (m_ActionEnd == EStoryTimelineActionEnd.TimelineEnd || m_ActionEnd == EStoryTimelineActionEnd.FragmentEnd || m_ActionEnd == EStoryTimelineActionEnd.ClipEnd)
			{
				return !m_needHold;
			}
			return false;
		case EClipStopSource.TimelineDestroy:
			if (m_ActionEnd != EStoryTimelineActionEnd.StoryEnd)
			{
				return true;
			}
			return false;
		case EClipStopSource.StoryEnd:
			return true;
		default:
			return false;
		}
	}

	private void ActionUpdate(double time)
	{
		OnActionUpdate((float)time);
	}

	private void StoryEndStopAction(EStoryEvent id, VarList args)
	{
		TryActionStop(EClipStopSource.StoryEnd);
		if (EventAdapter<EStoryEvent>.instance != null)
		{
			EventAdapter<EStoryEvent>.instance.Cancel(EStoryEvent.StoryEnd, StoryEndStopAction);
		}
	}

	public virtual void OnActionStart()
	{
	}

	public virtual void OnActionStop()
	{
	}

	public virtual void OnActionUpdate(float curTime)
	{
	}

	public virtual void OnTimelinePause()
	{
	}

	public virtual void OnTimelineResume()
	{
	}

	public virtual void OnTimelineStop()
	{
	}

	public virtual void OnTimelineStart()
	{
	}
}
