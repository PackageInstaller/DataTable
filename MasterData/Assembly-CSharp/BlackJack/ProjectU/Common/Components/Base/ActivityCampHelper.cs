using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class ActivityCampHelper
{
	public static int _0024gLB(int p1)
	{
		ConfigDataActivityOperationInCamp configDataActivityOperationInCamp = ConfigDataLoader.Instance.GetConfigDataActivityOperationInCamp(p1);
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
