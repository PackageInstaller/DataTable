using System;
using System.Collections.Generic;
using CSnap.Core;
using CustomGamePlay;
using Entitas;

namespace CSnap.Client;

public class UTCAChargeProcess : IUTCAModelProcess<UTCAChargeParam>, IUTCAModelProcessBase, IResetable, IUTCATickable
{
	public UTCAWeaponBaseDataCollection wpDataCollection;

	public UTCARoleDataCollection rlDataCollection;

	private int frameCount;

	public Action DisposeAction { get; set; }

	public UTCAController controller { get; set; }

	public List<IUTCAMonoOperator<UTCAChargeParam>> monoOperators { get; set; }

	public UTCAChargeParam Param { get; set; }

	public void RequestProgressDataCollection(UTCAController controller)
	{
		wpDataCollection = controller.RequestProgressDataCollection<UTCAWeaponBaseDataCollection>();
		rlDataCollection = controller.RequestProgressDataCollection<UTCARoleDataCollection>();
	}

	public void InitProgress()
	{
	}

	public void OnUTCAStart()
	{
		Param.IsShow = true;
		Param.IsPause = false;
		foreach (IUTCAMonoOperator<UTCAChargeParam> monoOperator in monoOperators)
		{
			monoOperator.OperateMono(Param);
		}
	}

	public void TickProgress()
	{
		frameCount++;
		if (frameCount < 2 || wpDataCollection == null || wpDataCollection.world == null || wpDataCollection.weapon == null || wpDataCollection.fireLogic == null)
		{
			return;
		}
		bool isShow = WeaponFireTypeUtil.IsChargingWeapon(wpDataCollection.world, wpDataCollection.weapon);
		uint weaponId = WeaponUtil.GetWeaponId(wpDataCollection.weapon);
		_ = WeaponConfigManager.Manager.GetWeaponFireLogicData(wpDataCollection.world, weaponId, wpDataCollection.fireLogic.m_FireMode).FireLogicData;
		BaseCombatActorComponent component = wpDataCollection.weapon.GetComponent<BaseCombatActorComponent>();
		if (component == null || !(component.BaseCombatActor is CombatActorWeapon combatActorWeapon))
		{
			return;
		}
		WeaponAdditionChargeComponent weaponAdditionChargeComponent = combatActorWeapon.GetWeaponAdditionChargeComponent();
		if (weaponAdditionChargeComponent != null)
		{
			Param.Value = weaponAdditionChargeComponent.CurrentChargeDamageMultiplierPoint;
			Param.MaxValue = weaponAdditionChargeComponent.EnergyPointsTotalAmount;
			Param.MinValue = weaponAdditionChargeComponent.MinChargeDamageMultiplierPoint;
			Param.IsShow = isShow;
			Param.IsPause = false;
			foreach (IUTCAMonoOperator<UTCAChargeParam> monoOperator in monoOperators)
			{
				monoOperator.OperateMono(Param);
			}
		}
		frameCount = 0;
	}

	public void OnUTCAPause()
	{
		Param.IsPause = true;
		foreach (IUTCAMonoOperator<UTCAChargeParam> monoOperator in monoOperators)
		{
			monoOperator.OperateMono(Param);
		}
	}

	public void DisposeProgress()
	{
		wpDataCollection = null;
		rlDataCollection = null;
		frameCount = 0;
		Param.IsShow = false;
		Param.IsPause = true;
		if (monoOperators == null)
		{
			return;
		}
		foreach (IUTCAMonoOperator<UTCAChargeParam> monoOperator in monoOperators)
		{
			monoOperator.OperateMono(Param);
		}
	}

	public void Reset()
	{
		DisposeProgress();
	}
}
