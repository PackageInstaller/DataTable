using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Guild.Base;

public class GuildGuildBattleDataSectionBase : GuildSelfDataSectionBase
{
	public List<GuildBattleReportInfo> m_battleReports = new List<GuildBattleReportInfo>();

	public override GuildDataSectionId _0024ReC()
	{
		return GuildDataSectionId.GuildBattleDS;
	}

	public override void ClearInitedData()
	{
		m_battleReports.Clear();
	}
}
