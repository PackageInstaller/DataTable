using CSnap.Core;
using CustomGamePlay;
using Entitas;
using UnityEngine.UI;

namespace CSnap.Client;

public class UTCAEnergyBuffNormalOperator : IUTCAMonoOperator<UTCAEnergyBuffParam>, IUTCAMonoOperatorBase, IResetable, IUTCARequestData
{
	public Image slider;

	private UTCAAmmoDataCollection _ammoDataCollection;

	private float CurAnimFrame;

	private float curAnimStopTime;

	public void RequestProgressDataCollection(UTCAController controller)
	{
		_ammoDataCollection = controller.RequestProgressDataCollection<UTCAAmmoDataCollection>();
	}

	public void Init()
	{
	}

	public void OperateMono(UTCAEnergyBuffParam param)
	{
		SetFillAmount();
	}

	private void SetFillAmount()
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
		if (component != null && component.BaseCombatActor is CombatActorWeapon combatActorWeapon)
		{
			WeaponConfigManager.Manager.GetWeaponFireLogicValue(weaponBaseDataCollection.world, weaponBaseDataCollection.weapon, weaponBaseDataCollection.fireLogic.m_FireMode);
			WeaponAdditionEnergyBuffComponent weaponAdditionEnergyBuffComponent = combatActorWeapon.GetWeaponAdditionEnergyBuffComponent();
			if (weaponAdditionEnergyBuffComponent != null)
			{
				slider.fillAmount = (float)(int)weaponAdditionEnergyBuffComponent.CurrentEnergyBuffPoint / weaponAdditionEnergyBuffComponent.EnergyPointsTotalAmount;
			}
		}
	}

	public void Dispose()
	{
		CurAnimFrame = 0f;
		curAnimStopTime = 0f;
		slider = null;
		_ammoDataCollection = null;
	}

	public void Reset()
	{
		slider = null;
	}
}
