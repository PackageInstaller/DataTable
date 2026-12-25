using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Guild.Base;

public class GuildTalentDataContainerBase : IGuildTalentDataContainerBase
{
	protected GuildTalentDataSectionBase m_dsBase;

	public virtual void Init(GuildTalentDataSectionBase p1)
	{
		m_dsBase = p1;
	}

	public void _0024PeC(int p1, int p2, int p3)
	{
		GuildTalentStatusInfo guildTalentStatusInfo = m_dsBase.m_talentId2Exp.get_Item(p1);
		guildTalentStatusInfo.m_level = p2;
		guildTalentStatusInfo.m_experience = p3;
		m_dsBase._0024wHd(p1: false);
	}

	public GuildTalentStatusInfo _0024peC(int p1)
	{
		if (!m_dsBase.m_talentId2Exp.ContainsKey(p1))
		{
			return null;
		}
		return m_dsBase.m_talentId2Exp.get_Item(p1);
	}

	public void _0024reC(int p1)
	{
		if (!m_dsBase.m_talentId2Exp.ContainsKey(p1))
		{
			GuildTalentStatusInfo value = new GuildTalentStatusInfo
			{
				m_talentId = p1
			};
			m_dsBase.m_talentId2Exp.Add(p1, value);
			m_dsBase._0024wHd();
		}
	}

	public int _0024qeC()
	{
		return m_dsBase.m_recommendedTalentId;
	}

	public void _0024QeC(int p1)
	{
		m_dsBase.m_recommendedTalentId = p1;
		m_dsBase._0024wHd(p1: false);
	}
}
