using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public static class WeaponUtility
{
	public static void ChangeEntityWeapon(this AliveEntity entity, int weaponIndex, bool show, bool hideEffect)
	{
		using WeaponActiveTransmitArgs weaponActiveTransmitArgs = ClassManager.Get<WeaponActiveTransmitArgs>();
		weaponActiveTransmitArgs.weaponIndex = weaponIndex;
		weaponActiveTransmitArgs.show = show;
		weaponActiveTransmitArgs.hideEffect = hideEffect;
		entity?.Transmit(ETransmitType.ChangeWeaponActive, weaponActiveTransmitArgs);
	}
}
