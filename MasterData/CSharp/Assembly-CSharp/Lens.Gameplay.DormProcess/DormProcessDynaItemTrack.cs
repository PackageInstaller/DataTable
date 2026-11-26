using System.ComponentModel;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.DormProcess;

[TrackClipType(typeof(DormProcessDynaItemClip))]
[TrackBindingType(typeof(DormProcessDynaItemControl))]
[TrackColor(0.5f, 0.8f, 0.35f)]
[DisplayName("通用剧情编辑器【宿舍】/动态道具")]
public class DormProcessDynaItemTrack : TrackAsset
{
	public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
	{
		ScriptPlayable<DormProcessDynaItemMixer> scriptPlayable = ScriptPlayable<DormProcessDynaItemMixer>.Create(graph, inputCount);
		DormProcessDynaItemMixer behaviour = scriptPlayable.GetBehaviour();
		PlayableDirector component = go.GetComponent<PlayableDirector>();
		if (component != null)
		{
			behaviour.ItemControl = component.GetGenericBinding(this) as DormProcessDynaItemControl;
		}
		foreach (TimelineClip clip in GetClips())
		{
			if (clip != null && !(clip.asset == null))
			{
				DormProcessDynaItemClip dormProcessDynaItemClip = clip.asset as DormProcessDynaItemClip;
				if (!(dormProcessDynaItemClip == null))
				{
					dormProcessDynaItemClip.config.timelineClip = clip;
					dormProcessDynaItemClip.config.ItemControl = behaviour.ItemControl;
				}
			}
		}
		return scriptPlayable;
	}
}
