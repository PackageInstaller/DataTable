#define LOG_WARNING
using CSnap.Core;
using CSnap.HFSM;
using cfg.GamePlay;

namespace CustomGamePlay;

internal class WeaponZoomingState_Scope : WeaponFSMState_Additive
{
	public WeaponZoomingState_Scope(CombatActorWeapon combatActorWeapon, World w)
		: base(combatActorWeapon, w)
	{
	}

	protected override void SetFSMTransition()
	{
		if (IsAutonomousEntity())
		{
			weaponFsmComp.FSMInstance.GetLayerFsm(EWeaponLayer.UpperAdditiveLayer).AddTransition(new Transition<byte>(2, 4, (Transition<byte> t) => !attachedCombatActorWeapon.IsAiming || attachedCombatActorWeapon.IsDashingMove || attachedCombatActorWeapon.IsGallopInput));
		}
	}

	public override void OnEnter()
	{
		base.OnEnter();
		attachedCombatActorWeapon.StartIsJustAfterAds();
		WeaponScopeLocalComponent component = attachedEntity.GetComponent<WeaponScopeLocalComponent, Game>();
		WeaponPersistenceConfigInstantSniperData weaponPersistenceConfigData = WeaponConfigManager.Manager.GetWeaponPersistenceConfigData<WeaponPersistenceConfigInstantSniperData>(attachedWorld, WeaponId);
		component.ZoomInFovSpeed = weaponPersistenceConfigData.ZoomInFOVRate;
		component.OriginFov = WeaponStateUtil.GetWorldCameraFov(attachedWorld, OwnerRoleEntity);
		component.TargetFov = WeaponFireUtil.GetScopeFOV(attachedWorld, attachedEntity, EScopeMode.Scope1X);
		attachedWorld.IsRunningClient();
		attachedCombatActorWeapon.TrySetWeaponBattleState(EWeaponBattleState.GunRaise);
		PlayEnterZoomSound_1P();
	}

	public override void OnLogic(float dt)
	{
		base.OnLogic(dt);
		if (IsAutonomousEntity())
		{
			ElapseMainState(dt);
			WeaponScopeLocalComponent component = attachedEntity.GetComponent<WeaponScopeLocalComponent, Game>();
			component.IsZoomFinished = WeaponFireUtil.OnSniperScopeClosingToFOV(ref component.OriginFov, component.TargetFov, component.ZoomInFovSpeed, dt);
			if (component.IsZoomFinished)
			{
				WeaponGotoStateType(EWeaponUpperAdditiveStateType.AdsActive);
				component.IsZoomFinished = false;
				WeaponStateUtil.SetWorldCameraFov_Client(OwnerRoleEntity, component.TargetFov);
			}
		}
	}

	public override void OnExit()
	{
		base.OnExit();
		attachedCombatActorWeapon.TrySetWeaponBattleState(EWeaponBattleState.GunNotRaise);
	}

	private void PlayEnterZoomSound_1P()
	{
		if (!attachedWorld.IsRunningClient() || !IsAutonomousEntity())
		{
			return;
		}
		if (OwnerRoleEntity == null)
		{
			Log.Warning($"[PlayEnterZoomSound_1P] weapon={attachedEntity?.ID} OwnerEntity == null");
			return;
		}
		WeaponPersistenceConfigComponentData weaponPersistenceConfigData = WeaponConfigManager.Manager.GetWeaponPersistenceConfigData(attachedWorld, attachedEntity);
		if (weaponPersistenceConfigData == null)
		{
			Log.Warning($"[PlayEnterZoomSound_1P] weapon={attachedEntity?.ID} owner={OwnerRoleEntity?.ID} wpConfigData == null");
			return;
		}
		string zoomingSound1P = weaponPersistenceConfigData.ZoomingSound1P;
		AudioUtil.PostWeaponNormalEvent(attachedWorld, OwnerRoleEntity.ID, zoomingSound1P);
	}
}
