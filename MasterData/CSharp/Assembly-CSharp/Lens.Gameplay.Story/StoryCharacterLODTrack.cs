using System.ComponentModel;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Story;

[TrackClipType(typeof(StoryCharacterLODClip))]
[TrackBindingType(typeof(CharacterActor))]
[DisplayName("剧情编辑器/角色LOD")]
public class StoryCharacterLODTrack : TrackAsset
{
	protected override Playable CreatePlayable(PlayableGraph graph, GameObject gameObject, TimelineClip clip)
	{
		if (clip.asset is StoryCharacterLODClip storyCharacterLODClip)
		{
			storyCharacterLODClip.config.clip = clip;
		}
		return base.CreatePlayable(graph, gameObject, clip);
	}
}
