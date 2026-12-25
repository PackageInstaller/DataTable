using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public static class SelfBuildSectHelper
{
	public static ConfigDataSelfBuildSectOrganLevelInfo _0024dmb(int p1, int p2)
	{
		foreach (KeyValuePair<int, ConfigDataSelfBuildSectOrganLevelInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSelfBuildSectOrganLevelInfo())
		{
			ConfigDataSelfBuildSectOrganLevelInfo value = item.Value;
			if (value.OrganId == p1 && value.OrganLevel == p2)
			{
				return value;
			}
		}
		return null;
	}
}
