using CSnap.Core;

namespace CustomGamePlay;

internal class WeaponEnterHipFireState_Base : WeaponFSMState_Base
{
	public WeaponEnterHipFireState_Base(CombatActorWeapon combatWeapon, World w)
		: base(combatWeapon, w)
	{
	}

	public override void OnEnter()
	{
		base.OnEnter();
		attachedCombatActorWeapon.TrySetWeaponBattleState(EWeaponBattleState.GunRaise);
	}

	public override void OnLogic(float dt)
	{
		base.OnLogic(dt);
		float enterADSTime = weaponFireLogicData.FireLogicData.EnterADSTime;
		if (IsAutonomousEntity())
		{
			ElapseMainState(dt);
			if (attachedEntity != null && GetStateElapseTime() >= enterADSTime)
			{
				WeaponGotoStateType(EWeaponMainStateType.WS_Fire);
			}
		}
		else if (OwnerRoleEntity != null && attachedEntity != null)
		{
			ElapseMainState(dt);
		}
	}

	public override void OnExit()
	{
		base.OnExit();
		attachedCombatActorWeapon.TrySetWeaponBattleState(EWeaponBattleState.GunNotRaise);
	}
}
