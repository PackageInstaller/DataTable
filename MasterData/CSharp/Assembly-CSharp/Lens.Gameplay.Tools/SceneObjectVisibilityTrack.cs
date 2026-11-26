using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools;

[TrackClipType(typeof(SceneObjectVisibilityClip))]
[TrackBindingType(typeof(TimelineSceneObject))]
[TrackColor(0f, 0.8f, 0f)]
public class SceneObjectVisibilityTrack : TrackAsset
{
	public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
	{
		ScriptPlayable<SceneObjectVisibilityMixer> scriptPlayable = ScriptPlayable<SceneObjectVisibilityMixer>.Create(graph, inputCount);
		SceneObjectVisibilityMixer behaviour = scriptPlayable.GetBehaviour();
		if (behaviour != null)
		{
			PlayableDirector playableDirector = (behaviour.m_Director = go.GetComponent<PlayableDirector>());
			behaviour.m_Clips = GetClips();
			behaviour.m_Go = (TimelineSceneObject)playableDirector.GetGenericBinding(this);
		}
		return scriptPlayable;
	}

	public override void OnCreateTrack(PlayableDirector playableDirector)
	{
	}
}
