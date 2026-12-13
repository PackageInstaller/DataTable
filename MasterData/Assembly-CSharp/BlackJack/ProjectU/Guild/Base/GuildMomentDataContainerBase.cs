using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Guild.Base;

public class GuildMomentDataContainerBase : IGuildMomentDataContainerBase
{
	protected GuildMomentDataSectionBase m_dsBase;

	public virtual void _0024VYc(GuildMomentDataSectionBase _1)
	{
		m_dsBase = _1;
	}

	public bool _0024sYc(GuildMomentInfo _1)
	{
		m_dsBase.m_momentInfos.Add(_1);
		m_dsBase._0024scd();
		return true;
	}

	public GuildMomentInfo _0024SYc(ulong _1)
	{
		return m_dsBase.m_momentInfos.Find((GuildMomentInfo guildMomentInfo) => guildMomentInfo.Seq == _1);
	}

	public bool _0024tYc(ulong _1)
	{
		GuildMomentInfo guildMomentInfo = _0024SYc(_1);
		if (guildMomentInfo == null)
		{
			return false;
		}
		m_dsBase.m_momentInfos.Remove(guildMomentInfo);
		m_dsBase._0024scd();
		return true;
	}

	public List<GuildMomentInfo> _0024TYc()
	{
		return m_dsBase.m_momentInfos;
	}

	public void _0024uYc()
	{
		m_dsBase.m_momentInfos.Clear();
		m_dsBase._0024scd();
	}

	public void _0024UYc(ulong _1, string _1)
	{
		if (_0024SYc(_1) is MomentOfAssistDelegateMission momentOfAssistDelegateMission)
		{
			momentOfAssistDelegateMission.AssistMembers.Add(_1);
			m_dsBase._0024scd();
		}
	}

	public void _0024vYc(ulong _1, string _1)
	{
		if (_0024SYc(_1) is MomentOfCooperateDelegateMission momentOfCooperateDelegateMission)
		{
			momentOfCooperateDelegateMission.AssistUser = _1;
			m_dsBase._0024scd();
		}
	}
}
