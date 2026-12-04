#define LOG_WARNING
using CSnap.Core;
using CSnap.HFSM;
using cfg.GamePlay;

namespace CustomGamePlay;

internal class WeaponZoomRecoverState_Scope : WeaponFSMState_Additive
{
	public WeaponZoomRecoverState_Scope(CombatActorWeapon combatActorWeapon, World w)
		: base(combatActorWeapon, w)
	{
	}

	protected override void SetFSMTransition()
	{
		if (IsAutonomousEntity())
		{
			weaponFsmComp.FSMInstance.GetLayerFsm(EWeaponLayer.UpperAdditiveLayer).AddTransition(new Transition<byte>(4, 2, (Transition<byte> t) => attachedCombatActorWeapon.IsAiming && !attachedCombatActorWeapon.IsDashingMove && !attachedCombatActorWeapon.IsGallopInput && !WeaponStateUtil.GetWeaponIsReloadState(attachedEntity)));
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
		WeaponScopeLocalComponent weaponScopeLocalComponent = attachedEntity?.GetComponent<WeaponScopeLocalComponent, Game>();
		if (weaponScopeLocalComponent != null)
		{
			weaponScopeLocalComponent.IsZoomRecoverEntered = false;
		}
		WeaponPersistenceConfigInstantSniperData weaponPersistenceConfigData = WeaponConfigManager.Manager.GetWeaponPersistenceConfigData<WeaponPersistenceConfigInstantSniperData>(attachedWorld, WeaponId);
		weaponScopeLocalComponent.ZoomOutFovSpeed = weaponPersistenceConfigData.ZoomOutFOVRate;
		weaponScopeLocalComponent.OriginFov = WeaponStateUtil.GetWorldCameraFov(attachedWorld, OwnerRoleEntity);
		attachedWorld.IsRunningClient();
		attachedCombatActorWeapon.TrySetWeaponBattleState(EWeaponBattleState.GunNotRaise);
		PlayExitZoomSound_1P();
	}

	public override void OnLogic(float dt)
	{
		base.OnLogic(dt);
		WeaponScopeLocalComponent component = attachedEntity.GetComponent<WeaponScopeLocalComponent, Game>();
		if (IsAutonomousEntity())
		{
			ElapseMainState(dt);
			attachedWorld.IsRunningClient();
			float scopeFOV = WeaponFireUtil.GetScopeFOV(attachedWorld, attachedEntity, EScopeMode.ScopeDefault);
			component.IsZoomFinished = WeaponFireUtil.OnSniperScopeClosingToFOV(ref component.OriginFov, scopeFOV, component.ZoomOutFovSpeed, dt);
			if (component.IsZoomFinished && component.IsZoomRecoverEntered)
			{
				float scopeFOV2 = WeaponFireUtil.GetScopeFOV(attachedWorld, attachedEntity, EScopeMode.ScopeDefault);
				WeaponStateUtil.SetWorldCameraFov_Client(OwnerRoleEntity, scopeFOV2);
				WeaponGotoStateType(EWeaponUpperAdditiveStateType.None);
				component.IsZoomFinished = false;
				component.IsZoomRecoverEntered = false;
				return;
			}
		}
		component.IsZoomRecoverEntered = true;
	}

	public override void OnExit()
	{
		base.OnExit();
	}

	private void PlayExitZoomSound_1P()
	{
		if (!attachedWorld.IsRunningClient() || !IsAutonomousEntity())
		{
			return;
		}
		if (OwnerRoleEntity == null)
		{
			Log.Warning($"[PlayExitZoomSound_1P] weapon={attachedEntity?.ID} OwnerEntity == null");
			return;
		}
		WeaponPersistenceConfigComponentData weaponPersistenceConfigData = WeaponConfigManager.Manager.GetWeaponPersistenceConfigData(attachedWorld, attachedEntity);
		if (weaponPersistenceConfigData == null)
		{
			Log.Warning($"[PlayExitZoomSound_1P] weapon={attachedEntity?.ID} owner={OwnerRoleEntity?.ID} wpConfigData == null");
			return;
		}
		string zoomRecoverSound1P = weaponPersistenceConfigData.ZoomRecoverSound1P;
		AudioUtil.PostWeaponNormalEvent(attachedWorld, OwnerRoleEntity.ID, zoomRecoverSound1P);
	}
}
