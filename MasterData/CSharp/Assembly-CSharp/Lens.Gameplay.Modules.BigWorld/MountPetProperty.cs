using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Gameplay.UI;

namespace Lens.Gameplay.Modules.BigWorld;

public class MountPetProperty : BaseMountProperty
{
	private int m_PetType;

	public TDMount mountCfg { get; set; }

	public int StarColorId => data.createMountData.starColorId;

	public int PetType
	{
		get
		{
			return m_PetType;
		}
		set
		{
			m_PetType = value;
		}
	}

	public TDPet config { get; private set; }

	public override void SetConfig(int configId)
	{
		config = TDBaseTable<TDPetTable, TDPet, int>.GetData(configId);
		if (config == null)
		{
			MJLog.LogError("MountPetProperty SetConfig config is null");
			return;
		}
		if (config.element != null)
		{
			for (int i = 0; i < config.element.Count; i++)
			{
				data.elementProperty.SetElementType(config.element.get_Item(i));
			}
		}
		TDMount tDMount = TDBaseTable<TDMountTable, TDMount, int>.GetData(config.id);
		mountCfg = tDMount;
		moveType = mountCfg.GetMoveType();
		defaultMoveType = mountCfg.defaultMoveType;
		sprintCd = mountCfg.GetSprintCd();
		changeFlyOffset = mountCfg.changeFlyOffset;
		landing_distance = mountCfg.landing_distance;
		paragliderMaxStamina = mountCfg.paragliderMaxStamina;
		paragliderStaminaCost = mountCfg.paragliderStaminaCost;
		paragliderStaminaRecover = mountCfg.paragliderStaminaRecover;
		paragliderStaminaGiveOut = mountCfg.paragliderStaminaGiveOut;
		if (data.isMainControl)
		{
			data.mountControlConfig = MountControlConfigManager.Get(mountCfg.controlConfig[0], entityId);
		}
		TDUnit unitConfig = TDBaseTable<TDUnitTable, TDUnit, int>.GetData(config.unitId);
		TDUnitProperty unitPropertyConfig = TDBaseTable<TDUnitPropertyTable, TDUnitProperty, int>.GetData(config.propertyId);
		data.SetConfigId(configId);
		data.SetPlayerId(0);
		data.SetConfigName(config.name.value);
		data.SetCampType(ECampType.Player);
		data.SetCollisionType(config.collisionType);
		data.SetCorpseTime(unitConfig.corpseTime);
		data.SetUnitConfig(unitConfig);
		data.SetUnitPropertyConfig(unitPropertyConfig);
		data.SetBaseAttributeId(unitPropertyConfig.baseAttributeId);
		data.SetMountSkill(config.mountSkill);
	}

	public override void OnReset()
	{
		mountCfg = default;
		config = default;
		base.OnReset();
	}

	public override void SaveParagliderStamina(double dismountTime, float stamina)
	{
		Lens.Gameplay.UI.PetData pet = StoreManager.GetStore<PetStore>().GetPet(data.UUID);
		if (pet != null)
		{
			pet.paragliderDismountTime = dismountTime;
			pet.paragliderDismountStamina = stamina;
		}
	}

	public override (double dismountTime, float stamina) LoadParagliderStamina()
	{
		Lens.Gameplay.UI.PetData pet = StoreManager.GetStore<PetStore>().GetPet(data.UUID);
		if (pet != null)
		{
			return (dismountTime: pet.paragliderDismountTime, stamina: pet.paragliderDismountStamina);
		}
		return (dismountTime: 0.0, stamina: 0f);
	}

	public override void ClearParagliderStaminaRecord()
	{
		Lens.Gameplay.UI.PetData pet = StoreManager.GetStore<PetStore>().GetPet(data.UUID);
		if (pet != null)
		{
			pet.paragliderDismountTime = 0.0;
		}
	}
}
