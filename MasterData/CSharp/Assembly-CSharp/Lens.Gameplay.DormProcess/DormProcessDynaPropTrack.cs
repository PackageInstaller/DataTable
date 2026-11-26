using System.ComponentModel;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.DormProcess;

[TrackClipType(typeof(DormProcessDynaPropClip))]
[TrackBindingType(typeof(DormProcessDynaPropControl))]
[TrackColor(0.5f, 0.8f, 0.35f)]
[DisplayName("通用剧情编辑器【宿舍】/动态物件")]
public class DormProcessDynaPropTrack : TrackAsset
{
	public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
	{
		ScriptPlayable<DormProcessDynaPropMixer> scriptPlayable = ScriptPlayable<DormProcessDynaPropMixer>.Create(graph, inputCount);
		DormProcessDynaPropMixer behaviour = scriptPlayable.GetBehaviour();
		PlayableDirector component = go.GetComponent<PlayableDirector>();
		if (component != null)
		{
			behaviour.ItemControl = component.GetGenericBinding(this) as DormProcessDynaPropControl;
		}
		foreach (TimelineClip clip in GetClips())
		{
			if (clip != null && !(clip.asset == null))
			{
				DormProcessDynaPropClip dormProcessDynaPropClip = clip.asset as DormProcessDynaPropClip;
				if (!(dormProcessDynaPropClip == null))
				{
					dormProcessDynaPropClip.config.timelineClip = clip;
					dormProcessDynaPropClip.config.ItemControl = behaviour.ItemControl;
				}
			}
		}
		return scriptPlayable;
	}
}
