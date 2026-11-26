using System.ComponentModel;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Story;

[TrackClipType(typeof(StoryControlAnimationClip))]
[TrackBindingType(typeof(Animator))]
[TrackColor(0.9f, 0.9f, 0.9f)]
[DisplayName("剧情编辑器/演出总规-动画轨道")]
public class StoryControlAnimationTrack : TrackAsset
{
	protected override void OnCreateClip(TimelineClip clip)
	{
		base.OnCreateClip(clip);
	}

	public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
	{
		return ScriptPlayable<StoryControlAnimationMixer>.Create(graph, inputCount);
	}
}
