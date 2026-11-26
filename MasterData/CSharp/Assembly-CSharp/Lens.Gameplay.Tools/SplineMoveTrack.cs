using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools;

[TrackClipType(typeof(SplineMoveClip))]
[TrackBindingType(typeof(Transform))]
public class SplineMoveTrack : TrackAsset
{
	public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
	{
		ScriptPlayable<SplineMoveMixer> scriptPlayable = ScriptPlayable<SplineMoveMixer>.Create(graph, inputCount);
		SplineMoveMixer behaviour = scriptPlayable.GetBehaviour();
		if (behaviour != null)
		{
			PlayableDirector playableDirector = (behaviour.m_Director = go.GetComponent<PlayableDirector>());
			behaviour.m_Clips = GetClips();
			behaviour.m_Go = (Transform)playableDirector.GetGenericBinding(this);
		}
		return scriptPlayable;
	}

	public override void OnCreateTrack(PlayableDirector playableDirector)
	{
	}
}
