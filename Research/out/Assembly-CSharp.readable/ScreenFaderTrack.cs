using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;
using UnityEngine.UI;

[TrackColor(0.875f, 0.5944853f, 0.1737132f)]
[TrackClipType(typeof(ScreenFaderClip))]
[TrackBindingType(typeof(Image))]
public class ScreenFaderTrack : TrackAsset
{
	public override Playable CreateTrackMixer(PlayableGraph p1, GameObject p2, int p3)
	{
		return ScriptPlayable<ScreenFaderMixerBehaviour>.Create(p1, p3);
	}

	public override void GatherProperties(PlayableDirector p1, IPropertyCollector p2)
	{
		base.GatherProperties(p1, p2);
	}
}
