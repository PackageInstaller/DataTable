using System.Collections.Generic;

namespace BlackJack.ConfigData;

public class ConfigDataCardGuaranteeRateGroupInfo
{
	public static Dictionary<int, ConfigDataCardGuaranteeRate> Group2Rate = new Dictionary<int, ConfigDataCardGuaranteeRate>();

	public static ConfigDataCardGuaranteeRate GetRateOfGroup(int _1)
	{
		ConfigDataCardGuaranteeRate value = null;
		if (!Group2Rate.TryGetValue(_1, out value))
		{
			return null;
		}
		return value;
	}
}
