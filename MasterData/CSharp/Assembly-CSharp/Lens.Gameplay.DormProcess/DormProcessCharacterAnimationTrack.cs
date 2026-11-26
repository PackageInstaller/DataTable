using System.ComponentModel;
using Azur.Gameplay.Log;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.DormProcess;

[SupportsChildTracks(typeof(DormProcessCharacterAnimationOverrideTrack), int.MaxValue)]
[TrackClipType(typeof(DormProcessCharacterAnimationClip))]
[TrackBindingType(typeof(DormProcessCharacterAnimationControl))]
[TrackColor(0.86f, 0.22f, 0.1f)]
[DisplayName("通用剧情编辑器【宿舍】/角色动画")]
public class DormProcessCharacterAnimationTrack : TrackAsset
{
	public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
	{
		ScriptPlayable<DormProcessCharacterAnimationMixer> scriptPlayable = ScriptPlayable<DormProcessCharacterAnimationMixer>.Create(graph, inputCount);
		DormProcessCharacterAnimationMixer behaviour = scriptPlayable.GetBehaviour();
		PlayableDirector component = go.GetComponent<PlayableDirector>();
		behaviour.control = (DormProcessCharacterAnimationControl)component.GetGenericBinding(this);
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
				DormProcessLog.LogError(component.name + " StoryCharacterAnimationTrack.CreateTrackMixer: clip or clip.asset is null");
				continue;
			}
			DormProcessCharacterAnimationClip dormProcessCharacterAnimationClip = clip.asset as DormProcessCharacterAnimationClip;
			dormProcessCharacterAnimationClip.config.clip = clip;
			dormProcessCharacterAnimationClip.config.Control = behaviour.control;
			behaviour.control.SetAutoIdle(clip.GetHashCode(), dormProcessCharacterAnimationClip.config.IsAutoFadeToIdle);
		}
		return scriptPlayable;
	}
}
