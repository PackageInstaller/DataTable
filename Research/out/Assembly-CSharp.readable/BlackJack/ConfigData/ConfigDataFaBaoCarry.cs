using System.Collections.Generic;

namespace BlackJack.ConfigData;

public class ConfigDataFaBaoCarry
{
	public int CarryId;

	public List<ConfigDataFaBaoCarryInfo> CarrySlots = new List<ConfigDataFaBaoCarryInfo>();

	public ConfigDataFaBaoCarryInfo GetSlotInfoOfCarry(int p1)
	{
		p1--;
		if (p1 < 0 || p1 >= CarrySlots.Count)
		{
			return null;
		}
		return CarrySlots.get_Item(p1);
	}
}
