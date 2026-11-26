using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Rendering.Azur;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools;

[TrackClipType(typeof(ShadowQualityClip))]
[TrackBindingType(typeof(VolumeProfile))]
public class ShadowQualityTrack : TrackAsset
{
	public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
	{
		ScriptPlayable<ShadowQualityMixer> scriptPlayable = ScriptPlayable<ShadowQualityMixer>.Create(graph, inputCount);
		ShadowQualityMixer behaviour = scriptPlayable.GetBehaviour();
		if (behaviour != null)
		{
			VolumeProfile volumeProfile = (VolumeProfile)go.GetComponent<PlayableDirector>().GetGenericBinding(this);
			if (volumeProfile != null)
			{
				behaviour.SetVolumeProfile(volumeProfile);
			}
		}
		return scriptPlayable;
	}

	public override void OnCreateTrack(PlayableDirector playableDirector)
	{
	}
}
