using System.ComponentModel;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Story;

[TrackClipType(typeof(StoryCharacterEyeLookAtClip))]
[TrackBindingType(typeof(CharacterActor))]
[TrackColor(0.25f, 0.4f, 0.8f)]
[DisplayName("剧情编辑器/眼球LookAt")]
public class StoryCharacterEyeLookAtTrack : TrackAsset
{
	public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
	{
		ScriptPlayable<StoryCharacterEyeLookAtMixer> scriptPlayable = ScriptPlayable<StoryCharacterEyeLookAtMixer>.Create(graph, inputCount);
		StoryCharacterEyeLookAtMixer behaviour = scriptPlayable.GetBehaviour();
		PlayableDirector component = go.GetComponent<PlayableDirector>();
		behaviour.characterActor = (CharacterActor)component.GetGenericBinding(this);
		return scriptPlayable;
	}
}
