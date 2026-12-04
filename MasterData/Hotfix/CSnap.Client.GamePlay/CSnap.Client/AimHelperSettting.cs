using System.Collections.Generic;
using CSnap.Core;
using CustomGamePlay;
using Entitas;
using UnityEngine;
using cfg.GamePlay;

namespace CSnap.Client;

public class AimHelperSettting
{
	private Dictionary<uint, SmartAimConfig> SmartAimConfigs = new Dictionary<uint, SmartAimConfig>();

	private Dictionary<uint, AutoAimConfig> AutoAimConfigs = new Dictionary<uint, AutoAimConfig>();

	public SmartAimConfig SmartAimConfig;

	public AutoAimConfig AutoAimConfig;

	public static float AutoRotateTime = 0.35f;

	public static Dictionary<EAimRangeUI, UIRangeInfo> AimRangeUIInfos = new Dictionary<EAimRangeUI, UIRangeInfo>(3);

	public void CheckWeaponInfo(World world, Entity assistedEntity, ref uint currentWeaponId)
	{
		if (assistedEntity == null)
		{
			return;
		}
		uint currentWeaponEntityId = assistedEntity.GetComponent<PlayerCurrentWeaponComponent, Game>().CurrentWeaponEntityId;
		Entity entity = world.GetEntity(currentWeaponEntityId);
		if (entity != null)
		{
			uint weaponId = entity.GetComponent<WeaponTagComponent, Game>().WeaponId;
			FireMode currentFireMode = entity.GetComponent<WeaponFireStateComponent, Game>().m_CurrentFireMode;
			if (weaponId != currentWeaponId)
			{
				BaseFireLogicConfigData weaponFireLogicValue = WeaponConfigManager.Manager.GetWeaponFireLogicValue(world, weaponId, currentFireMode);
				currentWeaponId = weaponId;
				InitializeSmartAimConfig(weaponId, weaponFireLogicValue);
				InitializeAutoAimConfig(weaponId, weaponFireLogicValue);
			}
		}
	}

	public void InitializeSmartAimConfig(uint curwepaonID, BaseFireLogicConfigData fireLogicConfigData)
	{
		if (SmartAimConfigs.TryGetValue(curwepaonID, out var value))
		{
			SmartAimConfig = value;
		}
		else if (fireLogicConfigData is WeaponFireLogicInstantConfigData { SmartAimConfig: var smartAimConfig } && !string.IsNullOrEmpty(smartAimConfig))
		{
			SmartAimConfig smartAimConfig2 = AssetFacade4Battle.LoadAsset<SmartAimConfig>(smartAimConfig);
			if (smartAimConfig2 != null)
			{
				SmartAimConfig = smartAimConfig2;
				SmartAimConfigs.Add(curwepaonID, smartAimConfig2);
			}
		}
	}

	public void InitializeAutoAimConfig(uint curwepaonID, BaseFireLogicConfigData fireLogicConfigData)
	{
		if (AutoAimConfigs.TryGetValue(curwepaonID, out var value))
		{
			AutoAimConfig = value;
			AutoRotateTime = AutoAimConfig.RotateTime;
		}
		else if (fireLogicConfigData is WeaponFireLogicInstantConfigData { AutoAimConfig: var autoAimConfig } && !string.IsNullOrEmpty(autoAimConfig))
		{
			AutoAimConfig autoAimConfig2 = AssetFacade4Battle.LoadAsset<AutoAimConfig>(autoAimConfig);
			if (autoAimConfig2 != null)
			{
				AutoAimConfig = autoAimConfig2;
				AutoAimConfigs.Add(curwepaonID, autoAimConfig2);
			}
		}
	}

	public static UIRangeInfo GetUIRangeInfo(EAimRangeUI index)
	{
		if (!AimRangeUIInfos.TryGetValue(index, out var value))
		{
			return null;
		}
		return value;
	}

	public static UIRangeInfo InitUIRangeInfo(EAimRangeUI index, Vector2 pos, Vector2 size, bool setBtnType, EBtnShapeType btnType)
	{
		UIRangeInfo uIRangeInfo = GetUIRangeInfo(index);
		if (uIRangeInfo != null)
		{
			uIRangeInfo.Position = pos;
			uIRangeInfo.Size = size;
			if (setBtnType)
			{
				uIRangeInfo.ButtonType = btnType;
			}
		}
		return uIRangeInfo;
	}
}
