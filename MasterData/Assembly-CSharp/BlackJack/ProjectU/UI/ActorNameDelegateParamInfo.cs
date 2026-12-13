using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class ActorNameDelegateParamInfo : DelegateConditionParamInfo
{
	public override string GetString(int _1)
	{
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1);
		if (configDataCharacterInfo != null)
		{
			return ConfigDataUtils._0024kGb(configDataCharacterInfo.NameStrKey);
		}
		return string.Empty;
	}
}
