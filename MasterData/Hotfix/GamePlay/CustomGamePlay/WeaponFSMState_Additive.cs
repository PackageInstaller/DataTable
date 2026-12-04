using CSnap.Core;
using CSnap.Math;
using cfg.GamePlay;

namespace CustomGamePlay;

internal class WeaponFSMState_Additive : WeaponFSMState_Base
{
	protected const uint ClientSyncFrame = 30u;

	protected override bool NeedResetCurrentStateElapseTimeAndFrameOnEnterAndExit => false;

	protected WeaponFSMState_Additive(CombatActorWeapon combatActorWeapon, World w)
		: base(combatActorWeapon, w)
	{
	}

	public override void OnLogic(float dt)
	{
		UpdateAimSpreadValue(dt);
	}

	protected void UpdateAimSpreadValue(float dt)
	{
		if (weaponFireLogicData.FireLogicData is WeaponFireLogicInstantConfigData weaponFireLogicInstantConfigData)
		{
			float target = UpdateSpreadAimTargetValue(weaponFireLogicInstantConfigData);
			currentFireLogicComp.m_AimSpreadValue = MathExtendUtils.FInterpConstantTo(currentFireLogicComp.m_AimSpreadValue, target, dt, math.abs(weaponFireLogicInstantConfigData.SpreadAim) * 5f);
		}
	}

	protected float UpdateSpreadAimTargetValue(WeaponFireLogicInstantConfigData fireLogicInstant)
	{
		switch ((EWeaponUpperAdditiveStateType)name)
		{
		case EWeaponUpperAdditiveStateType.None:
		case EWeaponUpperAdditiveStateType.ZoomingRecover:
			return 0f;
		case EWeaponUpperAdditiveStateType.Aim:
		case EWeaponUpperAdditiveStateType.Zooming:
		case EWeaponUpperAdditiveStateType.AdsActive:
			return fireLogicInstant.SpreadAim;
		default:
			return 0f;
		}
	}
}
