using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class GuildSimpleInfo
{
	[CompilerGenerated]
	private ulong _0024cNA;

	[CompilerGenerated]
	private string _0024CNA;

	[CompilerGenerated]
	private int _0024dNA;

	[CompilerGenerated]
	private UserSummary _0024DNA;

	public ulong GuildId
	{
		[CompilerGenerated]
		get
		{
			return _0024cNA;
		}
		[CompilerGenerated]
		set
		{
			_0024cNA = value;
		}
	}

	public string GuildName
	{
		[CompilerGenerated]
		get
		{
			return _0024CNA;
		}
		[CompilerGenerated]
		set
		{
			_0024CNA = value;
		}
	}

	public int Fight
	{
		[CompilerGenerated]
		get
		{
			return _0024dNA;
		}
		[CompilerGenerated]
		set
		{
			_0024dNA = value;
		}
	}

	public UserSummary Chairman
	{
		[CompilerGenerated]
		get
		{
			return _0024DNA;
		}
		[CompilerGenerated]
		set
		{
			_0024DNA = value;
		}
	}
}
