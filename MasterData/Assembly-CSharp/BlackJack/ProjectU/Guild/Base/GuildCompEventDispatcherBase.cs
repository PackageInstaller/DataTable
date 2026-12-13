using System;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Guild.Base;

public abstract class GuildCompEventDispatcherBase : GuildCompBase, IGuildCompEventDispatcherBase, IGuildCompBase, IGuildEventDispatcherBase
{
	protected GuildCompBasicBase m_compBasicBase;

	protected GuildCompMembersBase m_compMembersBase;

	protected GuildCompGuildBattleBase m_compBattleBase;

	protected GuildCompMomentBase m_compMomentBase;

	protected GuildCompEventDispatcherBase(IGuildCompOwner _1)
		: base(_1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		m_compBasicBase = m_owner._0024hcC() as GuildCompBasicBase;
		m_compMembersBase = m_owner._0024HcC() as GuildCompMembersBase;
		m_compBattleBase = m_owner._0024NcC() as GuildCompGuildBattleBase;
		m_compMomentBase = m_owner._0024IcC() as GuildCompMomentBase;
		return true;
	}

	public void _0024lbC(Action _1)
	{
		m_compBasicBase.EventOnDailyRefresh += _1;
	}

	public void _0024LbC(Action _1)
	{
		m_compBasicBase.EvenOnWeeklyRefresh += _1;
	}

	public void _0024mbC(Action<GuildMemberInfo> _1)
	{
		m_compMembersBase.EventOnGuildMemberJoin += _1;
	}

	public void _0024MbC(Action<GuildMemberInfo, GuildMemberQuitReasonType> _1)
	{
		m_compMembersBase.EventOnGuildMemberQuit += _1;
	}

	public void _0024nbC(Action _1)
	{
		m_compBattleBase.EventOnBattleSwitchStage += _1;
	}

	public void _0024NbC(Action _1)
	{
		m_compBattleBase.EventOnBattleSwitchSeason += _1;
	}

	public void _0024obC(Action<string, MomentOfAssistDelegateMission> _1)
	{
		m_compMomentBase.EventOnAssistSharedDelegateMission += _1;
	}

	public void _0024ObC(Action<string, MomentOfCooperateDelegateMission> _1)
	{
		m_compMomentBase.EventOnAssistCooperateDelegateMission += _1;
	}

	public void _0024pbC(Action<GuildMemberInfo> _1)
	{
		m_compMembersBase.EventOnGuildMemberSummaryUpdate += _1;
	}

	public void _0024PbC(Action<string> _1)
	{
		m_compBasicBase.EventOnGuildNameModify += _1;
	}
}
