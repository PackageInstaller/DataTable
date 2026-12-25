using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class TeamSetting
{
	public int JoinMinLevel;

	public int JoinMaxLevel;

	public TeamAuthority Authority;

	[CompilerGenerated]
	private ulong _0024rtA;

	public ulong GuildId
	{
		[CompilerGenerated]
		get
		{
			return _0024rtA;
		}
		[CompilerGenerated]
		set
		{
			_0024rtA = value;
		}
	}
}
