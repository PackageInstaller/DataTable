using System.ComponentModel;
using Azur.Gameplay.Log;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Story;

[TrackClipType(typeof(StoryCharacterLowerBodyClip))]
[TrackBindingType(typeof(StoryCharacterAnimationControl))]
[TrackColor(0.86f, 0.22f, 0.1f)]
[DisplayName("剧情编辑器/角色半身动画")]
public class StoryCharacterLowerBodyTrack : TrackAsset
{
	public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
	{
		ScriptPlayable<StoryCharacterLowerBodyMixer> scriptPlayable = ScriptPlayable<StoryCharacterLowerBodyMixer>.Create(graph, inputCount);
		StoryCharacterLowerBodyMixer behaviour = scriptPlayable.GetBehaviour();
		PlayableDirector component = go.GetComponent<PlayableDirector>();
		behaviour.control = (StoryCharacterAnimationControl)component.GetGenericBinding(this);
		if (behaviour.control == null)
		{
			MJLog.LogError("角色半身动画轨道{0} {1} 上的绑定对象丢失了，呼叫策划~", name, component, ELogModule.Story);
			return scriptPlayable;
		}
		return scriptPlayable;
	}
}
