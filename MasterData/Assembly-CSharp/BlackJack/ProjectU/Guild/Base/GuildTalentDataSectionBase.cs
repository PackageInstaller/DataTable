using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Guild.Base;

public class GuildTalentDataSectionBase : GuildSelfDataSectionBase
{
	public Dictionary<int, GuildTalentStatusInfo> m_talentId2Exp = new Dictionary<int, GuildTalentStatusInfo>();

	public int m_recommendedTalentId;

	public override void ClearInitedData()
	{
		m_talentId2Exp.Clear();
		m_recommendedTalentId = 0;
	}

	public override GuildDataSectionId _0024WdC()
	{
		return GuildDataSectionId.TalentDS;
	}
}
