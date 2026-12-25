using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

public class TimelineTrackEx : PlayableTrack
{
	protected PlayableDirector m_director;

	private bool m_inited;

	protected virtual bool needInit => !m_inited;

	protected virtual void OnInit()
	{
	}

	public override void GatherProperties(PlayableDirector p1, IPropertyCollector p2)
	{
		base.GatherProperties(p1, p2);
		m_director = p1;
		Init();
	}

	protected override Playable CreatePlayable(PlayableGraph p1, GameObject p2, TimelineClip p3)
	{
		Init();
		TimelineClipEx timelineClipEx = p3.asset as TimelineClipEx;
		if (timelineClipEx != null)
		{
			timelineClipEx.Init(this);
		}
		return base.CreatePlayable(p1, p2, p3);
	}

	private void Init()
	{
		if (!needInit)
		{
			m_inited = true;
			OnInit();
		}
	}
}
