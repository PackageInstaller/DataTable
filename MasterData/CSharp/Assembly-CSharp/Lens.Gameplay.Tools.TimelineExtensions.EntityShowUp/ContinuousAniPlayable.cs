using System;
using Lens.Gameplay.Managers.CostumeChangeManager;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Story;
using UnityEngine;
using UnityEngine.Playables;

namespace Lens.Gameplay.Tools.TimelineExtensions.EntityShowUp;

[Serializable]
public class ContinuousAniPlayable : PlayableBehaviour
{
	public ContinuousAniClip.AniState[] clips;

	public Transform _trans;

	public bool forceFinish;

	private bool m_HasReopenStoryReplace;

	private EntityHandle _entityHandle;

	private bool isPlaying;

	public override void OnBehaviourPlay(Playable playable, FrameData info)
	{
		base.OnBehaviourPlay(playable, info);
		if (isPlaying)
		{
			return;
		}
		isPlaying = true;
		if (_trans == null)
		{
			return;
		}
		BiologyAvatar componentInChildren = _trans.transform.GetComponentInChildren<BiologyAvatar>();
		if ((bool)componentInChildren && componentInChildren.entityId != 0)
		{
			_entityHandle = EntityManager.GetEntity(componentInChildren.entityId);
			if (_entityHandle != null)
			{
				_entityHandle.entity.data.animator.CrossFadeContinuous(clips, _entityHandle.entity.data.configId);
				_entityHandle.entity.data.animator.Update(0f);
			}
		}
	}

	public void ReopenStoryReplaceEntity()
	{
		m_HasReopenStoryReplace = false;
		if (!Application.isPlaying || !_trans)
		{
			return;
		}
		BiologyAvatar componentInChildren = _trans.transform.GetComponentInChildren<BiologyAvatar>();
		if (!componentInChildren || componentInChildren.entityId == 0)
		{
			return;
		}
		StorySection storySection = AzurWorld.StoryMgr?.Section;
		if (!storySection)
		{
			return;
		}
		foreach (StoryReplaceRecord value in storySection.storyReplacedObjs.Values)
		{
			AliveEntity aliveEntity = value.aliveEntityHandle?.GetEntity<AliveEntity>();
			if (aliveEntity != null && aliveEntity.data.entityId == componentInChildren.entityId)
			{
				componentInChildren.animator.enabled = true;
				componentInChildren.animator.applyRootMotion = true;
				componentInChildren.animator.animator.updateMode = AnimatorUpdateMode.Normal;
				AzurWorld.visbleMgr.SetEntityVisibleForStoryLogic(show: true, componentInChildren.entityId);
				aliveEntity.PauseAI();
				m_HasReopenStoryReplace = true;
				break;
			}
		}
	}

	public override void OnGraphStop(Playable playable)
	{
		base.OnGraphStop(playable);
	}

	public override void OnPlayableDestroy(Playable playable)
	{
		if (Application.isPlaying && m_HasReopenStoryReplace && (bool)_trans)
		{
			BiologyAvatar componentInChildren = _trans.transform.GetComponentInChildren<BiologyAvatar>();
			if (componentInChildren.entityId != 0)
			{
				isPlaying = false;
				(EntityManager.GetAliveEntity(componentInChildren.entityId).entity as AliveEntity)?.ResumeAI();
				m_HasReopenStoryReplace = false;
			}
		}
	}

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		base.ProcessFrame(playable, info, playerData);
		if (Application.isPlaying && _entityHandle != null)
		{
			_entityHandle.entity.data.animator?.Update(Time.deltaTime * info.effectiveSpeed * info.effectiveWeight);
		}
	}
}
