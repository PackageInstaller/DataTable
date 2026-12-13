using BlackJack.ConfigData;
using Newtonsoft.Json;

namespace ProjectU.LogicComp.DataStruct;

public class CharacterDivineWeaponEnhanceUnitInfo
{
	public int UnitId { get; set; }

	public int Level { get; set; }

	[JsonIgnore]
	public ConfigDataDivineWeaponEnhanceUnitInfo Config { get; private set; }

	public CharacterDivineWeaponEnhanceUnitInfo()
	{
	}

	public CharacterDivineWeaponEnhanceUnitInfo(int _1, int _1)
	{
		UnitId = _1;
		Level = _1;
		Config = ConfigDataLoader.Instance.GetConfigDataDivineWeaponEnhanceUnitInfo(_1);
	}

	public CharacterDivineWeaponEnhanceUnitInfo(ConfigDataDivineWeaponEnhanceUnitInfo _1)
	{
		UnitId = _1.ID;
		Level = 0;
		Config = _1;
	}

	public ConfigDataDivineWeaponEnhanceUnitLevelInfo GetLevelConf(int _1)
	{
		if (_1 > 0 && _1 <= Config.UnitLevelInfos.Count)
		{
			return Config.UnitLevelInfos.get_Item(_1 - 1);
		}
		return null;
	}

	public CharacterDivineWeaponEnhanceUnitInfo Copy()
	{
		return new CharacterDivineWeaponEnhanceUnitInfo(UnitId, Level);
	}
}
