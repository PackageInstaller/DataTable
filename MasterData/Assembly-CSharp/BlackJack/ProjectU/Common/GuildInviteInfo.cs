using System;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class GuildInviteInfo
{
	[CompilerGenerated]
	private ulong _0024AjA;

	[CompilerGenerated]
	private DateTime _0024bjA;

	public ulong GuildId
	{
		[CompilerGenerated]
		get
		{
			return _0024AjA;
		}
		[CompilerGenerated]
		set
		{
			_0024AjA = value;
		}
	}

	public DateTime ExpiredTime
	{
		[CompilerGenerated]
		get
		{
			return _0024bjA;
		}
		[CompilerGenerated]
		set
		{
			_0024bjA = value;
		}
	}

	public bool _0024YIb(DateTime _1)
	{
		return _1 >= ExpiredTime;
	}
}
