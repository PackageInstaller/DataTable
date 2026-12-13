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
		m_compBasicBase = _0024DG()._0024lXc();
		m_compMembersBase = _0024DG()._0024LXc();
		m_compActivityBase = _0024DG()._0024OXc();
		m_compGuildBattleBase = _0024DG()._0024RXc();
		_0024OG();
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

	public GuildSummaryInfo _0024IXc()
	{
		_0024OG();
		return m_guildSummaryInfo;
	}

	protected void _0024OG()
	{
		m_guildSummaryInfo.GuildId = m_compBasicBase._0024aWc();
		m_guildSummaryInfo.Announcement = m_compBasicBase._0024bWc();
		m_guildSummaryInfo.MemberCount = m_compMembersBase._0024Fxc().Count();
		m_guildSummaryInfo.Chairman = m_compMembersBase._0024Hxc();
		m_guildSummaryInfo.GuildName = m_compBasicBase._0024AWc();
		m_guildSummaryInfo.AutoJoin = m_compBasicBase._0024CWc();
		m_guildSummaryInfo.LastWeekActivities = m_compMembersBase._0024Nxc();
		m_guildSummaryInfo.Fight = m_compMembersBase._0024oxc();
		m_guildSummaryInfo.IsMemberFlowFrequently = m_compBasicBase._0024iWc();
		m_guildSummaryInfo.LastWeekMemberActivity = m_compBasicBase._0024oWc();
		m_guildSummaryInfo.LastRecruitTime = m_compBasicBase._0024OWc();
		m_guildSummaryInfo.CompleteExpeditionCount = m_compActivityBase._0024uwc();
		m_guildSummaryInfo.GuildBattleGradeScore = m_compGuildBattleBase._0024axc();
	}
}
