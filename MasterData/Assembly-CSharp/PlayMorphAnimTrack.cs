using UnityEngine;
using UnityEngine.Timeline;

[TrackBindingType(typeof(GameObject))]
[TrackClipType(typeof(PlayMorphAnimClip))]
public class PlayMorphAnimTrack : TimelineTrackEx
{
	public GameObject root;

	protected override void OnInit()
	{
		root = m_director.GetGenericBinding(this) as GameObject;
	}
}
