using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class GuildDataContainerBase : IGuildDataContainerBase
{
	private GuildDataSectionBase _0024vpb;

	public virtual void _0024due(GuildDataSectionBase _1)
	{
		_0024vpb = _1;
	}

	public ulong _0024xTe()
	{
		return _0024vpb.m_guildInfo.GuildId;
	}

	public void _0024XTe(ulong _1)
	{
		_0024vpb.m_guildInfo.GuildId = _1;
		_0024vpb._0024scd();
	}

	public DateTime _0024yTe()
	{
		return _0024vpb.m_guildInfo.CanJoinGuildTime;
	}

	public void _0024YTe(DateTime _1)
	{
		_0024vpb.m_guildInfo.CanJoinGuildTime = _1;
		_0024vpb._0024scd();
	}

	public void _0024zTe()
	{
		_0024vpb.m_guildInfo.IsKickOut = true;
		_0024vpb._0024scd();
	}

	public void _0024ZTe()
	{
		_0024vpb.m_guildInfo.IsKickOut = false;
		_0024vpb._0024scd();
	}

	public bool _0024aue()
	{
		return _0024vpb.m_guildInfo.IsKickOut;
	}

	public List<GuildInviteInfo> _0024Aue()
	{
		return _0024vpb.m_guildInfo.InviteInfos;
	}

	public GuildInviteInfo _0024bue(ulong _1)
	{
		return _0024vpb.m_guildInfo.InviteInfos.Find((GuildInviteInfo guildInviteInfo) => guildInviteInfo.GuildId == _1);
	}

	public void _0024Bue(GuildInviteInfo _1)
	{
		if (_0024bue(_1.GuildId) == null)
		{
			int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_GuildInviteMaxCount);
			if (_0024vpb.m_guildInfo.InviteInfos.Count >= configDataConfigableConstInt)
			{
				_0024vpb.m_guildInfo.InviteInfos.RemoveAt(0);
			}
			_0024vpb.m_guildInfo.InviteInfos.Add(_1);
			_0024vpb._0024scd();
		}
	}

	public void _0024cue(ulong _1)
	{
		GuildInviteInfo guildInviteInfo = _0024bue(_1);
		if (guildInviteInfo != null)
		{
			_0024vpb.m_guildInfo.InviteInfos.Remove(guildInviteInfo);
			_0024vpb._0024scd();
		}
	}

	public void _0024Cue()
	{
		_0024vpb.m_guildInfo.InviteInfos.Clear();
		_0024vpb._0024scd();
	}
}
