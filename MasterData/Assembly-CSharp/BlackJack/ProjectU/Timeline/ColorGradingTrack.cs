using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Rendering.PostProcessing;
using UnityEngine.Timeline;

namespace BlackJack.ProjectU.Timeline;

[TrackColor(0.2f, 0.8f, 0.2f)]
[TrackClipType(typeof(ColorGradingClip))]
[TrackBindingType(typeof(PostProcessVolume))]
public class ColorGradingTrack : TrackAsset
{
	public override Playable CreateTrackMixer(PlayableGraph _1, GameObject _1, int _1)
	{
		Debug.Log("[ColorGradingTrack] CreateTrackMixer");
		PostProcessVolume postProcessVolume = _1.GetComponent<PlayableDirector>().GetGenericBinding(this) as PostProcessVolume;
		foreach (TimelineClip clip in GetClips())
		{
			ColorGradingClip colorGradingClip = clip.asset as ColorGradingClip;
			if ((bool)colorGradingClip && (bool)postProcessVolume)
			{
				colorGradingClip.volume = postProcessVolume;
			}
		}
		return Playable.Create(_1, _1);
	}
}
