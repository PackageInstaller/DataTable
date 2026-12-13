using System;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class GuildInviteInfo
{
	[CompilerGenerated]
	private ulong _0024DjA;

	[CompilerGenerated]
	private DateTime _0024ejA;

	public ulong GuildId
	{
		[CompilerGenerated]
		get
		{
			return _0024DjA;
		}
		[CompilerGenerated]
		set
		{
			_0024DjA = value;
		}
	}

	public DateTime ExpiredTime
	{
		[CompilerGenerated]
		get
		{
			return _0024ejA;
		}
		[CompilerGenerated]
		set
		{
			_0024ejA = value;
		}
	}

	public bool _0024bjb(DateTime _1)
	{
		return _1 >= ExpiredTime;
	}
}
