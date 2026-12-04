using CSnap.Core;
using CustomGamePlay;
using Entitas;

namespace CSnap.Client;

public class UTCAEnergyBuffColorOperator : IUTCAMonoOperator<UTCAEnergyBuffParam>, IUTCAMonoOperatorBase, IResetable, IUTCARequestData, IUTCATickable
{
	public UTCAEnergyTextColorConfig Config;

	private UTCAAmmoDataCollection _ammoDataCollection;

	private UTCARoleDataCollection _roleDataCollection;

	public void RequestProgressDataCollection(UTCAController controller)
	{
		_ammoDataCollection = controller.RequestProgressDataCollection<UTCAAmmoDataCollection>();
		_roleDataCollection = controller.RequestProgressDataCollection<UTCARoleDataCollection>();
	}

	public void Init()
	{
	}

	public void OperateMono(UTCAEnergyBuffParam param)
	{
		if (_ammoDataCollection == null || _ammoDataCollection.WeaponBaseDataCollection == null || _ammoDataCollection.WeaponBaseDataCollection.fireLogic == null)
		{
			return;
		}
		_ = _ammoDataCollection;
		UTCAWeaponBaseDataCollection weaponBaseDataCollection = _ammoDataCollection.WeaponBaseDataCollection;
		if (weaponBaseDataCollection == null || weaponBaseDataCollection.weapon == null)
		{
			return;
		}
		BaseCombatActorComponent component = weaponBaseDataCollection.weapon.GetComponent<BaseCombatActorComponent>();
		if (component == null || !(component.BaseCombatActor is CombatActorWeapon combatActorWeapon))
		{
			return;
		}
		WeaponConfigManager.Manager.GetWeaponFireLogicValue(weaponBaseDataCollection.world, weaponBaseDataCollection.weapon, weaponBaseDataCollection.fireLogic.m_FireMode);
		WeaponAdditionEnergyBuffComponent weaponAdditionEnergyBuffComponent = combatActorWeapon.GetWeaponAdditionEnergyBuffComponent();
		if (weaponAdditionEnergyBuffComponent != null)
		{
			if (weaponAdditionEnergyBuffComponent.CurrentEnergyBuffPoint >= 1f)
			{
				Config.SafeSetColor(isEnergy: true);
			}
			else
			{
				Config.SafeSetColor(isEnergy: false);
			}
		}
	}

	public void TickProgress()
	{
	}

	public void Dispose()
	{
		_ammoDataCollection = null;
		_roleDataCollection = null;
	}

	public void Reset()
	{
	}
}
