using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Spine.Unity.Playables;

[TrackColor(0.855f, 0.8623f, 0.87f)]
[TrackClipType(typeof(SpineSkeletonFlipClip))]
[TrackBindingType(typeof(SpinePlayableHandleBase))]
public class SpineSkeletonFlipTrack : TrackAsset
{
	public override Playable CreateTrackMixer(PlayableGraph _1, GameObject _1, int _1)
	{
		return ScriptPlayable<SpineSkeletonFlipMixerBehaviour>.Create(_1, _1);
	}

	public override void GatherProperties(PlayableDirector _1, IPropertyCollector _1)
	{
		base.GatherProperties(_1, _1);
	}
}
