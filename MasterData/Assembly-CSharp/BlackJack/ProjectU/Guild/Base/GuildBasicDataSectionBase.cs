using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Guild.Base;

public class GuildBasicDataSectionBase : GuildSelfDataSectionBase
{
	public GuildBasicInfo m_guildBasicInfo;

	public override void ClearInitedData()
	{
	}

	public override GuildDataSectionId _0024Azc()
	{
		return GuildDataSectionId.BasicDS;
	}
}
