using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld.Args;

namespace Lens.Gameplay.Modules.BigWorld.Common;

public class DeadState : BaseState
{
	private DeadStateArgs.EEffectStageType m_curEffectStage;

	private string m_deadEffectMediaPack = "";

	private float m_fadeDuration;

	private float m_delayDyingFade = 0.15f;

	private float m_curEffectStageTime;

	private float delayEffTime;

	private bool delayEffPlayed_1;

	private bool delayEffPlayed_2;

	private float DELAY_TIME_1 = 0.2f;

	private float DELAY_TIME_2 = 0.15f;

	private int dead_effect_0;

	public override void Initialize(EntityHandle entity)
	{
		base.Initialize(entity);
	}

	public override void OnUpdate()
	{
		if (m_curEffectStage == DeadStateArgs.EEffectStageType.None)
		{
			EffectPlay();
		}
		else if (m_curEffectStage == DeadStateArgs.EEffectStageType.Fade)
		{
			m_curEffectStageTime += blackBoard.deltaTime;
			if (m_curEffectStageTime >= m_delayDyingFade)
			{
				OnEnterFadeEffect();
			}
		}
		base.OnUpdate();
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
		MediaPackUtility.MediaPackPlay(m_deadEffectMediaPack, m_entity, data.corpseTime, EEffectBindType.World, "", default, EEffectBindTarget.Self, isUseWorldEffectScale: false, default, null, null, ignoreEntityFade: false, EEffectRotateType.BindPoint, freezeRot: false, EffectTag.Free | EffectTag.Battle);
		m_curEffectStage = DeadStateArgs.EEffectStageType.Over;
		m_curEffectStageTime = 0f;
	}

	private void EffectPlay()
	{
		if (m_entity.GetEntity<AliveEntity>().data.unitConfig.GetDeadEffect() == null || delayEffPlayed_2)
		{
			return;
		}
		if (m_entity.GetEntity<AliveEntity>().data.finalKilled)
		{
			delayEffTime = 0f;
			DELAY_TIME_2 = 0.1f;
			m_entity.GetEntity<AliveEntity>().data.SetFinalKilled(finalKill: false);
		}
		delayEffTime -= blackBoard.deltaTime;
		if (!(delayEffTime <= 0f))
		{
			return;
		}
		if (delayEffPlayed_1 && m_entity.GetEntity<AliveEntity>().data.unitConfig.GetDeadEffect().Count > 1)
		{
			dead_effect_0 = MediaPackUtility.MediaPackPlay(m_entity.GetEntity<AliveEntity>().data.unitConfig.GetDeadEffect().get_Item(1), m_entity, m_entity.GetEntity<AliveEntity>().data.corpseTime, EEffectBindType.Local, "Spine", default, EEffectBindTarget.Self, isUseWorldEffectScale: false, default, null, null, ignoreEntityFade: false, EEffectRotateType.BindPoint, freezeRot: false, EffectTag.Free | EffectTag.Battle);
			using DissolveArgs dissolveArgs = ClassManager.Get<DissolveArgs>();
			dissolveArgs.dissolveTime = m_entity.GetEntity<AliveEntity>().data.corpseTime;
			m_entity.GetEntity<AliveEntity>().Transmit(ETransmitType.DyingDissolve, dissolveArgs);
			delayEffPlayed_2 = true;
			return;
		}
		if (!delayEffPlayed_1 && m_entity.GetEntity<AliveEntity>().data.unitConfig.GetDeadEffect().Count > 0)
		{
			MediaPackUtility.MediaPackPlay(m_entity.GetEntity<AliveEntity>().data.unitConfig.GetDeadEffect().get_Item(0), m_entity, m_entity.GetEntity<AliveEntity>().data.corpseTime, EEffectBindType.World, "", default, EEffectBindTarget.Self, isUseWorldEffectScale: false, default, null, null, ignoreEntityFade: false, EEffectRotateType.BindPoint, freezeRot: false, EffectTag.Free | EffectTag.Battle);
			delayEffPlayed_1 = true;
			delayEffTime = DELAY_TIME_2;
		}
	}

	public override void OnReset()
	{
		if (dead_effect_0 > 0)
		{
			MediaPackUtility.MediaPackRemoveImmediately(m_entity, dead_effect_0);
			dead_effect_0 = 0;
		}
		base.OnReset();
		m_curEffectStage = DeadStateArgs.EEffectStageType.None;
		m_deadEffectMediaPack = null;
		m_fadeDuration = 0f;
		m_delayDyingFade = 0f;
		m_curEffectStageTime = 0f;
		delayEffTime = 0f;
		delayEffPlayed_1 = false;
		delayEffPlayed_2 = false;
		DELAY_TIME_1 = 0.2f;
		DELAY_TIME_2 = 0.15f;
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

	public override void Leave(long toStateId)
	{
		if (dead_effect_0 > 0)
		{
			MediaPackUtility.MediaPackRemoveImmediately(m_entity, dead_effect_0);
			dead_effect_0 = 0;
		}
		blackBoard.deadStateArgs.ResetData();
		m_entity.GetEntity<AliveEntity>().state.SetBool(m_entity.GetEntity<AliveEntity>().state.globalData.isDead, v: true);
		m_entity.GetEntity<AliveEntity>().state.lockState = false;
		m_entity.GetEntity<AliveEntity>().data.animator.lockState = false;
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanSkill(canSkill: true);
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanMove(canMove: true);
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanAttack(canAttack: true);
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanRotate(canRotate: true);
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetFreezeSkillSlot(ESkillSlotType.Jump, canUse: true);
		base.Leave(toStateId);
	}

	protected override void EnterDefaultPose()
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		bool flag = entity.data is MonsterData monsterData && monsterData.HasCorpseTimeOverride;
		if (blackBoard.deadStateArgs.deadEffectStageType != DeadStateArgs.EEffectStageType.None)
		{
			float? animatorStateLength = entity.data.animator.GetAnimatorStateLength(blackBoard.deadStateArgs.deadStateName, 0);
			entity.data.animator.CrossFade(blackBoard.deadStateArgs.deadStateName, 0.1f);
			if (!flag && animatorStateLength.HasValue && m_data.unitConfig.corpseTime <= animatorStateLength.Value)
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
			m_deadEffectMediaPack = blackBoard.deadStateArgs.deadEffectMediaPack;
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
			if (!flag && num.HasValue && m_data.unitConfig.corpseTime <= num.Value)
			{
				entity.data.SetCorpseTime(num.Value);
			}
		}
		entity.state.SetBool(entity.state.globalData.isDead, v: false);
		entity.state.lockState = true;
		entity.data.animator.lockState = true;
		entity.data.controlProperty.SetCanSkill(canSkill: false);
		entity.data.controlProperty.SetCanMove(canMove: false);
		entity.data.controlProperty.SetCanAttack(canAttack: false);
		entity.data.controlProperty.SetCanRotate(canRotate: false);
		entity.data.controlProperty.SetFreezeSkillSlot(ESkillSlotType.Jump, canUse: false);
		delayEffTime = DELAY_TIME_1;
		delayEffPlayed_1 = false;
		delayEffPlayed_2 = false;
	}
}
