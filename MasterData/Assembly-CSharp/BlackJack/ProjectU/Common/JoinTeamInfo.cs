using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class JoinTeamInfo
{
	[CompilerGenerated]
	private ulong _0024osA;

	public List<string> FriendList = new List<string>();

	[CompilerGenerated]
	private int _0024OsA;

	public ulong GuildId
	{
		[CompilerGenerated]
		get
		{
			return _0024osA;
		}
		[CompilerGenerated]
		set
		{
			_0024osA = value;
		}
	}

	public int PlayerLevel
	{
		[CompilerGenerated]
		get
		{
			return _0024OsA;
		}
		[CompilerGenerated]
		set
		{
			_0024OsA = value;
		}
	}
}
