using Cinemachine;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools;

[TrackClipType(typeof(CameraShakeClip))]
[TrackBindingType(typeof(CinemachineVirtualCamera))]
[TrackColor(0.45f, 0f, 0.15f)]
public class CameraShakeTrack : TrackAsset
{
	public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
	{
		ScriptPlayable<CameraShakeMixer> scriptPlayable = ScriptPlayable<CameraShakeMixer>.Create(graph, inputCount);
		CameraShakeMixer behaviour = scriptPlayable.GetBehaviour();
		if (behaviour != null)
		{
			PlayableDirector playableDirector = (behaviour.m_Director = go.GetComponent<PlayableDirector>());
			behaviour.m_Clips = GetClips();
			behaviour.m_Binding = (CinemachineVirtualCamera)playableDirector.GetGenericBinding(this);
		}
		return scriptPlayable;
	}

	public override void OnCreateTrack(PlayableDirector playableDirector)
	{
	}
}
