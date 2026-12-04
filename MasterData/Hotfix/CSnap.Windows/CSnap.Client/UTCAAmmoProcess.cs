using System;
using System.Collections.Generic;
using CSnap.Core;
using CustomGamePlay;
using CustomGamePlay.MessageService;
using Entitas;
using UnityEngine;
using cfg.GamePlay;

namespace CSnap.Client;

public class UTCAAmmoProcess : IUTCAModelProcess<UTCAAmmoParam>, IUTCAModelProcessBase, IResetable, IUTCATickable
{
	public UTCAAmmoDataCollection AmmoDataCollection;

	public UTCAReloadDataCollection ReloadDataCollection;

	private UTCARoleDataCollection _roleDataCollection;

	private uint tickFrame;

	private const uint TickInteral = 10u;

	private int cacheAmmoCount = -1;

	public Action DisposeAction { get; set; }

	public UTCAController controller { get; set; }

	public List<IUTCAMonoOperator<UTCAAmmoParam>> monoOperators { get; set; }

	public UTCAAmmoParam Param { get; set; }

	public void RequestProgressDataCollection(UTCAController controller)
	{
		AmmoDataCollection = controller.RequestProgressDataCollection<UTCAAmmoDataCollection>(OnAmmoValueChange);
		ReloadDataCollection = controller.RequestProgressDataCollection<UTCAReloadDataCollection>(OnReloadValueChange);
		_roleDataCollection = controller.RequestProgressDataCollection<UTCARoleDataCollection>();
	}

	public void InitProgress()
	{
	}

	public void OnUTCAStart()
	{
		MonoSingleton<UIViewManager>.Instance.GetWorld()?.GetService<IMessageSystem>("MessageService").AddListenerCB<FRefreshButtonCD>(9011u, OnRefreshButtonCD);
		controller?.SendProcessCallBack(() =>
		{
			OnAmmoValueChange();
			TickReloadPercent();
		});
	}

	public void OnUTCAPause()
	{
		MonoSingleton<UIViewManager>.Instance.GetWorld()?.GetService<IMessageSystem>("MessageService").RemoveListenerCB<FRefreshButtonCD>(9011u, OnRefreshButtonCD);
		cacheAmmoCount = -1;
		tickFrame = 0u;
	}

	public void TickProgress()
	{
		if (tickFrame == 0)
		{
			AmmoValueChangeLogic(ignoreAmmoCache: true);
			tickFrame = 10u;
		}
		tickFrame--;
		TickReloadPercent();
	}

	public void DisposeProgress()
	{
		AmmoDataCollection = null;
		ReloadDataCollection = null;
		_roleDataCollection = null;
	}

	protected void OnRefreshButtonCD(FRefreshButtonCD info)
	{
		if (info.CdButtonType != ECdButtonType.ReloadExecuteButton)
		{
			return;
		}
		controller?.SendProcessCallBack(() =>
		{
			if (controller.TargetCrosshair != null)
			{
				controller.TargetCrosshair.CurReloadTime = info.CurrentCDTime;
				controller.TargetCrosshair.TotalReloadTime = info.MaxCDTime;
			}
		});
	}

	private void TickReloadPercent()
	{
		if (ReloadDataCollection.bIsReloading && controller.TargetCrosshair != null)
		{
			controller.TargetCrosshair.CurReloadTime += Time.deltaTime;
			if (controller.TargetCrosshair.TotalReloadTime > 0f)
			{
				Param.ReloadPercent = controller.TargetCrosshair.CurReloadTime / controller.TargetCrosshair.TotalReloadTime;
			}
			else
			{
				Param.ReloadPercent = 0f;
			}
			Param.ValueChanged = false;
			{
				foreach (IUTCAMonoOperator<UTCAAmmoParam> monoOperator in monoOperators)
				{
					monoOperator.OperateMono(Param);
				}
				return;
			}
		}
		if (controller.TargetCrosshair != null)
		{
			controller.TargetCrosshair.CurReloadTime = 0f;
		}
	}

	public void OnAmmoValueChange()
	{
		AmmoValueChangeLogic();
	}

	private void AmmoValueChangeLogic(bool ignoreAmmoCache = false)
	{
		if (AmmoDataCollection == null)
		{
			return;
		}
		UTCAWeaponBaseDataCollection weaponBaseDataCollection = AmmoDataCollection.WeaponBaseDataCollection;
		if (weaponBaseDataCollection == null || weaponBaseDataCollection.weapon == null || (!ignoreAmmoCache && AmmoDataCollection.curAmmoCount == cacheAmmoCount))
		{
			return;
		}
		BaseFireLogicConfigData weaponFireLogicValue = WeaponConfigManager.Manager.GetWeaponFireLogicValue(weaponBaseDataCollection.world, weaponBaseDataCollection.weapon, FireMode.First);
		if (weaponFireLogicValue == null)
		{
			return;
		}
		ushort finalMaxClipAmmo = WeaponUtil.GetFinalMaxClipAmmo(weaponBaseDataCollection.world, weaponBaseDataCollection.weapon, _roleDataCollection.role, weaponFireLogicValue.ClipAmmoCount);
		Param.baseMaxAmmoCount = weaponFireLogicValue.ClipAmmoCount;
		Param.curAmmoCount = AmmoDataCollection.curAmmoCount;
		Param.maxAmmoCount = finalMaxClipAmmo;
		Param.ValueChanged = true;
		foreach (IUTCAMonoOperator<UTCAAmmoParam> monoOperator in monoOperators)
		{
			monoOperator.OperateMono(Param);
		}
		cacheAmmoCount = AmmoDataCollection.curAmmoCount;
		TickReloadPercent();
	}

	public void OnReloadValueChange()
	{
		if (ReloadDataCollection == null)
		{
			return;
		}
		if (!ReloadDataCollection.bIsReloading)
		{
			if (controller.TargetCrosshair != null)
			{
				controller.TargetCrosshair.CurReloadTime = 0f;
				controller.TargetCrosshair.TotalReloadTime = 0f;
			}
			Param.ReloadPercent = 0f;
		}
		if (Param == null || monoOperators == null)
		{
			return;
		}
		Param.ValueChanged = false;
		foreach (IUTCAMonoOperator<UTCAAmmoParam> monoOperator in monoOperators)
		{
			monoOperator.OperateMono(Param);
		}
	}

	public void Reset()
	{
		DisposeProgress();
	}
}
