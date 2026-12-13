using UnityEngine;
using UnityEngine.Timeline;

[TrackBindingType(typeof(GameObject))]
[TrackClipType(typeof(PlayTalkMorphClip))]
public class PlayTalkMorphTrack : TimelineTrackEx
{
	private GameObject m_root;

	public GameObject root
	{
		get
		{
			if (m_root == null && m_director != null)
			{
				m_root = m_director.GetGenericBinding(this) as GameObject;
			}
			return m_root;
		}
	}
}
