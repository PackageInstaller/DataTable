using System.Collections.Generic;
using BlackJack.ProjectU.Common;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Guild.Base;

public class GuildMembersDataContainerBase : IGuildMembersDataContainerBase
{
	protected GuildMembersDataSectionBase m_dsBase;

	public virtual void _0024NYc(GuildMembersDataSectionBase _1)
	{
		m_dsBase = _1;
	}

	public void _0024eYc(GuildMemberInfo _1)
	{
		m_dsBase.m_members.Add(_1);
		m_dsBase._0024scd();
	}

	public void _0024EYc(string _1)
	{
		m_dsBase.m_members.Remove((GuildMemberInfo guildMemberInfo) => guildMemberInfo.UserId == _1);
		m_dsBase._0024scd();
	}

	public List<GuildMemberInfo> _0024fYc()
	{
		return m_dsBase.m_members;
	}

	public GuildMemberInfo _0024FYc(string _1)
	{
		return m_dsBase.m_members.Find((GuildMemberInfo guildMemberInfo) => guildMemberInfo.UserId == _1);
	}

	public List<string> _0024gYc()
	{
		return m_dsBase.m_applyUsers;
	}

	public void _0024GYc(string _1)
	{
		m_dsBase.m_applyUsers.Add(_1);
		m_dsBase._0024scd();
	}

	public void _0024hYc(string _1)
	{
		if (m_dsBase.m_applyUsers.Remove(_1))
		{
			m_dsBase._0024scd();
		}
	}

	public void _0024HYc()
	{
		if (m_dsBase.m_applyUsers.Count > 0)
		{
			m_dsBase.m_applyUsers.Clear();
			m_dsBase._0024scd();
		}
	}

	public void _0024iYc(string _1, int _1)
	{
		GuildMemberInfo guildMemberInfo = _0024FYc(_1);
		if (guildMemberInfo != null)
		{
			guildMemberInfo.EnergyConsume = _1;
			m_dsBase._0024scd();
		}
	}

	public void _0024IYc(string _1, GuildTitle _1)
	{
		GuildMemberInfo guildMemberInfo = _0024FYc(_1);
		if (guildMemberInfo != null)
		{
			guildMemberInfo.Title = _1;
			m_dsBase._0024scd();
		}
	}

	public void _0024jYc(string _1, UserSummary _1)
	{
		GuildMemberInfo guildMemberInfo = _0024FYc(_1);
		if (guildMemberInfo != null)
		{
			guildMemberInfo.Summary = _1;
			m_dsBase._0024Ezc();
		}
	}

	public void _0024JYc(string _1, bool _1)
	{
		GuildMemberInfo guildMemberInfo = _0024FYc(_1);
		if (_1)
		{
			guildMemberInfo.WeekDonationItem++;
		}
		else
		{
			guildMemberInfo.WeekDonationCrystal++;
		}
		m_dsBase._0024scd(_1: false);
	}

	public void _0024kYc(string _1, int _1)
	{
		GuildMemberInfo guildMemberInfo = _0024FYc(_1);
		if (guildMemberInfo != null)
		{
			guildMemberInfo.GuildBattleWeekScore += _1;
			guildMemberInfo.GuildBattleSeasonScore += _1;
			m_dsBase._0024scd();
		}
	}

	public void _0024KYc(string _1)
	{
		GuildMemberInfo guildMemberInfo = _0024FYc(_1);
		if (guildMemberInfo != null)
		{
			guildMemberInfo.IsUrgeAttack = true;
			m_dsBase._0024scd();
		}
	}

	public void _0024lYc()
	{
		foreach (GuildMemberInfo item in _0024fYc())
		{
			if (item != null)
			{
				item.IsUrgeAttack = true;
			}
		}
		m_dsBase._0024scd();
	}

	public void _0024LYc()
	{
		foreach (GuildMemberInfo member in m_dsBase.m_members)
		{
			if (member != null)
			{
				member.EnergyConsume = 0;
				member.GuildBattleWeekScore = 0;
			}
		}
		m_dsBase._0024scd();
	}

	public void _0024mYc()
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
		m_dsBase._0024scd();
	}

	public void _0024MYc()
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
		m_dsBase._0024scd();
	}

	public void _0024nYc(string _1)
	{
		GuildMemberInfo guildMemberInfo = _0024FYc(_1);
		if (guildMemberInfo != null)
		{
			guildMemberInfo.GuildBattleStageBattleTimes++;
			guildMemberInfo.GuildBattleSeasonBattleTimes++;
			m_dsBase._0024scd();
		}
	}
}
