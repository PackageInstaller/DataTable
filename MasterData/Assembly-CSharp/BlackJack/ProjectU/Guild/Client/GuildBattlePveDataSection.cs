using BlackJack.ProjectU.Guild.Base;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Guild.Client;

internal class GuildBattlePveDataSection : GuildBattlePveDataSectionBase, IGuildDataSection, IGuildSelfDataSectionBase
{
	public int[] CurPVELevelGroupIds = new int[2];

	public override void ClearInitedData()
	{
	}

	public void InitFromPB(object p1)
	{
		ClearInitedData();
	}

	public void UpdateGuildBattleInfoFromPB(ProGuildBattleEntityInfo p1)
	{
		if (p1 != null && p1.DynamicInfo != null && p1.DynamicInfo.PveUserInfo != null)
		{
			for (int i = 0; i < p1.DynamicInfo.PveUserInfo.UserLevelGroupInfo.Count; i++)
			{
				CurPVELevelGroupIds[i] = p1.DynamicInfo.PveUserInfo.UserLevelGroupInfo.get_Item(i);
			}
		}
	}
}
