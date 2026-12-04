using System.Collections.Generic;
using CSnap.Core;

namespace CustomGamePlay;

public class WeaponFSM_Scope : WeaponFSM
{
	public WeaponFSM_Scope(World world)
		: base(world)
	{
	}

	protected override void InitializeAllStates()
	{
		WeaponLayerFSM weaponLayerFSM = new WeaponLayerFSM();
		weaponLayerFSM.EnableLog(CustomFSMCfg.EnableFSMLOG, WeaponEntity.ID);
		WeaponLayerFSM weaponLayerFSM2 = new WeaponLayerFSM();
		weaponLayerFSM2.EnableLog(CustomFSMCfg.EnableFSMLOG, WeaponEntity.ID);
		List<WeaponLayerFSM> layerFSMList = new List<WeaponLayerFSM> { weaponLayerFSM, weaponLayerFSM2 };
		SetLayerFSMList(layerFSMList);
		weaponLayerFSM.AddState(0, new WeaponNoneState_Base(AttachedCombatActorWeapon, AttachedWorld));
		weaponLayerFSM.AddState(1, new WeaponTakeOutState_Base(AttachedCombatActorWeapon, AttachedWorld));
		weaponLayerFSM.AddState(2, new WeaponActiveState_Scope(AttachedCombatActorWeapon, AttachedWorld));
		weaponLayerFSM.AddState(3, new WeaponEnterHipFireState_Base(AttachedCombatActorWeapon, AttachedWorld));
		weaponLayerFSM.AddState(4, new WeaponChargingState_Base(AttachedCombatActorWeapon, AttachedWorld));
		weaponLayerFSM.AddState(5, new WeaponFireState_Scope(AttachedCombatActorWeapon, AttachedWorld));
		weaponLayerFSM.AddState(7, new WeaponReloadState_Sniper(AttachedCombatActorWeapon, AttachedWorld));
		weaponLayerFSM.AddState(8, new WeaponInactiveState_Base(AttachedCombatActorWeapon, AttachedWorld));
		weaponLayerFSM.AddState(9, new WeaponDeadNoDropState_Base(AttachedCombatActorWeapon, AttachedWorld));
		weaponLayerFSM2.AddState(0, new WeaponAdditive_NoneState_Scope(AttachedCombatActorWeapon, AttachedWorld));
		weaponLayerFSM2.AddState(2, new WeaponZoomingState_Scope(AttachedCombatActorWeapon, AttachedWorld));
		weaponLayerFSM2.AddState(3, new WeaponAdsActiveState_Scope(AttachedCombatActorWeapon, AttachedWorld));
		weaponLayerFSM2.AddState(4, new WeaponZoomRecoverState_Scope(AttachedCombatActorWeapon, AttachedWorld));
		if (WeaponEntity.IsAutonomousEntity(AttachedWorld))
		{
			GetLayerFsm(0)?.SetStartState(0);
			GetLayerFsm(1)?.SetStartState(0);
		}
	}
}
