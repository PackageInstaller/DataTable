using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Spine.Unity.Playables;

[TrackColor(0.9960785f, 64f / 255f, 1f / 255f)]
[TrackClipType(typeof(SpineAnimationStateClip))]
[TrackBindingType(typeof(SkeletonGraphic))]
public class SpineAnimationStateGraphicTrack : TrackAsset
{
	public int trackIndex;

	public override Playable CreateTrackMixer(PlayableGraph _1, GameObject _1, int _1)
	{
		ScriptPlayable<SpineAnimationStateMixerBehaviour> scriptPlayable = ScriptPlayable<SpineAnimationStateMixerBehaviour>.Create(_1, _1);
		scriptPlayable.GetBehaviour().trackIndex = trackIndex;
		return scriptPlayable;
	}
}
