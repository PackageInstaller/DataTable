using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class GuildCreateInfo
{
	[CompilerGenerated]
	private ulong _0024aiA;

	[CompilerGenerated]
	private string _0024AiA;

	[CompilerGenerated]
	private string _0024biA;

	[CompilerGenerated]
	private bool _0024BiA;

	[CompilerGenerated]
	private GuildMemberInfo _0024ciA;

	public ulong GuildId
	{
		[CompilerGenerated]
		get
		{
			return _0024aiA;
		}
		[CompilerGenerated]
		set
		{
			_0024aiA = value;
		}
	}

	public string GuildName
	{
		[CompilerGenerated]
		get
		{
			return _0024AiA;
		}
		[CompilerGenerated]
		set
		{
			_0024AiA = value;
		}
	}

	public string Announcement
	{
		[CompilerGenerated]
		get
		{
			return _0024biA;
		}
		[CompilerGenerated]
		set
		{
			_0024biA = value;
		}
	}

	public bool AutoJoin
	{
		[CompilerGenerated]
		get
		{
			return _0024BiA;
		}
		[CompilerGenerated]
		set
		{
			_0024BiA = value;
		}
	}

	public GuildMemberInfo Creator
	{
		[CompilerGenerated]
		get
		{
			return _0024ciA;
		}
		[CompilerGenerated]
		set
		{
			_0024ciA = value;
		}
	}
}
