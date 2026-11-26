using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Common;

public class PopperPartyDeadState : BaseState
{
	private enum EDeadState
	{
		None,
		Start,
		Fade
	}

	private float m_StateOverTime = 20f;

	private float m_CurTime;

	private bool m_EndFlag;

	private float m_EffectDelay;

	private float m_FadeEndTime;

	private float m_FadeDuration = 1f;

	private EDeadState m_State;

	public override void Initialize(EntityHandle entity)
	{
		base.Initialize(entity);
	}

	public override void OnUpdate()
	{
		m_CurTime += Time.deltaTime;
		if (m_EndFlag || m_CurTime >= m_StateOverTime)
		{
			m_CurTime = 0f;
			m_entity?.GetEntity<AliveEntity>()?.state?.ForceChangeState(EFsmStateType.Idle);
		}
		switch (m_State)
		{
		case EDeadState.Start:
			if (m_CurTime > m_EffectDelay)
			{
				m_State = EDeadState.Fade;
				m_FadeEndTime = m_EffectDelay + m_FadeDuration + 0.2f;
				OnPoint();
			}
			break;
		case EDeadState.Fade:
			if (m_CurTime > m_FadeEndTime)
			{
				m_State = EDeadState.None;
				m_EndFlag = true;
				AzurWorld.popperPartyMgr.GetPlayerUUID(m_entity);
			}
			break;
		}
	}

	public override bool CanLeave(long toStateId)
	{
		return true;
	}

	public override bool CanEnter(long stateId)
	{
		return true;
	}

	public override void Leave(long toStateId)
	{
		m_State = EDeadState.None;
		uint playerUUID = AzurWorld.popperPartyMgr.GetPlayerUUID(m_entity);
		if (!AzurWorld.popperPartyMgr.IsPlayerDeadDone(playerUUID))
		{
			m_entity.GetEntity<AliveEntity>().state.SetBool(m_entity.GetEntity<AliveEntity>().state.globalData.isDead, v: true);
			m_entity.GetEntity<AliveEntity>().data.animator.CrossFade("Idle", 0.25f);
			m_entity.GetEntity<AliveEntity>().state.lockState = false;
			m_entity.GetEntity<AliveEntity>().data.animator.lockState = false;
			m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanPopperPartySkill(canSkill: true);
			m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanSkill(canSkill: true);
			m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanMove(canMove: true);
			m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanAttack(canAttack: true);
			m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanRotate(canRotate: true);
			m_entity.GetEntity<AliveEntity>().data.controlProperty.SetFreezeSkillSlot(ESkillSlotType.Jump, canUse: true);
			m_entity.GetEntity<AliveEntity>().data.banishProperty.SetCanBeCollided("PopperParty", MixBool.ETriState.None);
			m_entity.GetEntity<AliveEntity>().data.banishProperty.SetCanBeSelected(b: true);
			AzurWorld.popperPartyMgr.AddToPlayerDeadDone(playerUUID);
			PopperPartyFadeEnd();
		}
	}

	protected override void EnterDefaultPose()
	{
		m_EndFlag = false;
		uint playerUUID = AzurWorld.popperPartyMgr.GetPlayerUUID(m_entity);
		(m_entity?.GetEntity<HeroEntity>()?.data?.entityId).GetValueOrDefault();
		if (!AzurWorld.popperPartyMgr.IsPlayerDeadDone(playerUUID))
		{
			m_CurTime = 0f;
			m_StateOverTime = TDGameTable.QueryFloat(ConstType.POPPERPARTY_DEAD_DURATION, 20f);
			m_entity.GetEntity<AliveEntity>().state.SetBool(m_entity.GetEntity<AliveEntity>().state.globalData.isDead, v: false);
			m_entity.GetEntity<AliveEntity>().data.animator.CrossFade("Dead", 0.1f);
			m_EffectDelay = AzurWorld.popperPartyMgr.GetDeadEffectDelay();
			m_FadeDuration = AzurWorld.popperPartyMgr.GetFadeDuration();
			m_entity.GetEntity<AliveEntity>().state.lockState = true;
			m_entity.GetEntity<AliveEntity>().data.animator.lockState = true;
			m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanPopperPartySkill(canSkill: false);
			m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanSkill(canSkill: false);
			m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanMove(canMove: false);
			m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanAttack(canAttack: false);
			m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanRotate(canRotate: false);
			m_entity.GetEntity<AliveEntity>().data.banishProperty.SetCanBeCollided("PopperParty", MixBool.ETriState.False);
			m_entity.GetEntity<AliveEntity>().data.banishProperty.SetCanBeSelected(b: false);
			m_entity.GetEntity<AliveEntity>().data.controlProperty.SetFreezeSkillSlot(ESkillSlotType.Jump, canUse: false);
			m_State = EDeadState.Start;
		}
	}

	private void OnPoint()
	{
		MediaPackOption option = default;
		option.Reset();
		option.packName = "pre_popperparty_char_dead_01";
		option.entity = m_entity;
		option.duration = m_FadeDuration;
		option.posOffset = Vector3.zero;
		option.bindType = EEffectBindType.Local;
		option.bindTarget = EEffectBindTarget.Self;
		MediaPackUtility.MediaPackPlay(option);
		GraduallyFadeArgs graduallyFadeArgs = ClassManager.Get<GraduallyFadeArgs>();
		graduallyFadeArgs.visible = false;
		graduallyFadeArgs.duration = m_FadeDuration;
		graduallyFadeArgs.endCallback = null;
		m_entity.GetEntity<AliveEntity>().Transmit(ETransmitType.GraduallyFade, graduallyFadeArgs);
		graduallyFadeArgs.Free();
		AzurWorld.popperPartyMgr.GetPlayerUUID(m_entity);
	}

	private void PopperPartyFadeEnd()
	{
		if (m_entity == EntityManager.ControllingEntity)
		{
			AzurWorld.popperPartyMgr.OnSelfDeadStateEnd(m_entity);
		}
		else
		{
			AzurWorld.popperPartyMgr.OnDeadStateEnd(m_entity);
		}
	}

	public override void OnReset()
	{
		base.OnReset();
		m_EndFlag = false;
		m_CurTime = 0f;
	}
}
