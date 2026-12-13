using BlackJack.ProjectU.Guild.Base;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Guild.Client;

internal class GuildBattlePveDataSection : GuildBattlePveDataSectionBase, IGuildDataSection, IGuildSelfDataSectionBase
{
	public int[] CurPVELevelGroupIds = new int[2];

	public override void ClearInitedData()
	{
	}

	public void InitFromPB(object _1)
	{
		ClearInitedData();
	}

	public void UpdateGuildBattleInfoFromPB(ProGuildBattleEntityInfo _1)
	{
		if (_1 != null && _1.DynamicInfo != null && _1.DynamicInfo.PveUserInfo != null)
		{
			for (int i = 0; i < _1.DynamicInfo.PveUserInfo.UserLevelGroupInfo.Count; i++)
			{
				CurPVELevelGroupIds[i] = _1.DynamicInfo.PveUserInfo.UserLevelGroupInfo.get_Item(i);
			}
		}
	}
}
