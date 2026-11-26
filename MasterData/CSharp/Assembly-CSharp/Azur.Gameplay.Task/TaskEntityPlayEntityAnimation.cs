using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.Task;

public class TaskEntityPlayEntityAnimation : TaskEntityBase
{
	private AliveEntity m_currentEntity;

	private WorldEntity m_npcEntity;

	private int m_animationHandlerId;

	private float m_elapsedTime;

	private float m_timerDuration;

	private bool m_waiting;

	private bool m_stopNpcAnimationOnDelete;

	private bool m_autoStopCurrentAnimation;

	private EntityHandle m_npcHandle;

	public override void Execute()
	{
		base.Execute();
		TaskPlayEntityAnimationData contentData = GetContentData<TaskPlayEntityAnimationData>();
		if (contentData == null || string.IsNullOrEmpty(contentData.animName))
		{
			Finish(success: false);
			return;
		}
		switch ((ETaskPlayAnimTargetType)contentData.targetType)
		{
		case ETaskPlayAnimTargetType.CurrentPlayer:
			PlayCurrentPlayerAnimation(contentData);
			break;
		case ETaskPlayAnimTargetType.Npc:
			PlayNpcAnimation(contentData);
			break;
		default:
			Finish(success: false);
			break;
		}
	}

	public override void Update()
	{
		if (m_waiting && !(m_timerDuration <= 0f))
		{
			m_elapsedTime += Time.deltaTime;
			if (m_elapsedTime >= m_timerDuration)
			{
				Finish(success: true);
			}
		}
	}

	public override void Delete()
	{
		if (m_stopNpcAnimationOnDelete && m_animationHandlerId != 0 && m_npcEntity != null && m_npcEntity.IsValid())
		{
			m_npcEntity.StopWorldAnimation(m_animationHandlerId);
		}
		m_npcHandle = null;
		m_animationHandlerId = 0;
		m_currentEntity = null;
		m_npcEntity = null;
		m_waiting = false;
		m_autoStopCurrentAnimation = false;
		m_stopNpcAnimationOnDelete = false;
		m_timerDuration = 0f;
		m_elapsedTime = 0f;
		base.Delete();
	}

	private void PlayCurrentPlayerAnimation(TaskPlayEntityAnimationData data)
	{
		m_currentEntity = EntityManager.ControllingEntity?.GetEntity<AliveEntity>();
		if (m_currentEntity == null || !m_currentEntity.IsValid() || m_currentEntity.data?.animator == null)
		{
			MJLog.LogError("[TaskExec][Action][PlayEntityAnimation] 找不到当前主控角色", ELogModule.Task);
			Finish(success: false);
			return;
		}
		if (data.crossfade)
		{
			m_currentEntity.CrossFade(data.animName, data.crossfadeTime);
		}
		else
		{
			m_currentEntity.Play(data.animName);
		}
		if (!data.waitAnimationEnd)
		{
			Finish(success: true);
			return;
		}
		m_autoStopCurrentAnimation = data.needAutoStop;
		m_elapsedTime = 0f;
		m_timerDuration = data.waitTime;
		if (m_timerDuration <= 0f)
		{
			m_timerDuration = m_currentEntity.data.animator.GetStateLength(data.animName).GetValueOrDefault();
		}
		if (m_timerDuration <= 0f)
		{
			Finish(success: true);
		}
		else
		{
			m_waiting = true;
		}
	}

	private void PlayNpcAnimation(TaskPlayEntityAnimationData data)
	{
		if (!TaskCameraGazeLookAtResolver.TryResolveAliveEntity(data.targetNpc, m_taskId, m_taskCore, requireValidHandle: true, out var alive))
		{
			MJLog.LogError("[TaskExec][Action][PlayEntityAnimation] 找不到指定NPC", ELogModule.Task);
			Finish(success: false);
			return;
		}
		m_npcEntity = alive as WorldEntity;
		if (m_npcEntity == null || !m_npcEntity.IsValid())
		{
			MJLog.LogError("[TaskExec][Action][PlayEntityAnimation] 指定NPC不是世界实体", ELogModule.Task);
			Finish(success: false);
			return;
		}
		m_npcHandle = m_npcEntity.BindHandle;
		m_timerDuration = 0f;
		m_waiting = data.waitAnimationEnd;
		m_stopNpcAnimationOnDelete = data.needAutoStop && data.waitAnimationEnd;
		m_npcEntity.PlayWorldAnimation(data.animName, data.waitTime, OnNpcAnimationEnd, OnNpcAnimationCreated);
		if (!data.waitAnimationEnd)
		{
			Finish(success: true);
		}
	}

	public override void Refresh()
	{
		if (m_waiting && m_npcHandle != null && !m_npcHandle.IsValid())
		{
			m_animationHandlerId = 0;
			m_npcEntity = null;
			m_npcHandle = null;
			m_stopNpcAnimationOnDelete = false;
			Finish(success: false);
		}
	}

	private void OnNpcAnimationCreated(int handlerId)
	{
		m_animationHandlerId = handlerId;
	}

	private void OnNpcAnimationEnd(bool success)
	{
		m_animationHandlerId = 0;
		if (m_waiting)
		{
			Finish(success);
		}
	}

	private void Finish(bool success)
	{
		if (!m_isComplate)
		{
			if (m_autoStopCurrentAnimation && m_currentEntity != null && m_currentEntity.IsValid() && (bool)m_currentEntity.data?.animator)
			{
				m_currentEntity.CrossFade(WorldConst.AnimationStateName.GetIdleStateName(m_currentEntity.data.controlProperty.currentMoveType), 0.1f);
			}
			m_waiting = false;
			m_timerDuration = 0f;
			m_autoStopCurrentAnimation = false;
			StepOver(success);
			Complate();
		}
	}
}
