using Lens.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class PetUltimateBehavior : FluentBehavior
{
	private PetEntity m_petEntity;

	public Vector2 m_FlashDir;

	private bool lastIsStay = true;

	public override void Initialize(EntityHandle aliveEntity)
	{
		base.Initialize(aliveEntity);
		m_petEntity = aliveEntity.entity as PetEntity;
		EntityHandle heroEntity = m_petEntity.data.heroEntity;
		if (heroEntity != null)
		{
			CastSkillAction castSkillAction = ClassManager.Get<CastSkillAction>();
			castSkillAction.slot = 205;
			castSkillAction.finishImmediately = false;
			castSkillAction.finishIfNotIllegal = false;
			m_actions.Enqueue((EntityAction)castSkillAction);
			BlinkAction blinkAction = ClassManager.Get<BlinkAction>();
			blinkAction.position = heroEntity.entity.data.transform.position;
			blinkAction.direction = m_FlashDir;
			m_actions.Enqueue((EntityAction)blinkAction);
			if (!m_petEntity.data.IsPresent())
			{
				lastIsStay = false;
				PetDisPlayAction petDisPlayAction = ClassManager.Get<PetDisPlayAction>();
				petDisPlayAction.isShow = true;
				m_actions.Enqueue((EntityAction)petDisPlayAction);
			}
			PetUltimateCameraStartAction petUltimateCameraStartAction = ClassManager.Get<PetUltimateCameraStartAction>();
			petUltimateCameraStartAction.m_direction = m_FlashDir;
			m_actions.Enqueue((EntityAction)petUltimateCameraStartAction);
			CastPetUltimateAction castPetUltimateAction = ClassManager.Get<CastPetUltimateAction>();
			m_actions.Enqueue((EntityAction)castPetUltimateAction);
			if (m_petEntity.data.IsFloatGun())
			{
				FloatPetUltimateBackAction floatPetUltimateBackAction = ClassManager.Get<FloatPetUltimateBackAction>();
				m_actions.Enqueue((EntityAction)floatPetUltimateBackAction);
			}
		}
	}

	public override void OnStart()
	{
		m_entity.GetEntity<AliveEntity>().data.SetFluentBehaviorType(EFluentBehaviorType.PetUltimate);
		int slotType = 206;
		SkillProperty.Skill skillBySlot = m_entity.GetEntity<AliveEntity>().data.skillProperty.GetSkillBySlot(slotType);
		PetCastUltraSkill arg = new PetCastUltraSkill
		{
			petId = m_petEntity.data.configId,
			skillId = skillBySlot.config.skillId,
			petGuid = m_petEntity.data.createPetData.uid
		};
		ExternalManager.DispatchEvent(EExternalEventType.PetCastUltraSkill, arg);
		if (m_entity.entity.data is PetData petData)
		{
			petData.SetIsManualStopBT(isStop: true);
			petData.SetIsStay(isStay: true);
		}
		base.OnStart();
	}

	public override void OnFinish()
	{
		m_entity.GetEntity<AliveEntity>().data.SetFluentBehaviorType(EFluentBehaviorType.None);
		if (m_entity.entity.data is PetData petData)
		{
			petData.SetIsManualStopBT(isStop: false);
		}
		bool flag = lastIsStay;
		HeroData heroData = m_petEntity.data.heroEntity?.GetData<HeroData>();
		bool flag2 = heroData?.controlProperty.background ?? false;
		if (!flag2 && heroData != null)
		{
			flag2 = heroData.IsInSwitch && heroData.fluentBehaviorType == EFluentBehaviorType.SwitchExit;
		}
		if (flag & flag2)
		{
			flag = false;
		}
		if (!flag)
		{
			using PetStayBehaviorArg petStayBehaviorArg = ClassManager.Get<PetStayBehaviorArg>();
			petStayBehaviorArg.lastIsPresent = flag;
			petStayBehaviorArg.behaviorType = EFluentBehaviorType.PetUltimate;
			m_entity.entity.Transmit(ETransmitType.PetUltimateFinish, petStayBehaviorArg);
			petStayBehaviorArg.Free();
		}
		base.OnFinish();
	}

	public override void OnReset()
	{
		m_petEntity = null;
		m_FlashDir = Vector2.zero;
		lastIsStay = true;
		base.OnReset();
	}
}
