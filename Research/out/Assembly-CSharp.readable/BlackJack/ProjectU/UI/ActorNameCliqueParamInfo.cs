using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class ActorNameCliqueParamInfo : CliqueChallengeCondParamInfo
{
	public override string GetString(int p1)
	{
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p1);
		if (configDataCharacterInfo != null)
		{
			return ConfigDataUtils._0024Shb(configDataCharacterInfo.NameStrKey);
		}
		return string.Empty;
	}
}
