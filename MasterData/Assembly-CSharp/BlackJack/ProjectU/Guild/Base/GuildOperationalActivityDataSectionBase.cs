using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Guild.Base;

public class GuildOperationalActivityDataSectionBase : GuildSelfDataSectionBase
{
	public GuildConveneOperationalActivityInfo m_guildConveneOperationalActivityInfo = new GuildConveneOperationalActivityInfo();

	public override void ClearInitedData()
	{
	}

	public override GuildDataSectionId _0024WdC()
	{
		return GuildDataSectionId.OperationalActivityDS;
	}
}
