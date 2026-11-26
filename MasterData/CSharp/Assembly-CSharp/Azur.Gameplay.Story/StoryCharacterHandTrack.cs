using System.ComponentModel;
using Azur.Gameplay.Log;
using Lens.Gameplay.Story;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Azur.Gameplay.Story;

[TrackClipType(typeof(StoryCharacterHandClip))]
[TrackBindingType(typeof(StoryCharacterAnimationControl))]
[TrackColor(0.43f, 0.35f, 0.9f)]
[DisplayName("剧情编辑器/角色手部动画")]
public class StoryCharacterHandTrack : TrackAsset
{
	public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
	{
		ScriptPlayable<StoryCharacterHandMixer> scriptPlayable = ScriptPlayable<StoryCharacterHandMixer>.Create(graph, inputCount);
		StoryCharacterHandMixer behaviour = scriptPlayable.GetBehaviour();
		PlayableDirector component = go.GetComponent<PlayableDirector>();
		behaviour.control = (StoryCharacterAnimationControl)component.GetGenericBinding(this);
		if (!behaviour.control)
		{
			MJLog.LogError("角色手部动画轨道{0} {1} 上的绑定对象丢失了，呼叫策划~", name, component, ELogModule.Story);
		}
		foreach (TimelineClip clip in GetClips())
		{
			if (clip == null || clip.asset == null)
			{
				StoryLog.LogError(component.name + " StoryCharacterHandTrack.CreateTrackMixer: clip or clip.asset is null");
			}
			else
			{
				(clip.asset as StoryCharacterHandClip).config.Control = behaviour.control;
			}
		}
		return scriptPlayable;
	}
}
