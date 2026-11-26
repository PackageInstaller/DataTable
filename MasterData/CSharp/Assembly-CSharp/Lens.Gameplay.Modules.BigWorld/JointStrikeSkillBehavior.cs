using Azur.Gameplay.WorldElapse;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.PetBreak;

namespace Lens.Gameplay.Modules.BigWorld;

public class JointStrikeSkillBehavior : FluentBehavior
{
	public EntityHandle petEntity;

	public EntityHandle heroEntity;

	public EntityHandle monsterEntity;

	private ulong heroUUId;

	private ulong monsterUUId;

	private bool lastIsStay = true;

	private bool isFloatingGun;

	private bool isFinish = true;

	private bool pausedForJointStrike;

	public override void Initialize(EntityHandle aliveEntity)
	{
		base.Initialize(aliveEntity);
		heroEntity = aliveEntity;
		heroUUId = heroEntity.GetEntity<AliveEntity>().data.UUID;
		monsterUUId = monsterEntity.GetEntity<AliveEntity>().data.UUID;
		isFloatingGun = petEntity.GetEntity<PetEntity>().data.IsFloatGun();
		if (!petEntity.GetEntity<PetEntity>().data.IsPresent())
		{
			lastIsStay = false;
			PetDisPlayAction petDisPlayAction = ClassManager.Get<PetDisPlayAction>();
			petDisPlayAction.isShow = true;
			m_actions.Enqueue((EntityAction)petDisPlayAction);
		}
		if (aliveEntity.GetEntity<AliveEntity>().data.isMainControl)
		{
			LocalControlledActionRegister();
		}
		else
		{
			RemoteControlledActionRegister();
		}
	}

	private void LocalControlledActionRegister()
	{
		if (!AzurWorld.Instance.IsMulitPlayerOnlineMode)
		{
			LockBreakWeakPointAction lockBreakWeakPointAction = ClassManager.Get<LockBreakWeakPointAction>();
			lockBreakWeakPointAction.monsterEntityHandle = monsterEntity;
			m_actions.Enqueue((EntityAction)lockBreakWeakPointAction);
		}
		InputIgnoreAction inputIgnoreAction = ClassManager.Get<InputIgnoreAction>();
		m_actions.Enqueue((EntityAction)inputIgnoreAction);
		SetInvincibleBuffAction setInvincibleBuffAction = ClassManager.Get<SetInvincibleBuffAction>();
		setInvincibleBuffAction.isFloatingGun = isFloatingGun;
		setInvincibleBuffAction.petEntity = petEntity;
		setInvincibleBuffAction.heroEntity = heroEntity;
		m_actions.Enqueue((EntityAction)setInvincibleBuffAction);
		SlowEffectAction slowEffectAction = ClassManager.Get<SlowEffectAction>();
		m_actions.Enqueue((EntityAction)slowEffectAction);
		SlowTimeAction slowTimeAction = ClassManager.Get<SlowTimeAction>();
		m_actions.Enqueue((EntityAction)slowTimeAction);
		CustomMediaPackPlayAction customMediaPackPlayAction = ClassManager.Get<CustomMediaPackPlayAction>();
		customMediaPackPlayAction.mediaPackEventType = EMediaPackBattleEvent.PetBreakRelease;
		customMediaPackPlayAction.petEntity = petEntity;
		m_actions.Enqueue((EntityAction)customMediaPackPlayAction);
		PlayerFindPointAction playerFindPointAction = ClassManager.Get<PlayerFindPointAction>();
		playerFindPointAction.monsterEntity = monsterEntity;
		m_actions.Enqueue((EntityAction)playerFindPointAction);
		PetFindPointAction petFindPointAction = ClassManager.Get<PetFindPointAction>();
		petFindPointAction.isFloatingGun = isFloatingGun;
		petFindPointAction.petEntity = petEntity;
		m_actions.Enqueue((EntityAction)petFindPointAction);
		CommonEffectAction commonEffectAction = ClassManager.Get<CommonEffectAction>();
		m_actions.Enqueue((EntityAction)commonEffectAction);
		PlayerMoveAction playerMoveAction = ClassManager.Get<PlayerMoveAction>();
		m_actions.Enqueue((EntityAction)playerMoveAction);
		PetFlashAction petFlashAction = ClassManager.Get<PetFlashAction>();
		petFlashAction.petEntity = petEntity;
		m_actions.Enqueue((EntityAction)petFlashAction);
		InputRemoveIgnoreAction inputRemoveIgnoreAction = ClassManager.Get<InputRemoveIgnoreAction>();
		m_actions.Enqueue((EntityAction)inputRemoveIgnoreAction);
		RemoveInvincibleBuffAction removeInvincibleBuffAction = ClassManager.Get<RemoveInvincibleBuffAction>();
		removeInvincibleBuffAction.isFloatingGun = isFloatingGun;
		removeInvincibleBuffAction.petEntity = petEntity;
		removeInvincibleBuffAction.heroEntity = heroEntity;
		m_actions.Enqueue((EntityAction)removeInvincibleBuffAction);
		JointStrikeSkillCastSkillAction jointStrikeSkillCastSkillAction = ClassManager.Get<JointStrikeSkillCastSkillAction>();
		jointStrikeSkillCastSkillAction.petEntity = petEntity;
		jointStrikeSkillCastSkillAction.heroEntity = heroEntity;
		m_actions.Enqueue((EntityAction)jointStrikeSkillCastSkillAction);
		if (!AzurWorld.Instance.IsMulitPlayerOnlineMode)
		{
			UnlockBreakWeakPointAction unlockBreakWeakPointAction = ClassManager.Get<UnlockBreakWeakPointAction>();
			unlockBreakWeakPointAction.monsterEntityHandle = monsterEntity;
			m_actions.Enqueue((EntityAction)unlockBreakWeakPointAction);
		}
	}

	private void RemoteControlledActionRegister()
	{
		SlowEffectAction slowEffectAction = ClassManager.Get<SlowEffectAction>();
		m_actions.Enqueue((EntityAction)slowEffectAction);
		PlayerMoveAction playerMoveAction = ClassManager.Get<PlayerMoveAction>();
		m_actions.Enqueue((EntityAction)playerMoveAction);
		CustomMediaPackPlayAction customMediaPackPlayAction = ClassManager.Get<CustomMediaPackPlayAction>();
		customMediaPackPlayAction.mediaPackEventType = EMediaPackBattleEvent.PetBreakRelease;
		customMediaPackPlayAction.petEntity = petEntity;
		m_actions.Enqueue((EntityAction)customMediaPackPlayAction);
		CommonEffectAction commonEffectAction = ClassManager.Get<CommonEffectAction>();
		m_actions.Enqueue((EntityAction)commonEffectAction);
	}

	public override void OnStart()
	{
		base.OnStart();
		isFinish = false;
		if (monsterEntity.IsValid())
		{
			monsterEntity.GetEntity<MonsterEntity>().data.IsJointStrikeSkillLocked = true;
		}
		heroEntity.GetEntity<AliveEntity>().data.SetFluentBehaviorType(EFluentBehaviorType.JointStrikeSkill);
		petEntity.GetEntity<AliveEntity>().data.SetFluentBehaviorType(EFluentBehaviorType.JointStrikeSkill);
		JointStrikeSkillBehaviorArgs jointStrikeSkillBehaviorArgs = ClassManager.Get<JointStrikeSkillBehaviorArgs>();
		jointStrikeSkillBehaviorArgs.behaviorType = EFluentBehaviorType.JointStrikeSkill;
		petEntity.GetEntity<AliveEntity>().Transmit(ETransmitType.FluentBehavior, jointStrikeSkillBehaviorArgs);
		jointStrikeSkillBehaviorArgs.Free();
		petEntity.GetEntity<PetEntity>().data.SetIsStay(isStay: true);
		petEntity.GetEntity<AliveEntity>().state?.ForceChangeState(EFsmStateType.JointStrikeSkill);
		heroEntity.GetEntity<AliveEntity>().state.ForceChangeState(EFsmStateType.JointStrikeSkill);
		if (heroEntity.GetEntity<AliveEntity>().data.isMainControl)
		{
			petEntity.GetEntity<PetEntity>().data.SetIsManualStopBT(isStop: true);
			AzurWorld.WorldElapseMgr.CommonJointStrike(strike: true, ETimePauseTypeFlag.UIComp);
			pausedForJointStrike = true;
		}
	}

	public override void OnFinish()
	{
		if (!isFinish)
		{
			isFinish = true;
			FinishJointStrike(cancelled: false);
		}
		base.OnFinish();
	}

	private void FinishJointStrike(bool cancelled)
	{
		if (monsterEntity.IsValid())
		{
			monsterEntity.GetEntity<MonsterEntity>().data.IsJointStrikeSkillLocked = false;
		}
		AliveEntity aliveEntity = heroEntity?.GetEntity<AliveEntity>();
		if (aliveEntity != null && aliveEntity.data.fluentBehaviorType == EFluentBehaviorType.JointStrikeSkill)
		{
			aliveEntity.data.SetFluentBehaviorType(EFluentBehaviorType.None);
		}
		PetEntity petEntity = this.petEntity?.GetEntity<PetEntity>();
		if (petEntity != null && petEntity.data.fluentBehaviorType == EFluentBehaviorType.JointStrikeSkill)
		{
			petEntity.data.SetFluentBehaviorType(EFluentBehaviorType.None);
		}
		if (cancelled)
		{
			if (aliveEntity != null && aliveEntity.isAlive)
			{
				Fsm state = aliveEntity.state;
				if (state != null && state.currentFsmStateType == EFsmStateType.JointStrikeSkill)
				{
					aliveEntity.state.ChangeState(EFsmStateType.Idle);
				}
			}
			if (petEntity != null && petEntity.isAlive)
			{
				Fsm state2 = petEntity.state;
				if (state2 != null && state2.currentFsmStateType == EFsmStateType.JointStrikeSkill)
				{
					petEntity.state.ChangeState(EFsmStateType.Idle);
				}
			}
		}
		if (petEntity != null && petEntity.isAlive)
		{
			using PetStayBehaviorArg petStayBehaviorArg = ClassManager.Get<PetStayBehaviorArg>();
			petStayBehaviorArg.lastIsPresent = lastIsStay;
			petStayBehaviorArg.behaviorType = EFluentBehaviorType.JointStrikeSkill;
			petEntity.Transmit(ETransmitType.PetJointStrikeFinish, petStayBehaviorArg);
		}
		if (pausedForJointStrike)
		{
			pausedForJointStrike = false;
			AzurWorld.WorldElapseMgr.CommonJointStrike(strike: false, ETimePauseTypeFlag.UIComp);
			if (petEntity != null && petEntity.isAlive)
			{
				petEntity.data.SetIsManualStopBT(isStop: false);
			}
			ServiceProxy.Instance.Get<SkillService>().SendCombineAttackEnd(heroUUId, monsterUUId);
		}
	}

	public override void OnReset()
	{
		base.OnReset();
		if (!isFinish)
		{
			isFinish = true;
			FinishJointStrike(cancelled: true);
		}
		lastIsStay = true;
		heroEntity = null;
		petEntity = null;
		monsterEntity = null;
		heroUUId = 0uL;
		monsterUUId = 0uL;
		isFloatingGun = false;
	}
}
