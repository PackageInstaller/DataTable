using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class GuildSimpleInfo
{
	[CompilerGenerated]
	private ulong _0024FOA;

	[CompilerGenerated]
	private string _0024gOA;

	[CompilerGenerated]
	private int _0024GOA;

	[CompilerGenerated]
	private UserSummary _0024hOA;

	public ulong GuildId
	{
		[CompilerGenerated]
		get
		{
			return _0024FOA;
		}
		[CompilerGenerated]
		set
		{
			_0024FOA = value;
		}
	}

	public string GuildName
	{
		[CompilerGenerated]
		get
		{
			return _0024gOA;
		}
		[CompilerGenerated]
		set
		{
			_0024gOA = value;
		}
	}

	public int Fight
	{
		[CompilerGenerated]
		get
		{
			return _0024GOA;
		}
		[CompilerGenerated]
		set
		{
			_0024GOA = value;
		}
	}

	public UserSummary Chairman
	{
		[CompilerGenerated]
		get
		{
			return _0024hOA;
		}
		[CompilerGenerated]
		set
		{
			_0024hOA = value;
		}
	}
}
