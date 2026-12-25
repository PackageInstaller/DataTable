using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class JoinTeamInfo
{
	[CompilerGenerated]
	private ulong _0024RtA;

	public List<string> FriendList = new List<string>();

	[CompilerGenerated]
	private int _0024stA;

	public ulong GuildId
	{
		[CompilerGenerated]
		get
		{
			return _0024RtA;
		}
		[CompilerGenerated]
		set
		{
			_0024RtA = value;
		}
	}

	public int PlayerLevel
	{
		[CompilerGenerated]
		get
		{
			return _0024stA;
		}
		[CompilerGenerated]
		set
		{
			_0024stA = value;
		}
	}
}
