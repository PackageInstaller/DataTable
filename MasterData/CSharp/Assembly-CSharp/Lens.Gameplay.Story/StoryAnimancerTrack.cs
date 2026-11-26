using System.ComponentModel;
using Azur.Gameplay.Log;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Story;

[TrackClipType(typeof(StoryAnimancerClip))]
[TrackBindingType(typeof(StoryAnimancerControl))]
[TrackColor(0.2f, 0.6f, 0.9f)]
[DisplayName("剧情编辑器/Animancer动画")]
public class StoryAnimancerTrack : TrackAsset
{
	public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
	{
		ScriptPlayable<StoryAnimancerMixer> scriptPlayable = ScriptPlayable<StoryAnimancerMixer>.Create(graph, inputCount);
		StoryAnimancerMixer behaviour = scriptPlayable.GetBehaviour();
		PlayableDirector component = go.GetComponent<PlayableDirector>();
		behaviour.control = (StoryAnimancerControl)component.GetGenericBinding(this);
		if (behaviour.control == null)
		{
			MJLog.LogError("StoryAnimancer轨道 {0} 在 {1} 上的绑定对象丢失了", name, component, ELogModule.Story);
			return scriptPlayable;
		}
		behaviour.control.ResetNextClip();
		foreach (TimelineClip clip in GetClips())
		{
			if (clip == null || clip.asset == null)
			{
				StoryLog.LogError(component.name + "  StoryAnimancer轨道存在空clip");
				continue;
			}
			StoryAnimancerClip storyAnimancerClip = clip.asset as StoryAnimancerClip;
			if (storyAnimancerClip != null)
			{
				storyAnimancerClip.config.timelineClip = clip;
				storyAnimancerClip.config.control = behaviour.control;
				if (storyAnimancerClip.config.clip != null && storyAnimancerClip.config.nextClip != null)
				{
					behaviour.control.SetNextClip(storyAnimancerClip.config.clip.GetHashCode(), storyAnimancerClip.config.nextClip);
				}
			}
		}
		return scriptPlayable;
	}
}
