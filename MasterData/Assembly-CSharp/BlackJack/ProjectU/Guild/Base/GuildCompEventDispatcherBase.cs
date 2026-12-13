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
		m_compBasicBase = m_owner._0024lXc() as GuildCompBasicBase;
		m_compMembersBase = m_owner._0024LXc() as GuildCompMembersBase;
		m_compBattleBase = m_owner._0024RXc() as GuildCompGuildBattleBase;
		m_compMomentBase = m_owner._0024MXc() as GuildCompMomentBase;
		return true;
	}

	public void _0024pWc(Action _1)
	{
		m_compBasicBase.EventOnDailyRefresh += _1;
	}

	public void _0024PWc(Action _1)
	{
		m_compBasicBase.EvenOnWeeklyRefresh += _1;
	}

	public void _0024qWc(Action<GuildMemberInfo> _1)
	{
		m_compMembersBase.EventOnGuildMemberJoin += _1;
	}

	public void _0024QWc(Action<GuildMemberInfo, GuildMemberQuitReasonType> _1)
	{
		m_compMembersBase.EventOnGuildMemberQuit += _1;
	}

	public void _0024rWc(Action _1)
	{
		m_compBattleBase.EventOnBattleSwitchStage += _1;
	}

	public void _0024RWc(Action _1)
	{
		m_compBattleBase.EventOnBattleSwitchSeason += _1;
	}

	public void _0024sWc(Action<string, MomentOfAssistDelegateMission> _1)
	{
		m_compMomentBase.EventOnAssistSharedDelegateMission += _1;
	}

	public void _0024SWc(Action<string, MomentOfCooperateDelegateMission> _1)
	{
		m_compMomentBase.EventOnAssistCooperateDelegateMission += _1;
	}

	public void _0024tWc(Action<GuildMemberInfo> _1)
	{
		m_compMembersBase.EventOnGuildMemberSummaryUpdate += _1;
	}

	public void _0024TWc(Action<string> _1)
	{
		m_compBasicBase.EventOnGuildNameModify += _1;
	}
}
