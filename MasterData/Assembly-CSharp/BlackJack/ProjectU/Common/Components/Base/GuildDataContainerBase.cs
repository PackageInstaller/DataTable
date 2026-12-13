using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class GuildDataContainerBase : IGuildDataContainerBase
{
	private GuildDataSectionBase _0024Rsb;

	public virtual void _0024xaE(GuildDataSectionBase _1)
	{
		_0024Rsb = _1;
	}

	public ulong _0024raE()
	{
		return _0024Rsb.m_guildInfo.GuildId;
	}

	public void _0024RaE(ulong _1)
	{
		_0024Rsb.m_guildInfo.GuildId = _1;
		_0024Rsb._0024uGd();
	}

	public DateTime _0024saE()
	{
		return _0024Rsb.m_guildInfo.CanJoinGuildTime;
	}

	public void _0024SaE(DateTime _1)
	{
		_0024Rsb.m_guildInfo.CanJoinGuildTime = _1;
		_0024Rsb._0024uGd();
	}

	public void _0024taE()
	{
		_0024Rsb.m_guildInfo.IsKickOut = true;
		_0024Rsb._0024uGd();
	}

	public void _0024TaE()
	{
		_0024Rsb.m_guildInfo.IsKickOut = false;
		_0024Rsb._0024uGd();
	}

	public bool _0024uaE()
	{
		return _0024Rsb.m_guildInfo.IsKickOut;
	}

	public List<GuildInviteInfo> _0024UaE()
	{
		return _0024Rsb.m_guildInfo.InviteInfos;
	}

	public GuildInviteInfo _0024vaE(ulong _1)
	{
		return _0024Rsb.m_guildInfo.InviteInfos.Find((GuildInviteInfo guildInviteInfo) => guildInviteInfo.GuildId == _1);
	}

	public void _0024VaE(GuildInviteInfo _1)
	{
		if (_0024vaE(_1.GuildId) == null)
		{
			int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_GuildInviteMaxCount);
			if (_0024Rsb.m_guildInfo.InviteInfos.Count >= configDataConfigableConstInt)
			{
				_0024Rsb.m_guildInfo.InviteInfos.RemoveAt(0);
			}
			_0024Rsb.m_guildInfo.InviteInfos.Add(_1);
			_0024Rsb._0024uGd();
		}
	}

	public void _0024waE(ulong _1)
	{
		GuildInviteInfo guildInviteInfo = _0024vaE(_1);
		if (guildInviteInfo != null)
		{
			_0024Rsb.m_guildInfo.InviteInfos.Remove(guildInviteInfo);
			_0024Rsb._0024uGd();
		}
	}

	public void _0024WaE()
	{
		_0024Rsb.m_guildInfo.InviteInfos.Clear();
		_0024Rsb._0024uGd();
	}
}
