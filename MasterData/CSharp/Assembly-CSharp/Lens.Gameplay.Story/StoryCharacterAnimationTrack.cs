using System.ComponentModel;
using Azur.Gameplay.Log;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Story;

[TrackClipType(typeof(StoryCharacterAnimationClip))]
[TrackBindingType(typeof(StoryCharacterAnimationControl))]
[TrackColor(0.86f, 0.22f, 0.1f)]
[DisplayName("剧情编辑器/角色动画")]
public class StoryCharacterAnimationTrack : TrackAsset
{
	public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
	{
		ScriptPlayable<StoryCharacterAnimationMixer> scriptPlayable = ScriptPlayable<StoryCharacterAnimationMixer>.Create(graph, inputCount);
		StoryCharacterAnimationMixer behaviour = scriptPlayable.GetBehaviour();
		PlayableDirector component = go.GetComponent<PlayableDirector>();
		behaviour.control = (StoryCharacterAnimationControl)component.GetGenericBinding(this);
		if (behaviour.control == null)
		{
			MJLog.LogError("角色动画轨道{0} {1} 上的绑定对象丢失了，呼叫策划~", name, component, ELogModule.Story);
			return scriptPlayable;
		}
		behaviour.control.ResetAutoIdle();
		foreach (TimelineClip clip in GetClips())
		{
			if (clip == null || clip.asset == null)
			{
				StoryLog.LogError(component.name + " StoryCharacterAnimationTrack.CreateTrackMixer: clip or clip.asset is null");
				continue;
			}
			StoryCharacterAnimationClip storyCharacterAnimationClip = clip.asset as StoryCharacterAnimationClip;
			storyCharacterAnimationClip.config.clip = clip;
			storyCharacterAnimationClip.config.Control = behaviour.control;
			behaviour.control.SetAutoIdle(clip.GetHashCode(), storyCharacterAnimationClip.config.IsAutoFadeToIdle);
		}
		return scriptPlayable;
	}
}
