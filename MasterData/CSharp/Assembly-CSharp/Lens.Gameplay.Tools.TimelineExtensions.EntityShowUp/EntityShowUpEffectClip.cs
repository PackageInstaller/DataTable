using System;
using System.ComponentModel;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools.TimelineExtensions.EntityShowUp;

[Serializable]
[DisplayName("实体出场特效轨道")]
public class EntityShowUpEffectClip : PlayableAsset, ITimelineClipAsset
{
	private EntityShowUpEffectPlayable _effectPlayable = new EntityShowUpEffectPlayable();

	public string effectName;

	public float effectDuration;

	public TrackAsset _track;

	public Transform effectTransform;

	public AnimationClip effectClip;

	public ClipCaps clipCaps { get; }

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		PlayableDirector component = owner.GetComponent<PlayableDirector>();
		ScriptPlayable<EntityShowUpEffectPlayable> scriptPlayable = ScriptPlayable<EntityShowUpEffectPlayable>.Create(graph, _effectPlayable);
		EntityShowUpEffectPlayable behaviour = scriptPlayable.GetBehaviour();
		behaviour.EffectName = effectName;
		behaviour.EffectTransform = effectTransform;
		behaviour.Duration = effectDuration;
		behaviour.TrackPlayableDirector = component;
		behaviour.Clip = effectClip;
		behaviour.TargetTransform = component.GetGenericBinding(_track) as Transform;
		return scriptPlayable;
	}

	public void SetTrack(TrackAsset track)
	{
		_track = track;
	}
}
