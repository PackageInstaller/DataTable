namespace BlackJack.ProjectU.Guild.Base;

public class GuildOperationalActivityDataContainerBase : IGuildOperationalActivityDataContainerBase
{
	protected GuildOperationalActivityDataSectionBase m_dsBase;

	public virtual void _0024XYc(GuildOperationalActivityDataSectionBase _1)
	{
		m_dsBase = _1;
	}

	public void _0024wYc(int _1)
	{
		m_dsBase.m_guildConveneOperationalActivityInfo.Contribution += _1;
		m_dsBase._0024scd();
	}

	public int _0024WYc(ulong _1)
	{
		if (m_dsBase.m_guildConveneOperationalActivityInfo.ActivityInsId == _1)
		{
			return m_dsBase.m_guildConveneOperationalActivityInfo.Contribution;
		}
		return 0;
	}

	public bool _0024xYc(int _1, ulong _1)
	{
		if (_1 <= 0 || _1 == 0)
		{
			return false;
		}
		if (m_dsBase.m_guildConveneOperationalActivityInfo.ActivityInsId == _1)
		{
			return false;
		}
		m_dsBase.m_guildConveneOperationalActivityInfo.ActivityId = _1;
		m_dsBase.m_guildConveneOperationalActivityInfo.ActivityInsId = _1;
		m_dsBase.m_guildConveneOperationalActivityInfo.Contribution = 0;
		m_dsBase._0024scd();
		return true;
	}
}
