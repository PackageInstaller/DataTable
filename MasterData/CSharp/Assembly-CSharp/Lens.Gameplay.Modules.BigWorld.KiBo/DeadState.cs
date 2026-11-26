using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld.Args;
using Lens.Gameplay.Modules.BigWorld.Common;

namespace Lens.Gameplay.Modules.BigWorld.KiBo;

public class DeadState : BaseState
{
	private DeadStateArgs.EEffectStageType m_curEffectStage;

	private const float delayDeadEffectTime = 0.2f;

	private const float delayDyingDissolve = 0.15f;

	private const string kiboDeadEffectMediaPackRed = "pre_kibo_dead";

	private const string kiboDeadEffectMediaPackBlue = "pre_kibo_dead2";

	private string m_deadEffectMediaPack = "";

	private float m_fadeDuration;

	private float m_delayDyingFade = 0.15f;

	private float m_curEffectStageTime;

	protected override void EnterDefaultPose()
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (blackBoard.deadStateArgs.deadEffectStageType != DeadStateArgs.EEffectStageType.None)
		{
			float? animatorStateLength = entity.data.animator.GetAnimatorStateLength(blackBoard.deadStateArgs.deadStateName, 0);
			entity.data.animator.CrossFade(blackBoard.deadStateArgs.deadStateName, 0.1f);
			if (animatorStateLength.HasValue && m_data.unitConfig.corpseTime <= animatorStateLength.Value)
			{
				entity.data.SetCorpseTime(animatorStateLength.Value);
			}
			m_fadeDuration = (float)blackBoard.deadStateArgs.fadeDuration / 1000f;
			if (animatorStateLength.HasValue)
			{
				if (animatorStateLength.Value < m_fadeDuration)
				{
					m_fadeDuration = animatorStateLength.Value;
					m_delayDyingFade = 0f;
				}
				else
				{
					m_delayDyingFade = animatorStateLength.Value - m_fadeDuration;
				}
			}
			else
			{
				m_delayDyingFade = 0f;
			}
			m_curEffectStageTime = 0f;
			m_curEffectStage = blackBoard.deadStateArgs.deadEffectStageType;
		}
		else
		{
			float? num = 0f;
			if (entity.data.controlProperty.currentMoveType == ControlProperty.EMoveType.Air)
			{
				num = entity.data.animator.GetAnimatorStateLength("Dead_Air", 0);
			}
			else if (entity.data.controlProperty.currentMoveType == ControlProperty.EMoveType.WaterSurface)
			{
				num = entity.data.animator.GetAnimatorStateLength("Dead_Water", 0);
				entity.data.animator.CrossFade("Dead_Water", 0.1f);
			}
			else
			{
				num = entity.data.animator.GetAnimatorStateLength("Dead", 0);
				entity.data.animator.CrossFade("Dead", 0.1f);
			}
			if (num.HasValue && m_data.unitConfig.corpseTime <= num.Value)
			{
				entity.data.SetCorpseTime(num.Value);
			}
			m_curEffectStageTime = 0f;
			m_curEffectStage = DeadStateArgs.EEffectStageType.None;
		}
		entity.state.SetBool(entity.state.globalData.isDead, v: false);
		entity.state.lockState = true;
		entity.data.animator.lockState = true;
		entity.data.controlProperty.SetCanSkill(canSkill: false);
		entity.data.controlProperty.SetCanMove(canMove: false);
		entity.data.controlProperty.SetCanAttack(canAttack: false);
		entity.data.controlProperty.SetCanRotate(canRotate: false);
	}

	public override void OnUpdate()
	{
		UpdateDeadStage();
		base.OnUpdate();
	}

	private void UpdateDeadStage()
	{
		if (m_curEffectStage == DeadStateArgs.EEffectStageType.None)
		{
			m_curEffectStageTime += blackBoard.deltaTime;
			if (m_curEffectStageTime >= 0.2f)
			{
				OnEnterDeadEffect();
			}
		}
		else if (m_curEffectStage == DeadStateArgs.EEffectStageType.DeadEffect)
		{
			m_curEffectStageTime += blackBoard.deltaTime;
			if (m_curEffectStageTime >= 0.15f)
			{
				OnEnterDyingDissolveEffect();
			}
		}
		else if (m_curEffectStage == DeadStateArgs.EEffectStageType.Fade)
		{
			m_curEffectStageTime += blackBoard.deltaTime;
			if (m_curEffectStageTime >= m_delayDyingFade)
			{
				OnEnterFadeEffect();
			}
		}
	}

	private void OnEnterFadeEffect()
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		AliveData data = entity.data;
		using GraduallyFadeArgs graduallyFadeArgs = ClassManager.Get<GraduallyFadeArgs>();
		graduallyFadeArgs.visible = false;
		graduallyFadeArgs.duration = m_fadeDuration;
		graduallyFadeArgs.resetProgress = true;
		entity.Transmit(ETransmitType.GraduallyFade, graduallyFadeArgs);
		MediaPackUtility.MediaPackPlay(m_deadEffectMediaPack, m_entity, data.corpseTime);
		m_curEffectStage = DeadStateArgs.EEffectStageType.Over;
		m_curEffectStageTime = 0f;
	}

	private void OnEnterDeadEffect()
	{
		AliveData data = m_entity.GetEntity<AliveEntity>().data;
		if (data.campType == KiboDuelDefine.EnemyCamp)
		{
			MediaPackUtility.MediaPackPlay("pre_kibo_dead", m_entity, data.corpseTime);
		}
		else if (data.campType == KiboDuelDefine.SelfCamp)
		{
			MediaPackUtility.MediaPackPlay("pre_kibo_dead2", m_entity, data.corpseTime);
		}
		m_curEffectStage = DeadStateArgs.EEffectStageType.DeadEffect;
		m_curEffectStageTime = 0f;
	}

	private void OnEnterDyingDissolveEffect()
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (entity.data.unitConfig.GetDeadEffect().Count > 1)
		{
			MediaPackUtility.MediaPackPlay(entity.data.unitConfig.GetDeadEffect().get_Item(1), m_entity, entity.data.corpseTime, EEffectBindType.Local, "Spine");
			DissolveArgs dissolveArgs = ClassManager.Get<DissolveArgs>();
			dissolveArgs.dissolveTime = entity.data.corpseTime;
			entity.Transmit(ETransmitType.DyingDissolve, dissolveArgs);
			dissolveArgs.Free();
			if (entity is KiBoEntity { m_outLineEffect: var outLineEffect } kiBoEntity && outLineEffect.IsValid())
			{
				EffectManager.FreeEffectHandleRef(kiBoEntity.m_outLineEffect, -1);
				kiBoEntity.m_outLineEffect = default;
			}
			if (entity is KiBoMonsterEntity { m_outLineEffect: var outLineEffect2 } kiBoMonsterEntity && outLineEffect2.IsValid())
			{
				EffectManager.FreeEffectHandleRef(kiBoMonsterEntity.m_outLineEffect, -1);
				kiBoMonsterEntity.m_outLineEffect = default;
			}
			if (entity is PetEntity { m_outLineEffect: var outLineEffect3 } petEntity && outLineEffect3.IsValid())
			{
				EffectManager.FreeEffectHandleRef(petEntity.m_outLineEffect, -1);
				petEntity.m_outLineEffect = default;
			}
			if (entity is KiBoBossEntity { m_outLineEffect: var outLineEffect4 } kiBoBossEntity && outLineEffect4.IsValid())
			{
				EffectManager.FreeEffectHandleRef(kiBoBossEntity.m_outLineEffect, -1);
				kiBoBossEntity.m_outLineEffect = default;
			}
		}
		m_curEffectStage = DeadStateArgs.EEffectStageType.DyingDissolve;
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
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		entity.state.SetBool(entity.state.globalData.isDead, v: true);
		entity.state.lockState = false;
		entity.data.animator.lockState = false;
		entity.data.controlProperty.SetCanSkill(canSkill: true);
		entity.data.controlProperty.SetCanMove(canMove: true);
		entity.data.controlProperty.SetCanAttack(canAttack: true);
		entity.data.controlProperty.SetCanRotate(canRotate: true);
		base.Leave(toStateId);
	}

	public override void OnReset()
	{
		m_entity.entity.data.animator.lockState = false;
		base.OnReset();
	}
}
