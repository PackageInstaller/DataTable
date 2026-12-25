using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Spine.Unity.Playables;

[TrackColor(0.855f, 0.8623f, 0.87f)]
[TrackClipType(typeof(SpineSkeletonFlipClip))]
[TrackBindingType(typeof(SpinePlayableHandleBase))]
public class SpineSkeletonFlipTrack : TrackAsset
{
	public override Playable CreateTrackMixer(PlayableGraph p1, GameObject p2, int p3)
	{
		return ScriptPlayable<SpineSkeletonFlipMixerBehaviour>.Create(p1, p3);
	}

	public override void GatherProperties(PlayableDirector p1, IPropertyCollector p2)
	{
		base.GatherProperties(p1, p2);
	}
}
