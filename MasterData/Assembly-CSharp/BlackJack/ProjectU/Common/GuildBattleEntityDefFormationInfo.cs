using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class GuildBattleEntityDefFormationInfo : GuildBattleEntityInfoBase
{
	public List<GuildBattleDefFormationSimpleInfo> ClientFormationList = new List<GuildBattleDefFormationSimpleInfo>();

	public GuildBattleEntityDefFormationInfo()
	{
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_GuildBattleDefFormationCount);
		for (int i = 0; i < configDataConfigableConstInt; i++)
		{
			ClientFormationList.Add(null);
		}
	}
}
