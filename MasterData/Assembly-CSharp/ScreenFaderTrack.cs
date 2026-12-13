using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;
using UnityEngine.UI;

[TrackColor(0.875f, 0.5944853f, 0.1737132f)]
[TrackClipType(typeof(ScreenFaderClip))]
[TrackBindingType(typeof(Image))]
public class ScreenFaderTrack : TrackAsset
{
	public override Playable CreateTrackMixer(PlayableGraph _1, GameObject _1, int _1)
	{
		return ScriptPlayable<ScreenFaderMixerBehaviour>.Create(_1, _1);
	}

	public override void GatherProperties(PlayableDirector _1, IPropertyCollector _1)
	{
		base.GatherProperties(_1, _1);
	}
}
