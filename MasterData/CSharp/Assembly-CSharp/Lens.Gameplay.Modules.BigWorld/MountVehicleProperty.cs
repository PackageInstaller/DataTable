using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Gameplay.UI;

namespace Lens.Gameplay.Modules.BigWorld;

public class MountVehicleProperty : BaseMountProperty
{
	public TDVehicle config { get; private set; }

	public override void SetConfig(int configId)
	{
		config = TDBaseTable<TDVehicleTable, TDVehicle, int>.GetData(configId);
		if (config == null)
		{
			MJLog.LogError("MountPetProperty SetConfig config is null");
			return;
		}
		moveType = config.GetMoveType();
		defaultMoveType = config.defaultMoveType;
		sprintCd = config.GetSprintCd();
		changeFlyOffset = config.changeFlyOffset;
		landing_distance = config.landing_distance;
		paragliderMaxStamina = config.paragliderMaxStamina;
		paragliderStaminaCost = config.paragliderStaminaCost;
		paragliderStaminaRecover = config.paragliderStaminaRecover;
		paragliderStaminaGiveOut = config.paragliderStaminaGiveOut;
		if (data.isMainControl)
		{
			data.mountControlConfig = MountControlConfigManager.Get(config.controlConfig[0], entityId);
		}
		TDUnit unitConfig = TDBaseTable<TDUnitTable, TDUnit, int>.GetData(config.unitId);
		data.SetConfigId(configId);
		data.SetPlayerId(0);
		data.SetConfigName(config.name.value);
		data.SetCampType(ECampType.Player);
		data.SetCollisionType(config.collisionType);
		data.SetCorpseTime(unitConfig.corpseTime);
		data.SetUnitConfig(unitConfig);
		data.SetBaseAttributeId(config.baseAttributeId);
		data.SetMountSkill(new Dictionary<int, int>());
	}

	public override void SaveParagliderStamina(double dismountTime, float stamina)
	{
		VehicleData vehicleData = StoreManager.GetStore<MountStore>().GetVehicleData(data.UUID);
		if (vehicleData != null)
		{
			vehicleData.paragliderDismountTime = dismountTime;
			vehicleData.paragliderDismountStamina = stamina;
		}
	}

	public override (double dismountTime, float stamina) LoadParagliderStamina()
	{
		VehicleData vehicleData = StoreManager.GetStore<MountStore>().GetVehicleData(data.UUID);
		if (vehicleData != null)
		{
			return (dismountTime: vehicleData.paragliderDismountTime, stamina: vehicleData.paragliderDismountStamina);
		}
		return (dismountTime: 0.0, stamina: 0f);
	}

	public override void ClearParagliderStaminaRecord()
	{
		VehicleData vehicleData = StoreManager.GetStore<MountStore>().GetVehicleData(data.UUID);
		if (vehicleData != null)
		{
			vehicleData.paragliderDismountTime = 0.0;
		}
	}
}
