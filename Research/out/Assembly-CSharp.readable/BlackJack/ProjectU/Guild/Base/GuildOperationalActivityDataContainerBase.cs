namespace BlackJack.ProjectU.Guild.Base;

public class GuildOperationalActivityDataContainerBase : IGuildOperationalActivityDataContainerBase
{
	protected GuildOperationalActivityDataSectionBase m_dsBase;

	public virtual void _0024OeC(GuildOperationalActivityDataSectionBase p1)
	{
		m_dsBase = p1;
	}

	public void _0024neC(int p1)
	{
		m_dsBase.m_guildConveneOperationalActivityInfo.Contribution += p1;
		m_dsBase._0024wHd();
	}

	public int _0024NeC(ulong p1)
	{
		if (m_dsBase.m_guildConveneOperationalActivityInfo.ActivityInsId == p1)
		{
			return m_dsBase.m_guildConveneOperationalActivityInfo.Contribution;
		}
		return 0;
	}

	public bool _0024oeC(int p1, ulong p2)
	{
		if (p1 <= 0 || p2 == 0)
		{
			return false;
		}
		if (m_dsBase.m_guildConveneOperationalActivityInfo.ActivityInsId == p2)
		{
			return false;
		}
		m_dsBase.m_guildConveneOperationalActivityInfo.ActivityId = p1;
		m_dsBase.m_guildConveneOperationalActivityInfo.ActivityInsId = p2;
		m_dsBase.m_guildConveneOperationalActivityInfo.Contribution = 0;
		m_dsBase._0024wHd();
		return true;
	}
}
