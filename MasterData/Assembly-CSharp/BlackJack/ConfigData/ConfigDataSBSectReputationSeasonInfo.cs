using System.Collections.Generic;

namespace BlackJack.ConfigData;

public class ConfigDataSBSectReputationSeasonInfo
{
	public ConfigDataSBSectReputationInfo MaxLevelReputationInfo;

	public Dictionary<int, ConfigDataSBSectReputationInfo> ReputationLevelInfoMap = new Dictionary<int, ConfigDataSBSectReputationInfo>();
}
