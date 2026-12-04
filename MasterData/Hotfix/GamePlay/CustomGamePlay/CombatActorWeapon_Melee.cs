using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class CombatActorWeapon_Melee : CombatActorWeapon
{
	public CombatActorWeapon_Melee(World pWorld, Entity wpEntity)
		: base(pWorld, wpEntity)
	{
		FSMComponent component = wpEntity.GetComponent<FSMComponent>();
		if (component != null)
		{
			component.CustomFSM = new WeaponLayerFSM();
			component.CustomFSM.EnableLog(CustomFSMCfg.EnableFSMLOG, wpEntity.ID);
			component.CustomFSM.AddState(0, new WeaponNoneState_Base(this, pWorld), "EWeaponMainStateType.WS_None");
			component.CustomFSM.AddState(1, new WeaponTakeOutState_Base(this, pWorld), "EWeaponMainStateType.WS_TakeOut");
			component.CustomFSM.AddState(2, new WeaponActiveState_Base(this, pWorld), "EWeaponMainStateType.WS_Active");
			component.CustomFSM.AddState(5, new WeaponFireState_Base(this, pWorld), "EWeaponMainStateType.WS_Fire");
			component.CustomFSM.AddState(6, new WeaponDashingMoveState_Base(this, pWorld), "EWeaponMainStateType.WS_DashingMove");
			component.CustomFSM.AddState(7, new WeaponReloadState_Base(this, pWorld), "EWeaponMainStateType.WS_Reload");
			component.CustomFSM.AddState(8, new WeaponInactiveState_Base(this, pWorld), "EWeaponMainStateType.WS_Inactive,");
			component.CustomFSM.AddState(9, new WeaponDeadNoDropState_Base(this, pWorld), "EWeaponMainStateType.WS_DeadNoDrop");
			if (IsAutonomousEntity())
			{
				component.CurrentState = 1;
			}
		}
	}
}
