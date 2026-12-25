using System.Collections.Generic;
using BlackJack.ProjectU.Common;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Guild.Base;

public class GuildMembersDataContainerBase : IGuildMembersDataContainerBase
{
	protected GuildMembersDataSectionBase m_dsBase;

	public virtual void _0024EeC(GuildMembersDataSectionBase p1)
	{
		m_dsBase = p1;
	}

	public void _0024vDC(GuildMemberInfo p1)
	{
		m_dsBase.m_members.Add(p1);
		m_dsBase._0024wHd();
	}

	public void _0024VDC(string p1)
	{
		m_dsBase.m_members.Remove((GuildMemberInfo guildMemberInfo) => guildMemberInfo.UserId == p1);
		m_dsBase._0024wHd();
	}

	public List<GuildMemberInfo> _0024wDC()
	{
		return m_dsBase.m_members;
	}

	public GuildMemberInfo _0024WDC(string p1)
	{
		return m_dsBase.m_members.Find((GuildMemberInfo guildMemberInfo) => guildMemberInfo.UserId == p1);
	}

	public List<string> _0024xDC()
	{
		return m_dsBase.m_applyUsers;
	}

	public void _0024XDC(string p1)
	{
		m_dsBase.m_applyUsers.Add(p1);
		m_dsBase._0024wHd();
	}

	public void _0024yDC(string p1)
	{
		if (m_dsBase.m_applyUsers.Remove(p1))
		{
			m_dsBase._0024wHd();
		}
	}

	public void _0024YDC()
	{
		if (m_dsBase.m_applyUsers.Count > 0)
		{
			m_dsBase.m_applyUsers.Clear();
			m_dsBase._0024wHd();
		}
	}

	public void _0024zDC(string p1, int p2)
	{
		GuildMemberInfo guildMemberInfo = _0024WDC(p1);
		if (guildMemberInfo != null)
		{
			guildMemberInfo.EnergyConsume = p2;
			m_dsBase._0024wHd();
		}
	}

	public void _0024ZDC(string p1, GuildTitle p2)
	{
		GuildMemberInfo guildMemberInfo = _0024WDC(p1);
		if (guildMemberInfo != null)
		{
			guildMemberInfo.Title = p2;
			m_dsBase._0024wHd();
		}
	}

	public void _0024aeC(string p1, UserSummary p2)
	{
		GuildMemberInfo guildMemberInfo = _0024WDC(p1);
		if (guildMemberInfo != null)
		{
			guildMemberInfo.Summary = p2;
			m_dsBase._0024VeC();
		}
	}

	public void _0024AeC(string p1, bool p2)
	{
		GuildMemberInfo guildMemberInfo = _0024WDC(p1);
		if (p2)
		{
			guildMemberInfo.WeekDonationItem++;
		}
		else
		{
			guildMemberInfo.WeekDonationCrystal++;
		}
		m_dsBase._0024wHd(p1: false);
	}

	public void _0024beC(string p1, int p2)
	{
		GuildMemberInfo guildMemberInfo = _0024WDC(p1);
		if (guildMemberInfo != null)
		{
			guildMemberInfo.GuildBattleWeekScore += p2;
			guildMemberInfo.GuildBattleSeasonScore += p2;
			m_dsBase._0024wHd();
		}
	}

	public void _0024BeC(string p1)
	{
		GuildMemberInfo guildMemberInfo = _0024WDC(p1);
		if (guildMemberInfo != null)
		{
			guildMemberInfo.IsUrgeAttack = true;
			m_dsBase._0024wHd();
		}
	}

	public void _0024ceC()
	{
		foreach (GuildMemberInfo item in _0024wDC())
		{
			if (item != null)
			{
				item.IsUrgeAttack = true;
			}
		}
		m_dsBase._0024wHd();
	}

	public void _0024CeC()
	{
		foreach (GuildMemberInfo member in m_dsBase.m_members)
		{
			if (member != null)
			{
				member.EnergyConsume = 0;
				member.GuildBattleWeekScore = 0;
			}
		}
		m_dsBase._0024wHd();
	}

	public void _0024deC()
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
		m_dsBase._0024wHd();
	}

	public void _0024DeC()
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
		m_dsBase._0024wHd();
	}

	public void _0024eeC(string p1)
	{
		GuildMemberInfo guildMemberInfo = _0024WDC(p1);
		if (guildMemberInfo != null)
		{
			guildMemberInfo.GuildBattleStageBattleTimes++;
			guildMemberInfo.GuildBattleSeasonBattleTimes++;
			m_dsBase._0024wHd();
		}
	}
}
