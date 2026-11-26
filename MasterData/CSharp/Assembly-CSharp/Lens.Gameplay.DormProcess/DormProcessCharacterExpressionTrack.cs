using System.ComponentModel;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.DormProcess;

[TrackClipType(typeof(DormProcessCharacterExpressionClip))]
[TrackBindingType(typeof(DormProcessCharacterAnimationControl))]
[TrackColor(0.25f, 0.4f, 0.8f)]
[DisplayName("通用剧情编辑器【宿舍】/角色表情")]
public class DormProcessCharacterExpressionTrack : TrackAsset, ILayerable
{
	[SerializeField]
	[HideInInspector]
	private string m_CustomTag = "";

	public string customTag
	{
		get
		{
			return m_CustomTag;
		}
		set
		{
			m_CustomTag = value;
		}
	}

	public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
	{
		ScriptPlayable<DormProcessCharacterExpressionMixer> scriptPlayable = ScriptPlayable<DormProcessCharacterExpressionMixer>.Create(graph, inputCount);
		DormProcessCharacterExpressionMixer behaviour = scriptPlayable.GetBehaviour();
		PlayableDirector component = go.GetComponent<PlayableDirector>();
		if (isSubTrack)
		{
			behaviour.control = (DormProcessCharacterAnimationControl)component.GetGenericBinding(parent);
		}
		else
		{
			behaviour.control = (DormProcessCharacterAnimationControl)component.GetGenericBinding(this);
		}
		behaviour.track = this;
		foreach (TrackAsset childTrack in GetChildTracks())
		{
			foreach (TimelineClip clip in childTrack.GetClips())
			{
				DormProcessCharacterExpressionClip obj = clip.asset as DormProcessCharacterExpressionClip;
				obj.config.IsOverrideClip = true;
				obj.config.Control = behaviour.control;
				obj.config.timelineClip = clip;
			}
		}
		foreach (TimelineClip clip2 in GetClips())
		{
			DormProcessCharacterExpressionClip obj2 = clip2.asset as DormProcessCharacterExpressionClip;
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
