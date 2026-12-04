using CSnap.Core;
using CSnap.Math;
using Entitas;

namespace CustomGamePlay;

public class WeaponStateUtil
{
	public static bool AmmoColdTimeCanFire(World world, Entity ownerEntity, Entity wpEntity)
	{
		if (WeaponFireUtil.AmmoCanFire(ownerEntity, wpEntity, WeaponFireUtil.GetWeaponCurrentFireLogic(wpEntity), world))
		{
			return ColdTimeCanFire(world, wpEntity);
		}
		return false;
	}

	private static bool ColdTimeCanFire(World world, Entity wpEntity)
	{
		if (math.abs(WeaponFireUtil.CalculateWeaponColdTime(wpEntity, world)) > 0.0001f)
		{
			return false;
		}
		return true;
	}

	public static EWeaponMainStateType GetWeaponBaseState(Entity weaponEntity)
	{
		if (weaponEntity != null)
		{
			return (EWeaponMainStateType)(weaponEntity.GetComponent<WeaponFSMComponent, Game>()?.CurrentBaseState ?? 0);
		}
		return EWeaponMainStateType.WS_None;
	}

	public static EWeaponMainStateType GetWeaponFsmBaseStateType(Entity weaponEntity)
	{
		return (EWeaponMainStateType)(GetWeaponActiveBaseState(weaponEntity)?.name ?? 0);
	}

	public static WeaponFSMState_Base GetWeaponActiveBaseState(Entity weaponEntity)
	{
		if (weaponEntity == null)
		{
			return null;
		}
		return GetWeaponActiveBaseState(weaponEntity.Get<WeaponFSMComponent, Game>());
	}

	public static WeaponFSMState_Base GetWeaponActiveBaseState(WeaponFSMComponent weaponFsmComponent)
	{
		if (weaponFsmComponent == null)
		{
			return null;
		}
		return weaponFsmComponent.FSMInstance.GetLayerFsm(EWeaponLayer.BaseLayer).ActiveState as WeaponFSMState_Base;
	}

	public static bool GetWeaponIsRaiseGun(Entity weaponEntity)
	{
		if (weaponEntity == null)
		{
			return false;
		}
		if (!(weaponEntity.GetComponent<BaseCombatActorComponent, Game>()?.BaseCombatActor is CombatActorWeapon combatActorWeapon))
		{
			return false;
		}
		return combatActorWeapon.GetWeaponBattleState() == EWeaponBattleState.GunRaise;
	}

	public static bool WeaponStateIsRaisingGun(Entity weaponEntity)
	{
		EWeaponMainStateType weaponBaseState = GetWeaponBaseState(weaponEntity);
		if (!GetWeaponIsInGeneralAdsOrAimState(weaponEntity) && weaponBaseState != EWeaponMainStateType.WS_Fire && weaponBaseState != EWeaponMainStateType.WS_EnterHipFire && weaponBaseState != EWeaponMainStateType.WS_Charging)
		{
			return weaponBaseState == EWeaponMainStateType.WS_Reload;
		}
		return true;
	}

	public static bool GetWeaponIsFireState(Entity weaponEntity)
	{
		return GetWeaponBaseState(weaponEntity) == EWeaponMainStateType.WS_Fire;
	}

	public static bool GetWeaponIsReloadState(Entity weaponEntity, bool fromFsm = false)
	{
		return (fromFsm ? GetWeaponFsmBaseStateType(weaponEntity) : GetWeaponBaseState(weaponEntity)) == EWeaponMainStateType.WS_Reload;
	}

	public static bool GetWeaponIsShotGunReloadState(Entity weaponEntity)
	{
		if (weaponEntity.GetComponent<WeaponShotGunStateComponent, Game>() == null)
		{
			return false;
		}
		return GetWeaponIsReloadState(weaponEntity);
	}

	public static bool GetWeaponIsSniperGunReloadState(Entity weaponEntity)
	{
		WeaponFSMComponent component = weaponEntity.GetComponent<WeaponFSMComponent, Game>();
		if (component == null)
		{
			return false;
		}
		if (component.FSMInstance is WeaponFSM_Sniper)
		{
			return GetWeaponIsReloadState(weaponEntity);
		}
		return false;
	}

	public static EShotGunReloadState GetWeaponShotGunReloadState(Entity weaponEntity)
	{
		return weaponEntity.GetComponent<WeaponShotGunStateComponent, Game>()?.ShotGunReloadState ?? EShotGunReloadState.None;
	}

	public static ESniperReloadState GetWeaponSniperGunReloadState(Entity weaponEntity)
	{
		return weaponEntity.GetComponent<WeaponSniperStateComponent, Game>()?.SniperReloadState ?? ESniperReloadState.None;
	}

	public static bool GetThisReloadIsEmptyReload(Entity weaponEntity)
	{
		return weaponEntity.GetComponent<WeaponFireStateLocalComponent, Game>().IsEmptyReload;
	}

	public static bool GetWeaponIsAimState(Entity weaponEntity)
	{
		if (weaponEntity == null)
		{
			return false;
		}
		WeaponFSMComponent component = weaponEntity.GetComponent<WeaponFSMComponent, Game>();
		if (component == null)
		{
			return false;
		}
		return component.CurrentUpperAdditiveState == 1;
	}

	public static bool GetWeaponIsZoomingState(Entity weaponEntity)
	{
		return GetWeaponUpperAdditiveState(weaponEntity) == EWeaponUpperAdditiveStateType.Zooming;
	}

	public static bool GetWeaponIsZoomRecoverState(Entity weaponEntity)
	{
		return GetWeaponUpperAdditiveState(weaponEntity) == EWeaponUpperAdditiveStateType.ZoomingRecover;
	}

	public static bool GetWeaponIsAdsActiveState(Entity weaponEntity)
	{
		return GetWeaponUpperAdditiveState(weaponEntity) == EWeaponUpperAdditiveStateType.AdsActive;
	}

	public static bool GetWeaponIsNoneAimAdsState(Entity weaponEntity)
	{
		return GetWeaponUpperAdditiveState(weaponEntity) == EWeaponUpperAdditiveStateType.None;
	}

	public static bool GetWeaponIsHipFireState(Entity weaponEntity)
	{
		if (!GetWeaponIsRaiseGun(weaponEntity))
		{
			return false;
		}
		return !GetWeaponIsInGeneralAdsOrAimState(weaponEntity);
	}

	public static bool GetWeaponIsInGeneralAdsState(Entity weaponEntity)
	{
		return GetWeaponIsInGeneralAdsState(GetWeaponUpperAdditiveState(weaponEntity));
	}

	public static bool GetWeaponIsInGeneralAdsState(EWeaponUpperAdditiveStateType upperAdditiveState)
	{
		if (upperAdditiveState != EWeaponUpperAdditiveStateType.AdsActive)
		{
			return upperAdditiveState == EWeaponUpperAdditiveStateType.Zooming;
		}
		return true;
	}

	public static bool GetWeaponIsInGeneralAdsOrAimState(Entity weaponEntity)
	{
		EWeaponUpperAdditiveStateType weaponUpperAdditiveState = GetWeaponUpperAdditiveState(weaponEntity);
		if (weaponUpperAdditiveState != EWeaponUpperAdditiveStateType.AdsActive && weaponUpperAdditiveState != EWeaponUpperAdditiveStateType.Zooming)
		{
			return weaponUpperAdditiveState == EWeaponUpperAdditiveStateType.Aim;
		}
		return true;
	}

	public static EWeaponUpperAdditiveStateType GetWeaponUpperAdditiveState(Entity weaponEntity)
	{
		if (weaponEntity != null)
		{
			WeaponFSMComponent component = weaponEntity.GetComponent<WeaponFSMComponent, Game>();
			if (component != null)
			{
				return (EWeaponUpperAdditiveStateType)component.CurrentUpperAdditiveState;
			}
		}
		return EWeaponUpperAdditiveStateType.None;
	}

	public static bool GetIsOverheatState(Entity weaponEntity)
	{
		BaseCombatActorComponent baseCombatActorComponent = weaponEntity?.GetComponent<BaseCombatActorComponent, Game>();
		if (baseCombatActorComponent == null)
		{
			return false;
		}
		if (!(baseCombatActorComponent.BaseCombatActor is CombatActorWeapon combatActorWeapon))
		{
			return false;
		}
		WeaponAdditionOverheatComponent weaponAdditionOverheatComponent = combatActorWeapon.GetWeaponAdditionOverheatComponent();
		if (weaponAdditionOverheatComponent == null)
		{
			return false;
		}
		return weaponAdditionOverheatComponent.OverheatState == EOverheatState.CompletelyOverheat;
	}

	public static float GetWorldCameraFov(World world, Entity ownerEntity)
	{
		if (ownerEntity == null)
		{
			return 45f;
		}
		return (ownerEntity?.GetComponent<CameraControllerComponent, Game>())?.WorldCameraFoV ?? 45f;
	}

	public static void SetWorldCameraFov_Client(Entity ownerEntity, float fov)
	{
		if (ownerEntity != null && !(fov < 0f) && !(fov > 200f))
		{
			CameraControllerComponent component = ownerEntity.GetComponent<CameraControllerComponent, Game>();
			if (component != null)
			{
				component.WorldCameraFoV = fov;
			}
		}
	}
}
