using System.ComponentModel;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.DormProcess;

[TrackClipType(typeof(DormProcessCharacterLookAtClip))]
[TrackBindingType(typeof(DormProcessCharacterActor))]
[DisplayName("通用剧情编辑器【宿舍】/Look At")]
public class DormProcessCharacterLookAtTrack : TrackAsset
{
	public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
	{
		ScriptPlayable<DormProcessCharacterLookAtMixer> scriptPlayable = ScriptPlayable<DormProcessCharacterLookAtMixer>.Create(graph, inputCount);
		scriptPlayable.GetBehaviour();
		PlayableDirector component = go.GetComponent<PlayableDirector>();
		DormProcessCharacterActor characterActor = (DormProcessCharacterActor)component.GetGenericBinding(this);
		foreach (TimelineClip clip in GetClips())
		{
			DormProcessCharacterLookAtClip dormProcessCharacterLookAtClip = (DormProcessCharacterLookAtClip)clip.asset;
			dormProcessCharacterLookAtClip.config.characterActor = characterActor;
			dormProcessCharacterLookAtClip.config.director = component;
			dormProcessCharacterLookAtClip.config.clip = clip;
		}
		return scriptPlayable;
	}
}
