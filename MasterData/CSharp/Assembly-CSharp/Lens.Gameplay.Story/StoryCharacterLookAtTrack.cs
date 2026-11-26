using System.ComponentModel;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Story;

[TrackClipType(typeof(StoryCharacterLookAtClip))]
[TrackBindingType(typeof(CharacterActor))]
[DisplayName("剧情编辑器/Look At")]
public class StoryCharacterLookAtTrack : TrackAsset
{
	public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
	{
		ScriptPlayable<StoryCharacterLookAtMixer> scriptPlayable = ScriptPlayable<StoryCharacterLookAtMixer>.Create(graph, inputCount);
		scriptPlayable.GetBehaviour();
		PlayableDirector component = go.GetComponent<PlayableDirector>();
		CharacterActor characterActor = (CharacterActor)component.GetGenericBinding(this);
		foreach (TimelineClip clip in GetClips())
		{
			StoryCharacterLookAtClip storyCharacterLookAtClip = (StoryCharacterLookAtClip)clip.asset;
			storyCharacterLookAtClip.config.characterActor = characterActor;
			storyCharacterLookAtClip.config.director = component;
			storyCharacterLookAtClip.config.clip = clip;
		}
		return scriptPlayable;
	}
}
