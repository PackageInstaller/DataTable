using CSnap.Core;
using CSnap.HFSM;
using Entitas;

namespace CustomGamePlay;

internal class WeaponAdditive_NoneState_Base : WeaponFSMState_Additive
{
	public WeaponAdditive_NoneState_Base(CombatActorWeapon combatActorActorWeapon, World w)
		: base(combatActorActorWeapon, w)
	{
	}

	protected override void SetFSMTransition()
	{
		base.SetFSMTransition();
		if (IsAutonomousEntity())
		{
			weaponFsmComp.FSMInstance.GetLayerFsm(EWeaponLayer.UpperAdditiveLayer).AddTransitionFromAny(new Transition<byte>(0, 0, (Transition<byte> t) => (OwnerRoleEntity != null && GamePlayStaticUtils.IsInStatusEffect(attachedWorld, OwnerRoleEntity.ID, EStatusEffectType.Stun)) || (OwnerRoleEntity != null && GamePlayStaticUtils.IsInStatusEffect(attachedWorld, OwnerRoleEntity.ID, EStatusEffectType.Freeze))));
			weaponFsmComp.FSMInstance.GetLayerFsm(EWeaponLayer.UpperAdditiveLayer).AddTransition(new Transition<byte>(0, 1, (Transition<byte> t) => (attachedCombatActorWeapon.IsAimingInput || attachedCombatActorWeapon.IsAiming) && !attachedCombatActorWeapon.IsDashingMove && !attachedCombatActorWeapon.IsGallopInput && !WeaponFireTypeUtil.IsIgnoreCharging(attachedWorld, attachedEntity) && (OwnerRoleEntity == null || !GamePlayStaticUtils.IsInStatusEffect(attachedWorld, OwnerRoleEntity.ID, EStatusEffectType.Stun)) && (OwnerRoleEntity == null || !GamePlayStaticUtils.IsInStatusEffect(attachedWorld, OwnerRoleEntity.ID, EStatusEffectType.Freeze))));
			weaponFsmComp.FSMInstance.GetLayerFsm(EWeaponLayer.UpperAdditiveLayer).AddTransition(new Transition<byte>(0, 5, (Transition<byte> t) => attachedCombatActorWeapon.IsSkillDominate));
		}
	}

	public override void OnEnter()
	{
		base.OnEnter();
		WeaponParamLocalComponent weaponParamLocalComponent = attachedEntity?.GetComponent<WeaponParamLocalComponent, Game>();
		if (weaponParamLocalComponent != null)
		{
			weaponParamLocalComponent.CachedScopeState = false;
		}
	}

	public override void OnExit()
	{
		base.OnExit();
	}

	public override void OnLogic(float dt)
	{
		base.OnLogic(dt);
		if (attachedWorld.CommandFrame % 30 == 0 && attachedEntity.IsAutonomousEntity(attachedWorld) && attachedWorld.IsRunningClient())
		{
			int index = ReliableEventIndex<WeaponStateNotifyReliableMsg>.Index;
			Entity ownerRoleEntity = OwnerRoleEntity;
			if (ReliableMsgManager.Alloc(index) is WeaponStateNotifyReliableMsg weaponStateNotifyReliableMsg)
			{
				weaponStateNotifyReliableMsg.RequestFrame = 0u;
				weaponStateNotifyReliableMsg.State = 0;
				weaponStateNotifyReliableMsg.WeaponLayer = EWeaponLayer.UpperAdditiveLayer;
				weaponStateNotifyReliableMsg.WeaponEntityId = attachedEntity.ID;
				weaponStateNotifyReliableMsg.OwnerRoleEntityId = ownerRoleEntity?.ID ?? 0;
				ReliableEventUtil.ClientSendReliableEvent(attachedWorld, weaponStateNotifyReliableMsg);
			}
		}
	}
}
