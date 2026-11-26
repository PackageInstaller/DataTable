using System.ComponentModel;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Story;

[TrackClipType(typeof(StoryBlinkEyeClip))]
[TrackBindingType(typeof(CharacterActor))]
[TrackColor(0.86f, 0.86f, 0.1f)]
[DisplayName("剧情编辑器/角色眨眼")]
public class StoryBlinkEyeTrack : TrackAsset
{
	protected override Playable CreatePlayable(PlayableGraph graph, GameObject gameObject, TimelineClip clip)
	{
		if (clip.asset is StoryBlinkEyeClip storyBlinkEyeClip)
		{
			storyBlinkEyeClip.config.clip = clip;
		}
		return base.CreatePlayable(graph, gameObject, clip);
	}
}
