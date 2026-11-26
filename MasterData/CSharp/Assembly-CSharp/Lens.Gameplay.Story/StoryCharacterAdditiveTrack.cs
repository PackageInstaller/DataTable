using System.ComponentModel;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Story;

[TrackClipType(typeof(StoryCharacterAdditiveClip))]
[TrackBindingType(typeof(StoryCharacterAnimationControl))]
[TrackColor(0.2f, 0.8f, 0.4f)]
[DisplayName("剧情编辑器/角色叠加动画")]
public class StoryCharacterAdditiveTrack : TrackAsset
{
	public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
	{
		StoryCharacterAnimationControl control = go.GetComponent<PlayableDirector>().GetGenericBinding(this) as StoryCharacterAnimationControl;
		foreach (TimelineClip clip in GetClips())
		{
			if (clip?.asset is StoryCharacterAdditiveClip storyCharacterAdditiveClip)
			{
				storyCharacterAdditiveClip.templateAsset.clip = clip;
				storyCharacterAdditiveClip.templateAsset.control = control;
			}
		}
		return base.CreateTrackMixer(graph, go, inputCount);
	}
}
