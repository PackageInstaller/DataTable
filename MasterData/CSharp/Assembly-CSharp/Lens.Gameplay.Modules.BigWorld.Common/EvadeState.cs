using Azur.Gameplay.Table;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Common;

public class EvadeState : BaseState
{
	private int dodgeSkillId;

	private bool hasLeave;

	private bool hasSet;

	private MyFloat m_currentDodgeTime;

	private MyFloat m_lastDodgeTime;

	private UniTask camTas = UniTask.CompletedTask;

	private bool m_useUnityRootMotion;

	public override void Initialize(EntityHandle entity)
	{
		base.Initialize(entity);
		dodgeSkillId = -1;
	}

	public override void Enter(IFsmArgs args)
	{
		base.Enter(args);
		CameraUtility.CameraFixDis(m_entity, camTas);
	}

	public override void OnUpdate()
	{
		m_currentDodgeTime += (MyFloat)blackBoard.deltaTime;
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (entity == null)
		{
			return;
		}
		if (entity.data.controlProperty.dodgeRecoverTime > 0)
		{
			MyFloat myFloat = entity.data.controlProperty.dodgeRecoverTime - blackBoard.deltaTime;
			entity.data.controlProperty.SetDodgeRecoverTime(myFloat);
			if (myFloat <= 0)
			{
				entity.data.controlProperty.SetDodgeRecoverTime(-1);
				OnLeave();
				OnResetRotate();
			}
		}
		if (entity.data.controlProperty.dodgeRecoverTime <= 0 && entity.data.animator.GetCurrentAnimatorStateInfo(0).name == "Evade_FrontTurnFastRun" && Vector3.Angle(entity.data.moveProperty.moveDirection, entity.data.transform.forward) > entity.data.characterControlProperty.turnAngle)
		{
			entity.state.SetTrigger(entity.state.globalData.Turn);
		}
		if (entity == null || entity.data.entityType != EEntityType.Hero || (entity.data.animator.GetCurrentAnimatorStateInfo(0).name != "Evade_Front" && entity.data.animator.GetCurrentAnimatorStateInfo(0).name != "Evade_Back") || BattleManager.IsInKiBoBattle())
		{
			return;
		}
		HeroData heroData = m_entity.GetEntity<AliveEntity>().data as HeroData;
		if (!heroData.IsInWitchTimeArea || !(m_currentDodgeTime <= (float)BattleConfigManager.Data.dodgeWitchTimeFrame * TimeManager.fixedDeltaTime) || !(m_currentDodgeTime >= m_lastDodgeTime) || heroData.controlProperty.HasControlElement(EControlElementType.FreezeDodge))
		{
			return;
		}
		heroData.SetWitchTimeLeftTime(BattleConfigManager.Data.dodgeWitchTimeDuration + BattleConfigManager.Data.witchTimeAttackExtendTime);
		SkillUtility.DodgeEnterWitchTime(m_entity, blackBoard.evadeRelatedSkillIndex);
		m_lastDodgeTime = m_currentDodgeTime + BattleConfigManager.Data.dodgeWitchTimeGap * 0.001f;
		EntityHandle witchTimeAreaFrom = heroData.GetWitchTimeAreaFrom();
		if (witchTimeAreaFrom != null)
		{
			entity.data.SetLockTarget(witchTimeAreaFrom);
		}
		TDHeroBattleInfo data = TDBaseTable<TDHeroBattleInfoTable, TDHeroBattleInfo, int>.GetData(TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetData(AzurWorld.heroMgr.GetUsingClothingId(heroData.UUID, heroData.configId)).battleInfo);
		SkillProperty.Skill skill = entity.data.skillProperty.GetSkill(data._LimitEvade);
		if (skill == null)
		{
			return;
		}
		using SkillStopTransmitArgs skillStopTransmitArgs = ClassManager.Get<SkillStopTransmitArgs>();
		skillStopTransmitArgs.nextSkillId = skill.id;
		skillStopTransmitArgs.nextSkillIndex = ((entity.data.skillSyncInfo.evadeType == EEvadeDirectionType.Back) ? 1 : 0);
		skillStopTransmitArgs.costHint = true;
		skillStopTransmitArgs.nextSkillDirection = LockUtility.GetSkillLockDirection(skill.config, m_entity);
		entity.Transmit(ETransmitType.SkillStop, skillStopTransmitArgs);
	}

	public override Vector3 CalcDesiredVelocity()
	{
		if (m_entity.GetEntity<AliveEntity>().data.controlProperty.canMove)
		{
			return base.CalcDesiredVelocity();
		}
		return Vector3.zero;
	}

	public override void OnReset()
	{
		base.OnReset();
		dodgeSkillId = 0;
		hasLeave = false;
		hasSet = false;
		m_currentDodgeTime = MyFloat.Zero;
		m_lastDodgeTime = MyFloat.Zero;
		camTas = default;
		m_useUnityRootMotion = false;
	}

	public override void OnFixedUpdate()
	{
	}

	public override bool CanLeave(long toStateId)
	{
		return true;
	}

	public override bool CanEnter(long stateId)
	{
		return true;
	}

	private void OnResetRotate()
	{
		if (!hasSet)
		{
			m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanRotate(canRotate: true);
			hasSet = true;
		}
	}

	private void OnLeave()
	{
		if (!hasLeave)
		{
			m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanAttack(canAttack: true);
			m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanSkill(canSkill: true);
			m_entity.GetEntity<AliveEntity>().data.controlProperty.SetFreezeSkillSlot(ESkillSlotType.Jump, canUse: true);
			m_entity.GetEntity<AliveEntity>().data.controlProperty.SetFreezeSkillSlot(ESkillSlotType.Evade, canUse: true);
			hasLeave = true;
			camTas.Forget();
		}
	}

	public override void Leave(long toStateId)
	{
		m_entity.GetEntity<AliveEntity>().useUnityRootMotion = m_useUnityRootMotion;
		SetVelocity(Vector3.zero);
		(m_entity.GetEntity<AliveEntity>().data as HeroData)?.SetWitchTimeLeftTime(-1f);
		if (m_entity.GetEntity<AliveEntity>().state.fsmConfig.GetFsmStateData(toStateId).stateType != EFsmStateType.Evade && (m_entity.GetEntity<AliveEntity>().data.skillSyncInfo.curSkillSlot == 101 || m_entity.GetEntity<AliveEntity>().data.skillSyncInfo.curSkillSlot == 102))
		{
			using SkillStopTransmitArgs skillStopTransmitArgs = ClassManager.Get<SkillStopTransmitArgs>();
			skillStopTransmitArgs.stopNormalAttack = true;
			m_entity.GetEntity<AliveEntity>().Transmit(ETransmitType.SkillStop, skillStopTransmitArgs);
		}
		OnLeave();
		OnResetRotate();
		base.Leave(toStateId);
	}

	protected override void EnterDefaultPose()
	{
		m_currentDodgeTime = 0;
		m_lastDodgeTime = 0;
		hasLeave = false;
		hasSet = false;
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanRotate(canRotate: false);
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanAttack(canAttack: false);
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanSkill(canSkill: false);
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetFreezeSkillSlot(ESkillSlotType.Evade, canUse: false);
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetFreezeSkillSlot(ESkillSlotType.Jump, canUse: false);
		m_entity.GetEntity<AliveEntity>().state.SetBool(m_entity.GetEntity<AliveEntity>().state.globalData.IsEvadeBack, m_entity.GetEntity<AliveEntity>().data.skillSyncInfo.evadeType == EEvadeDirectionType.Back);
		m_useUnityRootMotion = m_entity.GetEntity<AliveEntity>().useUnityRootMotion;
		m_entity.GetEntity<AliveEntity>().useUnityRootMotion = false;
		float fixedTransitionTime = 0.125f;
		if (m_entity.GetEntity<AliveEntity>().data.entityType == EEntityType.Hero)
		{
			HeroData heroData = m_entity.GetEntity<AliveEntity>().data as HeroData;
			if (m_entity.GetEntity<AliveEntity>().state.GetPreviousState() == EFsmStateType.Stand && !heroData.IsInWitchTimeArea)
			{
				fixedTransitionTime = 0.2f;
			}
		}
		m_entity.GetEntity<AliveEntity>().data.animator.CrossFadeInFixedTime((m_entity.GetEntity<AliveEntity>().data.skillSyncInfo.evadeType == EEvadeDirectionType.Back) ? "Evade_Back" : "Evade_Front", fixedTransitionTime);
	}

	public override void Translate(Vector3 velocity, bool accumulatedVelocity, float deltaTime = 0f)
	{
		if (m_entity.GetEntity<AliveEntity>().data.controlProperty.canSkillMove)
		{
			SkillTranslate(velocity, accumulatedVelocity, deltaTime);
		}
	}
}
