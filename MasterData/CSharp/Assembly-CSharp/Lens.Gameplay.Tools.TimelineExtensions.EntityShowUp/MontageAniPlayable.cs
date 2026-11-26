using System;
using Lens.Gameplay.Managers.CostumeChangeManager;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using Lens.Gameplay.Story;
using UnityEngine;
using UnityEngine.Playables;

namespace Lens.Gameplay.Tools.TimelineExtensions.EntityShowUp;

[Serializable]
public class MontageAniPlayable : PlayableBehaviour
{
	public AnimationClip[] clips;

	public Lens.Gameplay.Modules.BigWorld.PlayableAnimator.RootMotion rootMotion;

	public Transform _trans;

	public float fusionTime;

	public float enterTime;

	public float exitTime;

	public bool forceFinish;

	public string[] paths = new string[0];

	private bool m_HasReopenStoryReplace;

	private EntityHandle _entityHandle;

	private bool isPlaying;

	private Quaternion m_startQuaternion;

	private RuntimeMontageState m_state;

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
		if (componentInChildren.entityId != 0)
		{
			_entityHandle = EntityManager.GetEntity(componentInChildren.entityId);
			if (_entityHandle != null)
			{
				Debug.LogError($"playable play {GetHashCode()} info = {playable.GetTime()} isDOne = {playable.GetGraph().IsDone()} fusionTime = {fusionTime}");
				m_state = _entityHandle.entity.data.animator.CrossFadeMontage(paths, rootMotion, enterTime / clips[0].length, fusionTime, autoExit: true, exitTime / clips[0].length);
				_entityHandle.entity.data.animator.Update(0f);
				m_startQuaternion = _entityHandle.GetEntity<AliveEntity>().LogicRotation;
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
		if (componentInChildren.entityId == 0)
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
		if (!m_HasReopenStoryReplace && m_state.IsValid())
		{
			m_state.Stop(0f);
		}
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
			AliveEntity entity = _entityHandle.GetEntity<AliveEntity>();
			if (entity.data.animator.applyRootMotion)
			{
				Vector3 vector = Vector3.Slerp(Vector3.zero, entity.data.animator.GetCurrentDeltaPosition(Time.deltaTime * info.effectiveSpeed), info.effectiveWeight);
				Quaternion quaternion = Quaternion.Slerp(Quaternion.identity, _entityHandle.entity.data.animator.GetCurrentDeltaRotation(Time.deltaTime * info.effectiveSpeed * info.effectiveWeight), info.effectiveWeight);
				entity.SetPosition(_entityHandle.GetEntity<AliveEntity>().LogicPosition + m_startQuaternion * vector);
				entity.SetRotation(_entityHandle.GetEntity<AliveEntity>().LogicRotation * quaternion);
			}
			entity.data.animator?.Update(Time.deltaTime * info.effectiveSpeed * info.effectiveWeight);
		}
	}
}
