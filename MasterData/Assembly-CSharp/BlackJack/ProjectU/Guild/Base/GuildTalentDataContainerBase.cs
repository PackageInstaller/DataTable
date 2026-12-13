using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Guild.Base;

public class GuildTalentDataContainerBase : IGuildTalentDataContainerBase
{
	protected GuildTalentDataSectionBase m_dsBase;

	public virtual void Init(GuildTalentDataSectionBase _1)
	{
		m_dsBase = _1;
	}

	public void _0024YYc(int _1, int _1, int _1)
	{
		GuildTalentStatusInfo guildTalentStatusInfo = m_dsBase.m_talentId2Exp.get_Item(_1);
		guildTalentStatusInfo.m_level = _1;
		guildTalentStatusInfo.m_experience = _1;
		m_dsBase._0024scd(_1: false);
	}

	public GuildTalentStatusInfo _0024yYc(int _1)
	{
		if (!m_dsBase.m_talentId2Exp.ContainsKey(_1))
		{
			return null;
		}
		return m_dsBase.m_talentId2Exp.get_Item(_1);
	}

	public void _0024azc(int _1)
	{
		if (!m_dsBase.m_talentId2Exp.ContainsKey(_1))
		{
			GuildTalentStatusInfo value = new GuildTalentStatusInfo
			{
				m_talentId = _1
			};
			m_dsBase.m_talentId2Exp.Add(_1, value);
			m_dsBase._0024scd();
		}
	}

	public int _0024zYc()
	{
		return m_dsBase.m_recommendedTalentId;
	}

	public void _0024ZYc(int _1)
	{
		m_dsBase.m_recommendedTalentId = _1;
		m_dsBase._0024scd(_1: false);
	}
}
