using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class PlayerGuildInfo
{
	[CompilerGenerated]
	private ulong _0024WjA;

	[CompilerGenerated]
	private DateTime _0024xjA;

	[CompilerGenerated]
	private bool _0024XjA;

	public List<GuildInviteInfo> InviteInfos = new List<GuildInviteInfo>();

	public ulong GuildId
	{
		[CompilerGenerated]
		get
		{
			return _0024WjA;
		}
		[CompilerGenerated]
		set
		{
			_0024WjA = value;
		}
	}

	public DateTime CanJoinGuildTime
	{
		[CompilerGenerated]
		get
		{
			return _0024xjA;
		}
		[CompilerGenerated]
		set
		{
			_0024xjA = value;
		}
	}

	public bool IsKickOut
	{
		[CompilerGenerated]
		get
		{
			return _0024XjA;
		}
		[CompilerGenerated]
		set
		{
			_0024XjA = value;
		}
	}
}
