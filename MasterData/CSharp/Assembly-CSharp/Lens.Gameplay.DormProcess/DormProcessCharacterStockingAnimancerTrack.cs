using System.ComponentModel;
using Azur.Gameplay.Log;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.DormProcess;

[TrackClipType(typeof(DormProcessCharacterStockingAnimancerClip))]
[TrackBindingType(typeof(DormProcessCharacterStockingAnimancerControl))]
[TrackColor(0.7f, 0.6f, 0.2f)]
[DisplayName("通用剧情编辑器【宿舍】/丝袜动画")]
public class DormProcessCharacterStockingAnimancerTrack : TrackAsset
{
	public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
	{
		ScriptPlayable<DormProcessCharacterStockingAnimancerMixer> scriptPlayable = ScriptPlayable<DormProcessCharacterStockingAnimancerMixer>.Create(graph, inputCount);
		DormProcessCharacterStockingAnimancerMixer behaviour = scriptPlayable.GetBehaviour();
		PlayableDirector component = go.GetComponent<PlayableDirector>();
		behaviour.control = (DormProcessCharacterStockingAnimancerControl)component.GetGenericBinding(this);
		if (behaviour.control == null)
		{
			MJLog.LogError("StoryAnimancer轨道 {0} 在 {1} 上的绑定对象丢失了", name, component, ELogModule.Story);
			return scriptPlayable;
		}
		behaviour.control.ResetLayers();
		foreach (TimelineClip clip in GetClips())
		{
			if (clip == null || clip.asset == null)
			{
				DormProcessLog.LogError(component.name + "  StoryAnimancer轨道存在空clip");
				continue;
			}
			DormProcessCharacterStockingAnimancerClip dormProcessCharacterStockingAnimancerClip = clip.asset as DormProcessCharacterStockingAnimancerClip;
			if (dormProcessCharacterStockingAnimancerClip != null)
			{
				dormProcessCharacterStockingAnimancerClip.config.timelineClip = clip;
				dormProcessCharacterStockingAnimancerClip.config.control = behaviour.control;
			}
		}
		return scriptPlayable;
	}
}
