using System;
using System.Collections.Generic;
using Azur.Core.Collection;
using Azur.Core.MMap;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.KiboDuelArena;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.WorldElapse;
using Cysharp.Threading.Tasks;
using Gameplay.Modules.BigWorld.Tools.GraphToSkillPreloadTool;
using Gameplay.Utility;
using Lens.Framework;
using Lens.Gameplay.KiboArenaSystem;
using Lens.Gameplay.KiboDuel;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using Lens.Gameplay.Modules.BigWorld.Skill;
using Lens.Gameplay.Modules.BigWorld.UIEffect;
using Lens.Gameplay.UI.Item;
using Protocal.Cs;
using Unity.Profiling;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class AliveSkillSystem : BaseManualUpdateSystem, ITransmit, IBorn, IDead
{
	private static readonly ProfilerMarker s_startSkillProfilerMarker = new ProfilerMarker("AliveSkillCommonSystem.StartSkill");

	private Dictionary<int, SkillPlayer> m_skills = new Dictionary<int, SkillPlayer>(30);

	private int m_curSkillId = -1;

	private int m_curSkillSlot = -1;

	private int m_curKiboExpression = -1;

	protected AliveData m_data;

	protected EntityHandle m_entity;

	private int m_entityId;

	private AliveHandler m_handler;

	private bool m_nextCostHint;

	private bool m_lockSkillCast;

	private ETimePauseFlag flag = ETimePauseFlag.AzurWorld;

	private CustomBattleVerifyInfo m_nextSkillVerifyInfo;

	private List<PreloadSkillComponent> _preloadSkillComponents = new List<PreloadSkillComponent>();

	private readonly List<SkillProperty.Skill> _cooldownSkills = new List<SkillProperty.Skill>();

	private readonly List<SkillProperty.PassiveSkill> _passiveSkills = new List<SkillProperty.PassiveSkill>();

	private readonly List<SkillPlayer> _activePassiveSkillPlayers = new List<SkillPlayer>();

	private bool _hadCurrentSkillOnLastManualUpdate;

	private bool _hadRuntimeActiveStateOnLastManualUpdate;

	private List<ReferenceClipLoadTaskHandle> m_preloadClipHandles = new List<ReferenceClipLoadTaskHandle>();

	private SkillTuningPerformanceChecker m_tuningPerformanceChecker;

	public override bool staticLateUpdateCondition { get; } = true;

	public override bool staticBeforeUpdateCondition => false;

	public override string className { get; set; } = "AliveSkillSystem";

	public override bool isUpdateFrameAble { get; }

	public override bool IsUpdateOnce => false;

	private bool HasPendingDelayedSkill
	{
		get
		{
			if (m_data?.skillProperty != null)
			{
				return m_data.skillProperty.nextSkillSlot != -1;
			}
			return false;
		}
	}

	private bool HasRuntimeActiveState
	{
		get
		{
			if (m_curSkillId <= 0 && _cooldownSkills.Count <= 0 && _activePassiveSkillPlayers.Count <= 0)
			{
				return HasPendingDelayedSkill;
			}
			return true;
		}
	}

	private void LoadPassiveSkill(int skillId, int level = 1)
	{
		if (skillId <= 0)
		{
			return;
		}
		ConfigSkillControlData configSkillControlData = SkillUtility.LoadSkillConfigWithFallback(m_data.skillProperty, skillId, out var configSkillId);
		TDSkillLevel skillLevel = TDSkillLevelTable.GetSkillLevel(skillId, level);
		if (skillLevel == null)
		{
			TDSkill data = TDBaseTable<TDSkillTable, TDSkill, int>.GetData(configSkillId);
			if (data != null && data.parentSkill > 0)
			{
				skillLevel = TDSkillLevelTable.GetSkillLevel(data.parentSkill, level);
				if (skillLevel != null)
				{
					level = skillLevel.level;
				}
				else
				{
					skillLevel = TDSkillLevelTable.GetSkillLevel(skillId, 1);
					level = 1;
				}
			}
			else
			{
				skillLevel = TDSkillLevelTable.GetSkillLevel(skillId, 1);
			}
		}
		if (configSkillControlData != null && skillLevel != null)
		{
			TDSkill data2 = TDBaseTable<TDSkillTable, TDSkill, int>.GetData(skillLevel.skillId);
			TDSkillsubLogic data3 = TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetData(configSkillId);
			SkillProperty.PassiveSkill skill = SkillUtility.GetSkill<SkillProperty.PassiveSkill>(m_entity, configSkillControlData, data2, data3, 0, skillId, skillId);
			skill.SetLevel(level);
			SkillValidityConditionArrayObject skillValidityConditionArrayObject = ClassManager.Get<SkillValidityConditionArrayObject>();
			skillValidityConditionArrayObject.SetEntity(m_entity);
			skillValidityConditionArrayObject.Init(data3.GetSkillValidityCondition());
			skill.SetSkillValidityConditionArrayObject(skillValidityConditionArrayObject);
			SkillTargetRecord record = ClassManager.Get<SkillTargetRecord>();
			m_data.skillSyncInfo.AddSkillTargetRecord(skillId, record);
			m_data.skillProperty.skills.Add(skill);
			if (!m_skills.ContainsKey(skillId))
			{
				SkillPlayer skillPlayer = ClassManager.Get<SkillPlayer>();
				skillPlayer.Initialize(m_entity, configSkillControlData, SkillUpdateType.PassiveSkill, level);
				skill.SetSkillPlayer(skillPlayer);
				skill.SetPassiveSkillState(SkillProperty.PassiveSkill.PassiveSkillState.None);
				m_skills.Add(skillId, skillPlayer);
			}
			else
			{
				skill.SetSkillPlayer(m_skills.get_Item(skillId));
				skill.SetPassiveSkillState(SkillProperty.PassiveSkill.PassiveSkillState.None);
			}
			TrackPassiveSkill(skill);
		}
		else
		{
			_ = skillLevel == null;
			_ = configSkillControlData == null;
		}
	}

	public void ResetPassiveSkills()
	{
		if (m_data != null)
		{
			for (int i = 0; i < _passiveSkills.Count; i++)
			{
				SkillProperty.PassiveSkill passiveSkill = _passiveSkills.get_Item(i);
				passiveSkill.skillPlayer?.Stop();
				passiveSkill.SetPassiveSkillState(SkillProperty.PassiveSkill.PassiveSkillState.None);
				passiveSkill.skillValidityConditionArrayObject?.SetExected(_exected: false);
			}
			_activePassiveSkillPlayers.Clear();
			CheckCastPassiveSkill();
		}
	}

	private void CheckCastPassiveSkill()
	{
		if (m_data != null)
		{
			for (int i = 0; i < _passiveSkills.Count; i++)
			{
				CheckCastPassiveSkill(_passiveSkills.get_Item(i));
			}
		}
	}

	private void CheckCastPassiveSkill(SkillProperty.PassiveSkill passiveSkill, bool forceCast = false)
	{
		SkillValidityConditionArrayObject skillValidityConditionArrayObject = passiveSkill.skillValidityConditionArrayObject;
		if (!skillValidityConditionArrayObject.CheckCondition())
		{
			if (skillValidityConditionArrayObject.exected && !(m_entity.entity is IndependentEntity) && !passiveSkill.config.skillTag.Contains(200))
			{
				skillValidityConditionArrayObject.SetExected(_exected: false);
				passiveSkill.skillPlayer?.Stop();
				UntrackActivePassiveSkillPlayer(passiveSkill.skillPlayer);
			}
		}
		else if (!skillValidityConditionArrayObject.exected | forceCast)
		{
			UntrackActivePassiveSkillPlayer(passiveSkill.skillPlayer);
			passiveSkill.skillPlayer?.Stop();
			CustomBattleVerifyInfo customBattleVerifyInfo = new CustomBattleVerifyInfo
			{
				battleIndex = BattleVerifyService.GetBattleIndex(),
				relatedIndex = 0uL,
				skillVerifyType = SkillVerifyType.SkillVerifyTypeNone,
				source_id = 0L,
				opTime = (ulong)TimeUtility.NowMillisecond
			};
			ServiceProxy.Instance.Get<BattleVerifyService>().LogSkillVerifyInfo(passiveSkill.id, customBattleVerifyInfo);
			passiveSkill.skillPlayer?.Start(customBattleVerifyInfo);
			skillValidityConditionArrayObject.SetExected(_exected: true);
			TrackActivePassiveSkillPlayer(passiveSkill.skillPlayer);
		}
	}

	private void OnPassiveSkillStart(ITransmitArgs args)
	{
		if (args is PassiveSkillStartTransmitArgs passiveSkillStartTransmitArgs && m_data.skillProperty.GetSkill(passiveSkillStartTransmitArgs.skillId) is SkillProperty.PassiveSkill passiveSkill)
		{
			if (passiveSkillStartTransmitArgs.switchSkillIndex)
			{
				passiveSkill.skillPlayer?.SwitchSkillIndex(passiveSkillStartTransmitArgs.skillIndex);
			}
			passiveSkill.skillPlayer?.Start(passiveSkillStartTransmitArgs.verifyInfo);
			passiveSkill.skillValidityConditionArrayObject.SetExected(_exected: true);
			TrackActivePassiveSkillPlayer(passiveSkill.skillPlayer);
		}
	}

	private void OnPassiveSkillStop(ITransmitArgs args)
	{
		PassiveSkillStopTransmitArgs passiveSkillStopTransmitArgs = args as PassiveSkillStopTransmitArgs;
		SkillProperty.Skill skill = m_data.skillProperty.GetSkill(passiveSkillStopTransmitArgs.skillId);
		if (skill != null && skill is SkillProperty.PassiveSkill { skillPlayer: var skillPlayer } passiveSkill)
		{
			skillPlayer?.Stop();
			UntrackActivePassiveSkillPlayer(passiveSkill.skillPlayer);
		}
	}

	private void UpdatePassiveSkill(float deltaTime)
	{
		if (!Macro.OPEN_ENTITY_MANUAL_UPDATE || !Macro._OPEN_MANUALUPDATE)
		{
			for (int i = 0; i < _passiveSkills.Count; i++)
			{
				_passiveSkills.get_Item(i)?.skillPlayer?.Update(deltaTime);
			}
			return;
		}
		for (int num = _activePassiveSkillPlayers.Count - 1; num >= 0; num--)
		{
			SkillPlayer skillPlayer = _activePassiveSkillPlayers.get_Item(num);
			if (skillPlayer == null || !skillPlayer.IsInSkill())
			{
				_activePassiveSkillPlayers.RemoveAt(num);
			}
			else
			{
				skillPlayer.Update(deltaTime);
			}
		}
	}

	private void OnCheckPassiveSkill(ETransmitType type, ITransmitArgs args)
	{
		switch (type)
		{
		case ETransmitType.PetAdd:
		case ETransmitType.PetEnterFinish:
		case ETransmitType.PetExitFinish:
			CheckCastPassiveSkill();
			break;
		case ETransmitType.FluentBehavior:
			if (args is FluentBehaviorArgs fluentBehaviorArgs && (fluentBehaviorArgs.behaviorType == EFluentBehaviorType.Die || fluentBehaviorArgs.behaviorType == EFluentBehaviorType.Reborn))
			{
				CheckCastPassiveSkill();
			}
			break;
		case ETransmitType.CheckCastPassiveSkill:
			CheckCastPassiveSkill();
			break;
		}
	}

	private void SetSkillRndCDTime()
	{
		SkillCDManager.SetSkillRndCDTime(m_data, m_data.skillProperty);
		foreach (SkillProperty.Skill skill in m_data.skillProperty.skills)
		{
			if (!(skill is SkillProperty.PassiveSkill))
			{
				TrackSkillCooldown(skill);
			}
		}
	}

	private void StartSkill(SkillTransmitArgs param)
	{
		if (m_entity.GetEntity<AliveEntity>().state != null && m_entity.GetEntity<AliveEntity>().state.currentFsmStateType == EFsmStateType.PetCatch)
		{
			return;
		}
		int skillId = param.skillId;
		SkillProperty.Skill skill = m_data.skillProperty.GetSkill(skillId);
		if (skill is SkillProperty.PassiveSkill passiveSkill)
		{
			CheckCastPassiveSkill(passiveSkill, forceCast: true);
		}
		else
		{
			if (m_curSkillId > 0 || (m_lockSkillCast && !param.breakCombine) || (m_entity.GetEntity<AliveEntity>().data.entityType == EEntityType.Hero && m_data.controlProperty.background && skill != m_entity.GetEntity<AliveEntity>()?.data.skillProperty.GetSkillBySlot(201)) || (m_data.aliveState != EEntityAliveState.Alive && (!KiboDuelAPI.IsInKiBoDuel() || m_data.entityType != EEntityType.Hero)))
			{
				return;
			}
			bool flag = m_data.skillProperty.attackSkillId == param.skillId;
			if (param.skillId == m_curSkillId)
			{
				return;
			}
			int skillPriority = m_data.skillProperty.GetSkillPriority(param.skillId);
			if (flag && m_data.skillSyncInfo.nextSkillId > 0 && !param.isNormalNextAttack)
			{
				return;
			}
			m_data.skillSyncInfo.SetNextContinuousAttackGroupID(-1, -1, -1);
			if ((!CanCastSkill(param.slot, skillPriority) && !param.ignoreCantSkill) || skill == null || (!skill.Ready() && !param.ignoreSkillCd) || (!skill.CanReleaseSkill(m_data) && !param.ignoreCheckSkillCondition))
			{
				return;
			}
			int num = (BattleManager.IsInKiBoBattle() ? skill.config.kiBoSpMax : skill.config.spCost);
			if (!param.ignoreSpCost)
			{
				if ((float)num > m_data.aliveProperty.sp)
				{
					return;
				}
				if (num > 0)
				{
					m_data.aliveProperty.SetSp(m_data.aliveProperty.sp - (float)num);
				}
			}
			if (KiboDuelAPI.IsInKiBoDuel())
			{
				int slot = param.slot;
				if (slot == 1 || slot == 2)
				{
					using RecoverKiboSPArgs recoverKiboSPArgs = ClassManager.Get<RecoverKiboSPArgs>();
					recoverKiboSPArgs.isAttacker = true;
					recoverKiboSPArgs.recoverSp = skill.config.kiBoAttackSp;
					m_entity.entity.Transmit(ETransmitType.RecoverKiboSP, recoverKiboSPArgs);
				}
			}
			if (skill.petResponseSp > 0f)
			{
				float num2 = skill.config.GetPetSkillLogicTag().get_Item(150);
				if (skill.petResponseSp < num2)
				{
					return;
				}
				skill.petResponseSp -= num2;
				PetResponseSpChangeArgs petResponseSpChangeArgs = ClassManager.Get<PetResponseSpChangeArgs>();
				petResponseSpChangeArgs.castEntityId = m_entityId;
				petResponseSpChangeArgs.skillId = skill.id;
				ExternalManager.DispatchEvent(EExternalEventType.PetResponseSpChange, petResponseSpChangeArgs);
				ClassManager.Free(petResponseSpChangeArgs);
			}
			m_data.skillSyncInfo.SetSkillState(ESkillStateType.None);
			if (param.isRotateToTarget && (Mathf.Abs(param.direction.x) >= MyFloat.EN2 || Mathf.Abs(param.direction.y) > MyFloat.EN2))
			{
				Quaternion rotation = Quaternion.LookRotation(new Vector3(param.direction.x, 0f, param.direction.y), Vector3.up);
				m_entity.GetEntity<AliveEntity>()?.SetRotation(rotation);
			}
			if (param.hasForceTargetPos)
			{
				skill.hasLockTarget = true;
				skill.lockTargetPosition = param.forceTargetPosition;
				skill.lockTargetForward = param.forceTargetRotation;
			}
			if (m_skills.TryGetValue(skillId, out var value))
			{
				if (m_entity.entity is HeroEntity || m_entity.entity is PetEntity || m_entity.entity is MountEntity)
				{
					if (param.slot == 101 || param.slot == 102)
					{
						AliveEntity entity = m_entity.GetEntity<AliveEntity>();
						if (param.slot == 102)
						{
							entity.data.skillSyncInfo.SetEvadeType(EEvadeDirectionType.Back);
						}
						else
						{
							entity.data.skillSyncInfo.SetEvadeType(EEvadeDirectionType.Forward);
						}
						entity.state?.SetTrigger(entity.state.globalData.Evade);
						SkillProperty.Skill skillBySlot = m_data.skillProperty.GetSkillBySlot(102);
						SkillProperty.Skill skillBySlot2 = m_data.skillProperty.GetSkillBySlot(101);
						if (param.setCD)
						{
							if (skillBySlot != null)
							{
								SkillCDManager.CastSkillCD(m_data, skillBySlot.id, param.costHint);
							}
							if (skillBySlot2 != null)
							{
								SkillCDManager.CastSkillCD(m_data, skillBySlot2.id, param.costHint);
							}
							if (skillBySlot != null)
							{
								TrackSkillCooldown(skillBySlot);
							}
							if (skillBySlot2 != null)
							{
								TrackSkillCooldown(skillBySlot2);
							}
						}
					}
					else if (param.slot == 758 || param.slot == 759 || param.slot == 756 || param.slot == 757)
					{
						m_entity.GetEntity<AliveEntity>().state?.SetTrigger(m_entity.GetEntity<AliveEntity>().state.globalData.FlightTravelEvade);
						SkillProperty.Skill skillBySlot3 = m_data.skillProperty.GetSkillBySlot(758);
						SkillProperty.Skill skillBySlot4 = m_data.skillProperty.GetSkillBySlot(759);
						SkillProperty.Skill skillBySlot5 = m_data.skillProperty.GetSkillBySlot(756);
						SkillProperty.Skill skillBySlot6 = m_data.skillProperty.GetSkillBySlot(757);
						if (param.setCD)
						{
							SkillCDManager.CastSkillCD(m_data, skillBySlot3.id, param.costHint);
							SkillCDManager.CastSkillCD(m_data, skillBySlot4.id, param.costHint);
							SkillCDManager.CastSkillCD(m_data, skillBySlot5.id, param.costHint);
							SkillCDManager.CastSkillCD(m_data, skillBySlot6.id, param.costHint);
							TrackSkillCooldown(skillBySlot3);
							TrackSkillCooldown(skillBySlot4);
							TrackSkillCooldown(skillBySlot5);
							TrackSkillCooldown(skillBySlot6);
						}
					}
					else if (param.slot == 755)
					{
						m_entity.GetEntity<AliveEntity>().state?.SetTrigger(m_entity.GetEntity<AliveEntity>().state.globalData.FlightTravelRush);
						SkillProperty.Skill skillBySlot7 = m_data.skillProperty.GetSkillBySlot(755);
						if (param.setCD)
						{
							SkillCDManager.CastSkillCD(m_data, skillBySlot7.id, param.costHint);
							TrackSkillCooldown(skillBySlot7);
						}
					}
					else if (param.slot == 3 && skill.config.skillLogicType == 9)
					{
						if (param.setCD)
						{
							SkillCDManager.CastSkillCD(m_data, skill.id, param.costHint);
							TrackSkillCooldown(skill);
						}
					}
					else
					{
						m_entity.GetEntity<AliveEntity>().state?.SetTrigger(m_entity.GetEntity<AliveEntity>().state.globalData.Skill);
						if (param.setCD)
						{
							SkillCDManager.CastSkillCD(m_data, skill.id, param.costHint);
							TrackSkillCooldown(skill);
						}
					}
				}
				else
				{
					m_entity.GetEntity<AliveEntity>().state?.SetTrigger(m_entity.GetEntity<AliveEntity>().state.globalData.Skill);
					if (param.setCD)
					{
						SkillCDManager.CastSkillCD(m_data, skill.id, param.costHint);
						TrackSkillCooldown(skill);
					}
				}
				StartSkillDash(skill.config);
				PrepareMovementForSkillStart();
				m_curSkillSlot = param.slot;
				SkillUtility.InvokeTriggerElement_SkillHandle(m_entity, m_entity, null, EElementTriggerEventType.BeforeSkill, m_curSkillSlot, skillId);
				if (skill.emotionIndex > 0)
				{
					KiboExpression kiboExpression = (m_entity.entity as AliveEntity)?.model.Get<KiboExpression>();
					if ((bool)kiboExpression)
					{
						kiboExpression.SetEyeAndMouth(skill.emotionIndex, KiboExpression.EEmoteLayer.High);
						m_curKiboExpression = skill.emotionIndex;
					}
				}
				m_data.skillSyncInfo.skillTargetRecodMap.get_Item(skillId).OnReset();
				m_curSkillId = skillId;
				MarkDirty();
				int index = param.index;
				index = SkillUtility.CalcSkillIndex(m_data, index, value);
				CustomBattleVerifyInfo customBattleVerifyInfo = new CustomBattleVerifyInfo
				{
					battleIndex = BattleVerifyService.GetBattleIndex(),
					relatedIndex = param.skillSource.relatedIndex,
					skillVerifyType = param.skillSource.skillVerifyType,
					source_id = param.skillSource.source_id,
					opTime = (ulong)TimeUtility.NowMillisecond
				};
				int num3 = (int)Vector3.SignedAngle(m_data.transform.transform.forward, Vector3.forward, Vector3.up);
				_ = m_entity.GetEntity<AliveEntity>()?.data.aiProperty;
				if (param.castKiboUltraSkill)
				{
					KiboDuelHelper.SendKiboCastUltraSkill(m_data, castUltraSkill: true);
					param.castKiboUltraSkill = false;
				}
				m_entity.GetEntity<AliveEntity>().handler.skillEventHandler.BroadCastSkillStartEvent(new SkillStartInfo
				{
					skillId = skillId,
					skillIndex = index,
					angle = num3,
					cd = skill.coolDown.coolDown,
					segment = skill.coolDown.currentChargeCount,
					pos = m_data.transform.position,
					targetId = ((m_entity.GetEntity<AliveEntity>().data.lockTarget != null) ? m_entity.GetEntity<AliveEntity>().data.lockTarget.GetEntity<AliveEntity>().data.UUID : 0),
					selfId = m_data.UUID,
					skillVerifyInfo = customBattleVerifyInfo,
					selfCd = ((skill.selfCDGroup > 0) ? SkillCDManager.GetSelfGroupCD(m_data.UUID, skill.selfCDGroup) : 0f),
					publicCd = ((skill.publicCDGroup > 0 && SkillCDManager.TryGetPublicGroupCD(skill.publicCDGroup, out var recoverTime)) ? recoverTime : 0f),
					gcd = SkillCDManager.GetGCD(m_data.UUID),
					breakCombine = param.breakCombine
				});
				ServiceProxy.Instance.Get<BattleVerifyService>().LogSkillVerifyInfo(skillId, customBattleVerifyInfo);
				if (m_entity.entity is PetEntity petEntity && (m_curSkillSlot == 206 || m_curSkillSlot == 1 || m_curSkillSlot == 2))
				{
					bool flag2 = m_curSkillSlot == 206;
					if (!AzurWorld.petMgr.GetCurPetSkillEnable(petEntity.data.UUID, flag2))
					{
						m_data.skillSyncInfo.SetLastSkillId(m_curSkillId);
						TrackSkillCooldown(skill);
						if (param.setCD)
						{
							SkillCDManager.RecordSkillCDTime(m_data.UUID, skillId, (float)skill.config.coolDown / 1000f, skill.coolDown.currentChargeCount);
						}
						SkillCDManager.CastSkillCD(m_data, skill.id);
						if (flag2)
						{
							petEntity.data.aliveProperty.SetSp(0f, fromServer: true);
							petEntity.Transmit(ETransmitType.ClearFluentBehavior, null);
							petEntity.data.SetIsManualStopBT(isStop: false);
							petEntity.data.SetIsStay(isStay: true);
							petEntity.data.SetPetState(0);
							m_entity.GetEntity<AliveEntity>().data.SetFluentBehaviorType(EFluentBehaviorType.None);
							using PetStayBehaviorArg petStayBehaviorArg = ClassManager.Get<PetStayBehaviorArg>();
							petStayBehaviorArg.lastIsPresent = true;
							petStayBehaviorArg.behaviorType = EFluentBehaviorType.PetUltimate;
							m_entity.entity.Transmit(ETransmitType.PetUltimateFinish, petStayBehaviorArg);
							petStayBehaviorArg.Free();
							petEntity.ai.RestartBehaviour();
							return;
						}
						SkillStopTransmitArgs skillStopTransmitArgs = ClassManager.Get<SkillStopTransmitArgs>();
						petEntity.Transmit(ETransmitType.SkillStop, skillStopTransmitArgs);
						skillStopTransmitArgs.Free();
						return;
					}
				}
				m_data.skillSyncInfo.SetLastSkillId(0);
				skill.needPlayTimeline = param.needSkillPerformance;
				value.Start(index, customBattleVerifyInfo);
				if (param.breakCombine)
				{
					m_data.skillSyncInfo.SetBreakCombine(isBreakCombine: true);
				}
				if (m_entity.entity is MonsterEntity monsterEntity)
				{
					if (!m_entity.GetEntity<AliveEntity>().data.controlProperty.show)
					{
						monsterEntity.SetBornSkillShow();
					}
					(m_entity.entity.data as MonsterData).summonProperty.SetBornSkillShowEnd(flag: true);
				}
				if (flag)
				{
					m_data.InvokeElementCountChangedHandle(EElementCountChangedEvent.AttackCount, 1);
				}
				else
				{
					m_data.InvokeElementCountChangedHandle(EElementCountChangedEvent.SkillUseCount, 1);
				}
				if (m_curSkillSlot == 207)
				{
					using (ModuleBattleTextInfoEventArgs e = ClassManager.Get<ModuleBattleTextInfoEventArgs>())
					{
						e.type = BattleInfoEventText.BattleTextInfoType.Counter;
						ExternalManager.DispatchEvent(EExternalEventType.RefreshBattleTextModuleEvent, e);
					}
					SkillUtility.EvadeAttackFx(m_entity);
				}
				else if (m_curSkillSlot == 208)
				{
					using ModuleBattleTextInfoEventArgs e2 = ClassManager.Get<ModuleBattleTextInfoEventArgs>();
					e2.type = BattleInfoEventText.BattleTextInfoType.Pet;
					ExternalManager.DispatchEvent(EExternalEventType.RefreshBattleTextModuleEvent, e2);
				}
			}
			m_data.skillSyncInfo.SetCurSkillSlot(m_curSkillSlot);
			m_data.skillSyncInfo.SetCurSkillId(m_curSkillId);
			m_handler.onCastSkill.Invoke(skill);
			bool flag3 = m_curSkillSlot == 203 || m_curSkillSlot == 201;
			if ((EntityManager.ControllingEntity == m_entity) | flag3)
			{
				SkillUIEventProcess.SkillUIEventInfo skillUIEventInfo = ClassManager.Get<SkillUIEventProcess.SkillUIEventInfo>();
				skillUIEventInfo.entityId = m_entity.GetEntity<AliveEntity>().data.entityId;
				skillUIEventInfo.eventType = SkillUIEventProcess.ESkillUIEventType.OnCastSkill;
				skillUIEventInfo.intArg = skill.id;
				skillUIEventInfo.subSkillIndex = value.subSkillPlayer?.subSkillIndex ?? (-1);
				VarList varList = VarList.Get();
				varList.AddObject(skillUIEventInfo);
				EventAdapter<EBattleEvents>.instance.Dispatch(EBattleEvents.SkillUIRefreshEvent, varList);
				CastSkillArgs castSkillArgs = ClassManager.Get<CastSkillArgs>();
				castSkillArgs.entityId = m_entity.GetEntity<AliveEntity>().data.entityId;
				castSkillArgs.castConfigId = m_entity.GetEntity<AliveEntity>().data.configId;
				castSkillArgs.type = param.slot;
				castSkillArgs.skillId = param.skillId;
				EventManager.Dispatch(EEventType.CastSkill, castSkillArgs);
				if (flag3)
				{
					SkillUIEventProcess.SkillUIEventInfo skillUIEventInfo2 = ClassManager.Get<SkillUIEventProcess.SkillUIEventInfo>();
					skillUIEventInfo2.entityId = m_entity.GetEntity<AliveEntity>().data.entityId;
					skillUIEventInfo2.eventType = SkillUIEventProcess.ESkillUIEventType.OnCastSwitchSkill;
					skillUIEventInfo2.castConfigId = m_entity.GetEntity<AliveEntity>().data.configId;
					skillUIEventInfo2.slotType = param.slot;
					skillUIEventInfo2.skillIdForCast = param.skillId;
					VarList varList2 = VarList.Get();
					varList2.AddObject(skillUIEventInfo2);
					EventAdapter<EBattleEvents>.instance.Dispatch(EBattleEvents.SkillUIRefreshEvent, varList2);
				}
				ClassManager.Free(castSkillArgs);
			}
			if (param.setCD)
			{
				SkillCDManager.RecordSkillCDTime(m_data.UUID, skillId, (float)skill.config.coolDown / 1000f, skill.coolDown.currentChargeCount);
			}
			if (KiboDuelAPI.IsInKiBoDuel() && param.slot == 206)
			{
				KiBoEntity entity2 = m_entity.GetEntity<KiBoEntity>();
				if (entity2 != null)
				{
					m_entity.GetEntity<AliveEntity>().Transmit(ETransmitType.LockGetSp, null);
					AzurWorld.KiboDuelSystemMgr.Dispatch(EKiboDuelEvent.KiBoUltraSkillStart, VarList.Get() < m_data.UUID < entity2.config.id < skillId < (m_data.campType == KiboDuelDefine.SelfCamp));
				}
			}
		}
	}

	private void StopSkill(SkillStopTransmitArgs param)
	{
		CustomBattleVerifyInfo nextSkillVerifyInfo = CustomBattleVerifyInfo.s_null;
		if (m_skills.TryGetValue(m_curSkillId, out var value) && value.subSkillPlayer != null)
		{
			nextSkillVerifyInfo = value.subSkillPlayer.skillVerifyInfo;
		}
		int curSkillId = m_curSkillId;
		int curSkillSlot = m_curSkillSlot;
		if (param == null)
		{
			InterruptSkill(stopNormalAttack: false, "SkillStop 请求（无参数）", finishedIsEnd: true);
		}
		else
		{
			InterruptSkill(param.stopNormalAttack, "SkillStop 请求", finishedIsEnd: true);
		}
		if (m_entity != null && m_entity == EntityManager.ControllingEntity)
		{
			AliveEntity entity = m_entity.GetEntity<AliveEntity>();
			CommonTwoIntEventArgs e = ClassManager.Get<CommonTwoIntEventArgs>();
			e.int1Arg = curSkillId;
			entity?.GetPlayer()?.GetEntity<AliveEntity>().DispatchUIEvent(EUIEventType.SkillStopNotice, e);
		}
		m_data.skillSyncInfo.SetNextSkillParam(NextSkillParam.Default);
		if (param != null)
		{
			int mappedSkillId = m_data.skillProperty.GetMappedSkillId(param.nextSkillId, out var _);
			if (mappedSkillId > 0)
			{
				m_nextCostHint = param.costHint;
				m_data.skillSyncInfo.SetNextSkillParam(new NextSkillParam
				{
					nextSkillId = mappedSkillId,
					nextSkillIndex = param.nextSkillIndex,
					ignoreSkillCd = param.ignoreSkillCd
				});
				m_nextSkillVerifyInfo = nextSkillVerifyInfo;
				m_lockSkillCast = param.lockSkillCast;
				m_data.skillSyncInfo.SetSkillState(ESkillStateType.SkillStart);
			}
		}
		SkillUtility.InvokeTriggerElement_SkillHandle(m_entity, m_entity, null, EElementTriggerEventType.AfterSkill, curSkillSlot, curSkillId);
	}

	private void OnSyncStartSkill(SkillStartInfo skillStart)
	{
		SkillStartInfo skillStartInfo = skillStart;
		if (!KiboDuelAPI.IsInKiBoDuel() && m_data.isMainControl)
		{
			MJLog.LogError("通知释放技能错误 mainPlayerId:{0} UUID:{1} skillId:{2} targetId:{3}", AzurWorld.playerMgr.myPlayerId, m_entity.GetData<AliveData>().UUID, skillStartInfo.skillId, skillStartInfo.targetId, ELogModule.BattleLogic);
			return;
		}
		ulong targetId = skillStartInfo.targetId;
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (targetId != 0)
		{
			EntityHandle aliveEntityByUUID = EntityManager.GetAliveEntityByUUID(targetId);
			if (aliveEntityByUUID != null && aliveEntityByUUID.IsValid())
			{
				entity.data.SetLockTarget(aliveEntityByUUID);
				if (Macro.displayServerSkillTarget)
				{
					IModel model = aliveEntityByUUID.GetEntity<AliveEntity>().model;
					Vector3 position = model.transform.position;
					if (model.Get("HitPoint") != null)
					{
						position = model.Get("HitPoint").position;
					}
					VisualizeDebugManager.DrawLine(entity.transform.position + new Vector3(0f, 0.2f, 0f), position, Color.green, 3f);
					VisualizeDebugManager.DrawCircle(skillStart.pos + new Vector3(0f, 0.2f, 0f), Quaternion.identity, 0.4f, 24, Color.green, 3f);
				}
			}
		}
		else
		{
			entity.data.SetLockTarget(null);
		}
		if (m_curSkillId > 0)
		{
			SkillStopTransmitArgs skillStopTransmitArgs = ClassManager.Get<SkillStopTransmitArgs>();
			m_entity.entity.Transmit(ETransmitType.SkillStop, skillStopTransmitArgs);
			skillStopTransmitArgs.Free();
		}
		SkillProperty.Skill skill = m_data.skillProperty.GetSkill(skillStartInfo.skillId, ignoreMapped: true);
		if (skill == null)
		{
			return;
		}
		int slotBySkillID = m_data.skillProperty.GetSlotBySkillID(skillStartInfo.skillId);
		bool flag = m_data.skillProperty.attackSkillId == skillStartInfo.skillId;
		m_data.skillSyncInfo.SetNextContinuousAttackGroupID(-1, -1, -1);
		if (AzurWorld.KiboDuelArenaMgr.IsInKiBoDuel())
		{
			int num = (BattleManager.IsInKiBoBattle() ? skill.config.kiBoSpMax : skill.config.spCost);
			if (num > 0 && m_data.isMainControl)
			{
				float value = Mathf.Max(m_data.aliveProperty.sp - (float)num, 0f);
				m_data.aliveProperty.SetSp(value);
			}
		}
		if (KiboDuelAPI.IsInKiBoDuel() && (slotBySkillID == 1 || slotBySkillID == 2))
		{
			using RecoverKiboSPArgs recoverKiboSPArgs = ClassManager.Get<RecoverKiboSPArgs>();
			recoverKiboSPArgs.isAttacker = true;
			recoverKiboSPArgs.recoverSp = skill.config.kiBoAttackSp;
			m_entity.entity.Transmit(ETransmitType.RecoverKiboSP, recoverKiboSPArgs);
		}
		m_data.skillSyncInfo.SetSkillState(ESkillStateType.None);
		if (m_skills.TryGetValue(skillStartInfo.skillId, out var value2))
		{
			m_entity.GetEntity<AliveEntity>().state?.SetTrigger(m_entity.GetEntity<AliveEntity>().state.globalData.Skill);
			PrepareMovementForSkillStart();
			m_curSkillSlot = slotBySkillID;
			SkillUtility.InvokeTriggerElement_SkillHandle(m_entity, m_entity, null, EElementTriggerEventType.BeforeSkill, m_curSkillSlot, skillStartInfo.skillId);
			if (skill.emotionIndex > 0)
			{
				KiboExpression kiboExpression = (m_entity.entity as AliveEntity)?.model.Get<KiboExpression>();
				if ((bool)kiboExpression)
				{
					kiboExpression.SetEyeAndMouth(skill.emotionIndex, KiboExpression.EEmoteLayer.High);
					m_curKiboExpression = skill.emotionIndex;
				}
			}
			m_data.skillSyncInfo.skillTargetRecodMap.get_Item(skillStartInfo.skillId).OnReset();
			m_curSkillId = skillStartInfo.skillId;
			MarkDirty();
			int skillIndex = skillStartInfo.skillIndex;
			skillIndex = SkillUtility.CalcSkillIndex(m_data, skillIndex, value2);
			CustomBattleVerifyInfo customBattleVerifyInfo = new CustomBattleVerifyInfo
			{
				battleIndex = BattleVerifyService.GetBattleIndex(),
				relatedIndex = 0uL,
				skillVerifyType = SkillVerifyType.SkillVerifyTypeBehavior,
				source_id = 0L,
				opTime = (ulong)TimeUtility.NowMillisecond
			};
			int num2 = (int)Vector3.SignedAngle(m_data.transform.transform.forward, Vector3.forward, Vector3.up);
			m_entity.GetEntity<AliveEntity>().handler.skillEventHandler.BroadCastSkillStartEvent(new SkillStartInfo
			{
				skillId = skillStartInfo.skillId,
				skillIndex = skillIndex,
				angle = num2,
				cd = skill.coolDown.coolDown,
				segment = skill.coolDown.currentChargeCount,
				pos = m_data.transform.position,
				selfId = m_data.UUID,
				skillVerifyInfo = customBattleVerifyInfo
			});
			ServiceProxy.Instance.Get<BattleVerifyService>().LogSkillVerifyInfo(skillStartInfo.skillId, customBattleVerifyInfo);
			skill.needPlayTimeline = skillStart.needTimelinePerformance;
			value2.Start(skillIndex, customBattleVerifyInfo);
			if (flag)
			{
				m_data.InvokeElementCountChangedHandle(EElementCountChangedEvent.AttackCount, 1);
			}
			else
			{
				m_data.InvokeElementCountChangedHandle(EElementCountChangedEvent.SkillUseCount, 1);
			}
		}
		m_data.skillSyncInfo.SetCurSkillSlot(m_curSkillSlot);
		m_data.skillSyncInfo.SetCurSkillId(m_curSkillId);
		if (KiboDuelAPI.IsInKiBoDuel() && slotBySkillID == 206 && m_entity.GetEntity<KiBoEntity>() != null)
		{
			m_entity.GetEntity<AliveEntity>().Transmit(ETransmitType.LockGetSp, null);
		}
		if (206 == slotBySkillID)
		{
			KiBoEntity entity2 = m_entity.GetEntity<KiBoEntity>();
			if (entity2 != null)
			{
				AzurWorld.KiboDuelSystemMgr.Dispatch(EKiboDuelEvent.KiBoUltraSkillStart, VarList.Get() < m_data.UUID < entity2.config.id < m_curSkillId < (m_data.campType == KiboDuelDefine.SelfCamp));
			}
		}
	}

	private void StartIndependentSkill(SkillTransmitArgs param)
	{
		if (m_curSkillId > 0 || m_data.aliveState != EEntityAliveState.Alive || param.skillId == m_curSkillId)
		{
			return;
		}
		int skillId = param.skillId;
		SkillProperty.Skill skill = m_data.skillProperty.GetSkill(skillId);
		if (skill == null)
		{
			return;
		}
		if (m_skills.TryGetValue(skillId, out var value))
		{
			StartSkillDash(skill.config);
			PrepareMovementForSkillStart();
			m_curSkillSlot = param.slot;
			SkillUtility.InvokeTriggerElement_SkillHandle(m_entity, m_entity, null, EElementTriggerEventType.BeforeSkill, m_curSkillSlot, skillId);
			if (skill.emotionIndex > 0)
			{
				KiboExpression kiboExpression = m_entity.GetEntity<AliveEntity>()?.model.Get<KiboExpression>();
				if ((bool)kiboExpression)
				{
					kiboExpression.SetEyeAndMouth(skill.emotionIndex, KiboExpression.EEmoteLayer.High);
					m_curKiboExpression = skill.emotionIndex;
				}
			}
			m_data.skillSyncInfo.skillTargetRecodMap.get_Item(skillId).OnReset();
			m_curSkillId = skillId;
			MarkDirty();
			CustomBattleVerifyInfo customBattleVerifyInfo = new CustomBattleVerifyInfo
			{
				battleIndex = BattleVerifyService.GetBattleIndex(),
				relatedIndex = param.skillSource.relatedIndex,
				skillVerifyType = param.skillSource.skillVerifyType,
				source_id = param.skillSource.source_id,
				opTime = (ulong)TimeUtility.NowMillisecond
			};
			ServiceProxy.Instance.Get<BattleVerifyService>().LogSkillVerifyInfo(skillId, customBattleVerifyInfo);
			int num = (int)Vector3.SignedAngle(m_data.transform.transform.forward, Vector3.forward, Vector3.up);
			_ = m_entity.GetEntity<AliveEntity>()?.data.aiProperty;
			m_entity.GetEntity<AliveEntity>().handler.skillEventHandler.BroadCastSkillStartEvent(new SkillStartInfo
			{
				skillId = skillId,
				skillIndex = param.index,
				angle = num,
				cd = skill.coolDown.coolDown,
				segment = skill.coolDown.currentChargeCount,
				pos = m_data.transform.position,
				skillVerifyInfo = customBattleVerifyInfo,
				targetId = ((m_entity.GetEntity<AliveEntity>().data.lockTarget != null) ? m_entity.GetEntity<AliveEntity>().data.lockTarget.GetEntity<AliveEntity>().data.UUID : 0),
				selfId = m_data.UUID,
				selfCd = ((skill.selfCDGroup > 0) ? SkillCDManager.GetSelfGroupCD(m_data.UUID, skill.selfCDGroup) : 0f),
				publicCd = ((skill.publicCDGroup > 0 && SkillCDManager.TryGetPublicGroupCD(skill.publicCDGroup, out var recoverTime)) ? recoverTime : 0f),
				gcd = SkillCDManager.GetGCD(m_data.UUID)
			});
			value.Start(param.index, customBattleVerifyInfo);
		}
		m_data.skillSyncInfo.SetCurSkillSlot(m_curSkillSlot);
		m_data.skillSyncInfo.SetCurSkillId(m_curSkillId);
		m_handler.onCastSkill.Invoke(skill);
	}

	private void ReplaceHeroGradeSkill()
	{
		if (!(m_data is HeroData heroData))
		{
			return;
		}
		TDHeroGrade dataByHero = TDHeroGradeTable.GetDataByHero(heroData.configId, heroData.star);
		if (!(dataByHero != null) || dataByHero.mainSkill.Count <= 0)
		{
			return;
		}
		foreach (int item in dataByHero.mainSkill)
		{
			TDHeroGradeEffect data = TDBaseTable<TDHeroGradeEffectTable, TDHeroGradeEffect, int>.GetData(item);
			if (data == null || data.switchSkill.Count <= 0)
			{
				continue;
			}
			foreach (System.Collections.Generic.KeyValuePair<int, int> item2 in data.switchSkill)
			{
				int slotBySkillID = heroData.skillProperty.GetSlotBySkillID(item2.Key, ignoreMapped: true);
				SkillProperty.Skill skillBySlot = heroData.skillProperty.GetSkillBySlot(slotBySkillID);
				if (skillBySlot != null)
				{
					SkillProperty.Skill skill = heroData.skillProperty.GetSkill(item2.Value);
					if (skill != null)
					{
						m_data.skillProperty.SetSkillBySlot(skill, slotBySkillID);
						CommonIntEventArgs e = ClassManager.Get<CommonIntEventArgs>();
						e.intArg = slotBySkillID;
						ExternalManager.DispatchEvent(EExternalEventType.RefreshSkillIcon, e);
						ClassManager.Free(e);
					}
					else
					{
						SkillTransmitArgs skillTransmitArgs = ClassManager.Get<SkillTransmitArgs>();
						skillTransmitArgs.skillId = item2.Value;
						skillTransmitArgs.slot = slotBySkillID;
						skillTransmitArgs.level = skillBySlot.skillLevel;
						UnlockLoadSkill(skillTransmitArgs);
						ClassManager.Free(skillTransmitArgs);
					}
				}
			}
		}
	}

	private void UnlockLoadSkill(SkillTransmitArgs param)
	{
		SkillUtility.LoadSkillConfigWithFallback(m_data.skillProperty, param.skillId, out var configSkillId);
		TDSkillLevel skillLevel = TDSkillLevelTable.GetSkillLevel(param.skillId, param.level);
		if (skillLevel == null)
		{
			skillLevel = TDSkillLevelTable.GetSkillLevel(param.skillId, 1);
		}
		if (!(skillLevel != null))
		{
			return;
		}
		int slot = param.slot;
		int skillId = param.skillId;
		int level = param.level;
		PreloadSkillComponent preloadSkillComponent = ClassManager.Get<PreloadSkillComponent>();
		_preloadSkillComponents.Add(preloadSkillComponent);
		preloadSkillComponent.InitPriority(m_data.entityType, m_data.isMainControl);
		preloadSkillComponent.controllerHash = m_data.controllerHash;
		preloadSkillComponent.preloadSkillAnimation = true;
		preloadSkillComponent.PreloadSkill(configSkillId, m_data.entityId, () =>
		{
			if (m_entity != null && m_entity.IsValid())
			{
				if (TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetData(configSkillId).skillLogicType == 6)
				{
					LoadPassiveSkill(skillId, level);
					if (m_data.skillProperty.GetSkill(skillId) is SkillProperty.PassiveSkill passiveSkill)
					{
						CheckCastPassiveSkill(passiveSkill);
					}
				}
				else
				{
					SkillProperty.Skill skill = SkillUtility.LoadSkill(m_entity, m_skills, skillId, (ESkillSlotType)slot, level);
					if (slot != 0)
					{
						m_data.skillProperty.SetSkillBySlot(skill, slot);
					}
					TrackSkillCooldown(skill);
					CommonIntEventArgs e = ClassManager.Get<CommonIntEventArgs>();
					e.intArg = slot;
					ExternalManager.DispatchEvent(EExternalEventType.RefreshSkillIcon, e);
					ClassManager.Free(e);
				}
			}
		});
	}

	private void RemoveSkill(SkillTransmitArgs param)
	{
		int skillId = param.skillId;
		if (m_curSkillId == skillId)
		{
			InterruptSkill(stopNormalAttack: true);
		}
		int slotBySkillID = m_data.skillProperty.GetSlotBySkillID(skillId);
		SkillProperty.Skill skill = m_data.skillProperty.GetSkill(skillId);
		UntrackSkillCooldown(skill);
		if (skill is SkillProperty.PassiveSkill passiveSkill)
		{
			UntrackPassiveSkill(passiveSkill);
		}
		SkillUtility.InvokeTriggerElement_SkillHandle(m_entity, m_entity, null, EElementTriggerEventType.UnloadSkill, slotBySkillID, skillId);
		m_data.skillProperty.RemoveSkill(skillId);
		if (!Macro.SKILL_OPT_VALUE)
		{
			m_data.skillProperty.RemoveSkillMapBySkillId(skillId);
		}
		if (m_skills.TryGetValue(skillId, out var value))
		{
			ClassManager.Free(value);
			m_skills.Remove(skillId);
		}
	}

	private void OnSkillStop(CustomBattleVerifyInfo verifyInfo, int subSkillIndex, bool interrupted = false, string endReason = null)
	{
		m_data.skillSyncInfo.curSkillLockTargets.Clear();
		int curSkillId = m_curSkillId;
		m_data.skillSyncInfo.OnReboundSkillStop(curSkillId);
		int curKiboExpression = m_curKiboExpression;
		m_curSkillId = -1;
		m_curSkillSlot = -1;
		m_curKiboExpression = -1;
		m_data.skillSyncInfo.SetCurSkillId(m_curSkillId);
		m_data.skillSyncInfo.SetCurSkillSlot(m_curSkillSlot);
		m_data.skillSyncInfo.IsNormalAttackInterrupt = false;
		if (m_data.animator != null)
		{
			m_data.animator.updateMode = Lens.Gameplay.Modules.BigWorld.PlayableAnimator.PlayableAnimator.UpdateMode.Manual;
		}
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		ClearSkillMotionState(entity);
		if (entity.state != null)
		{
			entity.state.updateMode = EFsmUpdateMode.EntityUpdate;
		}
		_hadCurrentSkillOnLastManualUpdate = false;
		entity.handler.skillEventHandler.BroadCastSkillStopEvent(new SkillStopInfo
		{
			skillId = curSkillId,
			verifyInfo = verifyInfo
		});
		if (curKiboExpression > 0)
		{
			KiboExpression kiboExpression = m_entity.GetEntity<AliveEntity>()?.model.Get<KiboExpression>();
			if ((bool)kiboExpression)
			{
				kiboExpression.RemoveEyeAndMouthLayer(KiboExpression.EEmoteLayer.High);
			}
		}
		if (m_entity == EntityManager.ControllingEntity)
		{
			CommonTwoIntEventArgs e = ClassManager.Get<CommonTwoIntEventArgs>();
			e.int1Arg = curSkillId;
			e.int2Arg = subSkillIndex;
			entity?.GetPlayer()?.entity.DispatchUIEvent(EUIEventType.SkillStopNotice, e);
		}
		SkillUIEventProcess.SkillUIEventInfo skillUIEventInfo = ClassManager.Get<SkillUIEventProcess.SkillUIEventInfo>();
		skillUIEventInfo.entityId = m_entity.GetEntity<AliveEntity>().data.entityId;
		skillUIEventInfo.eventType = SkillUIEventProcess.ESkillUIEventType.OnStopSkill;
		skillUIEventInfo.intArg = curSkillId;
		skillUIEventInfo.subSkillIndex = subSkillIndex;
		VarList varList = VarList.Get();
		varList.AddObject(skillUIEventInfo);
		EventAdapter<EBattleEvents>.instance.Dispatch(EBattleEvents.SkillUIRefreshEvent, varList);
		SkillCDManager.ResetSkillCoolDown(m_data, curSkillId);
		TrackSkillCooldown(m_data.skillProperty.GetSkill(curSkillId));
		using OnSkillStopTransmitArgs onSkillStopTransmitArgs = ClassManager.Get<OnSkillStopTransmitArgs>();
		onSkillStopTransmitArgs.skillId = curSkillId;
		onSkillStopTransmitArgs.subSkillId = subSkillIndex;
		m_entity.GetEntity<AliveEntity>().Transmit(ETransmitType.OnSkillStop, onSkillStopTransmitArgs);
	}

	public override async UniTask Initialize(EntityHandle entity)
	{
		m_entity = entity;
		m_entityId = m_entity.GetEntity<AliveEntity>().data.entityId;
		m_data = entity.entity.data as AliveData;
		m_handler = m_entity.GetEntity<AliveEntity>().handler;
		m_lockSkillCast = false;
		m_data.skillProperty.NextCastSkillChanged += OnNextCastSkillChanged;
		m_data.skillProperty.SkillCooldownChanged += OnSkillCooldownChanged;
		if (m_data.skillProperty.skillInitData.attackSkillId > 0)
		{
			SkillProperty.Skill skill = SkillUtility.LoadSkill(entity, m_skills, m_data.skillProperty.skillInitData.attackSkillId, ESkillSlotType.Attack, m_data.skillProperty.skillInitData.attackSkillIdLevel);
			m_data.skillProperty.SetSkillBySlot(skill, 1);
		}
		for (int i = 0; i < m_data.skillProperty.skillInitData.skillList.Count; i++)
		{
			SkillBaseData skillBaseData = m_data.skillProperty.skillInitData.skillList.get_Item(i);
			SkillProperty.Skill skill2 = SkillUtility.LoadSkill(entity, m_skills, skillBaseData.skillId, (ESkillSlotType)skillBaseData.skillSlot, skillBaseData.skillLevel);
			m_data.skillProperty.SetSkillBySlot(skill2, skillBaseData.skillSlot);
		}
		for (int j = 0; j < m_data.skillProperty.skillInitData.passiveSkillList.Count; j++)
		{
			SkillBaseData skillBaseData2 = m_data.skillProperty.skillInitData.passiveSkillList.get_Item(j);
			LoadPassiveSkill(skillBaseData2.skillId, skillBaseData2.skillLevel);
		}
		for (int k = 0; k < m_data.skillProperty.skillInitData.backupSkillList.Count; k++)
		{
			SkillBaseData skillBaseData3 = m_data.skillProperty.skillInitData.backupSkillList.get_Item(k);
			SkillUtility.LoadSkill(entity, m_skills, skillBaseData3.skillId, ESkillSlotType.None, skillBaseData3.skillLevel);
		}
		for (int l = 0; l < m_data.skillProperty.skillInitData.kiBoVersusSkillList.Count; l++)
		{
			SkillBaseData skillBaseData4 = m_data.skillProperty.skillInitData.kiBoVersusSkillList.get_Item(l);
			SkillProperty.Skill skill3 = SkillUtility.LoadSkill(entity, m_skills, skillBaseData4.skillId, (ESkillSlotType)skillBaseData4.skillSlot, skillBaseData4.skillLevel);
			m_data.skillProperty.SetSkillBySlot(skill3, skillBaseData4.skillSlot);
		}
		for (int m = 0; m < m_data.skillProperty.skillInitData.popperPartySkillList.Count; m++)
		{
			SkillBaseData skillBaseData5 = m_data.skillProperty.skillInitData.popperPartySkillList.get_Item(m);
			SkillProperty.Skill skill4 = SkillUtility.LoadSkill(m_entity, m_skills, skillBaseData5.skillId, (ESkillSlotType)skillBaseData5.skillSlot, skillBaseData5.skillLevel);
			m_data.skillProperty.SetNoSlotSkill(skill4);
			if (skillBaseData5.skillSlot != 0)
			{
				m_data.skillProperty.BindSkillSlot(skillBaseData5.skillSlot, skill4);
			}
		}
		foreach (System.Collections.Generic.KeyValuePair<int, int> weapon in m_data.weaponProperty.weaponList)
		{
			if (TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetData(weapon.Key).skillLogicType == 6)
			{
				LoadPassiveSkill(weapon.Key, weapon.Value);
			}
			else
			{
				SkillUtility.LoadSkill(entity, m_skills, weapon.Key, ESkillSlotType.None, weapon.Value);
			}
		}
		foreach (int skill5 in m_data.accessoryProperty.skills)
		{
			if (TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetData(skill5).skillLogicType == 6)
			{
				LoadPassiveSkill(skill5);
			}
			else
			{
				SkillUtility.LoadSkill(entity, m_skills, skill5, ESkillSlotType.None);
			}
		}
		if (m_data.entityType == EEntityType.Hero)
		{
			int star = (m_data as HeroData).star;
			if (star > 0)
			{
				List<int> mainSkill = TDHeroGradeTable.GetDataByHero(m_data.configId, star).mainSkill;
				if (mainSkill != null)
				{
					SkillUtility.LoadSkill(entity, m_skills, mainSkill.get_Item(0), ESkillSlotType.None);
				}
			}
		}
		ReconcileCooldownSkills();
		SmartTriggerManager.RegisterEventTrigger(ETriggerType.EnterBattle, OnEnterBattle);
		SmartTriggerManager.RegisterEventTrigger(ETriggerType.ExitBattle, OnExitBattle);
		(EntityManager.MainPlayer?.GetEntity<PlayerEntity>())?.handler.onControllingEntitySwitch.Add(OnEntityChange);
		m_entity.GetEntity<AliveEntity>().handler.SkillSyncEventHandler.RegisterSkillStartHandler(OnSyncStartSkill);
		InitTuningPerformanceChecker();
		if (KiboDuelAPI.kiboDuelType == ClientKiboDuelType.KiboRing_PVE || KiboDuelAPI.kiboDuelType == ClientKiboDuelType.KiboRing_PVP)
		{
			KiboDuelArenaManager kiboDuelArenaMgr = AzurWorld.KiboDuelArenaMgr;
			if (kiboDuelArenaMgr != null && kiboDuelArenaMgr.GetRuntimeData()?.currentStage == EKiboDuelStageType.Battle)
			{
				CheckCastPassiveSkill();
			}
			else
			{
				AzurWorld.KiboArenaSystemMgr?.RegisterEvent(EKiboArenaSystemEvent.FinishInitPick, OnArenaStart);
			}
		}
	}

	private void OnArenaStart(EKiboArenaSystemEvent id, VarList args)
	{
		CheckCastPassiveSkill();
	}

	private void OnExitBattle(BaseTriggerParams @params)
	{
		CheckCastPassiveSkill();
	}

	private void OnEnterBattle(BaseTriggerParams @params)
	{
		CheckCastPassiveSkill();
		SetSkillRndCDTime();
	}

	void IBorn.OnBorn()
	{
		try
		{
			P_OnBorn();
		}
		catch (Exception ex)
		{
			MJLog.LogError(ex.ToString(), ELogModule.BattleLogic);
		}
	}

	protected virtual void P_OnBorn()
	{
		if (KiboDuelAPI.kiboDuelType == ClientKiboDuelType.KiboRing_PVE || KiboDuelAPI.kiboDuelType == ClientKiboDuelType.KiboRing_PVP)
		{
			KiboDuelArenaManager kiboDuelArenaMgr = AzurWorld.KiboDuelArenaMgr;
			if (kiboDuelArenaMgr != null && kiboDuelArenaMgr.GetRuntimeData()?.currentStage == EKiboDuelStageType.Battle)
			{
				CheckCastPassiveSkill();
			}
		}
		else
		{
			CheckCastPassiveSkill();
		}
	}

	public override void OnBeforeUpdate()
	{
	}

	public override void OnUpdateDeltaTime(float deltaTime)
	{
		using (new ProfilerScopeName("skillUpdate.AliveSkillSystem::OnUpdateDeltaTime"))
		{
			if (m_entity == null || m_entity.GetEntity<AliveEntity>()?.data == null || AzurWorld.WorldElapseMgr.IsPaused(flag))
			{
				return;
			}
			m_data.skillSyncInfo.SetCurSkillId(m_curSkillId);
			m_data.skillSyncInfo.SetCurSkillSlot(m_curSkillSlot);
			GetCurrentSkillPlayer()?.Update(deltaTime);
			UpdatePassiveSkill(deltaTime);
			UpdateCooldownSkills(deltaTime);
			if (!m_data.controlProperty.canSkill || !HasPendingDelayedSkill)
			{
				return;
			}
			m_data.skillProperty.DecNextSkillDelayTime(m_entity.GetEntity<AliveEntity>().timeScale * deltaTime);
			if (!(m_data.skillProperty.nextSkillDelayedTime <= 0))
			{
				return;
			}
			SkillProperty.Skill skillBySlot = m_data.skillProperty.GetSkillBySlot(m_data.skillProperty.nextSkillSlot);
			using SkillTransmitArgs skillTransmitArgs = ClassManager.Get<SkillTransmitArgs>();
			skillTransmitArgs.isRotateToTarget = true;
			skillTransmitArgs.direction = m_data.skillProperty.nextSkillDir;
			skillTransmitArgs.skillId = skillBySlot.id;
			m_entity.GetEntity<AliveEntity>().Transmit(ETransmitType.SkillStart, skillTransmitArgs);
			m_data.skillProperty.SetNextCastSkill(-1);
		}
	}

	private void TriggerNextChargeSkill()
	{
		if (m_data.skillSyncInfo.nextSkillId > 0)
		{
			TDSkillsubLogic data = TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetData(m_data.skillSyncInfo.nextSkillId);
			if (!(data == null) && data.inputTriggerType == 1 && m_curSkillId <= 0)
			{
				CastNextSkill();
			}
		}
	}

	private void TriggerNextReboundSkill()
	{
		if (m_data.skillSyncInfo.nextSkillId > 0 && !(TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetData(m_data.skillSyncInfo.nextSkillId) == null) && m_curSkillId <= 0)
		{
			CastNextSkill();
		}
	}

	public override void OnLateUpdate()
	{
		if (m_entity == null || m_entity.GetEntity<AliveEntity>()?.data == null || AzurWorld.WorldElapseMgr.IsPaused(flag))
		{
			return;
		}
		if (m_curSkillId > 0)
		{
			SkillPlayer currentSkillPlayer = GetCurrentSkillPlayer();
			if (currentSkillPlayer != null && !currentSkillPlayer.IsInSkill())
			{
				OnSkillStop(currentSkillPlayer.subSkillPlayer?.skillVerifyInfo ?? CustomBattleVerifyInfo.s_null, currentSkillPlayer.subSkillPlayer?.subSkillIndex ?? (-1));
				AliveEntity entity = m_entity.GetEntity<AliveEntity>();
				if (entity == null || !entity.data.controlProperty.inAir)
				{
					m_entity.GetEntity<AliveEntity>().state?.SetTrigger(m_entity.GetEntity<AliveEntity>().state.globalData.Idle);
				}
			}
		}
		if (m_data.skillSyncInfo.continuousAttackProtectTime >= 0)
		{
			m_data.skillSyncInfo.SetNextContinuousAttackGroupID(m_data.skillSyncInfo.nextContinuousAttackGroupId, m_data.skillSyncInfo.nextContinuousAttackGroupIndex, m_data.skillSyncInfo.continuousAttackProtectTime - m_entity.GetEntity<AliveEntity>().deltaTimeFrame);
		}
		m_data.skillSyncInfo.SetCurSkillId(m_curSkillId);
		m_data.skillSyncInfo.SetCurSkillSlot(m_curSkillSlot);
		if (m_data.skillSyncInfo.nextSkillId > 0)
		{
			CastNextSkill();
		}
		else
		{
			m_lockSkillCast = false;
		}
	}

	private void CastNextSkill()
	{
		using SkillTransmitArgs skillTransmitArgs = ClassManager.Get<SkillTransmitArgs>();
		skillTransmitArgs.skillId = m_data.skillSyncInfo.nextSkillId;
		skillTransmitArgs.index = m_data.skillSyncInfo.nextSkillIndex;
		skillTransmitArgs.ignoreSkillCd = m_data.skillSyncInfo.nextSkillParam.ignoreSkillCd;
		SkillProperty.Skill skill = m_data.skillProperty.GetSkill(m_data.skillSyncInfo.nextSkillId);
		if (m_lockSkillCast)
		{
			skillTransmitArgs.ignoreCantSkill = true;
			skillTransmitArgs.ignoreCheckSkillCondition = true;
		}
		m_lockSkillCast = false;
		if (skill == null || (!skillTransmitArgs.ignoreSkillCd && !skill.Ready()))
		{
			m_data.skillSyncInfo.SetSkillState(ESkillStateType.None);
			m_data.skillSyncInfo.SetNextSkillParam(NextSkillParam.Default);
			return;
		}
		skillTransmitArgs.costHint = m_nextCostHint;
		skillTransmitArgs.direction = LockUtility.GetSkillLockDirection(skill.config, m_entity);
		skillTransmitArgs.slot = m_data.skillProperty.GetSlotBySkillID(m_data.skillSyncInfo.nextSkillId);
		skillTransmitArgs.skillSource = new SkillSource
		{
			relatedIndex = m_nextSkillVerifyInfo.battleIndex,
			skillVerifyType = SkillVerifyType.SkillVerifyTypeSkill
		};
		skillTransmitArgs.isNormalNextAttack = true;
		m_data.skillSyncInfo.SetNextSkillParam(NextSkillParam.Default);
		m_entity.GetEntity<AliveEntity>().Transmit(ETransmitType.SkillStart, skillTransmitArgs);
	}

	public override void OnReset()
	{
		DisposeTuningPerformanceChecker();
		if (m_data?.skillProperty != null)
		{
			m_data.skillProperty.NextCastSkillChanged -= OnNextCastSkillChanged;
			m_data.skillProperty.SkillCooldownChanged -= OnSkillCooldownChanged;
		}
		SmartTriggerManager.UnregisterEventTrigger(ETriggerType.EnterBattle, OnEnterBattle);
		SmartTriggerManager.UnregisterEventTrigger(ETriggerType.ExitBattle, OnExitBattle);
		AzurWorld.KiboArenaSystemMgr?.UnregisterEvent(EKiboArenaSystemEvent.FinishInitPick, OnArenaStart);
		m_entity.GetEntity<AliveEntity>().handler.SkillSyncEventHandler.RemoveSkillStartHandle(OnSyncStartSkill);
		EntityManager.MainPlayer?.GetEntity<PlayerEntity>()?.handler?.onControllingEntitySwitch.Remove(OnEntityChange);
		if (m_data.entityType == EEntityType.Hero)
		{
			m_handler?.stateChange.Clear();
		}
		if (m_data.animator != null)
		{
			m_data.animator.speed = 1f;
		}
		foreach (PreloadSkillComponent preloadSkillComponent in _preloadSkillComponents)
		{
			preloadSkillComponent.cancelPreload = true;
			ClassManager.Free(preloadSkillComponent);
		}
		_preloadSkillComponents.Clear();
		foreach (System.Collections.Generic.KeyValuePair<int, SkillPlayer> skill in m_skills)
		{
			ClassManager.Free(skill.Value);
		}
		foreach (ReferenceClipLoadTaskHandle preloadClipHandle in m_preloadClipHandles)
		{
			preloadClipHandle.Release();
		}
		m_data.skillProperty.ClearSkill();
		m_preloadClipHandles.Clear();
		m_curSkillId = -1;
		m_curSkillSlot = -1;
		m_curKiboExpression = -1;
		m_data.skillSyncInfo.SetCurFrame(0);
		m_skills.Clear();
		ClearRuntimeSkillCaches();
		m_lockSkillCast = false;
		m_data = null;
		m_entity = null;
		m_handler = null;
		base.OnReset();
	}

	private void OnEntityChange(EntityHandle lastEntity, EntityHandle nextEntity)
	{
		CheckCastPassiveSkill();
	}

	void ITransmit.OnTransmit(ETransmitType type, ITransmitArgs args)
	{
		switch (type)
		{
		case ETransmitType.SkillStart:
			StartSkill(args as SkillTransmitArgs);
			break;
		case ETransmitType.TriggerNextChargeSkill:
			TriggerNextChargeSkill();
			break;
		case ETransmitType.TriggerNextReboundSkill:
			TriggerNextReboundSkill();
			break;
		case ETransmitType.IndependentSkillStart:
		{
			SkillTransmitArgs param2 = args as SkillTransmitArgs;
			StartIndependentSkill(param2);
			break;
		}
		case ETransmitType.SkillStop:
		{
			SkillStopTransmitArgs param = args as SkillStopTransmitArgs;
			StopSkill(param);
			break;
		}
		case ETransmitType.SkillEvent:
		{
			SkillEventTransmitArgs skillEventTransmitArgs = args as SkillEventTransmitArgs;
			if (m_curSkillId > 0)
			{
				if (m_entity == EntityManager.ControllingEntity)
				{
					AliveEntity entity = m_entity.GetEntity<AliveEntity>();
					SkillEventEventArgs e3 = ClassManager.Get<SkillEventEventArgs>();
					e3.inputControlType = skillEventTransmitArgs.inputControlType;
					e3.curSkillId = m_curSkillId;
					e3.type = skillEventTransmitArgs.type;
					e3.direction = skillEventTransmitArgs.direction;
					entity?.GetPlayer()?.GetEntity<AliveEntity>().DispatchUIEvent(EUIEventType.SkillEventNotice, e3);
				}
				BaseSkillEventArgs e4 = ClassManager.Get<BaseSkillEventArgs>();
				e4.inputEventType = skillEventTransmitArgs.inputControlType;
				m_skills.get_Item(m_curSkillId).Dispatch(skillEventTransmitArgs.type, e4);
				ClassManager.Free(e4);
			}
			break;
		}
		case ETransmitType.TriggerRebound:
			if (args is TriggerReboundSkillEventArgs e)
			{
				ReboundSkillEventArgs e2 = ClassManager.Get<ReboundSkillEventArgs>();
				e2.customReboundId = e.customReboundId;
				e2.attacker = e.attacker;
				e2.reboundType = e.reboundType;
				e2.collisionInfo = e.collisionInfo;
				e2.inputEventType = EInputEventType.None;
				m_skills.get_Item(m_curSkillId).Dispatch(ESkillEventType.TriggerRebound, e2);
				ClassManager.Free(e2);
			}
			break;
		case ETransmitType.Move:
		{
			if (m_curSkillId <= 0)
			{
				break;
			}
			MoveTransmitArgs moveTransmitArgs = args as MoveTransmitArgs;
			if (moveTransmitArgs.moveStatus == MoveTransmitArgs.EMoveStatus.MovingDirection || moveTransmitArgs.moveStatus == MoveTransmitArgs.EMoveStatus.MovingJoyStick)
			{
				MoveSkillEventArgs e5 = ClassManager.Get<MoveSkillEventArgs>();
				m_skills.get_Item(m_curSkillId).Dispatch(ESkillEventType.Move, e5);
				if (Macro.SKILL_OPT_VALUE)
				{
					ClassManager.Free(e5);
				}
			}
			break;
		}
		case ETransmitType.ForceSkillStart:
			if (m_curSkillId > 0)
			{
				InterruptSkill(stopNormalAttack: true, "ForceSkillStart 强制打断");
			}
			m_entity.GetEntity<AliveEntity>().Transmit(ETransmitType.SkillStart, args);
			break;
		case ETransmitType.LoadSkill:
		{
			SkillTransmitArgs skillTransmitArgs2 = args as SkillTransmitArgs;
			if (SkillConfigManager.GetById(skillTransmitArgs2.skillId) == null)
			{
				string skillPath = PreloadSkillComponent.GetSkillPath(skillTransmitArgs2.skillId);
				SkillConfigManager.StoreSkillSync(m_data.entityId, skillPath);
			}
			m_data.skillProperty.AddDynamicSkill(skillTransmitArgs2.skillId);
			if (TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetData(skillTransmitArgs2.skillId).skillLogicType == 6)
			{
				LoadPassiveSkill(skillTransmitArgs2.skillId, skillTransmitArgs2.level);
				break;
			}
			SkillProperty.Skill skill2 = SkillUtility.LoadSkill(m_entity, m_skills, skillTransmitArgs2.skillId, (ESkillSlotType)skillTransmitArgs2.slot, skillTransmitArgs2.level);
			if (skill2 != null)
			{
				m_data.skillProperty.SetSkillBySlot(skill2, skillTransmitArgs2.slot);
				TrackSkillCooldown(skill2);
			}
			break;
		}
		case ETransmitType.UnlockLoadSkill:
		{
			SkillTransmitArgs param4 = args as SkillTransmitArgs;
			UnlockLoadSkill(param4);
			break;
		}
		case ETransmitType.RemoveLoadedSkill:
		{
			SkillTransmitArgs param3 = args as SkillTransmitArgs;
			RemoveSkill(param3);
			break;
		}
		case ETransmitType.LoadKiBoVersusCommonSkill:
		{
			SkillTransmitArgs skillTransmitArgs = args as SkillTransmitArgs;
			SkillProperty.Skill skill = SkillUtility.LoadSkill(m_entity, m_skills, skillTransmitArgs.skillId, (ESkillSlotType)skillTransmitArgs.slot, skillTransmitArgs.level);
			if (skill != null)
			{
				m_data.skillProperty.SetSkillBySlot(skill, skillTransmitArgs.slot);
				TrackSkillCooldown(skill);
			}
			break;
		}
		case ETransmitType.PassiveSkillStop:
			OnPassiveSkillStop(args);
			break;
		case ETransmitType.PassiveSkillStart:
			OnPassiveSkillStart(args);
			break;
		case ETransmitType.SkillUpdatePause:
			flag = (ETimePauseFlag)(AzurWorld.WorldElapseMgr.IsPaused(ETimePauseFlag.BattleSkill) ? 256 : 1);
			break;
		case ETransmitType.SkillUpdateNoPause:
			flag = ETimePauseFlag.None;
			break;
		case ETransmitType.MonsterChangeSceneState:
			OnMonsterChangeSceneState((MonsterChangeSceneStateTransmitArgs)args);
			break;
		case ETransmitType.AcquireSkill:
		{
			AcquireSkillTransmitArgs acquireSkillTransmitArgs = (AcquireSkillTransmitArgs)args;
			SkillProperty.Skill noSlotSkill = m_data.skillProperty.GetNoSlotSkill(acquireSkillTransmitArgs.skillId);
			if (noSlotSkill != null)
			{
				SkillCDManager.ClearSkillCD(m_data.UUID, noSlotSkill.id);
				m_data.skillProperty.BindSkillSlot(acquireSkillTransmitArgs.slot, noSlotSkill);
				TDSkillsubLogic data = TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetData(noSlotSkill.skillConfig.id);
				if (data != null)
				{
					SkillCDManager.InitSkillCoolDownFromConfig(m_data, noSlotSkill, data, acquireSkillTransmitArgs.slot);
				}
				TrackSkillCooldown(noSlotSkill);
			}
			EventAdapter<EPopperPartyEvents>.instance.DispatchEvent(EPopperPartyEvents.SkillShow);
			break;
		}
		case ETransmitType.DiscardSkill:
		{
			int slot = ((DiscardSkillTransmitArgs)args).slot;
			m_data.skillProperty.UnbindSkillSlot(slot);
			EventAdapter<EPopperPartyEvents>.instance.DispatchEvent(EPopperPartyEvents.SkillHide);
			break;
		}
		case ETransmitType.ResetPassiveSkills:
			ResetPassiveSkills();
			break;
		case ETransmitType.SetHeroGrade:
			ReplaceHeroGradeSkill();
			ResetPassiveSkills();
			break;
		}
		OnCheckPassiveSkill(type, args);
	}

	private void OnMonsterChangeSceneState(MonsterChangeSceneStateTransmitArgs args)
	{
		if (args.from == EEntityScene.World)
		{
			if (args.to != EEntityScene.Battle && args.to != EEntityScene.BattlePerform)
			{
				return;
			}
			TDEnemy data = TDBaseTable<TDEnemyTable, TDEnemy, int>.GetData(m_data.configId);
			if (data == null)
			{
				return;
			}
			string graphaPath = TDBaseTable<TDBattleBehaviortreeTable, TDBattleBehaviortree, int>.GetData(TDBaseTable<TDUnitPropertyTable, TDUnitProperty, int>.GetData(data.propertyId).behavior).behaviorTree[0];
			SkillPreloadConfig preloadConfig = BattleConfigManager.skillPreloadCommonConfig.GetPreloadConfig(graphaPath);
			{
				foreach (System.Collections.Generic.KeyValuePair<int, SkillProperty.Skill> item in m_data.skillProperty.GetSkillSlotMap())
				{
					EStreamLoadPriority eStreamLoadPriority = EStreamLoadPriority.PriorityLow;
					if (preloadConfig != null)
					{
						int key = item.Key;
						eStreamLoadPriority = (EStreamLoadPriority)preloadConfig.GetPriority(key);
					}
					else
					{
						TDSkillsubLogic data2 = TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetData(item.Value.id);
						if (data2 == null)
						{
							MJLog.LogError("{0}:SkillLogicTable不存在此技能", item.Value.id);
							continue;
						}
						eStreamLoadPriority = (EStreamLoadPriority)data2.streamLoadPriority;
					}
					ConfigArray<ConfigResourceMap> skillResourceMap = SkillConfigManager.GetSkillResourceMap(item.Value.id);
					if (skillResourceMap != null)
					{
						for (int i = 0; i < skillResourceMap.Count; i++)
						{
							PreloadSkillAnimation(skillResourceMap[i], eStreamLoadPriority);
						}
					}
				}
				return;
			}
		}
		if (args.to != EEntityScene.World)
		{
			return;
		}
		foreach (ReferenceClipLoadTaskHandle preloadClipHandle in m_preloadClipHandles)
		{
			preloadClipHandle.Release();
		}
		m_preloadClipHandles.Clear();
	}

	private void PreloadSkillAnimation(ConfigResourceMap data, EStreamLoadPriority streamLoadPriority)
	{
		if (!(data != null) || !(data.allSkillAnimations != null) || data.allSkillAnimations.Count <= 0)
		{
			return;
		}
		for (int i = 0; i < data.allSkillAnimations.Count; i++)
		{
			if (streamLoadPriority == EStreamLoadPriority.PriorityMax)
			{
				ReferenceClipLoadTaskHandle item = AnimatorControllerManager.PreloadClip(m_data.controllerHash, data.allSkillAnimations[i].stateName, StatePriority.Lod2);
				m_preloadClipHandles.Add(item);
			}
			if (streamLoadPriority == EStreamLoadPriority.PriorityMiddle)
			{
				ReferenceClipLoadTaskHandle item2 = AnimatorControllerManager.PreloadClip(m_data.controllerHash, data.allSkillAnimations[i].stateName, StatePriority.Lod3);
				m_preloadClipHandles.Add(item2);
			}
			if (streamLoadPriority == EStreamLoadPriority.PriorityLow)
			{
				ReferenceClipLoadTaskHandle item3 = AnimatorControllerManager.PreloadClip(m_data.controllerHash, data.allSkillAnimations[i].stateName, StatePriority.Lod4);
				m_preloadClipHandles.Add(item3);
			}
		}
	}

	private void StartSkillDash(TDSkillsubLogic config)
	{
		if (config.allowSprint != 0 && m_data.lockTarget != null && (config.directionType != 2 || !(m_data.moveProperty.inputMoveDir != MyVector3.zero) || m_data.isAlertLockTarget))
		{
			MyFloat myFloat = MyVector3.Distance(m_data.lockTarget.GetEntity<AliveEntity>().data.transform.position, m_data.transform.position);
			myFloat -= m_data.lockTarget.GetEntity<AliveEntity>().data.collisionProperty.radius + config.useDirection;
			if (!(myFloat > config.sprintMax))
			{
				_ = myFloat < config.sprintMin;
			}
		}
	}

	private void InterruptSkill(bool stopNormalAttack, string interruptReason = null, bool finishedIsEnd = false)
	{
		if ((stopNormalAttack || m_data.skillProperty.attackSkillId != m_curSkillId) && m_skills.TryGetValue(m_curSkillId, out var value))
		{
			CustomBattleVerifyInfo? customBattleVerifyInfo = value.subSkillPlayer?.skillVerifyInfo;
			int subSkillIndex = value.subSkillPlayer?.subSkillIndex ?? (-1);
			bool flag = value.IsInSkill();
			value.Stop();
			bool flag2 = !finishedIsEnd | flag;
			OnSkillStop(customBattleVerifyInfo ?? CustomBattleVerifyInfo.s_null, subSkillIndex, flag2, flag2 ? (interruptReason ?? "未知打断来源") : "技能已播完后的收尾停止");
		}
	}

	private bool CanCastSkill(int slot, int skillPriority)
	{
		if (m_entity.GetEntity<AliveEntity>().state != null && m_entity.GetEntity<AliveEntity>().state.GetCurrentStateType() == EFsmStateType.Ride)
		{
			return false;
		}
		bool flag = false;
		if (m_data.controlProperty.HasControlElement(EControlElementType.Hit))
		{
			flag = skillPriority >= BattleConfigManager.Data.globalHitPriority;
		}
		int freezeSkillSlotCounter = m_data.controlProperty.GetFreezeSkillSlotCounter(0);
		if (freezeSkillSlotCounter >= 1)
		{
			return false;
		}
		if (!flag && freezeSkillSlotCounter > 0)
		{
			return false;
		}
		int freezeSkillSlotCounter2 = m_data.controlProperty.GetFreezeSkillSlotCounter(slot);
		if (flag)
		{
			return freezeSkillSlotCounter2 <= 1;
		}
		return freezeSkillSlotCounter2 == 0;
	}

	public Dictionary<int, SkillPlayer> GetSkillPlayer()
	{
		return m_skills;
	}

	public void OnDead()
	{
		CheckCastPassiveSkill();
	}

	public bool TryGetSkillPlayer(int skillID, out SkillPlayer skillPlayer)
	{
		return m_skills.TryGetValue(skillID, out skillPlayer);
	}

	public void SwitchSkillIndex(int skillID, int index, bool inTimer)
	{
		if (index >= 0 && m_skills.TryGetValue(skillID, out var value))
		{
			value.SwitchSkillIndex(index);
			m_data.skillProperty.SetInTimerBySlot(m_data.skillProperty.GetSlotBySkillID(skillID), inTimer);
			m_tuningPerformanceChecker?.OnSkillIndexChanged(skillID);
		}
	}

	public bool GetSkillCanRelease(int slot)
	{
		SkillProperty.Skill skillBySlot = m_data.skillProperty.GetSkillBySlot(slot);
		if (m_curSkillId > 0)
		{
			return false;
		}
		if (m_lockSkillCast)
		{
			return false;
		}
		if (m_data.aliveState != EEntityAliveState.Alive)
		{
			return false;
		}
		if (skillBySlot == null)
		{
			return false;
		}
		if (skillBySlot.id == m_curSkillId)
		{
			return false;
		}
		if ((float)skillBySlot.config.spCost > m_data.aliveProperty.sp)
		{
			return false;
		}
		if (!skillBySlot.Ready())
		{
			return false;
		}
		if (!skillBySlot.CanReleaseSkill(m_data))
		{
			return false;
		}
		int skillPriority = m_data.skillProperty.GetSkillPriority(skillBySlot.id);
		if (!CanCastSkill(slot, skillPriority))
		{
			return false;
		}
		return true;
	}

	public override bool CheckDirty()
	{
		if (m_entity != null)
		{
			return HasRuntimeActiveState;
		}
		return false;
	}

	public override void OnManualUpdate(float deltaTime)
	{
		bool flag = m_curSkillId > 0;
		bool hasRuntimeActiveState = HasRuntimeActiveState;
		if ((flag && !_hadCurrentSkillOnLastManualUpdate) || (hasRuntimeActiveState && !_hadRuntimeActiveStateOnLastManualUpdate))
		{
			deltaTime = 0f;
		}
		OnUpdateDeltaTime(deltaTime);
		_hadCurrentSkillOnLastManualUpdate = m_curSkillId > 0;
		_hadRuntimeActiveStateOnLastManualUpdate = HasRuntimeActiveState;
		IsNeedUpdate = HasRuntimeActiveState;
	}

	private void MarkDirty()
	{
		IsNeedUpdate = true;
	}

	private void OnNextCastSkillChanged()
	{
		if (HasPendingDelayedSkill)
		{
			MarkDirty();
		}
	}

	private void OnSkillCooldownChanged()
	{
		ReconcileCooldownSkills();
	}

	private SkillPlayer GetCurrentSkillPlayer()
	{
		if (m_curSkillId > 0 && m_skills.TryGetValue(m_curSkillId, out var value))
		{
			return value;
		}
		return null;
	}

	private void PrepareMovementForSkillStart()
	{
		m_data.moveProperty.SetInputMoveDir(MyVector3.zero);
		MovementUtility.ClearMoveStatus(m_entity);
		m_entity.entity.Transmit(ETransmitType.ResetVelocity, null);
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		ClearSkillMotionState(entity);
		if (m_data.animator != null)
		{
			m_data.animator.updateMode = Lens.Gameplay.Modules.BigWorld.PlayableAnimator.PlayableAnimator.UpdateMode.SkillUpdate;
		}
		if (entity?.state != null)
		{
			entity.state.updateMode = EFsmUpdateMode.SkillUpdate;
		}
	}

	private void ClearSkillMotionState(AliveEntity aliveEntity)
	{
		if (aliveEntity != null)
		{
			if (aliveEntity.state != null)
			{
				aliveEntity.state.globalData.skillVelocity = Vector3.zero;
				aliveEntity.state.globalData.skillOffsetTime = 0f;
				aliveEntity.state.globalData.accumulatedVelocity = false;
				aliveEntity.state.globalData.skillDeltaTime = 0f;
			}
			aliveEntity.rootMotionController?.FlushAccumulatedDeltas();
		}
	}

	private void TrackSkillCooldown(SkillProperty.Skill skill)
	{
		if (skill == null || skill is SkillProperty.PassiveSkill)
		{
			return;
		}
		if (skill.coolDown.InCD())
		{
			if (!_cooldownSkills.Contains(skill))
			{
				_cooldownSkills.Add(skill);
			}
			MarkDirty();
		}
		else
		{
			_cooldownSkills.Remove(skill);
		}
	}

	private void UntrackSkillCooldown(SkillProperty.Skill skill)
	{
		if (skill != null)
		{
			_cooldownSkills.Remove(skill);
		}
	}

	private void UpdateCooldownSkills(float deltaTime)
	{
		for (int num = _cooldownSkills.Count - 1; num >= 0; num--)
		{
			SkillProperty.Skill skill = _cooldownSkills.get_Item(num);
			if (skill == null || !skill.coolDown.InCD())
			{
				_cooldownSkills.RemoveAt(num);
			}
			else
			{
				skill.Update(deltaTime);
				if (!skill.coolDown.InCD() && _cooldownSkills.Contains(skill))
				{
					_cooldownSkills.Remove(skill);
				}
			}
		}
	}

	private void ReconcileCooldownSkills()
	{
		for (int num = _cooldownSkills.Count - 1; num >= 0; num--)
		{
			SkillProperty.Skill skill = _cooldownSkills.get_Item(num);
			if (skill == null || !skill.coolDown.InCD())
			{
				_cooldownSkills.RemoveAt(num);
			}
		}
		List<SkillProperty.Skill> list = m_data?.skillProperty?.skills;
		if (list == null)
		{
			return;
		}
		for (int i = 0; i < list.Count; i++)
		{
			SkillProperty.Skill skill2 = list.get_Item(i);
			if (skill2 != null && !(skill2 is SkillProperty.PassiveSkill) && skill2.coolDown.InCD() && !_cooldownSkills.Contains(skill2))
			{
				_cooldownSkills.Add(skill2);
			}
		}
		if (_cooldownSkills.Count > 0)
		{
			MarkDirty();
		}
	}

	private void TrackPassiveSkill(SkillProperty.PassiveSkill passiveSkill)
	{
		if (passiveSkill != null && !_passiveSkills.Contains(passiveSkill))
		{
			_passiveSkills.Add(passiveSkill);
		}
	}

	private void UntrackPassiveSkill(SkillProperty.PassiveSkill passiveSkill)
	{
		if (passiveSkill != null)
		{
			_passiveSkills.Remove(passiveSkill);
			UntrackActivePassiveSkillPlayer(passiveSkill.skillPlayer);
		}
	}

	private void TrackActivePassiveSkillPlayer(SkillPlayer skillPlayer)
	{
		if (skillPlayer == null)
		{
			return;
		}
		if (skillPlayer.IsInSkill())
		{
			if (!_activePassiveSkillPlayers.Contains(skillPlayer))
			{
				_activePassiveSkillPlayers.Add(skillPlayer);
			}
			MarkDirty();
		}
		else
		{
			_activePassiveSkillPlayers.Remove(skillPlayer);
		}
	}

	private void UntrackActivePassiveSkillPlayer(SkillPlayer skillPlayer)
	{
		if (skillPlayer != null)
		{
			_activePassiveSkillPlayers.Remove(skillPlayer);
		}
	}

	private void ClearRuntimeSkillCaches()
	{
		_cooldownSkills.Clear();
		_passiveSkills.Clear();
		_activePassiveSkillPlayers.Clear();
		_hadCurrentSkillOnLastManualUpdate = false;
		_hadRuntimeActiveStateOnLastManualUpdate = false;
	}

	private void InitTuningPerformanceChecker()
	{
		if (m_data != null && m_data.isMainControl && m_data.entityType == EEntityType.Hero)
		{
			if (m_tuningPerformanceChecker == null)
			{
				m_tuningPerformanceChecker = new SkillTuningPerformanceChecker();
			}
			m_tuningPerformanceChecker.Initialize(m_entity, m_skills);
		}
	}

	private void DisposeTuningPerformanceChecker()
	{
		m_tuningPerformanceChecker?.Dispose();
	}
}
