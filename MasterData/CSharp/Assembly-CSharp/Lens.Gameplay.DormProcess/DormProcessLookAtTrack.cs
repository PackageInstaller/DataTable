using System.ComponentModel;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.DormProcess;

[TrackClipType(typeof(DormProcessLookAtClip))]
[TrackBindingType(typeof(DormProcessCharacterAnimationControl))]
[TrackColor(0.6f, 0.22f, 1f)]
[DisplayName("通用剧情编辑器【宿舍】/角色LookAt")]
public class DormProcessLookAtTrack : TrackAsset
{
	public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
	{
		ScriptPlayable<DormProcessLookAtMixer> scriptPlayable = ScriptPlayable<DormProcessLookAtMixer>.Create(graph, inputCount);
		DormProcessLookAtMixer behaviour = scriptPlayable.GetBehaviour();
		PlayableDirector component = go.GetComponent<PlayableDirector>();
		if (isSubTrack)
		{
			behaviour.Control = (DormProcessCharacterAnimationControl)component.GetGenericBinding(parent);
		}
		else
		{
			behaviour.Control = (DormProcessCharacterAnimationControl)component.GetGenericBinding(this);
		}
		foreach (TimelineClip clip in GetClips())
		{
			DormProcessLookAtClip obj = clip.asset as DormProcessLookAtClip;
			obj.config.Control = behaviour.Control;
			obj.config.timelineClip = clip;
		}
		return scriptPlayable;
	}
}
