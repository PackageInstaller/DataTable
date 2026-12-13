using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

public abstract class TimelineClipEx : PlayableAsset, ITimelineClipAsset
{
	protected TimelineTrackEx m_track;

	protected bool m_isInitialized;

	public TimelineTrackEx track => m_track;

	public virtual ClipCaps clipCaps => ClipCaps.None;

	public void Init(TimelineTrackEx _1)
	{
		m_track = _1;
		OnInit();
		m_isInitialized = true;
	}

	protected virtual void OnInit()
	{
	}
}
public class TimelineClipEx<T> : TimelineClipEx where T : TimelineBehaviourEx, new()
{
	public override Playable CreatePlayable(PlayableGraph _1, GameObject _1)
	{
		T val = new T();
		val.Init(this);
		return ScriptPlayable<T>.Create(_1, val);
	}
}
