using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;
using UnityEngine.UI;

[TrackColor(0.1394896f, 0.4411765f, 0.3413077f)]
[TrackClipType(typeof(TextSwitcherClip))]
[TrackBindingType(typeof(Text))]
public class TextSwitcherTrack : TrackAsset
{
	public override Playable CreateTrackMixer(PlayableGraph _1, GameObject _1, int _1)
	{
		return ScriptPlayable<TextSwitcherMixerBehaviour>.Create(_1, _1);
	}

	public override void GatherProperties(PlayableDirector _1, IPropertyCollector _1)
	{
		base.GatherProperties(_1, _1);
	}
}
