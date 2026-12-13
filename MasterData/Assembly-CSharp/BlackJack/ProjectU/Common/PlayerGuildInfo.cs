using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class PlayerGuildInfo
{
	[CompilerGenerated]
	private ulong _0024EjA;

	[CompilerGenerated]
	private DateTime _0024fjA;

	[CompilerGenerated]
	private bool _0024FjA;

	public List<GuildInviteInfo> InviteInfos = new List<GuildInviteInfo>();

	public ulong GuildId
	{
		[CompilerGenerated]
		get
		{
			return _0024EjA;
		}
		[CompilerGenerated]
		set
		{
			_0024EjA = value;
		}
	}

	public DateTime CanJoinGuildTime
	{
		[CompilerGenerated]
		get
		{
			return _0024fjA;
		}
		[CompilerGenerated]
		set
		{
			_0024fjA = value;
		}
	}

	public bool IsKickOut
	{
		[CompilerGenerated]
		get
		{
			return _0024FjA;
		}
		[CompilerGenerated]
		set
		{
			_0024FjA = value;
		}
	}
}
