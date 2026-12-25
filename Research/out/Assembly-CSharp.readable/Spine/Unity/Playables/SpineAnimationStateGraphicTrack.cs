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

	public override Playable CreateTrackMixer(PlayableGraph p1, GameObject p2, int p3)
	{
		ScriptPlayable<SpineAnimationStateMixerBehaviour> scriptPlayable = ScriptPlayable<SpineAnimationStateMixerBehaviour>.Create(p1, p3);
		scriptPlayable.GetBehaviour().trackIndex = trackIndex;
		return scriptPlayable;
	}
}
