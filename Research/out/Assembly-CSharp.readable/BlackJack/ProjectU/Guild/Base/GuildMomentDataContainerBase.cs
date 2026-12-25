using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Guild.Base;

public class GuildMomentDataContainerBase : IGuildMomentDataContainerBase
{
	protected GuildMomentDataSectionBase m_dsBase;

	public virtual void _0024MeC(GuildMomentDataSectionBase p1)
	{
		m_dsBase = p1;
	}

	public bool _0024jeC(GuildMomentInfo p1)
	{
		m_dsBase.m_momentInfos.Add(p1);
		m_dsBase._0024wHd();
		return true;
	}

	public GuildMomentInfo _0024JeC(ulong p1)
	{
		return m_dsBase.m_momentInfos.Find((GuildMomentInfo guildMomentInfo) => guildMomentInfo.Seq == p1);
	}

	public bool _0024keC(ulong p1)
	{
		GuildMomentInfo guildMomentInfo = _0024JeC(p1);
		if (guildMomentInfo == null)
		{
			return false;
		}
		m_dsBase.m_momentInfos.Remove(guildMomentInfo);
		m_dsBase._0024wHd();
		return true;
	}

	public List<GuildMomentInfo> _0024KeC()
	{
		return m_dsBase.m_momentInfos;
	}

	public void _0024leC()
	{
		m_dsBase.m_momentInfos.Clear();
		m_dsBase._0024wHd();
	}

	public void _0024LeC(ulong p1, string p2)
	{
		if (_0024JeC(p1) is MomentOfAssistDelegateMission momentOfAssistDelegateMission)
		{
			momentOfAssistDelegateMission.AssistMembers.Add(p2);
			m_dsBase._0024wHd();
		}
	}

	public void _0024meC(ulong p1, string p2)
	{
		if (_0024JeC(p1) is MomentOfCooperateDelegateMission momentOfCooperateDelegateMission)
		{
			momentOfCooperateDelegateMission.AssistUser = p2;
			m_dsBase._0024wHd();
		}
	}
}
