using System;
using Lens.Gameplay.Managers.CostumeChangeManager;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.Playables;

namespace Lens.Gameplay.Tools.TimelineExtensions.EntityShowUp;

[Serializable]
public class EntityShowUpEffectPlayable : PlayableBehaviour
{
	public string EffectName;

	public Transform EffectTransform;

	public Transform TargetTransform;

	public float Duration;

	public PlayableDirector TrackPlayableDirector;

	public AnimationClip Clip;

	public override void OnBehaviourPlay(Playable playable, FrameData info)
	{
		if (!Application.isPlaying)
		{
			return;
		}
		BiologyAvatar componentInChildren = TargetTransform.GetComponentInChildren<BiologyAvatar>();
		if (componentInChildren == null)
		{
			return;
		}
		EntityHandle entity = EntityManager.GetEntity(componentInChildren.entityId);
		if (entity != null && entity.IsValid() && entity.entity is AliveEntity)
		{
			if (!string.IsNullOrEmpty(EffectName))
			{
				MediaPackUtility.MediaPackPlay(EffectName, entity, Duration);
			}
			base.OnBehaviourPlay(playable, info);
		}
	}

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		base.ProcessFrame(playable, info, playerData);
		_ = Application.isPlaying;
	}
}
