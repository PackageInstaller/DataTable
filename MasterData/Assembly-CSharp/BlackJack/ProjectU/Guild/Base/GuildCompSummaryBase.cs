using System.Linq;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Guild.Base;

public abstract class GuildCompSummaryBase(IGuildCompOwner _1) : GuildCompBase(_1), IGuildCompSummaryBase, IGuildCompBase, IGuildSummaryBase
{
	protected GuildSummaryInfo m_guildSummaryInfo = new GuildSummaryInfo();

	protected IGuildCompBasicBase m_compBasicBase;

	protected IGuildCompMembersBase m_compMembersBase;

	protected IGuildCompActivityBase m_compActivityBase;

	protected IGuildCompGuildBattleBase m_compGuildBattleBase;

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		m_compBasicBase = _0024eG()._0024hcC();
		m_compMembersBase = _0024eG()._0024HcC();
		m_compActivityBase = _0024eG()._0024KcC();
		m_compGuildBattleBase = _0024eG()._0024NcC();
		_0024pG();
		return true;
	}

	public override bool PostInit()
	{
		if (!base.PostInit())
		{
			return false;
		}
		return true;
	}

	public GuildSummaryInfo _0024EcC()
	{
		_0024pG();
		return m_guildSummaryInfo;
	}

	protected void _0024pG()
	{
		m_guildSummaryInfo.GuildId = m_compBasicBase._0024wAC();
		m_guildSummaryInfo.Announcement = m_compBasicBase._0024xAC();
		m_guildSummaryInfo.MemberCount = m_compMembersBase._0024BBC().Count();
		m_guildSummaryInfo.Chairman = m_compMembersBase._0024DBC();
		m_guildSummaryInfo.GuildName = m_compBasicBase._0024WAC();
		m_guildSummaryInfo.AutoJoin = m_compBasicBase._0024YAC();
		m_guildSummaryInfo.LastWeekActivities = m_compMembersBase._0024JBC();
		m_guildSummaryInfo.Fight = m_compMembersBase._0024kBC();
		m_guildSummaryInfo.IsMemberFlowFrequently = m_compBasicBase._0024ebC();
		m_guildSummaryInfo.LastWeekMemberActivity = m_compBasicBase._0024kbC();
		m_guildSummaryInfo.LastRecruitTime = m_compBasicBase._0024KbC();
		m_guildSummaryInfo.CompleteExpeditionCount = m_compActivityBase._0024qAC();
		m_guildSummaryInfo.GuildBattleGradeScore = m_compGuildBattleBase._0024wbC();
	}
}
