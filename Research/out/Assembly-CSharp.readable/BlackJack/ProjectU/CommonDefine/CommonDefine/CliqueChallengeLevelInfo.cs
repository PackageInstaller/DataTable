using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.CommonDefine.CommonDefine;

public class CliqueChallengeLevelInfo
{
	public List<CharSimpleInfo> UsedCharSimpleInfos = new List<CharSimpleInfo>();

	public int Id { get; set; }

	public int RoundNum { get; set; }

	public ConfigDataCliqueChallengeLevelInfo ConfLevelInfo => ConfigDataLoader.Instance.GetConfigDataCliqueChallengeLevelInfo(Id);
}
