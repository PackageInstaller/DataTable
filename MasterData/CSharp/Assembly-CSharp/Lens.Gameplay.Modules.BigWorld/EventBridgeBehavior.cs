using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Lens.Framework;
using Lens.Framework.Core;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld.Skill;
using Lens.Gameplay.Modules.BigWorld.UIEffect;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(100)]
public class EventBridgeBehavior : SkillBehaviorBase, ISkillEvent, ISkillInterrupt, ISkillStartEvent
{
	private bool m_isInterrupt;

	private ESkillEventType m_type;

	private EventBridgeBehaviorData.EContinuousAttackType m_continuousAttackType;

	private int m_skillId;

	private int m_skillIndex = -1;

	private bool m_allowAttack;

	private bool m_allowSkill1;

	private bool m_allowSkill2;

	private bool m_allowSkill3;

	private bool m_allowMove;

	private bool m_allowJump;

	private bool m_allowDodge;

	private bool m_allowDodgeAttack;

	private bool m_allowHomeSkill;

	private bool m_allowJointStrikeSkill;

	private bool m_allowCountermeasuresSkill;

	private bool m_ready;

	private bool m_consumeAttackPreInputOnUpdate;

	private EntityHandle m_entity;

	private AliveData m_aliveData;

	private int m_frameIndex;

	private ConfigEventBridgeBehaviorData m_skillData;

	private int m_currentFrame;

	private bool m_baseOnInput;

	private bool m_inputToIndex;

	private List<ReferenceClipLoadTaskHandle> m_clipLoadTasks;

	private MyFloat m_runFactor = MyFloat.Zero;

	private bool m_enableHoldAttack;

	private int m_holdAttackFrames;

	private int m_attackHoldFrameCount;

	public override BehaviorUpdateMode behaviorUpdateMode => BehaviorUpdateMode.PostFrameUpdate;

	public override string behaviorName { get; set; } = "EventBridgeBehavior";

	public override void Initialize(EntityHandle entity, ConfigObject data)
	{
		base.Initialize(entity, data);
		m_isInterrupt = false;
		m_entity = entity;
		m_aliveData = m_entity.GetEntity<AliveEntity>().data;
		m_skillData = data.ReadAs<ConfigEventBridgeBehaviorData>();
		m_type = m_skillData.bridge;
		m_continuousAttackType = m_skillData.type;
		m_skillId = m_skillData.skillId;
		m_skillIndex = m_skillData.skillIndex;
		m_frameIndex = m_skillData.frameIndex;
		m_runFactor = m_skillData.runFactor.ToFloat() / 100.ToFloat();
		m_enableHoldAttack = m_skillData.enableHoldAttack;
		m_holdAttackFrames = m_skillData.holdAttackFrames;
		m_allowAttack = m_skillData.allowAttack;
		m_allowSkill1 = m_skillData.allowSkill1;
		m_allowSkill2 = m_skillData.allowSkill2;
		m_allowSkill3 = m_skillData.allowSkill3;
		m_allowMove = m_skillData.allowMove;
		m_allowJump = m_skillData.allowJump;
		m_allowDodge = m_skillData.allowDodge;
		m_allowHomeSkill = m_skillData.allowHomeSkill;
		m_allowJointStrikeSkill = m_skillData.allowJointStrikeSkill;
		m_allowCountermeasuresSkill = m_skillData.allowCountermeasuresSkill;
		m_baseOnInput = m_skillData.baseOnInput;
		m_inputToIndex = m_skillData.inputToIndex;
	}

	public void SkillStart()
	{
		if (m_skillId <= 0)
		{
			return;
		}
		ConfigResourceMap skillResourceMap = SkillConfigManager.GetSkillResourceMap(m_skillId, m_skillIndex);
		if (skillResourceMap != null)
		{
			for (int i = 0; i < skillResourceMap.allSkillAnimations.Count; i++)
			{
				ReferenceClipLoadTaskHandle item = AnimatorControllerManager.AsyncLoadClip(m_entity.GetEntity<AliveEntity>().data.controllerHash, skillResourceMap.allSkillAnimations[i].stateName, StatePriority.Lod1);
				(m_clipLoadTasks ?? (m_clipLoadTasks = new List<ReferenceClipLoadTaskHandle>())).Add(item);
			}
		}
	}

	public override void Start()
	{
		base.Start();
		m_isInterrupt = false;
		m_ready = false;
		m_consumeAttackPreInputOnUpdate = false;
		m_attackHoldFrameCount = 0;
		if (m_type == ESkillEventType.ContinuousAttack)
		{
			m_aliveData.controlProperty.SetForceReceiveInput(EInputEventType.Attack, b: true);
			m_aliveData.controlProperty.SetForceReceiveInput(EInputEventType.Move, b: true);
			m_entity.GetEntity<AliveEntity>().data.skillSyncInfo.SetInContinuousAttack(b: true);
			m_entity.GetEntity<AliveEntity>().data.skillSyncInfo.SetNextContinuousAttackGroupID(m_skillId, m_skillIndex, -1);
		}
		else if (m_type == ESkillEventType.InterruptSkill)
		{
			m_aliveData.controlProperty.SetInterruptSkill(b: true);
			if (m_skillData.interruptBehavior != EventBridgeBehaviorData.ESkillInterruptBehavior.None)
			{
				m_aliveData.controlProperty.SetIgnoreSkillReleaseCheck(b: true);
			}
			if (m_allowAttack)
			{
				m_aliveData.controlProperty.SetForceReceiveInput(EInputEventType.Attack, b: true);
				m_aliveData.skillSyncInfo.IsNormalAttackInterrupt = true;
			}
			if (m_allowSkill1)
			{
				m_aliveData.controlProperty.SetForceReceiveInput(EInputEventType.Skill1, b: true);
			}
			if (m_allowSkill2)
			{
				m_aliveData.controlProperty.SetForceReceiveInput(EInputEventType.Skill2, b: true);
			}
			if (m_allowSkill3)
			{
				m_aliveData.controlProperty.SetForceReceiveInput(EInputEventType.Skill3, b: true);
			}
			if (m_allowDodge)
			{
				m_aliveData.controlProperty.SetForceReceiveInput(EInputEventType.Dodge, b: true);
			}
			if (m_allowJump)
			{
				m_aliveData.controlProperty.SetForceReceiveInput(EInputEventType.Jump, b: true);
			}
			if (m_allowMove)
			{
				m_aliveData.controlProperty.SetForceReceiveInput(EInputEventType.Move, b: true);
			}
			if (m_allowHomeSkill)
			{
				m_aliveData.controlProperty.SetForceReceiveInput(EInputEventType.HomeSkill, b: true);
			}
			if (m_allowJointStrikeSkill)
			{
				m_aliveData.controlProperty.SetForceReceiveInput(EInputEventType.JointStrikeSkill, b: true);
			}
			if (m_allowCountermeasuresSkill)
			{
				m_aliveData.controlProperty.SetForceReceiveInput(EInputEventType.Countermeasures, b: true);
			}
			Entity entity = m_entity.GetEntity<AliveEntity>().GetPlayer()?.entity;
			if (IsCastNextSkillInterrupt(m_skillData.interruptBehavior) && entity != null)
			{
				m_entity.GetEntity<AliveEntity>().data.skillSyncInfo.SetEventBridgeInterrupt(b: true);
				EnqueueMultiSkillNotice(m_skillData.skillId, EMultiSkillNoticeOperateType.Start, 0f, entity.data.entityId);
			}
			else
			{
				m_entity.GetEntity<AliveEntity>().data.skillSyncInfo.SetEventBridgeInterrupt(b: false);
			}
			if (m_aliveData.skillSyncInfo.isBreakCombine && m_aliveData is HeroData && ServiceProxy.Instance.Get<SkillService>().IsAnyMonsterInBreakCombineState(out var monsterData))
			{
				ServiceProxy.Instance.Get<SkillService>().SendBreakCombineAttackPlayerEnd(monsterData.UUID);
			}
		}
		else if (m_type == ESkillEventType.Charging)
		{
			m_aliveData.skillSyncInfo.SetChargingTime(0);
			m_ready = false;
		}
		else if (m_type == ESkillEventType.Emoji)
		{
			using EmojiTransmitArgs emojiTransmitArgs = ClassManager.Get<EmojiTransmitArgs>();
			emojiTransmitArgs.emojiName = m_skillData.emojiName;
			m_entity.GetEntity<AliveEntity>().Transmit(ETransmitType.Emoji, emojiTransmitArgs);
		}
		m_currentFrame = ((ISkillBehavior)this).startFrame;
		m_consumeAttackPreInputOnUpdate = m_type == ESkillEventType.ContinuousAttack || (m_type == ESkillEventType.InterruptSkill && m_allowAttack);
	}

	public override void Update(int frame)
	{
		base.Update(frame);
		m_currentFrame = frame;
		if (m_consumeAttackPreInputOnUpdate)
		{
			m_consumeAttackPreInputOnUpdate = false;
			Entity entity = m_entity.GetEntity<AliveEntity>().GetPlayer()?.entity;
			AliveEntity entity2 = m_entity.GetEntity<AliveEntity>();
			if (entity2.data.controlMode != BaseData.ControlMode.NormalControl)
			{
				using RecordInputManager.ReplayExecutionPointScope replayExecutionPointScope = Singleton<RecordInputManager>.Instance.EnterAttackPreInput(entity2, skillId, skillIndex, behaviorIndex, frame);
				if (!replayExecutionPointScope.replaying)
				{
					entity?.GetSystem<PlayerInputSystem>()?.TryConsumeAttackPreInput();
				}
			}
			else
			{
				entity?.GetSystem<PlayerInputSystem>()?.TryConsumeAttackPreInput();
			}
			if (!isStart)
			{
				return;
			}
		}
		if (m_type == ESkillEventType.ContinuousAttack)
		{
			if (m_currentFrame == m_frameIndex && m_ready)
			{
				m_ready = false;
				using SkillStopTransmitArgs skillStopTransmitArgs = ClassManager.Get<SkillStopTransmitArgs>();
				skillStopTransmitArgs.stopNormalAttack = true;
				skillStopTransmitArgs.nextSkillId = m_skillId;
				skillStopTransmitArgs.nextSkillIndex = m_skillIndex;
				m_entity.GetEntity<AliveEntity>().Transmit(ETransmitType.SkillStop, skillStopTransmitArgs);
			}
		}
		else if (m_type == ESkillEventType.Charging)
		{
			MyFloat chargingTime = m_entity.GetEntity<AliveEntity>().data.skillSyncInfo.chargingTime;
			chargingTime += (MyFloat)TimeManager.fixedDeltaTime;
			m_entity.GetEntity<AliveEntity>().data.skillSyncInfo.SetChargingTime(chargingTime);
			if (m_currentFrame > m_frameIndex && m_ready)
			{
				using SkillStopTransmitArgs skillStopTransmitArgs2 = ClassManager.Get<SkillStopTransmitArgs>();
				skillStopTransmitArgs2.stopNormalAttack = true;
				skillStopTransmitArgs2.nextSkillId = m_skillId;
				skillStopTransmitArgs2.nextSkillIndex = m_skillIndex;
				m_entity.GetEntity<AliveEntity>().Transmit(ETransmitType.SkillStop, skillStopTransmitArgs2);
				m_isInterrupt = true;
			}
		}
		if (m_type != ESkillEventType.InterruptSkill)
		{
			return;
		}
		if (m_enableHoldAttack && m_holdAttackFrames > 0 && !m_isInterrupt)
		{
			if (!Macro.FORBID_PLAYER_INPUT && InputManager.GetKeyCache(EInputKeyType.EMainAttack))
			{
				m_attackHoldFrameCount++;
				if (m_attackHoldFrameCount >= m_holdAttackFrames)
				{
					m_attackHoldFrameCount = 0;
					using SkillEventTransmitArgs skillEventTransmitArgs = ClassManager.Get<SkillEventTransmitArgs>();
					skillEventTransmitArgs.type = ESkillEventType.InterruptSkill;
					skillEventTransmitArgs.inputControlType = EInputEventType.HoldAttackInterrupt;
					m_entity.GetEntity<AliveEntity>().Transmit(ETransmitType.SkillEvent, skillEventTransmitArgs);
				}
			}
			else
			{
				m_attackHoldFrameCount = 0;
			}
		}
		Entity entity3 = m_entity.GetEntity<AliveEntity>().GetPlayer()?.entity;
		if (IsCastNextSkillInterrupt(m_skillData.interruptBehavior) && entity3 != null)
		{
			int num = ((ISkillBehavior)this).endFrame - ((ISkillBehavior)this).startFrame;
			EnqueueMultiSkillNoticeUpdate((float)(m_currentFrame - ((ISkillBehavior)this).startFrame) / (float)num, entity3.data.entityId);
		}
	}

	public void UpdateTime(float deltaTime)
	{
	}

	public override void End()
	{
		base.End();
		if (m_type == ESkillEventType.InterruptSkill)
		{
			m_skillId = m_skillData.skillId;
			m_skillIndex = m_skillData.skillIndex;
			m_aliveData.controlProperty.SetInterruptSkill(b: false);
			if (m_skillData.interruptBehavior != EventBridgeBehaviorData.ESkillInterruptBehavior.None)
			{
				m_aliveData.controlProperty.SetIgnoreSkillReleaseCheck(b: false);
			}
			if (m_allowAttack)
			{
				m_aliveData.controlProperty.SetForceReceiveInput(EInputEventType.Attack, b: false);
			}
			if (m_allowSkill1)
			{
				m_aliveData.controlProperty.SetForceReceiveInput(EInputEventType.Skill1, b: false);
			}
			if (m_allowSkill2)
			{
				m_aliveData.controlProperty.SetForceReceiveInput(EInputEventType.Skill2, b: false);
			}
			if (m_allowSkill3)
			{
				m_aliveData.controlProperty.SetForceReceiveInput(EInputEventType.Skill3, b: false);
			}
			if (m_allowDodge)
			{
				m_aliveData.controlProperty.SetForceReceiveInput(EInputEventType.Dodge, b: false);
			}
			if (m_allowJump)
			{
				m_aliveData.controlProperty.SetForceReceiveInput(EInputEventType.Jump, b: false);
			}
			if (m_allowMove)
			{
				m_aliveData.controlProperty.SetForceReceiveInput(EInputEventType.Move, b: false);
			}
			if (m_allowJointStrikeSkill)
			{
				m_aliveData.controlProperty.SetForceReceiveInput(EInputEventType.JointStrikeSkill, b: false);
			}
			if (m_allowCountermeasuresSkill)
			{
				m_aliveData.controlProperty.SetForceReceiveInput(EInputEventType.Countermeasures, b: false);
			}
			if (IsCastNextSkillInterrupt(m_skillData.interruptBehavior))
			{
				m_entity.GetEntity<AliveEntity>().data.skillSyncInfo.SetEventBridgeInterrupt(b: false);
				Entity entity = m_entity.GetEntity<AliveEntity>().GetPlayer()?.entity;
				if (entity != null)
				{
					EnqueueMultiSkillNotice(m_skillData.skillId, EMultiSkillNoticeOperateType.End, 0f, entity.data.entityId);
				}
			}
			SkillCDManager.ResetSkillCoolDown(m_entity.GetEntity<AliveEntity>().data, m_entity.GetEntity<AliveEntity>().data.skillSyncInfo.curSkillId);
		}
		else if (m_type == ESkillEventType.ContinuousAttack)
		{
			m_entity.GetEntity<AliveEntity>().data.skillSyncInfo.SetInContinuousAttack(b: false);
			m_aliveData.controlProperty.SetForceReceiveInput(EInputEventType.Move, b: false);
			m_aliveData.controlProperty.SetForceReceiveInput(EInputEventType.Attack, b: false);
		}
		else if (m_type == ESkillEventType.Charging)
		{
			m_entity.GetEntity<AliveEntity>().data.skillSyncInfo.SetChargingTime(0);
		}
		else if (m_type == ESkillEventType.Emoji)
		{
			using EmojiTransmitArgs emojiTransmitArgs = ClassManager.Get<EmojiTransmitArgs>();
			emojiTransmitArgs.emojiName = null;
			m_entity.GetEntity<AliveEntity>().Transmit(ETransmitType.Emoji, emojiTransmitArgs);
		}
		if (m_clipLoadTasks == null)
		{
			return;
		}
		foreach (ReferenceClipLoadTaskHandle clipLoadTask in m_clipLoadTasks)
		{
			clipLoadTask.Release();
		}
		m_clipLoadTasks.Clear();
	}

	public override void OnReset()
	{
		base.OnReset();
		m_allowAttack = false;
		m_allowSkill1 = false;
		m_allowSkill2 = false;
		m_allowSkill3 = false;
		m_allowMove = false;
		m_allowJump = false;
		m_allowDodge = false;
		m_allowJointStrikeSkill = false;
		m_allowCountermeasuresSkill = false;
		m_consumeAttackPreInputOnUpdate = false;
		m_enableHoldAttack = false;
		m_holdAttackFrames = 0;
		m_attackHoldFrameCount = 0;
		if (m_clipLoadTasks != null)
		{
			foreach (ReferenceClipLoadTaskHandle clipLoadTask in m_clipLoadTasks)
			{
				clipLoadTask.Release();
			}
			m_clipLoadTasks.Clear();
		}
		m_entity = null;
		m_aliveData = null;
	}

	void ISkillEvent.OnEvent(ESkillEventType type, BaseSkillEventArgs args)
	{
		if (type != m_type)
		{
			return;
		}
		switch (type)
		{
		case ESkillEventType.ContinuousAttack:
			m_ready = true;
			if (m_currentFrame > m_frameIndex)
			{
				m_ready = false;
				using SkillStopTransmitArgs skillStopTransmitArgs4 = ClassManager.Get<SkillStopTransmitArgs>();
				skillStopTransmitArgs4.stopNormalAttack = true;
				skillStopTransmitArgs4.nextSkillId = m_skillId;
				skillStopTransmitArgs4.nextSkillIndex = m_skillIndex;
				m_entity.GetEntity<AliveEntity>().Transmit(ETransmitType.SkillStop, skillStopTransmitArgs4);
				m_isInterrupt = true;
				break;
			}
			break;
		case ESkillEventType.InterruptSkill:
		{
			if ((args.inputEventType == EInputEventType.HoldAttackInterrupt && !m_enableHoldAttack) || (args.inputEventType == EInputEventType.Attack && !m_allowAttack) || (args.inputEventType == EInputEventType.Skill1 && !m_allowSkill1) || (args.inputEventType == EInputEventType.Skill2 && !m_allowSkill2) || (args.inputEventType == EInputEventType.Skill3 && !m_allowSkill3) || (args.inputEventType == EInputEventType.Dodge && !m_allowDodge) || (args.inputEventType == EInputEventType.Jump && !m_allowJump) || (args.inputEventType == EInputEventType.Move && !m_allowMove) || (args.inputEventType == EInputEventType.HomeSkill && !m_allowHomeSkill) || (args.inputEventType == EInputEventType.JointStrikeSkill && !m_allowJointStrikeSkill) || (args.inputEventType == EInputEventType.Countermeasures && !m_allowCountermeasuresSkill))
			{
				break;
			}
			if (args.inputEventType == EInputEventType.Move && m_entity.GetEntity<AliveEntity>().data.skillSyncInfo.nextContinuousAttackGroupId > 0)
			{
				m_entity.GetEntity<AliveEntity>().data.skillSyncInfo.SetNextContinuousAttackGroupID(m_entity.GetEntity<AliveEntity>().data.skillSyncInfo.nextContinuousAttackGroupId, m_entity.GetEntity<AliveEntity>().data.skillSyncInfo.nextContinuousAttackGroupIndex, BattleConfigManager.Data.continuousAttackProtectTime / (1000 * MyFloat.One));
			}
			using SkillStopTransmitArgs skillStopTransmitArgs2 = ClassManager.Get<SkillStopTransmitArgs>();
			skillStopTransmitArgs2.stopNormalAttack = true;
			if (IsCastNextSkillInterrupt(m_skillData.interruptBehavior))
			{
				if (m_skillData.interruptBehavior == EventBridgeBehaviorData.ESkillInterruptBehavior.CastSkillBySlot)
				{
					m_skillId = m_entity.GetEntity<AliveEntity>().data.skillProperty.GetSkillBySlot((int)m_skillData.skillSlot)?.id ?? 0;
				}
				else if (m_baseOnInput)
				{
					m_skillIndex = 0;
					Vector2 movementInput = m_entity.GetEntity<AliveEntity>().state.globalData.movementInput;
					float num = Mathf.Atan2(movementInput.x, movementInput.y) * 57.29578f;
					if (m_entity.GetEntity<AliveEntity>().data.lockTarget != null)
					{
						if (num > 150f || num < -150f)
						{
							if (m_inputToIndex)
							{
								m_skillIndex = 1;
							}
							else
							{
								m_skillId++;
							}
						}
						else if (num <= -30f && num >= -150f)
						{
							if (m_inputToIndex)
							{
								m_skillIndex = 2;
							}
							else
							{
								m_skillId += 2;
							}
						}
						else if (num >= 30f && num <= 150f)
						{
							if (m_inputToIndex)
							{
								m_skillIndex = 3;
							}
							else
							{
								m_skillId += 3;
							}
						}
						else if (movementInput == Vector2.zero)
						{
							if (m_inputToIndex)
							{
								m_skillIndex = 4;
							}
							else
							{
								m_skillId += 4;
							}
						}
					}
					else if (movementInput == Vector2.zero)
					{
						if (m_inputToIndex)
						{
							m_skillIndex = 4;
						}
						else
						{
							m_skillId += 4;
						}
					}
				}
				SkillProperty.Skill skill = m_entity.GetEntity<AliveEntity>().data.skillProperty.GetSkill(m_skillId);
				if (skill != null)
				{
					SkillCDManager.MakeSkillReady(m_entity.GetEntity<AliveEntity>().data, skill.id);
				}
				skillStopTransmitArgs2.nextSkillId = m_skillId;
				skillStopTransmitArgs2.nextSkillIndex = m_skillIndex;
				skillStopTransmitArgs2.lockSkillCast = true;
				SkillCDManager.ResetSkillCoolDown(m_entity.GetEntity<AliveEntity>().data, m_entity.GetEntity<AliveEntity>().data.skillSyncInfo.curSkillId);
				Entity entity = m_entity.GetEntity<AliveEntity>().GetPlayer()?.entity;
				if (entity != null)
				{
					EnqueueMultiSkillNotice(m_skillData.skillId, EMultiSkillNoticeOperateType.Use, 0f, entity.data.entityId);
				}
			}
			m_entity.GetEntity<AliveEntity>().Transmit(ETransmitType.SkillStop, skillStopTransmitArgs2);
			m_isInterrupt = true;
			if (m_runFactor > 0)
			{
				m_entity.GetEntity<AliveEntity>().data.moveProperty.SetRunFactor(m_runFactor);
			}
			break;
		}
		case ESkillEventType.Charging:
			m_ready = true;
			if (m_currentFrame > m_frameIndex)
			{
				m_ready = false;
				using SkillStopTransmitArgs skillStopTransmitArgs3 = ClassManager.Get<SkillStopTransmitArgs>();
				skillStopTransmitArgs3.stopNormalAttack = true;
				skillStopTransmitArgs3.nextSkillId = m_skillId;
				skillStopTransmitArgs3.nextSkillIndex = m_skillIndex;
				m_entity.GetEntity<AliveEntity>().Transmit(ETransmitType.SkillStop, skillStopTransmitArgs3);
				m_isInterrupt = true;
				break;
			}
			break;
		case ESkillEventType.DuangDuangDuangOver:
			m_ready = true;
			if (m_currentFrame >= m_frameIndex)
			{
				m_ready = false;
				using SkillStopTransmitArgs skillStopTransmitArgs = ClassManager.Get<SkillStopTransmitArgs>();
				skillStopTransmitArgs.stopNormalAttack = true;
				skillStopTransmitArgs.nextSkillId = m_skillId;
				skillStopTransmitArgs.nextSkillIndex = m_skillIndex;
				m_entity.GetEntity<AliveEntity>().Transmit(ETransmitType.SkillStop, skillStopTransmitArgs);
				m_isInterrupt = true;
				break;
			}
			break;
		}
	}

	bool ISkillInterrupt.IsInterrupt()
	{
		return m_isInterrupt;
	}

	private static bool IsCastNextSkillInterrupt(EventBridgeBehaviorData.ESkillInterruptBehavior behavior)
	{
		if (behavior != EventBridgeBehaviorData.ESkillInterruptBehavior.CastSkill)
		{
			return behavior == EventBridgeBehaviorData.ESkillInterruptBehavior.CastSkillBySlot;
		}
		return true;
	}

	private static void EnqueueMultiSkillNotice(int skillId, EMultiSkillNoticeOperateType oprateType, float skillFill, int playerEntityId)
	{
		SkillUIEventProcess.SkillUIEventInfo skillUIEventInfo = ClassManager.Get<SkillUIEventProcess.SkillUIEventInfo>();
		skillUIEventInfo.entityId = playerEntityId;
		skillUIEventInfo.eventType = SkillUIEventProcess.ESkillUIEventType.MultiSkillNotice;
		skillUIEventInfo.skillId = skillId;
		skillUIEventInfo.oprateType = oprateType;
		skillUIEventInfo.skillFill = skillFill;
		skillUIEventInfo.playerEntityId = playerEntityId;
		VarList varList = VarList.Get();
		varList.AddObject(skillUIEventInfo);
		EventAdapter<EBattleEvents>.instance.Dispatch(EBattleEvents.SkillUIRefreshEvent, varList);
	}

	private static void EnqueueMultiSkillNoticeUpdate(float skillFill, int playerEntityId)
	{
		SkillUIEventProcess.SkillUIEventInfo skillUIEventInfo = ClassManager.Get<SkillUIEventProcess.SkillUIEventInfo>();
		skillUIEventInfo.entityId = playerEntityId;
		skillUIEventInfo.eventType = SkillUIEventProcess.ESkillUIEventType.MultiSkillNoticeUpdate;
		skillUIEventInfo.skillFill = skillFill;
		skillUIEventInfo.oprateType = EMultiSkillNoticeOperateType.Update;
		skillUIEventInfo.playerEntityId = playerEntityId;
		VarList varList = VarList.Get();
		varList.AddObject(skillUIEventInfo);
		EventAdapter<EBattleEvents>.instance.Dispatch(EBattleEvents.SkillUIRefreshEvent, varList);
	}
}
