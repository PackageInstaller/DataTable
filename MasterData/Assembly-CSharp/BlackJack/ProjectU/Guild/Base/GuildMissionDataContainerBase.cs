using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Guild.Base;

public class GuildMissionDataContainerBase : IGuildMissionDataContainerBase
{
	protected GuildMissionDataSectionBase m_dsBase;

	public virtual void _0024IeC(GuildMissionDataSectionBase p1)
	{
		m_dsBase = p1;
	}

	public GuildMissionInfo _0024feC(int p1)
	{
		return _0024FeC().Find((GuildMissionInfo guildMissionInfo) => guildMissionInfo.MissionId == p1);
	}

	public List<GuildMissionInfo> _0024FeC()
	{
		return m_dsBase.m_guildMissionInfos;
	}

	public bool _0024geC(GuildMissionInfo p1)
	{
		m_dsBase.m_guildMissionInfos.Add(p1);
		m_dsBase._0024wHd();
		return true;
	}

	public bool _0024GeC(int p1)
	{
		GuildMissionInfo guildMissionInfo = _0024feC(p1);
		if (guildMissionInfo == null)
		{
			return false;
		}
		m_dsBase.m_guildMissionInfos.Remove(guildMissionInfo);
		m_dsBase._0024wHd();
		return true;
	}

	public void _0024heC(int p1, int p2, int p3)
	{
		GuildMissionInfo guildMissionInfo = _0024feC(p1);
		if (guildMissionInfo != null)
		{
			guildMissionInfo.CompleteCondProgress.set_Item(p2, p3);
			m_dsBase._0024wHd();
		}
	}

	public void _0024HeC(int p1)
	{
		GuildMissionInfo guildMissionInfo = _0024feC(p1);
		if (guildMissionInfo != null)
		{
			guildMissionInfo.IsCompleted = true;
			m_dsBase._0024wHd();
		}
	}

	public void _0024ieC(int p1, string p2)
	{
		GuildMissionInfo guildMissionInfo = _0024feC(p1);
		if (guildMissionInfo != null && !guildMissionInfo.GetRewardMembers.Contains(p2))
		{
			guildMissionInfo.GetRewardMembers.Add(p2);
			m_dsBase._0024wHd();
		}
	}
}
