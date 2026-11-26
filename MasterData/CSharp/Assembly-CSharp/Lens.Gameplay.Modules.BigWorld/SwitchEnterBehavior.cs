using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.PetBreak;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class SwitchEnterBehavior : FluentBehavior
{
	private bool isForeSwitch;

	public Vector3 enterPosition;

	public Vector3 enterDirection;

	public Vector3 offset;

	public bool isGrounded;

	public bool isSvrSync;

	public bool hasTarget;

	public bool freezeEnterSkill;

	public override void Initialize(EntityHandle aliveEntity)
	{
		base.Initialize(aliveEntity);
		SkillProperty.Skill skillBySlot = m_entity.GetEntity<AliveEntity>().data.skillProperty.GetSkillBySlot(203);
		if (hasTarget)
		{
			CreateSwitchPlayerEffectAction createSwitchPlayerEffectAction = ClassManager.Get<CreateSwitchPlayerEffectAction>();
			createSwitchPlayerEffectAction.mediaPackName = BattleConfigManager.Data.enterSkillSwitchEffectName;
			createSwitchPlayerEffectAction.mediaPackRemainTime = BattleConfigManager.Data.enterSkillSwitchEffectRemainTime;
			m_actions.Enqueue((EntityAction)createSwitchPlayerEffectAction);
		}
		else
		{
			CreateSwitchPlayerEffectAction createSwitchPlayerEffectAction2 = ClassManager.Get<CreateSwitchPlayerEffectAction>();
			createSwitchPlayerEffectAction2.mediaPackName = BattleConfigManager.Data.switchEffectName;
			createSwitchPlayerEffectAction2.mediaPackRemainTime = BattleConfigManager.Data.switchEffectRemainTime;
			m_actions.Enqueue((EntityAction)createSwitchPlayerEffectAction2);
		}
		if (!isSvrSync)
		{
			SetInvincibleBuffAction setInvincibleBuffAction = ClassManager.Get<SetInvincibleBuffAction>();
			setInvincibleBuffAction.isFloatingGun = true;
			setInvincibleBuffAction.heroEntity = m_entity;
			m_actions.Enqueue((EntityAction)setInvincibleBuffAction);
		}
		SetEntityDisplayAction setEntityDisplayAction = ClassManager.Get<SetEntityDisplayAction>();
		setEntityDisplayAction.isShow = true;
		setEntityDisplayAction.position = enterPosition;
		setEntityDisplayAction.rotation = Quaternion.LookRotation(enterDirection);
		setEntityDisplayAction.isSvrSync = isSvrSync;
		m_actions.Enqueue((EntityAction)setEntityDisplayAction);
		if (!isSvrSync)
		{
			RemoveInvincibleBuffAction removeInvincibleBuffAction = ClassManager.Get<RemoveInvincibleBuffAction>();
			removeInvincibleBuffAction.isFloatingGun = true;
			removeInvincibleBuffAction.heroEntity = m_entity;
			m_actions.Enqueue((EntityAction)removeInvincibleBuffAction);
		}
		EntityHandle entityHandle = aliveEntity.GetEntity<AliveEntity>().GetPlayer() ?? AzurWorld.playerMgr.GetPlayerData(aliveEntity.GetEntity<HeroEntity>().data.PlayerUUID)?.playerEntity;
		if (!isSvrSync)
		{
			if (!freezeEnterSkill && skillBySlot != null && skillBySlot.Ready())
			{
				HeroEnterCastSkillAction heroEnterCastSkillAction = ClassManager.Get<HeroEnterCastSkillAction>();
				heroEnterCastSkillAction.slot = 203;
				heroEnterCastSkillAction.finishImmediately = true;
				heroEnterCastSkillAction.finishIfNotIllegal = false;
				m_actions.Enqueue((EntityAction)heroEnterCastSkillAction);
			}
			MoveDirectionAction moveDirectionAction = ClassManager.Get<MoveDirectionAction>();
			moveDirectionAction.finishCondition = MoveDirectionAction.FinishCondition.Time;
			moveDirectionAction.duration = BattleConfigManager.Data.enterDashDuration;
			moveDirectionAction.isExiting = false;
			moveDirectionAction.isGrounded = isGrounded;
			moveDirectionAction.direction = enterDirection.ToVector2XZ();
			moveDirectionAction.isSvrSync = isSvrSync;
			m_actions.Enqueue((EntityAction)moveDirectionAction);
		}
		isForeSwitch = entityHandle?.GetEntity<PlayerEntity>().data.isInBattleSwtichState ?? false;
	}

	public override void OnStart()
	{
		base.OnStart();
		if (m_entity.entity is HeroEntity heroEntity)
		{
			heroEntity.handler.onHeroSwitchHandler?.Invoke(isForeSwitch, parameter: true);
			heroEntity.data.SetFluentBehaviorType(EFluentBehaviorType.SwitchEnter);
		}
	}

	public override void OnFinish()
	{
		base.OnFinish();
		HeroEntity heroEntity = m_entity.entity as HeroEntity;
		if (heroEntity != null)
		{
			heroEntity.data.SetFluentBehaviorType(EFluentBehaviorType.None);
		}
		else
		{
			m_entity.entity.state.ChangeState(EFsmStateType.Idle);
		}
		using SwitchHeroFinishArgs switchHeroFinishArgs = ClassManager.Get<SwitchHeroFinishArgs>();
		switchHeroFinishArgs.isInBattle = true;
		switchHeroFinishArgs.isEnter = true;
		m_entity.entity.Transmit(ETransmitType.SwitchHeroFinish, switchHeroFinishArgs);
		heroEntity?.data.SetIsInSwitch(value: false);
	}

	public override void OnUpdate()
	{
		base.OnUpdate();
	}

	public override void OnReset()
	{
		base.OnReset();
		freezeEnterSkill = false;
	}
}
