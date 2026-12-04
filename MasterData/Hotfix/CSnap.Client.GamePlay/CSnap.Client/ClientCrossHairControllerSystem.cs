using CSnap.Core;
using CustomGamePlay;
using Entitas;
using cfg.GamePlay;

namespace CSnap.Client;

public class ClientCrossHairControllerSystem : SystemBase, IExecuteSystem, ISystem, ICleanupSystem
{
	private string oldCrossHair = "";

	private string curCrossHair = "";

	private EWeaponUpperAdditiveStateType oldWeaponStateType;

	private EWeaponUpperAdditiveStateType curWeaponStateType;

	protected override uint ExecuteFrameInterval => GameExportDefine.ExecuteFrameIntervalArray[(int)GameExportDefine.CurrentQuality];

	public void Execute()
	{
		Entity entity = PawnUtil.LocalRoleEntity(GetWorld());
		if (entity != null)
		{
			GetWeaponAndState(GetWorld(), entity);
			ShowCurCrossHair();
		}
	}

	private void ShowCurCrossHair()
	{
		if (curCrossHair != oldCrossHair)
		{
			if (!string.IsNullOrEmpty(oldCrossHair))
			{
				MonoSingleton<UIViewManager>.Instance.CloseScreen(oldCrossHair);
			}
			if (!string.IsNullOrEmpty(curCrossHair) && !MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen(curCrossHair))
			{
				MonoSingleton<UIViewManager>.Instance.OpenScreen(curCrossHair);
			}
			oldCrossHair = curCrossHair;
			oldWeaponStateType = curWeaponStateType;
		}
	}

	private void GetWeaponAndState(World world, Entity localRoleEntity)
	{
		curWeaponStateType = PawnUtil.GetCurrentPlayerWeaponAdditiveStateType(world);
		Entity currentWeaponEntity = PawnUtil.GetCurrentWeaponEntity(localRoleEntity, world);
		if (currentWeaponEntity == null)
		{
			return;
		}
		WeaponFireLogicInstantConfigData weaponFireLogicValue = WeaponConfigManager.Manager.GetWeaponFireLogicValue<WeaponFireLogicInstantConfigData>(world, currentWeaponEntity, FireMode.First);
		if (weaponFireLogicValue != null)
		{
			curCrossHair = ((BaseFireLogicConfigData)weaponFireLogicValue).CrosshairStateName.get_Item((int)curWeaponStateType).CrossHairStateName;
			if (curWeaponStateType == EWeaponUpperAdditiveStateType.Aim && string.IsNullOrEmpty(curCrossHair) && ((BaseFireLogicConfigData)weaponFireLogicValue).CrosshairStateName.ContainsKey(0))
			{
				curCrossHair = ((BaseFireLogicConfigData)weaponFireLogicValue).CrosshairStateName.get_Item(0).CrossHairStateName;
			}
		}
	}

	public void Cleanup()
	{
		if (!string.IsNullOrEmpty(curCrossHair) && MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen(curCrossHair))
		{
			MonoSingleton<UIViewManager>.Instance.CloseScreen(curCrossHair);
		}
		if (!string.IsNullOrEmpty(oldCrossHair) && MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen(oldCrossHair))
		{
			MonoSingleton<UIViewManager>.Instance.CloseScreen(curCrossHair);
		}
	}
}
