using System;
using System.Collections.Generic;
using Azur.Core.MMap;
using Cinemachine;
using Gameplay.Utility;
using Lens.Framework;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class SubSkillPlayer : ISubSkillPlayer
{
	private enum SkillExecutionOutcome
	{
		Interrupt,
		Succeed,
		Failure
	}

	private float m_animaSpeed = 1f;

	private float m_animatedDuration;

	private int m_nonFixedUpdateFrameCount;

	private float m_lineDuration;

	private float m_fsmDuration;

	private Vector3 m_startPos;

	private bool m_canUpdateMove;

	private ulong m_freezeControlVersion;

	private bool m_freezeDriverActive;

	private bool firstUpdateTime;

	private AliveEntity AliveEntity => m_entity.GetEntity<AliveEntity>();

	private void ReleaseFreezeDriver()
	{
		m_freezeDriverActive = false;
		if (m_data != null)
		{
			FreezeManager.RemoveSkillControl(m_data.entityId, m_freezeControlVersion);
		}
	}

	public override void OnReset()
	{
		ReleaseFreezeDriver();
		m_running = false;
		base.OnReset();
	}

	public override void Start(CustomBattleVerifyInfo verifyInfo)
	{
		ReleaseFreezeDriver();
		m_freezeDriverActive = true;
		m_freezeControlVersion = (Macro.NEW_SKILL_UPDATE ? FreezeManager.InjectSkillControl(parentSkillId, m_data.entityId) : 0);
		firstUpdateTime = true;
		SetupSkillState();
		_ = m_data.entityType;
		_ = 1;
		if (m_data.canSwapCancel && !HasSwapCancelTrack)
		{
			m_data.SetCanSwapCancel(canSwapCancel: false);
		}
		base.Start(verifyInfo);
		InitializeVariables();
		SetupFrameCount();
	}

	public override void Update(float deltaTime)
	{
		try
		{
			AliveEntity aliveEntity = AliveEntity;
			if (Macro.NEW_SKILL_UPDATE)
			{
				m_currentFrameTime = m_remainder + deltaTime;
				UpdateFrameNew(m_currentFrameTime, deltaTime);
				return;
			}
			float num = aliveEntity.timeScale * deltaTime;
			m_currentFrameTime = m_remainder + num;
			m_data.skillSyncInfo.SetSkillState(ESkillStateType.InSkill);
			UpdateFrame(m_currentFrameTime, num);
		}
		finally
		{
		}
	}

	private void UpdateFrameNew(float time, float deltaTime)
	{
		AliveEntity aliveEntity = AliveEntity;
		InitializeFrameUpdateEnvironment(aliveEntity);
		UpdateMainPlayerStatus();
		m_data.skillSyncInfo.SetSkillState(ESkillStateType.InSkill);
		m_canUpdateMove = true;
		m_remainder = time % TimeManager.fixedDeltaTime;
		int num = Mathf.RoundToInt((time - m_remainder) / TimeManager.fixedDeltaTime);
		aliveEntity.data.skillProperty.logicFrameStartPosition = aliveEntity.transform.position;
		float allSkillDeltaTime = 0f;
		int skillUpdateCount = 0;
		SkillExecutionOutcome executionOutcome = RunFixedUpdateLoop(aliveEntity, num, ref allSkillDeltaTime, ref skillUpdateCount);
		if (num == 0 || skillUpdateCount == 0)
		{
			if (num == 0)
			{
				allSkillDeltaTime = deltaTime * aliveEntity.timeScale;
			}
			if (!Singleton<RecordInputManager>.Instance.recording && EntityManager.IsControlEntity(m_entity.entity.data.entityId))
			{
				CinemachineCore.UniformDeltaTimeOverride = ((m_curFrame == -1) ? 0f : allSkillDeltaTime);
			}
			ProcessNonFixedUpdate(aliveEntity, (m_curFrame == -1) ? 0f : allSkillDeltaTime);
		}
		else
		{
			if (!Singleton<RecordInputManager>.Instance.recording && EntityManager.IsControlEntity(m_entity.entity.data.entityId))
			{
				CinemachineCore.UniformDeltaTimeOverride = (float)skillUpdateCount * TimeManager.fixedDeltaTime - m_animatedDuration;
			}
			ProcessFrameLoopResult(aliveEntity, skillUpdateCount, executionOutcome);
		}
	}

	private SkillExecutionOutcome RunFixedUpdateLoop(AliveEntity aliveEntity, int fixedUpdateCount, ref float allSkillDeltaTime, ref int skillUpdateCount)
	{
		SkillExecutionOutcome skillExecutionOutcome = SkillExecutionOutcome.Succeed;
		int num = aliveEntity.data.entityId;
		ulong freezeControlVersion = m_freezeControlVersion;
		for (int i = 0; i < fixedUpdateCount; i++)
		{
			if (!m_freezeDriverActive || !m_running || freezeControlVersion != m_freezeControlVersion)
			{
				return SkillExecutionOutcome.Interrupt;
			}
			FreezeManager.GetFreezeObject(num)?.UpdateSkillFrame(freezeControlVersion);
			float num2 = TimeManager.fixedDeltaTime * aliveEntity.timeScale;
			allSkillDeltaTime += num2;
			m_skillRemainder += num2;
			if (m_skillRemainder >= TimeManager.fixedDeltaTime)
			{
				m_skillRemainder -= TimeManager.fixedDeltaTime;
				skillExecutionOutcome = UpdateOneFrame(skillUpdateCount++);
				if (!m_freezeDriverActive || !m_running || freezeControlVersion != m_freezeControlVersion)
				{
					return SkillExecutionOutcome.Interrupt;
				}
				if (skillExecutionOutcome != SkillExecutionOutcome.Succeed)
				{
					break;
				}
			}
		}
		return skillExecutionOutcome;
	}

	private void ProcessFrameLoopResult(AliveEntity aliveEntity, int skillUpdateCount, SkillExecutionOutcome executionOutcome)
	{
		if (Macro.OPEN_SKILL_MOVE_OPTIMIZATION)
		{
			ProcessLastFrameMovementNew(aliveEntity);
		}
		UpdateTimeBehaviorsNew(skillUpdateCount);
		m_lineDuration = 0f;
		if (BattleManager.IsInKiBoBattle() && m_data.animator != null)
		{
			m_data.animator.Update(aliveEntity.state.globalData.skillOffsetTime);
		}
		if (executionOutcome == SkillExecutionOutcome.Failure)
		{
			HandleFrameUpdateFailure(aliveEntity);
		}
	}

	private SkillExecutionOutcome UpdateOneFrame(int frameIndex)
	{
		AliveEntity aliveEntity = AliveEntity;
		m_curFrame++;
		m_data.skillSyncInfo.SetCurFrame(m_curFrame);
		UpdatePreStateBehaviors();
		if (aliveEntity.state != null)
		{
			aliveEntity.state.globalData.deltaTime = TimeManager.fixedDeltaTime - m_fsmDuration;
		}
		if (Macro.OPEN_SKILL_MOVE_OPTIMIZATION)
		{
			ProcessIntermediateFrameMovement(aliveEntity);
		}
		else
		{
			ProcessNormalMovement(aliveEntity);
		}
		ResetSkillTranslateProperties(aliveEntity);
		if (aliveEntity.state != null)
		{
			UpdateStateAndAnimation(aliveEntity);
		}
		ResetTimingVariables();
		RunBehaviorsAtFrame(m_curFrame, skillStart: false);
		UpdatePostStateBehaviors();
		UpdateTimeBehaviorsCheckEnd(frameIndex);
		if (m_curFrame <= 0)
		{
			return SkillExecutionOutcome.Interrupt;
		}
		bool flag = CheckInterrupt();
		if (flag)
		{
			LateUpdate();
		}
		if (!(flag & (m_curFrame < m_data.skillSyncInfo.frameCount - 1)))
		{
			return SkillExecutionOutcome.Failure;
		}
		return SkillExecutionOutcome.Succeed;
	}

	public override void Stop()
	{
		AliveEntity aliveEntity = AliveEntity;
		_ = m_data.entityType;
		_ = 1;
		ReleaseFreezeDriver();
		StopAllBehaviors();
		m_curFrame = 0;
		m_running = false;
		m_data.skillSyncInfo.SetCurFrame(m_curFrame);
		m_data.skillSyncInfo.SetSkillState(ESkillStateType.None);
		m_loop = false;
		m_stop = false;
		if (!m_canUpdateMove)
		{
			ApplyStopMovementCompensation(aliveEntity);
		}
		if (aliveEntity.state != null)
		{
			aliveEntity.state.globalData.skillVelocity = Vector3.zero;
			aliveEntity.state.globalData.skillDeltaTime = 0f;
		}
	}

	protected override bool LateUpdate()
	{
		for (int i = 0; i < m_skillLoopBehaviors.Count; i++)
		{
			LateUpdateBehavior(m_skillLoopBehaviors.get_Item(i));
		}
		return true;
	}

	protected override void StopAllBehaviors()
	{
		base.StopAllBehaviors();
		if (m_data.animator != null)
		{
			AliveEntity.data.animator.speed = 1f;
		}
	}

	protected override void UpdateFrame(float time, float deltaTime)
	{
		AliveEntity aliveEntity = AliveEntity;
		InitializeFrameUpdateEnvironment(aliveEntity);
		m_remainder = time % TimeManager.fixedDeltaTime;
		int num = Mathf.RoundToInt((time - m_remainder) / TimeManager.fixedDeltaTime);
		UpdateMainPlayerStatus();
		aliveEntity.data.skillProperty.logicFrameStartPosition = aliveEntity.transform.position;
		if (num <= 0)
		{
			if (m_curFrame == -1)
			{
				ProcessNonFixedUpdate(aliveEntity, 0f);
			}
			else
			{
				ProcessNonFixedUpdate(aliveEntity, deltaTime);
			}
		}
		m_data.skillSyncInfo.SetSkillState(ESkillStateType.InSkill);
		m_canUpdateMove = true;
		if (!Singleton<RecordInputManager>.Instance.recording && EntityManager.IsControlEntity(m_entity.entity.data.entityId))
		{
			if (num > 0)
			{
				CinemachineCore.UniformDeltaTimeOverride = (float)num * TimeManager.fixedDeltaTime - m_animatedDuration;
			}
			else
			{
				CinemachineCore.UniformDeltaTimeOverride = deltaTime;
			}
		}
		float num2 = TimeManager.globalTime - time;
		for (int i = 0; i < num; i++)
		{
			num2 += TimeManager.fixedDeltaTime;
			if (!ProcessFixedUpdateFrame(num2, aliveEntity, i, num))
			{
				break;
			}
		}
		if (num > 0)
		{
			m_lineDuration = 0f;
		}
		if (BattleManager.IsInKiBoBattle() && m_data.animator != null)
		{
			m_data.animator.Update(aliveEntity.state.globalData.skillOffsetTime);
		}
	}

	private void InitializeVariables()
	{
		m_startPos = m_entity.entity.transform.position;
		m_remainder = 0f;
		m_skillRemainder = 0f;
		m_animatedDuration = 0f;
		m_lineDuration = 0f;
		m_nonFixedUpdateFrameCount = 0;
		m_fsmDuration = 0f;
		m_loop = false;
		m_stop = false;
		m_canUpdateMove = true;
		m_curFrame = m_targetFrame;
	}

	private void SetupSkillState()
	{
		m_data.skillSyncInfo.SetSkillState(ESkillStateType.SkillStart);
	}

	private void SetupFrameCount()
	{
		if (m_data.entityType != EEntityType.Independent)
		{
			m_data.skillSyncInfo.SetFrameCount(0, m_playerData);
			return;
		}
		int num = 0;
		foreach (KeyValuePair<int, ISkillBehavior> skillBehavior in m_skillBehaviors)
		{
			if (skillBehavior.Value.endFrame > num)
			{
				num = skillBehavior.Value.endFrame;
			}
		}
		ConfigFrameCountData value = ((m_playerData.frameCountDict.Count > 0) ? m_playerData.frameCountDict[0] : default(ConfigFrameCountData));
		int b = ((value != null) ? value.frameCount : 0);
		m_data.skillSyncInfo.SetFrameCount(Mathf.Max(num + 1, b));
	}

	private void InitializeFrameUpdateEnvironment(AliveEntity aliveEntity)
	{
		if (m_data.animator != null)
		{
			m_data.animator.updateMode = Lens.Gameplay.Modules.BigWorld.PlayableAnimator.PlayableAnimator.UpdateMode.SkillUpdate;
		}
		if (aliveEntity.state != null)
		{
			aliveEntity.state.updateMode = EFsmUpdateMode.SkillUpdate;
			aliveEntity.state.globalData.skillOffsetTime = 0f;
			aliveEntity.state.globalData.skillDeltaTime = 0f;
		}
	}

	private void UpdateMainPlayerStatus()
	{
		m_isMainPlayer = false;
		if (m_isHero && EntityManager.ControllingEntity != null)
		{
			m_isMainPlayer = EntityManager.ControllingEntity.entity.data.entityId == m_data.entityId;
		}
	}

	private void ProcessNonFixedUpdate(AliveEntity aliveEntity, float deltaTime)
	{
		using (new ProfilerScopeName("Skill.NonFixedUpdate"))
		{
			if (deltaTime == 0f)
			{
				RuntimeRail runtimeRail = aliveEntity?.data?.moveProperty?.railControl;
				if (runtimeRail != null && runtimeRail.mainRailId == -1)
				{
					runtimeRail.MarkUpdateState();
				}
				return;
			}
			if (aliveEntity.state != null)
			{
				using (new ProfilerScopeName("Skill.FsmUpdate"))
				{
					aliveEntity.state.Update(deltaTime);
				}
				aliveEntity.state.globalData.skillOffsetTime = deltaTime;
				m_fsmDuration += deltaTime;
			}
			if (m_data.animator != null && m_data.animator.speed > 0f)
			{
				m_data.animator.Update(deltaTime * m_animaSpeed / m_data.animator.speed);
				m_animatedDuration += deltaTime;
			}
			m_lineDuration += deltaTime;
			m_nonFixedUpdateFrameCount = m_curFrame;
			UpdateActiveBehaviorsByTime(m_activePostFrameTimeUpdateBehaviors, deltaTime);
		}
	}

	private bool ProcessFixedUpdateFrame(float time, AliveEntity aliveEntity, int frameIndex, int totalFrameCount)
	{
		m_curFrame++;
		m_data.skillSyncInfo.SetCurFrame(m_curFrame);
		UpdatePreStateBehaviors();
		if (aliveEntity.state != null)
		{
			aliveEntity.state.globalData.deltaTime = TimeManager.fixedDeltaTime - m_fsmDuration;
		}
		if (Macro.OPEN_SKILL_MOVE_OPTIMIZATION)
		{
			ProcessMovementOptimization(aliveEntity, frameIndex, totalFrameCount);
		}
		else
		{
			ProcessNormalMovement(aliveEntity);
		}
		ResetSkillTranslateProperties(aliveEntity);
		if (aliveEntity.state != null)
		{
			UpdateStateAndAnimation(aliveEntity);
		}
		ResetTimingVariables();
		RunBehaviorsAtFrame(m_curFrame, skillStart: false);
		UpdatePostStateBehaviors();
		UpdateTimeBehaviors(frameIndex, totalFrameCount);
		if (m_curFrame <= 0)
		{
			return false;
		}
		bool flag = CheckInterrupt();
		if (flag)
		{
			LateUpdate();
		}
		if (!(flag & (m_curFrame < m_data.skillSyncInfo.frameCount - 1)))
		{
			HandleFrameUpdateFailure(aliveEntity);
			return false;
		}
		return true;
	}

	private void UpdatePreStateBehaviors()
	{
		using (new ProfilerScopeName("Skill.PreFrameBehaviors"))
		{
			UpdateActiveBehaviors(m_activePreFrameUpdateBehaviors);
		}
	}

	private void ProcessMovementOptimization(AliveEntity aliveEntity, int frameIndex, int totalFrameCount)
	{
		if (frameIndex == totalFrameCount - 1)
		{
			ProcessLastFrameMovement(aliveEntity);
		}
		else
		{
			ProcessIntermediateFrameMovement(aliveEntity);
		}
	}

	private void ProcessLastFrameMovement(AliveEntity aliveEntity)
	{
		using (new ProfilerScopeName("Skill.Movement.LastFrame"))
		{
			Vector3 position = aliveEntity.data.transform.position;
			position = ((!aliveEntity.data.skillProperty.hasTranslate || !(aliveEntity.data.skillProperty.translateSpeed.sqrMagnitude > 0f)) ? aliveEntity.TranslateTransform(Vector3.zero, TimeManager.fixedDeltaTime - m_fsmDuration, accumulatedVelocity: true) : aliveEntity.TranslateTransform(aliveEntity.data.skillProperty.translateSpeed, TimeManager.fixedDeltaTime, aliveEntity.data.skillProperty.accumulatedVelocity));
			Vector3 vector = position - aliveEntity.data.skillProperty.logicFrameStartPosition;
			float num = TimeManager.fixedDeltaTime;
			if (aliveEntity.state != null)
			{
				num = ((aliveEntity.state.globalData.skillDeltaTime > 0f) ? aliveEntity.state.globalData.skillDeltaTime : num);
				aliveEntity.state.globalData.deltaTime = aliveEntity.state.globalData.skillDeltaTime;
			}
			Vector3 velocity = vector / num;
			aliveEntity.data.transform.position = aliveEntity.data.skillProperty.logicFrameStartPosition;
			aliveEntity.Translate(velocity, num, accumulatedVelocity: false);
			m_canUpdateMove = false;
		}
	}

	private void ProcessLastFrameMovementNew(AliveEntity aliveEntity)
	{
		using (new ProfilerScopeName("Skill.Movement.LastFrameNew"))
		{
			Vector3 vector = aliveEntity.data.transform.position - aliveEntity.data.skillProperty.logicFrameStartPosition;
			float num = TimeManager.fixedDeltaTime;
			if (aliveEntity.state != null)
			{
				num = ((aliveEntity.state.globalData.skillDeltaTime > 0f) ? aliveEntity.state.globalData.skillDeltaTime : num);
				aliveEntity.state.globalData.deltaTime = aliveEntity.state.globalData.skillDeltaTime;
			}
			Vector3 velocity = vector / num;
			aliveEntity.data.transform.position = aliveEntity.data.skillProperty.logicFrameStartPosition;
			aliveEntity.Translate(velocity, num, accumulatedVelocity: false);
			m_canUpdateMove = false;
		}
	}

	private void ProcessIntermediateFrameMovement(AliveEntity aliveEntity)
	{
		using (new ProfilerScopeName("Skill.Movement.IntermediateFrame"))
		{
			if (aliveEntity.data.skillProperty.hasTranslate && aliveEntity.data.skillProperty.translateSpeed.sqrMagnitude > 0f)
			{
				aliveEntity.TranslateTransform(aliveEntity.data.skillProperty.translateSpeed, TimeManager.fixedDeltaTime, aliveEntity.data.skillProperty.accumulatedVelocity);
			}
			else
			{
				aliveEntity.TranslateTransform(Vector3.zero, TimeManager.fixedDeltaTime - m_fsmDuration, accumulatedVelocity: true);
			}
			m_canUpdateMove = false;
		}
	}

	private void ProcessNormalMovement(AliveEntity aliveEntity)
	{
		using (new ProfilerScopeName("Skill.Movement.Normal"))
		{
			if (aliveEntity.data.skillProperty.hasTranslate && aliveEntity.data.skillProperty.translateSpeed.sqrMagnitude > 0f)
			{
				aliveEntity.Translate(aliveEntity.data.skillProperty.translateSpeed, TimeManager.fixedDeltaTime, aliveEntity.data.skillProperty.accumulatedVelocity);
			}
		}
	}

	private void ResetSkillTranslateProperties(AliveEntity aliveEntity)
	{
		aliveEntity.data.skillProperty.hasTranslate = false;
		aliveEntity.data.skillProperty.translateSpeed = Vector3.zero;
		aliveEntity.data.skillProperty.accumulatedVelocity = false;
	}

	private void UpdateStateAndAnimation(AliveEntity aliveEntity)
	{
		aliveEntity.state.globalData.accumulatedVelocity = m_canUpdateMove;
		using (new ProfilerScopeName("Skill.FsmUpdate"))
		{
			aliveEntity.state.Update(TimeManager.fixedDeltaTime - m_fsmDuration);
		}
		if (BattleManager.IsInKiBoBattle())
		{
			aliveEntity.state.globalData.skillOffsetTime += (TimeManager.fixedDeltaTime - m_animatedDuration) * m_animaSpeed / m_data.animator.speed;
		}
		else if (m_data.animator != null && m_data.animator.speed > 0f)
		{
			m_data.animator.Update((TimeManager.fixedDeltaTime - m_animatedDuration) * m_animaSpeed / m_data.animator.speed);
		}
		aliveEntity.state.globalData.skillVelocity = Vector3.zero;
	}

	private void ResetTimingVariables()
	{
		m_fsmDuration = 0f;
		m_animatedDuration = 0f;
		m_animaSpeed = 1f;
	}

	private void UpdatePostStateBehaviors()
	{
		using (new ProfilerScopeName("Skill.PostFrameBehaviors"))
		{
			for (int i = 0; i < m_activePostFrameUpdateBehaviors.Count; i++)
			{
				ISkillBehavior skillBehavior = m_activePostFrameUpdateBehaviors.get_Item(i);
				try
				{
					if (skillBehavior.isStart)
					{
						skillBehavior.Update(m_curFrame);
					}
				}
				catch (Exception message)
				{
					Debug.LogError(message);
				}
			}
		}
	}

	private void UpdateTimeBehaviors(int frameIndex, int totalFrameCount)
	{
		using (new ProfilerScopeName("Skill.TimeBehaviors"))
		{
			for (int i = 0; i < m_activePostFrameTimeUpdateBehaviors.Count; i++)
			{
				ISkillBehavior skillBehavior = m_activePostFrameTimeUpdateBehaviors.get_Item(i);
				if (!skillBehavior.isStart)
				{
					continue;
				}
				if (BehaviorIsEnd(skillBehavior))
				{
					float deltaTime = (float)(frameIndex + 1) * TimeManager.fixedDeltaTime - m_lineDuration;
					skillBehavior.UpdateTime(deltaTime, m_curFrame);
				}
				else if (frameIndex + 1 >= totalFrameCount)
				{
					float num = (float)totalFrameCount * TimeManager.fixedDeltaTime;
					if (skillBehavior.startFrame <= m_nonFixedUpdateFrameCount)
					{
						num -= m_lineDuration;
					}
					skillBehavior.UpdateTime(num, m_curFrame);
				}
				if (skillBehavior is AnimationBehavior && skillBehavior.isStart)
				{
					m_animaSpeed = m_data.animator.speed;
				}
			}
		}
	}

	private void UpdateTimeBehaviorsCheckEnd(int frameIndex)
	{
		for (int i = 0; i < m_activePostFrameTimeUpdateBehaviors.Count; i++)
		{
			ISkillBehavior skillBehavior = m_activePostFrameTimeUpdateBehaviors.get_Item(i);
			if (skillBehavior.isStart)
			{
				if (BehaviorIsEnd(skillBehavior))
				{
					float deltaTime = (float)(frameIndex + 1) * TimeManager.fixedDeltaTime - m_lineDuration;
					skillBehavior.UpdateTime(deltaTime, m_curFrame);
				}
				if (skillBehavior is AnimationBehavior && skillBehavior.isStart)
				{
					m_animaSpeed = m_data.animator.speed;
				}
			}
		}
	}

	private void UpdateTimeBehaviorsNew(int totalFrameCount)
	{
		for (int i = 0; i < m_activePostFrameTimeUpdateBehaviors.Count; i++)
		{
			ISkillBehavior skillBehavior = m_activePostFrameTimeUpdateBehaviors.get_Item(i);
			if (!skillBehavior.isStart)
			{
				continue;
			}
			if (!BehaviorIsEnd(skillBehavior))
			{
				float num = 0f;
				num = ((m_curFrame - totalFrameCount >= skillBehavior.startFrame) ? ((float)totalFrameCount * TimeManager.fixedDeltaTime) : ((float)(m_curFrame - skillBehavior.startFrame) * TimeManager.fixedDeltaTime));
				if (skillBehavior.startFrame <= m_nonFixedUpdateFrameCount)
				{
					num -= m_lineDuration;
				}
				skillBehavior.UpdateTime(num, m_curFrame);
			}
			if (skillBehavior is AnimationBehavior && skillBehavior.isStart)
			{
				m_animaSpeed = m_data.animator.speed;
			}
		}
	}

	private void HandleFrameUpdateFailure(AliveEntity aliveEntity)
	{
		if (m_data.animator != null)
		{
			aliveEntity.data.animator.speed = 1f;
		}
		using SkillStopTransmitArgs skillStopTransmitArgs = ClassManager.Get<SkillStopTransmitArgs>();
		skillStopTransmitArgs.stopNormalAttack = true;
		aliveEntity.Transmit(ETransmitType.SkillStop, skillStopTransmitArgs);
	}

	private void ApplyStopMovementCompensation(AliveEntity aliveEntity)
	{
		Vector3 vector = aliveEntity.transform.position - aliveEntity.data.skillProperty.logicFrameStartPosition;
		float num = TimeManager.fixedDeltaTime;
		if (aliveEntity.state != null)
		{
			num = ((aliveEntity.state.globalData.skillDeltaTime > 0f) ? aliveEntity.state.globalData.skillDeltaTime : num);
			aliveEntity.state.globalData.deltaTime = aliveEntity.state.globalData.skillDeltaTime;
		}
		Vector3 velocity = vector / num;
		Vector3 logicFrameStartPosition = m_entity.GetEntity<AliveEntity>().data.skillProperty.logicFrameStartPosition;
		m_entity.GetEntity<AliveEntity>().transform.position = logicFrameStartPosition;
		aliveEntity.Translate(velocity, num, accumulatedVelocity: false);
		m_canUpdateMove = true;
	}

	private bool ExecuteBeforeState(ISkillBehavior behavior)
	{
		if (!(behavior is TranslateBehaviorV2) && !(behavior is RotateBehavior))
		{
			return behavior is JumpStrikeBehavior;
		}
		return true;
	}
}
