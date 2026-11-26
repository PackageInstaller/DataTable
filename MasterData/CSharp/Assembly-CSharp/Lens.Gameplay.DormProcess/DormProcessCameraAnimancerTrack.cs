using System.ComponentModel;
using Azur.Gameplay.Log;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.DormProcess;

[TrackClipType(typeof(DormProcessCameraAnimancerClip))]
[TrackBindingType(typeof(DormProcessCameraAnimancerControl))]
[TrackColor(0.2f, 0.6f, 0.9f)]
[DisplayName("通用剧情编辑器【宿舍】/家具Camera动画")]
public class DormProcessCameraAnimancerTrack : TrackAsset
{
	public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
	{
		ScriptPlayable<DormProcessCameraAnimancerMixer> scriptPlayable = ScriptPlayable<DormProcessCameraAnimancerMixer>.Create(graph, inputCount);
		DormProcessCameraAnimancerMixer behaviour = scriptPlayable.GetBehaviour();
		PlayableDirector component = go.GetComponent<PlayableDirector>();
		behaviour.control = (DormProcessCameraAnimancerControl)component.GetGenericBinding(this);
		if (behaviour.control == null)
		{
			MJLog.LogError("DormProcessCameraAnimancerTrack轨道 {0} 在 {1} 上的绑定对象丢失了", name, component, ELogModule.Story);
			return scriptPlayable;
		}
		behaviour.control.ResetNextClip();
		foreach (TimelineClip clip in GetClips())
		{
			if (clip == null || clip.asset == null)
			{
				DormProcessLog.LogError(component.name + "  DormProcessCameraAnimancerTrack轨道存在空clip");
				continue;
			}
			DormProcessCameraAnimancerClip dormProcessCameraAnimancerClip = clip.asset as DormProcessCameraAnimancerClip;
			if (dormProcessCameraAnimancerClip != null)
			{
				dormProcessCameraAnimancerClip.config.timelineClip = clip;
				dormProcessCameraAnimancerClip.config.control = behaviour.control;
				if (dormProcessCameraAnimancerClip.config.clip != null && dormProcessCameraAnimancerClip.config.nextClip != null)
				{
					behaviour.control.SetNextClip(dormProcessCameraAnimancerClip.config.clip.GetHashCode(), dormProcessCameraAnimancerClip.config.nextClip);
				}
			}
		}
		return scriptPlayable;
	}
}
