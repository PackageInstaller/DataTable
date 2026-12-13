using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Guild.Base;

public class GuildMissionDataContainerBase : IGuildMissionDataContainerBase
{
	protected GuildMissionDataSectionBase m_dsBase;

	public virtual void _0024RYc(GuildMissionDataSectionBase _1)
	{
		m_dsBase = _1;
	}

	public GuildMissionInfo _0024oYc(int _1)
	{
		return _0024OYc().Find((GuildMissionInfo guildMissionInfo) => guildMissionInfo.MissionId == _1);
	}

	public List<GuildMissionInfo> _0024OYc()
	{
		return m_dsBase.m_guildMissionInfos;
	}

	public bool _0024pYc(GuildMissionInfo _1)
	{
		m_dsBase.m_guildMissionInfos.Add(_1);
		m_dsBase._0024scd();
		return true;
	}

	public bool _0024PYc(int _1)
	{
		GuildMissionInfo guildMissionInfo = _0024oYc(_1);
		if (guildMissionInfo == null)
		{
			return false;
		}
		m_dsBase.m_guildMissionInfos.Remove(guildMissionInfo);
		m_dsBase._0024scd();
		return true;
	}

	public void _0024qYc(int _1, int _1, int _1)
	{
		GuildMissionInfo guildMissionInfo = _0024oYc(_1);
		if (guildMissionInfo != null)
		{
			guildMissionInfo.CompleteCondProgress.set_Item(_1, _1);
			m_dsBase._0024scd();
		}
	}

	public void _0024QYc(int _1)
	{
		GuildMissionInfo guildMissionInfo = _0024oYc(_1);
		if (guildMissionInfo != null)
		{
			guildMissionInfo.IsCompleted = true;
			m_dsBase._0024scd();
		}
	}

	public void _0024rYc(int _1, string _1)
	{
		GuildMissionInfo guildMissionInfo = _0024oYc(_1);
		if (guildMissionInfo != null && !guildMissionInfo.GetRewardMembers.Contains(_1))
		{
			guildMissionInfo.GetRewardMembers.Add(_1);
			m_dsBase._0024scd();
		}
	}
}
