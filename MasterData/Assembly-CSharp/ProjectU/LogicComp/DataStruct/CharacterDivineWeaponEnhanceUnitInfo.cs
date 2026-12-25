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

	public CharacterDivineWeaponEnhanceUnitInfo(int p1, int p2)
	{
		UnitId = p1;
		Level = p2;
		Config = ConfigDataLoader.Instance.GetConfigDataDivineWeaponEnhanceUnitInfo(p1);
	}

	public CharacterDivineWeaponEnhanceUnitInfo(ConfigDataDivineWeaponEnhanceUnitInfo p1)
	{
		UnitId = p1.ID;
		Level = 0;
		Config = p1;
	}

	public ConfigDataDivineWeaponEnhanceUnitLevelInfo GetLevelConf(int p1)
	{
		if (p1 > 0 && p1 <= Config.UnitLevelInfos.Count)
		{
			return Config.UnitLevelInfos.get_Item(p1 - 1);
		}
		return null;
	}

	public CharacterDivineWeaponEnhanceUnitInfo Copy()
	{
		return new CharacterDivineWeaponEnhanceUnitInfo(UnitId, Level);
	}
}
