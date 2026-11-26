using Lens.Gameplay.Story;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Rendering.Azur;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools;

[TrackClipType(typeof(DepthOfFieldClip))]
[TrackClipType(typeof(StoryDepthOfFieldClip))]
[TrackBindingType(typeof(VolumeProfile))]
public class DepthOfFieldTrack : TrackAsset
{
	public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
	{
		ScriptPlayable<DepthOfFieldMixer> scriptPlayable = ScriptPlayable<DepthOfFieldMixer>.Create(graph, inputCount);
		DepthOfFieldMixer behaviour = scriptPlayable.GetBehaviour();
		if (behaviour != null)
		{
			VolumeProfile depthOfFieldVolumeProfile = (VolumeProfile)go.GetComponent<PlayableDirector>().GetGenericBinding(this);
			behaviour.m_DepthOfFieldVolumeProfile = depthOfFieldVolumeProfile;
		}
		return scriptPlayable;
	}

	public override void OnCreateTrack(PlayableDirector playableDirector)
	{
	}
}
