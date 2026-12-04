#define LOG_PUBLISH
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class LocalPlayerTriggerAbilitySystem : PreExecuteSystemBase<Game>
{
	public override bool ExecuteInOBMode => false;

	public LocalPlayerTriggerAbilitySystem()
		: base((IMatcher)null)
	{
		m_Matcher = Matcher.AllOfTags(1);
	}

	public override void PreExecute()
	{
		World world = GetWorld();
		Entity[] entities = m_Context.GetEntities(m_Matcher);
		foreach (Entity entity in entities)
		{
			PlayerInputComponent component = entity.GetComponent<PlayerInputComponent, Game>();
			Entity currentRoleEntity = PawnUtil.GetCurrentRoleEntity(world, entity);
			if (currentRoleEntity != null && !PawnUtil.IsDead(currentRoleEntity))
			{
				Entity currentWeaponEntity = PawnUtil.GetCurrentWeaponEntity(currentRoleEntity, world);
				if (currentWeaponEntity != null)
				{
					CheckEntityPreInput(world, currentRoleEntity, component);
					CheckEntityBigSkill(world, currentRoleEntity, component);
					CheckEntityDash(world, currentRoleEntity, currentWeaponEntity, component);
					PawnUtil.CheckEntitySpecialMove(world, currentRoleEntity, currentWeaponEntity, component);
					CheckEntityEmotes(world, currentRoleEntity);
				}
			}
		}
	}

	protected bool CheckEntityPreInput(World world, Entity roleEntity, PlayerInputComponent playerInputComponent)
	{
		if (playerInputComponent.AbilityTriggerInfo.TargetEntityID != 0)
		{
			AbilityTriggerInfo abilityTriggerInfo = playerInputComponent.AbilityTriggerInfo;
			if (abilityTriggerInfo.TargetEntityID != 0 && abilityTriggerInfo.ReasonParam.HasValue)
			{
				uint targetEntityID = abilityTriggerInfo.TargetEntityID;
				EAbilitySlotType abilitySlotType = abilityTriggerInfo.ReasonParam.Value.AbilitySlotType;
				EAbilityInputAction inputAction = abilityTriggerInfo.ReasonParam.Value.InputAction;
				bool isIgnoreCd = abilityTriggerInfo.ReasonParam.Value.IsIgnoreCd;
				EAbilityActiveReason abilityActiveReason = abilityTriggerInfo.ReasonParam.Value.AbilityActiveReason;
				bool fromPreInput = true;
				if (AbilityUtils.TryTriggerAbilitySlot(world, targetEntityID, abilitySlotType, isIgnoreCd, fromPreInput, abilityActiveReason, inputAction))
				{
					playerInputComponent.AbilityTriggerInfo.Reset();
				}
			}
		}
		return true;
	}

	protected bool CheckEntityEmotes(World world, Entity roleEntity)
	{
		if (!(AbilityUtils.GetAbilitySlotAbility(world, roleEntity.ID, EAbilitySlotType.Emotes) is AbilityBase abilityBase))
		{
			return false;
		}
		SpecialMoveComponent component = roleEntity.GetComponent<SpecialMoveComponent, Game>();
		if (component == null)
		{
			return false;
		}
		if (component.EmotesTriggered == 1)
		{
			AbilityUtils.ETriggerAbilityResult eTriggerAbilityResult = AbilityUtils.TryTriggerAbilityBySlotWithParam(world, roleEntity, EAbilitySlotType.Emotes, component.EmotesIndex);
			component.EmotesTriggered = 0;
			if (eTriggerAbilityResult == AbilityUtils.ETriggerAbilityResult.Succeed)
			{
				return true;
			}
		}
		if (abilityBase.IsActivating())
		{
			if (PawnUtil.IsAbnormalState(world, roleEntity.ID) || !PawnUtil.IsAlive(roleEntity))
			{
				AbilityUtils.TryCancelAbilityBySlot(world, roleEntity.ID, roleEntity.ID, EAbilitySlotType.Emotes, isClientAsk: true);
				return false;
			}
			MovementFSMComponent component2 = roleEntity.GetComponent<MovementFSMComponent, Game>();
			if (component2 == null)
			{
				return false;
			}
			if (component2.MoveState != EMoveState.Idle)
			{
				AbilityUtils.TryCancelAbilityBySlot(world, roleEntity.ID, roleEntity.ID, EAbilitySlotType.Emotes, isClientAsk: true);
				return false;
			}
		}
		return false;
	}

	protected bool CheckEntityBigSkill(World world, Entity roleEntity, PlayerInputComponent playerInputComponent)
	{
		if (playerInputComponent == null)
		{
			return false;
		}
		if (!PawnUtil.IsAlive(roleEntity))
		{
			return false;
		}
		EAbilityInputAction bigSkillAbilityInputAction = playerInputComponent.BigSkillAbilityInputAction;
		IAbilityCore abilitySlotAbility = AbilityUtils.GetAbilitySlotAbility(world, roleEntity.ID, EAbilitySlotType.BigSkill);
		if (abilitySlotAbility == null)
		{
			return false;
		}
		if (!abilitySlotAbility.IsActivating())
		{
			if (AbilityUtils.CheckInputCanTriggerAbility_Client(world, roleEntity.ID, EAbilitySlotType.BigSkill, bigSkillAbilityInputAction))
			{
				return AbilityUtils.TryTriggerAbilitySlot(world, roleEntity.ID, EAbilitySlotType.BigSkill, isIgnoreCd: false, fromPreInput: false, EAbilityActiveReason.AbilitySlotActive, bigSkillAbilityInputAction);
			}
			return false;
		}
		AbilityUtils.TryHandleInputActionAbilitySlot_Client(world, roleEntity.ID, EAbilitySlotType.BigSkill, bigSkillAbilityInputAction);
		return true;
	}

	protected bool CheckEntityDash(World world, Entity roleEntity, Entity weaponEntity, PlayerInputComponent playerInputComponent)
	{
		SpecialMoveComponent component = roleEntity.GetComponent<SpecialMoveComponent, Game>();
		if (!playerInputComponent.IsStartDash && !component.IsLAutoDash && !component.IsRAutoDash)
		{
			return false;
		}
		bool flag = PawnUtil.IsAbnormalState(world, roleEntity.ID) || !PawnUtil.IsAlive(roleEntity);
		bool isGrounded = roleEntity.GetComponent<VelocityComponent, Game>().IsGrounded;
		if (!(AbilityUtils.GetAbilitySlotAbility(world, roleEntity.ID, EAbilitySlotType.Dash) is AbilityBase abilityBase))
		{
			return false;
		}
		if (!abilityBase.IsConfirmed() || abilityBase.GetCDModule().GetUsageCount() <= 0 || abilityBase.GetCDModule().GetPublicCDTime() > 0f)
		{
			abilityBase.IsConfirmed();
			return false;
		}
		if (roleEntity.GetComponent<BaseCombatActorComponent>()?.BaseCombatActor is CombatBasePawnActor combatBasePawnActor)
		{
			DashMoveConfig dashMoveConfig = combatBasePawnActor.GetMoveConfigByState(EMoveState.DashMove) as DashMoveConfig;
			if (dashMoveConfig != null)
			{
				if (dashMoveConfig.config.duration <= 0f)
				{
					Log.Error($"{combatBasePawnActor}位移曲线运动的持续时间为0");
					return false;
				}
				if (!flag && (dashMoveConfig.canMoveInAir || (!dashMoveConfig.canMoveInAir & isGrounded)))
				{
					return AbilityUtils.TryTriggerAbilitySlot(world, roleEntity.ID, EAbilitySlotType.Dash);
				}
			}
		}
		return false;
	}

	protected bool CheckEntityIsDoubleJump(World world, Entity pawnEntity, PlayerInputComponent playerInputComponent)
	{
		SpecialMoveComponent component = pawnEntity.GetComponent<SpecialMoveComponent, Game>();
		VelocityComponent component2 = pawnEntity.GetComponent<VelocityComponent, Game>();
		MovementFSMComponent component3 = pawnEntity.GetComponent<MovementFSMComponent, Game>();
		if (component == null || component2 == null || component3 == null)
		{
			return false;
		}
		bool isGrounded = component2.IsGrounded;
		if (component3.ContinuousJumpCoolDownTime > 0f)
		{
			component3.ContinuousJumpCoolDownTime -= DeltaTime;
		}
		if (isGrounded)
		{
			component.IsCanStartDoubleJump = false;
			return false;
		}
		if (component3.ContinuousJumpCoolDownTime <= 0f && !isGrounded)
		{
			component.IsCanStartDoubleJump = true;
		}
		if (component.IsCanStartDoubleJump && component.IsJump)
		{
			AbilityUtils.TryTriggerAbilitySlot(world, pawnEntity.ID, EAbilitySlotType.DoubleJump);
			component.IsCanStartDoubleJump = false;
			return true;
		}
		return false;
	}
}
