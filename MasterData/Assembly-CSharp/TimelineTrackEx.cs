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

	public override void GatherProperties(PlayableDirector _1, IPropertyCollector _1)
	{
		base.GatherProperties(_1, _1);
		m_director = _1;
		Init();
	}

	protected override Playable CreatePlayable(PlayableGraph _1, GameObject _1, TimelineClip _1)
	{
		Init();
		TimelineClipEx timelineClipEx = _1.asset as TimelineClipEx;
		if (timelineClipEx != null)
		{
			timelineClipEx.Init(this);
		}
		return base.CreatePlayable(_1, _1, _1);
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
