using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class ActivityCampHelper
{
	public static int _0024XKB(int _1)
	{
		ConfigDataActivityOperationInCamp configDataActivityOperationInCamp = ConfigDataLoader.Instance.GetConfigDataActivityOperationInCamp(_1);
		if (configDataActivityOperationInCamp == null)
		{
			return 0;
		}
		if (configDataActivityOperationInCamp.CharInCamps.Count == 0)
		{
			return 0;
		}
		return configDataActivityOperationInCamp.CharInCamps.get_Item(0).ActivityId;
	}
}
