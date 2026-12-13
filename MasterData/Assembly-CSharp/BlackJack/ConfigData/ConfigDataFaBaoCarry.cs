using System.Collections.Generic;

namespace BlackJack.ConfigData;

public class ConfigDataFaBaoCarry
{
	public int CarryId;

	public List<ConfigDataFaBaoCarryInfo> CarrySlots = new List<ConfigDataFaBaoCarryInfo>();

	public ConfigDataFaBaoCarryInfo GetSlotInfoOfCarry(int _1)
	{
		_1--;
		if (_1 < 0 || _1 >= CarrySlots.Count)
		{
			return null;
		}
		return CarrySlots.get_Item(_1);
	}
}
