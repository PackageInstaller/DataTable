using Azur.Gameplay.Core.Misc;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.KiBoVersus.Ai;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Entity/技能")]
[Description("施放指定技能。若")]
[Name("释放技能", 0)]
[Icon("Skill", false, "")]
public class CastSkill : ActionTask
{
	[ShowIf("isPassiveSkill", 0, false)]
	[Name("技能槽位", 0)]
	public BBParameter<int> slot;

	[BlackboardOnly]
	[RequiredField]
	public BBParameter<EntityWrap> target;

	[Name("目标位置偏移(自身空间)", 0)]
	public Vector3 offset;

	[ShowIf("isPassiveSkill", 0, false)]
	[Name("判断普攻打断", 0)]
	public bool isNormalAttackInterruptCheck;

	[Name("节点结束停止释放技能", 0)]
	public bool isEndActionStopSkilling = true;

	[Name("是否被动技能", 0)]
	public bool isPassiveSkill;

	[Name("是否判断技能组CD", 0)]
	public bool isJudgleCD;

	[ShowIf("isPassiveSkill", 1, false)]
	[Name("被动技能id", 0)]
	public int passiveSkillId;

	private SkillProperty.Skill m_skill;

	private bool castSuccess;

	private bool canInterrupt = true;

	private bool isJudgleCdFail;

	protected override string info
	{
		get
		{
			if (m_skill != null)
			{
				return $"释放技能[{slot.value}]:<color=#f7e404>{m_skill.config.skillId}</color>";
			}
			return $"释放技能[{slot}]";
		}
	}

	protected override void OnExecute()
	{
		isJudgleCdFail = false;
		if (!isPassiveSkill)
		{
			m_skill = entity.GetEntity<AliveEntity>().data.skillProperty.GetSkillBySlot(slot.value);
		}
		else
		{
			m_skill = entity.GetEntity<AliveEntity>().data.skillProperty.GetSkill(passiveSkillId);
		}
		if (m_skill == null)
		{
			return;
		}
		AliveEntity aliveEntity = target.value.entity?.GetEntity<AliveEntity>();
		if (m_skill.config.targetType == 2)
		{
			if (entity.GetEntity<AliveEntity>().data.campType == ECampType.Player)
			{
				aliveEntity = EntityManager.ControllingEntity?.GetEntity<AliveEntity>();
			}
			else if (entity.GetEntity<AliveEntity>().data.campType == ECampType.Red || entity.GetEntity<AliveEntity>().data.campType == ECampType.Blue)
			{
				aliveEntity = EntityManager.GetEntity(KiboVersusAIUtility.GetNearstKiboEntity(entity, ETargetType.Ally))?.entity as AliveEntity;
			}
		}
		Vector3 targetPosition = Vector3.zero;
		if (aliveEntity != null && aliveEntity.data != null && aliveEntity.data.transform.IsTransformValid())
		{
			targetPosition = aliveEntity.data.transform.position + entity.GetEntity<AliveEntity>().transform.rotation * offset;
		}
		if (isNormalAttackInterruptCheck)
		{
			if (entity.GetEntity<AliveEntity>().data.skillSyncInfo.curSkillId < 0)
			{
				canInterrupt = true;
			}
			else
			{
				canInterrupt = entity.GetEntity<AliveEntity>().data.skillSyncInfo.IsNormalAttackInterrupt;
			}
			if (canInterrupt)
			{
				StopSkill();
				AICastSkill(entity, m_skill, target.value.entity, targetPosition);
				castSuccess = entity.GetEntity<AliveEntity>().data.skillSyncInfo.curSkillId == m_skill.id;
			}
		}
		else
		{
			AICastSkill(entity, m_skill, target.value.entity, targetPosition);
			castSuccess = entity.GetEntity<AliveEntity>().data.skillSyncInfo.curSkillId == m_skill.id;
		}
	}

	protected override void OnUpdate()
	{
		if (m_skill == null)
		{
			EndAction(success: false);
			return;
		}
		if (isNormalAttackInterruptCheck && !canInterrupt)
		{
			EndAction(success: false);
			return;
		}
		int curSkillId = entity.GetEntity<AliveEntity>().data.skillSyncInfo.curSkillId;
		if (isJudgleCD && isJudgleCdFail)
		{
			EndAction(success: false);
			isJudgleCdFail = false;
			return;
		}
		int nextSkillId = entity.GetEntity<AliveEntity>().data.skillSyncInfo.nextSkillId;
		if (curSkillId != m_skill.id && nextSkillId != m_skill.id)
		{
			EndAction();
		}
	}

	protected override void OnStop()
	{
		if (m_skill != null && castSuccess && entity.GetEntity<AliveEntity>().data.skillSyncInfo.curSkillId == m_skill.id && isEndActionStopSkilling)
		{
			StopSkill();
			m_skill = null;
		}
	}

	private void StopSkill()
	{
		SkillStopTransmitArgs skillStopTransmitArgs = ClassManager.Get<SkillStopTransmitArgs>();
		entity.GetEntity<AliveEntity>().Transmit(ETransmitType.SkillStop, skillStopTransmitArgs);
		skillStopTransmitArgs.Free();
	}

	private void OnAISkillCast(EntityHandle entity, SkillProperty.Skill skill)
	{
		SkillCDManager.OnAISkillCast(entity, skill);
	}

	private void AICastSkill(EntityHandle entity, SkillProperty.Skill skill, EntityHandle target, Vector3 targetPosition)
	{
		entity.GetEntity<AliveEntity>().data.SetLockTarget(null);
		entity.GetEntity<AliveEntity>().data.SetLockPosition(MyVector3.zero);
		if (entity.GetEntity<AliveEntity>().data.entityType == EEntityType.Hero && target == null && skill == entity.GetEntity<AliveEntity>().data.skillProperty.GetSkillBySlot(201))
		{
			target = LockUtility.GetInRangeTarget(entity.GetEntity<AliveEntity>().data, (ETargetType)skill.config.targetType, ELockSelectTargetType.NearestTarget, skill.config.lockRange, Vector3.zero);
		}
		if (target != null)
		{
			entity.GetEntity<AliveEntity>().data.SetLockTarget(target);
		}
		if (targetPosition != Vector3.zero)
		{
			entity.GetEntity<AliveEntity>().data.SetLockPosition(targetPosition);
		}
		if (skill == null)
		{
			return;
		}
		if (skill is SkillProperty.PassiveSkill passiveSkill)
		{
			CustomBattleVerifyInfo verifyInfo = new CustomBattleVerifyInfo
			{
				battleIndex = BattleVerifyService.GetBattleIndex(),
				relatedIndex = 0uL,
				skillVerifyType = SkillVerifyType.SkillVerifyTypeBehavior,
				source_id = (uint)entity.GetEntity<AliveEntity>().data.behaviorTreeID,
				opTime = (ulong)TimeUtility.NowMillisecond
			};
			using PassiveSkillStartTransmitArgs passiveSkillStartTransmitArgs = ClassManager.Get<PassiveSkillStartTransmitArgs>();
			passiveSkillStartTransmitArgs.skillId = passiveSkill.id;
			passiveSkillStartTransmitArgs.verifyInfo = verifyInfo;
			entity.GetEntity<AliveEntity>().Transmit(ETransmitType.PassiveSkillStart, passiveSkillStartTransmitArgs);
			EndAction();
			return;
		}
		if (entity.GetEntity<AliveEntity>().data.campType == ECampType.Monster || entity.GetEntity<AliveEntity>().data.campType == ECampType.Red || entity.GetEntity<AliveEntity>().data.campType == ECampType.Blue)
		{
			if (entity.GetEntity<AliveEntity>().data.controlProperty.inWeakState || entity.GetEntity<AliveEntity>().data.controlProperty.inLittleWeakState)
			{
				return;
			}
			if (isJudgleCD)
			{
				isJudgleCdFail = false;
				if (SkillCDManager.IsSkillBlockedByGroupCD(entity, skill))
				{
					isJudgleCdFail = true;
					return;
				}
			}
			OnAISkillCast(entity, skill);
		}
		SkillTransmitArgs skillTransmitArgs = ClassManager.Get<SkillTransmitArgs>();
		skillTransmitArgs.skillId = skill.id;
		skillTransmitArgs.ignoreSkillCd = true;
		skillTransmitArgs.ignoreCheckSkillCondition = true;
		skillTransmitArgs.isRotateToTarget = false;
		skillTransmitArgs.slot = slot.value;
		skillTransmitArgs.skillSource = new SkillSource
		{
			relatedIndex = 0uL,
			skillVerifyType = SkillVerifyType.SkillVerifyTypeBehavior,
			source_id = (uint)entity.GetEntity<AliveEntity>().data.behaviorTreeID
		};
		entity.GetEntity<AliveEntity>().Transmit(ETransmitType.SkillStart, skillTransmitArgs);
		skillTransmitArgs.Free();
		if (entity.GetEntity<AliveEntity>().data.skillSyncInfo.curSkillId == skill.id)
		{
			MyFloat myFloat = RandomUtility.Range(MyFloat.Zero, skill.config.rndCoolDownMax.ToFloat() / 1000);
			SkillCDManager.SetSkillCoolTime(entity.GetEntity<AliveEntity>().data, skill.id, skill.coolDown.coolDown - myFloat);
			if (skill.selfCDGroup > 0)
			{
				SkillCDManager.SetSelfGroupCD(entity.GetEntity<AliveEntity>().data.UUID, skill.selfCDGroup, TimeManager.globalTime + skill.selfCD);
			}
		}
	}
}
