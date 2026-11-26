using System.ComponentModel;
using Azur.Gameplay.Log;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.DormProcess;

[TrackClipType(typeof(DormProcessFurnitureAnimancerClip))]
[TrackBindingType(typeof(DormProcessFurnitureAnimancerControl))]
[TrackColor(0.2f, 0.6f, 0.9f)]
[DisplayName("通用剧情编辑器【宿舍】/家具动画")]
public class DormProcessFurnitureAnimancerTrack : TrackAsset
{
	public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
	{
		ScriptPlayable<DormProcessFurnitureAnimancerMixer> scriptPlayable = ScriptPlayable<DormProcessFurnitureAnimancerMixer>.Create(graph, inputCount);
		DormProcessFurnitureAnimancerMixer behaviour = scriptPlayable.GetBehaviour();
		PlayableDirector component = go.GetComponent<PlayableDirector>();
		behaviour.control = (DormProcessFurnitureAnimancerControl)component.GetGenericBinding(this);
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
				DormProcessLog.LogError(component.name + "  StoryAnimancer轨道存在空clip");
				continue;
			}
			DormProcessFurnitureAnimancerClip dormProcessFurnitureAnimancerClip = clip.asset as DormProcessFurnitureAnimancerClip;
			if (dormProcessFurnitureAnimancerClip != null)
			{
				dormProcessFurnitureAnimancerClip.config.timelineClip = clip;
				dormProcessFurnitureAnimancerClip.config.control = behaviour.control;
				if (dormProcessFurnitureAnimancerClip.config.clip != null && dormProcessFurnitureAnimancerClip.config.nextClip != null)
				{
					behaviour.control.SetNextClip(dormProcessFurnitureAnimancerClip.config.clip.GetHashCode(), dormProcessFurnitureAnimancerClip.config.nextClip);
				}
			}
		}
		return scriptPlayable;
	}
}
