using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class GuildDataContainerBase : IGuildDataContainerBase
{
	private GuildDataSectionBase _0024oSb;

	public virtual void _0024mBE(GuildDataSectionBase p1)
	{
		_0024oSb = p1;
	}

	public ulong _0024gBE()
	{
		return _0024oSb.m_guildInfo.GuildId;
	}

	public void _0024GBE(ulong p1)
	{
		_0024oSb.m_guildInfo.GuildId = p1;
		_0024oSb._0024wHd();
	}

	public DateTime _0024hBE()
	{
		return _0024oSb.m_guildInfo.CanJoinGuildTime;
	}

	public void _0024HBE(DateTime p1)
	{
		_0024oSb.m_guildInfo.CanJoinGuildTime = p1;
		_0024oSb._0024wHd();
	}

	public void _0024iBE()
	{
		_0024oSb.m_guildInfo.IsKickOut = true;
		_0024oSb._0024wHd();
	}

	public void _0024IBE()
	{
		_0024oSb.m_guildInfo.IsKickOut = false;
		_0024oSb._0024wHd();
	}

	public bool _0024jBE()
	{
		return _0024oSb.m_guildInfo.IsKickOut;
	}

	public List<GuildInviteInfo> _0024JBE()
	{
		return _0024oSb.m_guildInfo.InviteInfos;
	}

	public GuildInviteInfo _0024kBE(ulong p1)
	{
		return _0024oSb.m_guildInfo.InviteInfos.Find((GuildInviteInfo guildInviteInfo) => guildInviteInfo.GuildId == p1);
	}

	public void _0024KBE(GuildInviteInfo p1)
	{
		if (_0024kBE(p1.GuildId) == null)
		{
			int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_GuildInviteMaxCount);
			if (_0024oSb.m_guildInfo.InviteInfos.Count >= configDataConfigableConstInt)
			{
				_0024oSb.m_guildInfo.InviteInfos.RemoveAt(0);
			}
			_0024oSb.m_guildInfo.InviteInfos.Add(p1);
			_0024oSb._0024wHd();
		}
	}

	public void _0024lBE(ulong p1)
	{
		GuildInviteInfo guildInviteInfo = _0024kBE(p1);
		if (guildInviteInfo != null)
		{
			_0024oSb.m_guildInfo.InviteInfos.Remove(guildInviteInfo);
			_0024oSb._0024wHd();
		}
	}

	public void _0024LBE()
	{
		_0024oSb.m_guildInfo.InviteInfos.Clear();
		_0024oSb._0024wHd();
	}
}
