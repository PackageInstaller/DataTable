using System;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class GuildInviteInfo
{
	[CompilerGenerated]
	private ulong _0024VjA;

	[CompilerGenerated]
	private DateTime _0024wjA;

	public ulong GuildId
	{
		[CompilerGenerated]
		get
		{
			return _0024VjA;
		}
		[CompilerGenerated]
		set
		{
			_0024VjA = value;
		}
	}

	public DateTime ExpiredTime
	{
		[CompilerGenerated]
		get
		{
			return _0024wjA;
		}
		[CompilerGenerated]
		set
		{
			_0024wjA = value;
		}
	}

	public bool _0024hJb(DateTime p1)
	{
		return p1 >= ExpiredTime;
	}
}
