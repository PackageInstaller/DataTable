using System.Collections.Generic;
using CSnap.Core;

namespace CustomGamePlay;

public class WeaponFSM_Sniper : WeaponFSM
{
	public WeaponFSM_Sniper(World world)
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
		weaponLayerFSM.AddState(0, new WeaponNoneState_Base(AttachedCombatActorWeapon, AttachedWorld), "EWeaponMainStateType.WS_None");
		weaponLayerFSM.AddState(1, new WeaponTakeOutState_Base(AttachedCombatActorWeapon, AttachedWorld), "EWeaponMainStateType.WS_TakeOut");
		weaponLayerFSM.AddState(2, new WeaponActiveState_Base(AttachedCombatActorWeapon, AttachedWorld), "EWeaponMainStateType.WS_Active");
		weaponLayerFSM.AddState(3, new WeaponEnterHipFireState_Base(AttachedCombatActorWeapon, AttachedWorld), "EWeaponMainStateType.WS_EnterHipFire");
		weaponLayerFSM.AddState(4, new WeaponChargingState_Base(AttachedCombatActorWeapon, AttachedWorld), "EWeaponMainStateType.WS_Charging");
		weaponLayerFSM.AddState(5, new WeaponFireState_Instant(AttachedCombatActorWeapon, AttachedWorld), "EWeaponMainStateType.WS_Fire");
		weaponLayerFSM.AddState(7, new WeaponReloadState_Sniper(AttachedCombatActorWeapon, AttachedWorld), "EWeaponMainStateType.WS_Reload");
		weaponLayerFSM.AddState(8, new WeaponInactiveState_Base(AttachedCombatActorWeapon, AttachedWorld), "EWeaponMainStateType.WS_Inactive");
		weaponLayerFSM.AddState(9, new WeaponDeadNoDropState_Base(AttachedCombatActorWeapon, AttachedWorld), "EWeaponMainStateType.WS_DeadNoDrop");
		weaponLayerFSM2.AddState(0, new WeaponAdditive_NoneState_Sniper(AttachedCombatActorWeapon, AttachedWorld), "EWeaponUpperAdditiveStateType.WS_None");
		weaponLayerFSM2.AddState(1, new WeaponAimState_Sniper(AttachedCombatActorWeapon, AttachedWorld), "EWeaponUpperAdditiveStateType.Aim");
		if (WeaponEntity.IsAutonomousEntity(AttachedWorld))
		{
			GetLayerFsm(0)?.SetStartState(0);
			GetLayerFsm(1)?.SetStartState(0);
		}
	}
}
