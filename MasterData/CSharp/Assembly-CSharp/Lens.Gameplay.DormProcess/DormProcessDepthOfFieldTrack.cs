using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Rendering.Azur;
using UnityEngine.Timeline;

namespace Lens.Gameplay.DormProcess;

[TrackClipType(typeof(DormProcessDepthOfFieldClip))]
[TrackBindingType(typeof(VolumeProfile))]
public class DormProcessDepthOfFieldTrack : TrackAsset
{
	public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
	{
		ScriptPlayable<DormProcessDepthOfFieldMixer> scriptPlayable = ScriptPlayable<DormProcessDepthOfFieldMixer>.Create(graph, inputCount);
		DormProcessDepthOfFieldMixer behaviour = scriptPlayable.GetBehaviour();
		if (behaviour != null)
		{
			PlayableDirector component = go.GetComponent<PlayableDirector>();
			VolumeProfile depthOfFieldVolumeProfile = (VolumeProfile)component.GetGenericBinding(this);
			OnLoadBind(component);
			behaviour.m_DepthOfFieldVolumeProfile = depthOfFieldVolumeProfile;
		}
		return scriptPlayable;
	}

	private void OnLoadBind(PlayableDirector playableDirector)
	{
	}
}
