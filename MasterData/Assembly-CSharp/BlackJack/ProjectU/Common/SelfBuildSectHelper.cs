using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public static class SelfBuildSectHelper
{
	public static ConfigDataSelfBuildSectOrganLevelInfo _0024xlb(int _1, int _1)
	{
		foreach (KeyValuePair<int, ConfigDataSelfBuildSectOrganLevelInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSelfBuildSectOrganLevelInfo())
		{
			ConfigDataSelfBuildSectOrganLevelInfo value = item.Value;
			if (value.OrganId == _1 && value.OrganLevel == _1)
			{
				return value;
			}
		}
		return null;
	}
}
