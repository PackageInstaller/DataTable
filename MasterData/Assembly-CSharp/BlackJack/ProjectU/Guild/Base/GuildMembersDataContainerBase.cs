using System.Collections.Generic;
using BlackJack.ProjectU.Common;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Guild.Base;

public class GuildMembersDataContainerBase : IGuildMembersDataContainerBase
{
	protected GuildMembersDataSectionBase m_dsBase;

	public virtual void _0024JdC(GuildMembersDataSectionBase _1)
	{
		m_dsBase = _1;
	}

	public void _0024adC(GuildMemberInfo _1)
	{
		m_dsBase.m_members.Add(_1);
		m_dsBase._0024uGd();
	}

	public void _0024AdC(string _1)
	{
		m_dsBase.m_members.Remove((GuildMemberInfo guildMemberInfo) => guildMemberInfo.UserId == _1);
		m_dsBase._0024uGd();
	}

	public List<GuildMemberInfo> _0024bdC()
	{
		return m_dsBase.m_members;
	}

	public GuildMemberInfo _0024BdC(string _1)
	{
		return m_dsBase.m_members.Find((GuildMemberInfo guildMemberInfo) => guildMemberInfo.UserId == _1);
	}

	public List<string> _0024cdC()
	{
		return m_dsBase.m_applyUsers;
	}

	public void _0024CdC(string _1)
	{
		m_dsBase.m_applyUsers.Add(_1);
		m_dsBase._0024uGd();
	}

	public void _0024ddC(string _1)
	{
		if (m_dsBase.m_applyUsers.Remove(_1))
		{
			m_dsBase._0024uGd();
		}
	}

	public void _0024DdC()
	{
		if (m_dsBase.m_applyUsers.Count > 0)
		{
			m_dsBase.m_applyUsers.Clear();
			m_dsBase._0024uGd();
		}
	}

	public void _0024edC(string _1, int _1)
	{
		GuildMemberInfo guildMemberInfo = _0024BdC(_1);
		if (guildMemberInfo != null)
		{
			guildMemberInfo.EnergyConsume = _1;
			m_dsBase._0024uGd();
		}
	}

	public void _0024EdC(string _1, GuildTitle _1)
	{
		GuildMemberInfo guildMemberInfo = _0024BdC(_1);
		if (guildMemberInfo != null)
		{
			guildMemberInfo.Title = _1;
			m_dsBase._0024uGd();
		}
	}

	public void _0024fdC(string _1, UserSummary _1)
	{
		GuildMemberInfo guildMemberInfo = _0024BdC(_1);
		if (guildMemberInfo != null)
		{
			guildMemberInfo.Summary = _1;
			m_dsBase._0024ADC();
		}
	}

	public void _0024FdC(string _1, bool _1)
	{
		GuildMemberInfo guildMemberInfo = _0024BdC(_1);
		if (_1)
		{
			guildMemberInfo.WeekDonationItem++;
		}
		else
		{
			guildMemberInfo.WeekDonationCrystal++;
		}
		m_dsBase._0024uGd(_1: false);
	}

	public void _0024gdC(string _1, int _1)
	{
		GuildMemberInfo guildMemberInfo = _0024BdC(_1);
		if (guildMemberInfo != null)
		{
			guildMemberInfo.GuildBattleWeekScore += _1;
			guildMemberInfo.GuildBattleSeasonScore += _1;
			m_dsBase._0024uGd();
		}
	}

	public void _0024GdC(string _1)
	{
		GuildMemberInfo guildMemberInfo = _0024BdC(_1);
		if (guildMemberInfo != null)
		{
			guildMemberInfo.IsUrgeAttack = true;
			m_dsBase._0024uGd();
		}
	}

	public void _0024hdC()
	{
		foreach (GuildMemberInfo item in _0024bdC())
		{
			if (item != null)
			{
				item.IsUrgeAttack = true;
			}
		}
		m_dsBase._0024uGd();
	}

	public void _0024HdC()
	{
		foreach (GuildMemberInfo member in m_dsBase.m_members)
		{
			if (member != null)
			{
				member.EnergyConsume = 0;
				member.GuildBattleWeekScore = 0;
			}
		}
		m_dsBase._0024uGd();
	}

	public void _0024idC()
	{
		foreach (GuildMemberInfo member in m_dsBase.m_members)
		{
			if (member != null)
			{
				member.GuildBattleStageBattleTimes = 0;
				member.IsJoinCurrentStage = false;
				member.IsUrgeAttack = false;
			}
		}
		m_dsBase._0024uGd();
	}

	public void _0024IdC()
	{
		foreach (GuildMemberInfo member in m_dsBase.m_members)
		{
			if (member != null)
			{
				member.GuildBattleSeasonScore = 0;
				member.GuildBattleStageBattleTimes = 0;
				member.GuildBattleSeasonBattleTimes = 0;
				member.IsJoinCurrentStage = false;
				member.IsUrgeAttack = false;
			}
		}
		m_dsBase._0024uGd();
	}

	public void _0024jdC(string _1)
	{
		GuildMemberInfo guildMemberInfo = _0024BdC(_1);
		if (guildMemberInfo != null)
		{
			guildMemberInfo.GuildBattleStageBattleTimes++;
			guildMemberInfo.GuildBattleSeasonBattleTimes++;
			m_dsBase._0024uGd();
		}
	}
}
