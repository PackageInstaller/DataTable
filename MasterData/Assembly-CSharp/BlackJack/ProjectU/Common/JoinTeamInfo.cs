using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class JoinTeamInfo
{
	[CompilerGenerated]
	private ulong _0024YSA;

	public List<string> FriendList = new List<string>();

	[CompilerGenerated]
	private int _0024zSA;

	public ulong GuildId
	{
		[CompilerGenerated]
		get
		{
			return _0024YSA;
		}
		[CompilerGenerated]
		set
		{
			_0024YSA = value;
		}
	}

	public int PlayerLevel
	{
		[CompilerGenerated]
		get
		{
			return _0024zSA;
		}
		[CompilerGenerated]
		set
		{
			_0024zSA = value;
		}
	}
}
