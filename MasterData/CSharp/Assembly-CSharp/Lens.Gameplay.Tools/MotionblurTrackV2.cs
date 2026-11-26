using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Rendering.Azur;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools;

[TrackClipType(typeof(MotionblurClipV2))]
[TrackBindingType(typeof(VolumeProfile))]
public class MotionblurTrackV2 : TrackAsset
{
	public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
	{
		ScriptPlayable<MotionblurMixerV2> scriptPlayable = ScriptPlayable<MotionblurMixerV2>.Create(graph, inputCount);
		scriptPlayable.GetBehaviour();
		return scriptPlayable;
	}

	public override void OnCreateTrack(PlayableDirector playableDirector)
	{
	}
}
