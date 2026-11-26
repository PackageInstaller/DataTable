using System.ComponentModel;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.DormProcess;

[TrackClipType(typeof(DormProcessCharacterMouthShapeClip))]
[TrackBindingType(typeof(DormProcessCharacterAnimationControl))]
[TrackColor(0.6f, 0.22f, 1f)]
[DisplayName("通用剧情编辑器【宿舍】/角色口型")]
public class DormProcessCharacterMouthShapeTrack : TrackAsset, ILayerable
{
	public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
	{
		ScriptPlayable<DormProcessStoryCharacterMouthShapeMixer> scriptPlayable = ScriptPlayable<DormProcessStoryCharacterMouthShapeMixer>.Create(graph, inputCount);
		DormProcessStoryCharacterMouthShapeMixer behaviour = scriptPlayable.GetBehaviour();
		PlayableDirector component = go.GetComponent<PlayableDirector>();
		if (isSubTrack)
		{
			behaviour.control = (DormProcessCharacterAnimationControl)component.GetGenericBinding(parent);
		}
		else
		{
			behaviour.control = (DormProcessCharacterAnimationControl)component.GetGenericBinding(this);
		}
		foreach (TrackAsset childTrack in GetChildTracks())
		{
			foreach (TimelineClip clip in childTrack.GetClips())
			{
				DormProcessCharacterMouthShapeClip obj = clip.asset as DormProcessCharacterMouthShapeClip;
				obj.config.IsOverrideClip = true;
				obj.config.Control = behaviour.control;
				obj.config.timelineClip = clip;
			}
		}
		foreach (TimelineClip clip2 in GetClips())
		{
			DormProcessCharacterMouthShapeClip obj2 = clip2.asset as DormProcessCharacterMouthShapeClip;
			obj2.config.Control = behaviour.control;
			obj2.config.timelineClip = clip2;
		}
		return scriptPlayable;
	}

	public Playable CreateLayerMixer(PlayableGraph graph, GameObject go, int inputCount)
	{
		return Playable.Null;
	}
}
