using System;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Guild.Base;

public abstract class GuildCompEventDispatcherBase : GuildCompBase, IGuildCompEventDispatcherBase, IGuildCompBase, IGuildEventDispatcherBase
{
	protected GuildCompBasicBase m_compBasicBase;

	protected GuildCompMembersBase m_compMembersBase;

	protected GuildCompGuildBattleBase m_compBattleBase;

	protected GuildCompMomentBase m_compMomentBase;

	protected GuildCompEventDispatcherBase(IGuildCompOwner p1)
		: base(p1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		m_compBasicBase = m_owner._0024cdC() as GuildCompBasicBase;
		m_compMembersBase = m_owner._0024CdC() as GuildCompMembersBase;
		m_compBattleBase = m_owner._0024IdC() as GuildCompGuildBattleBase;
		m_compMomentBase = m_owner._0024DdC() as GuildCompMomentBase;
		return true;
	}

	public void _0024gcC(Action p1)
	{
		m_compBasicBase.EventOnDailyRefresh += p1;
	}

	public void _0024GcC(Action p1)
	{
		m_compBasicBase.EvenOnWeeklyRefresh += p1;
	}

	public void _0024hcC(Action<GuildMemberInfo> p1)
	{
		m_compMembersBase.EventOnGuildMemberJoin += p1;
	}

	public void _0024HcC(Action<GuildMemberInfo, GuildMemberQuitReasonType> p1)
	{
		m_compMembersBase.EventOnGuildMemberQuit += p1;
	}

	public void _0024icC(Action p1)
	{
		m_compBattleBase.EventOnBattleSwitchStage += p1;
	}

	public void _0024IcC(Action p1)
	{
		m_compBattleBase.EventOnBattleSwitchSeason += p1;
	}

	public void _0024jcC(Action<string, MomentOfAssistDelegateMission> p1)
	{
		m_compMomentBase.EventOnAssistSharedDelegateMission += p1;
	}

	public void _0024JcC(Action<string, MomentOfCooperateDelegateMission> p1)
	{
		m_compMomentBase.EventOnAssistCooperateDelegateMission += p1;
	}

	public void _0024kcC(Action<GuildMemberInfo> p1)
	{
		m_compMembersBase.EventOnGuildMemberSummaryUpdate += p1;
	}

	public void _0024KcC(Action<string> p1)
	{
		m_compBasicBase.EventOnGuildNameModify += p1;
	}
}
