#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using CustomGamePlay;
using Entitas;
using cfg.GamePlay;

namespace CSnap.Client;

public class CrossHairShowLogicController
{
	public enum CrossHairType
	{
		Normal,
		SmartAim,
		SkillDominate
	}

	private string curCrossHair = "";

	private EWeaponUpperAdditiveStateType curWeaponStateType;

	private CrossHairStateData curCrossHairStateData;

	private World world;

	private Dictionary<string, IUIAnimationController> animationController = new Dictionary<string, IUIAnimationController>();

	private static readonly Dictionary<EWeaponUpperAdditiveStateType, int> StateToIndex = new Dictionary<EWeaponUpperAdditiveStateType, int>
	{
		{
			EWeaponUpperAdditiveStateType.None,
			0
		},
		{
			EWeaponUpperAdditiveStateType.Aim,
			1
		},
		{
			EWeaponUpperAdditiveStateType.AdsActive,
			2
		},
		{
			EWeaponUpperAdditiveStateType.Zooming,
			2
		},
		{
			EWeaponUpperAdditiveStateType.ZoomingRecover,
			0
		}
	};

	public static Dictionary<EWeaponUpperAdditiveStateType, int> StateIndex => StateToIndex;

	public void Init()
	{
		world = MonoSingleton<UIViewManager>.Instance.GetWorld();
	}

	public void OnUpdate()
	{
		Entity entity = PawnUtil.LocalRoleEntity(world);
		if (entity == null)
		{
			DoDeath();
		}
		else if (PawnUtil.IsAlive(entity))
		{
			GetWeaponAndState(world, entity);
		}
		else
		{
			DoDeath();
		}
	}

	private void DoDeath()
	{
		if (!string.IsNullOrEmpty(curCrossHair))
		{
			Log.Publish("[Crosshair] DoDeath curCrossHair Change to null");
			CloseCrossHair(curCrossHair);
			curCrossHair = "";
			curCrossHairStateData = null;
		}
	}

	public void Clear()
	{
		if (!string.IsNullOrEmpty(curCrossHair) && MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen(curCrossHair))
		{
			MonoSingleton<UIViewManager>.Instance.CloseScreen(curCrossHair);
		}
		animationController.Clear();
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
		if (weaponFireLogicValue == null)
		{
			return;
		}
		CrossHairStateData value2;
		if (curWeaponStateType == EWeaponUpperAdditiveStateType.SkillDominate && weaponFireLogicValue.CrossHairStateConfigData.TryGetValue(2, out var value))
		{
			if (value != null && !string.IsNullOrEmpty(value.CrossHairStateName) && curCrossHairStateData != value)
			{
				Log.Publish($"[Crosshair] curCrossHairStateData to {CrossHairType.SkillDominate}: {value?.CrossHairStateName}");
				curCrossHairStateData = value;
			}
		}
		else if (world.GetSingletonComponent<AimHelperDataComponent>().GetSmartAimActiveFinal() && weaponFireLogicValue.CrossHairStateConfigData.TryGetValue(1, out value2) && value2 != null && !string.IsNullOrEmpty(value2.CrossHairStateName))
		{
			if (curCrossHairStateData != value2)
			{
				Log.Publish($"[Crosshair] curCrossHairStateData to {CrossHairType.SmartAim}: {value2?.CrossHairStateName}");
				curCrossHairStateData = value2;
			}
		}
		else
		{
			CrossHairStateData crossHairStateData = weaponFireLogicValue.CrossHairStateConfigData.get_Item(0);
			if (curCrossHairStateData != crossHairStateData)
			{
				Log.Publish($"[Crosshair] curCrossHairStateData to {CrossHairType.SmartAim}: {crossHairStateData?.CrossHairStateName}");
				curCrossHairStateData = weaponFireLogicValue.CrossHairStateConfigData.get_Item(0);
			}
		}
		TryChangeCrossHair(curCrossHairStateData?.CrossHairStateName);
	}

	public void TryChangeCrossHair(string newCrossHair)
	{
		if (curCrossHair != newCrossHair)
		{
			Log.Publish("[Crosshair] curCrossHair Change to " + curCrossHair + "->" + newCrossHair);
			MonoSingleton<UIViewManager>.Instance.SafeCloseScreen(curCrossHair);
			MonoSingleton<UIViewManager>.Instance.SafeOpenScreen(newCrossHair);
			curCrossHair = newCrossHair;
		}
	}

	private void CloseCrossHair(string curCrossHair)
	{
		MonoSingleton<UIViewManager>.Instance.SafeCloseScreen(curCrossHair);
	}
}
