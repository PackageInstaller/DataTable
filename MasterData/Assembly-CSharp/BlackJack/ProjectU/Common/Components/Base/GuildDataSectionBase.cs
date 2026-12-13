namespace BlackJack.ProjectU.Common.Components.Base;

public class GuildDataSectionBase : DataSection
{
	public PlayerGuildInfo m_guildInfo = new PlayerGuildInfo();

	public override DataSectionId _0024WpD()
	{
		return DataSectionId.DataSectionId_Guild;
	}

	public override void ClearInitedData()
	{
		base.ClearInitedData();
		m_guildInfo.GuildId = 0uL;
		m_guildInfo.InviteInfos.Clear();
	}
}
