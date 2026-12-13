using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class PlayerGuildInfo
{
	[CompilerGenerated]
	private ulong _0024BjA;

	[CompilerGenerated]
	private DateTime _0024cjA;

	[CompilerGenerated]
	private bool _0024CjA;

	public List<GuildInviteInfo> InviteInfos = new List<GuildInviteInfo>();

	public ulong GuildId
	{
		[CompilerGenerated]
		get
		{
			return _0024BjA;
		}
		[CompilerGenerated]
		set
		{
			_0024BjA = value;
		}
	}

	public DateTime CanJoinGuildTime
	{
		[CompilerGenerated]
		get
		{
			return _0024cjA;
		}
		[CompilerGenerated]
		set
		{
			_0024cjA = value;
		}
	}

	public bool IsKickOut
	{
		[CompilerGenerated]
		get
		{
			return _0024CjA;
		}
		[CompilerGenerated]
		set
		{
			_0024CjA = value;
		}
	}
}
