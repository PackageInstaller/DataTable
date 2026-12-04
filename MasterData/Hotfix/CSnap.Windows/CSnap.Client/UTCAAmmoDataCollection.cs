using System;
using CSnap.Core;
using CustomGamePlay;
using Entitas;
using cfg.GamePlay;

namespace CSnap.Client;

public class UTCAAmmoDataCollection : IUTCADependDataCollection, IUTCADataCollection, IResetable
{
	public int curAmmoCount;

	public int maxAmmoCount;

	public UTCAWeaponBaseDataCollection WeaponBaseDataCollection;

	public UTCARoleDataCollection RoleDataCollection;

	private ClipDataComponent weaponCache;

	private ClipDataComponent.OnAmmoCountChangedDelegate _OnAmmoCountChange;

	private Entity cacheWeapon;

	public UTCAController Controller { get; set; }

	public Action OnValueUpdated { get; set; }

	public void RegisterDependencyData(UTCAController controller)
	{
		WeaponBaseDataCollection = controller.RequestDependProgressDataCollection<UTCAWeaponBaseDataCollection>(this, OnWeaponChanged);
		RoleDataCollection = controller.RequestDependProgressDataCollection<UTCARoleDataCollection>(this);
	}

	public void Init()
	{
		_OnAmmoCountChange = OnAmmoCountChange;
	}

	public void OnUTCAStart()
	{
		Entity weapon = WeaponBaseDataCollection.weapon;
		UnRegisterAmmoCountModifyEvent();
		RegisterAmmoCountModifyEvent(weapon);
		RefreshCurAmmoCountData();
	}

	public void OnUTCAPause()
	{
		curAmmoCount = 0;
		UnRegisterAmmoCountModifyEvent();
	}

	public void Dispose()
	{
		WeaponBaseDataCollection = null;
	}

	public void TickValue()
	{
		NotifyFireConsume();
	}

	public void Reset()
	{
	}

	public void NotifyFireConsume()
	{
		if (WeaponBaseDataCollection.weapon != null && WeaponStateUtil.GetWeaponBaseState(WeaponBaseDataCollection.weapon) == EWeaponMainStateType.WS_Fire)
		{
			uint weaponId = WeaponUtil.GetWeaponId(WeaponBaseDataCollection.weapon);
			uint fireIndex = WeaponUtil.GetFireIndex(WeaponBaseDataCollection.weapon);
			Signals.Get<FlowGuideWeaponAmmoConsumeListenSignal>().Dispatch(weaponId, fireIndex);
		}
	}

	protected void OnWeaponChanged()
	{
		if (WeaponBaseDataCollection != null && WeaponBaseDataCollection.weapon != null)
		{
			Entity weapon = WeaponBaseDataCollection.weapon;
			if (weapon != null)
			{
				UnRegisterAmmoCountModifyEvent();
				RegisterAmmoCountModifyEvent(weapon);
				RefreshCurAmmoCountData();
			}
		}
	}

	private void UnRegisterAmmoCountModifyEvent()
	{
		if (weaponCache != null)
		{
			ClipDataComponent clipDataComponent = weaponCache;
			clipDataComponent.OnAmmoCountChanged = (ClipDataComponent.OnAmmoCountChangedDelegate)Delegate.Remove(clipDataComponent.OnAmmoCountChanged, _OnAmmoCountChange);
			weaponCache = null;
		}
	}

	private void RegisterAmmoCountModifyEvent(Entity weaponEntity)
	{
		if (weaponEntity != null)
		{
			ClipDataComponent component = weaponEntity.GetComponent<ClipDataComponent, Game>();
			if (component != null)
			{
				component.OnAmmoCountChanged = (ClipDataComponent.OnAmmoCountChangedDelegate)Delegate.Combine(component.OnAmmoCountChanged, _OnAmmoCountChange);
				weaponCache = component;
			}
		}
	}

	protected virtual void OnAmmoCountChange(ushort oldAmmoCount, ushort newAmmoCount)
	{
		if (oldAmmoCount != newAmmoCount)
		{
			Controller?.SendDataCallBack(RefreshCurAmmoCountData);
		}
	}

	protected void RefreshCurAmmoCountData()
	{
		if (WeaponBaseDataCollection == null || WeaponBaseDataCollection.weapon == null)
		{
			curAmmoCount = 0;
		}
		else
		{
			ClipDataComponent weaponClipComponent = ExportUtil.GetWeaponClipComponent(WeaponBaseDataCollection.world, WeaponBaseDataCollection.weapon);
			if (weaponClipComponent != null)
			{
				curAmmoCount = weaponClipComponent.GetAmmoCount(FireMode.First);
				BaseFireLogicConfigData weaponFireLogicValue = WeaponConfigManager.Manager.GetWeaponFireLogicValue(WeaponBaseDataCollection.world, WeaponBaseDataCollection.weapon, WeaponBaseDataCollection.fireLogic.m_FireMode);
				if (weaponFireLogicValue != null)
				{
					maxAmmoCount = WeaponUtil.GetFinalMaxClipAmmo(WeaponBaseDataCollection.world, WeaponBaseDataCollection.weapon, RoleDataCollection.role, weaponFireLogicValue.ClipAmmoCount);
				}
			}
		}
		Controller?.SendDataCallBack(OnValueUpdated);
	}
}
