using Azur.Gameplay.FunctionModuleForbid;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using Unity.Mathematics;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Common;

public class IdleState : BaseGroundState
{
	private float m_stayVoiceDuration;

	public override void Enter(IFsmArgs args)
	{
		base.Enter(args);
		m_stayVoiceDuration = 0f;
	}

	public override void OnUpdate()
	{
		if (BattleManager.IsInBattle(m_entity) || KiboDuelAPI.IsInKiBoDuel() || AzurWorld.StoryMgr.IsPlaying || !m_entity.GetEntity<AliveEntity>().data.controlProperty.show || AzurWorld.FunctionModuleForbidMgr.CheckIsFunctionModuleForbid(EForbidModuleType.PlayerIdleStateVoice, isRefuseReq: true) || AzurWorld.playerMgr.myPlayerData.GetFormationHero(m_entity.GetEntity<AliveEntity>().data.UUID) == null)
		{
			return;
		}
		m_stayVoiceDuration += blackBoard.deltaTime;
		TDBattleMessageUnitrule voiceUnitRule = AliveVoiceManager.GetVoiceUnitRule(AliveVoiceManager.VoiceType.EVoiceIdle);
		if (voiceUnitRule.GetEventParameter().Count < 1)
		{
			return;
		}
		float num = (float)voiceUnitRule.GetEventParameter().get_Item(0) / 1000f;
		if (!(m_stayVoiceDuration >= num))
		{
			return;
		}
		m_stayVoiceDuration = 0f;
		AliveVoiceManager.VoiceType voiceType = AliveVoiceManager.VoiceType.EVoiceIdle;
		if (m_entity.GetEntity<AliveEntity>() is HeroEntity heroEntity)
		{
			global::Azur.Gameplay.PlayerModule.HeroData heroByConfigId = AzurWorld.heroMgr.GetHeroByConfigId(heroEntity.data.configId);
			if (heroByConfigId != null)
			{
				int favorabilityLevel = heroByConfigId.favorabilityLevel;
				favorabilityLevel = math.clamp(favorabilityLevel, 0, 10);
				if (favorabilityLevel > 0)
				{
					voiceType = (AliveVoiceManager.VoiceType)(301 + favorabilityLevel - 1);
				}
			}
		}
		AliveVoiceManager.PlayVoice(voiceType, m_entity);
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
		IFsmState state = m_entity.entity.state.GetState<IFsmState>(toStateId);
		bool valueOrDefault = EntityManager.MainPlayer?.GetEntity<PlayerEntity>()?.data.onWalk == true;
		bool flag = (state is RunState) & valueOrDefault;
		if (!flag)
		{
			HeroSetIKWeightTransmitArgs heroSetIKWeightTransmitArgs = ClassManager.Get<HeroSetIKWeightTransmitArgs>();
			heroSetIKWeightTransmitArgs.weight = 0f;
			m_entity.GetEntity<AliveEntity>().Transmit(ETransmitType.SetIKWeight, heroSetIKWeightTransmitArgs);
			heroSetIKWeightTransmitArgs.Free();
		}
		GroundIKClothConstraintTransmitArgs groundIKClothConstraintTransmitArgs = ClassManager.Get<GroundIKClothConstraintTransmitArgs>();
		groundIKClothConstraintTransmitArgs.active = flag;
		groundIKClothConstraintTransmitArgs.forceSet = true;
		m_entity.GetEntity<AliveEntity>().Transmit(ETransmitType.GroundIKClothConstraint, groundIKClothConstraintTransmitArgs);
		groundIKClothConstraintTransmitArgs.Free();
		HeroSetEyeBlinkTransmitArgs heroSetEyeBlinkTransmitArgs = ClassManager.Get<HeroSetEyeBlinkTransmitArgs>();
		heroSetEyeBlinkTransmitArgs.enable = false;
		m_entity.GetEntity<AliveEntity>().Transmit(ETransmitType.SetEyeBlink, heroSetEyeBlinkTransmitArgs);
		heroSetEyeBlinkTransmitArgs.Free();
		base.Leave(toStateId);
	}

	protected override void EnterDefaultPose()
	{
		m_entity.GetEntity<AliveEntity>().data.animator.SetInteger(AnimParamHash.MoveStateEnum, 0);
		HeroSetIKWeightTransmitArgs heroSetIKWeightTransmitArgs = ClassManager.Get<HeroSetIKWeightTransmitArgs>();
		heroSetIKWeightTransmitArgs.weight = 1f;
		m_entity.GetEntity<AliveEntity>().Transmit(ETransmitType.SetIKWeight, heroSetIKWeightTransmitArgs);
		heroSetIKWeightTransmitArgs.Free();
		GroundIKClothConstraintTransmitArgs groundIKClothConstraintTransmitArgs = ClassManager.Get<GroundIKClothConstraintTransmitArgs>();
		groundIKClothConstraintTransmitArgs.active = true;
		groundIKClothConstraintTransmitArgs.forceSet = true;
		m_entity.GetEntity<AliveEntity>().Transmit(ETransmitType.GroundIKClothConstraint, groundIKClothConstraintTransmitArgs);
		groundIKClothConstraintTransmitArgs.Free();
		HeroSetEyeBlinkTransmitArgs heroSetEyeBlinkTransmitArgs = ClassManager.Get<HeroSetEyeBlinkTransmitArgs>();
		heroSetEyeBlinkTransmitArgs.enable = true;
		m_entity.GetEntity<AliveEntity>().Transmit(ETransmitType.SetEyeBlink, heroSetEyeBlinkTransmitArgs);
		heroSetEyeBlinkTransmitArgs.Free();
	}

	public override Vector3 CalcDesiredVelocity()
	{
		if (!m_entity.GetEntity<AliveEntity>().data.controlProperty.canMove)
		{
			return Vector3.zero;
		}
		return base.CalcDesiredVelocity();
	}
}
