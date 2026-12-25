using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;
using UnityEngine.UI;

[TrackColor(0.1394896f, 0.4411765f, 0.3413077f)]
[TrackClipType(typeof(TextSwitcherClip))]
[TrackBindingType(typeof(Text))]
public class TextSwitcherTrack : TrackAsset
{
	public override Playable CreateTrackMixer(PlayableGraph p1, GameObject p2, int p3)
	{
		return ScriptPlayable<TextSwitcherMixerBehaviour>.Create(p1, p3);
	}

	public override void GatherProperties(PlayableDirector p1, IPropertyCollector p2)
	{
		base.GatherProperties(p1, p2);
	}
}
