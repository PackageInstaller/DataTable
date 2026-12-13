using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class GuildCreateInfo
{
	[CompilerGenerated]
	private ulong _0024xHA;

	[CompilerGenerated]
	private string _0024XHA;

	[CompilerGenerated]
	private string _0024yHA;

	[CompilerGenerated]
	private bool _0024YHA;

	[CompilerGenerated]
	private GuildMemberInfo _0024zHA;

	public ulong GuildId
	{
		[CompilerGenerated]
		get
		{
			return _0024xHA;
		}
		[CompilerGenerated]
		set
		{
			_0024xHA = value;
		}
	}

	public string GuildName
	{
		[CompilerGenerated]
		get
		{
			return _0024XHA;
		}
		[CompilerGenerated]
		set
		{
			_0024XHA = value;
		}
	}

	public string Announcement
	{
		[CompilerGenerated]
		get
		{
			return _0024yHA;
		}
		[CompilerGenerated]
		set
		{
			_0024yHA = value;
		}
	}

	public bool AutoJoin
	{
		[CompilerGenerated]
		get
		{
			return _0024YHA;
		}
		[CompilerGenerated]
		set
		{
			_0024YHA = value;
		}
	}

	public GuildMemberInfo Creator
	{
		[CompilerGenerated]
		get
		{
			return _0024zHA;
		}
		[CompilerGenerated]
		set
		{
			_0024zHA = value;
		}
	}
}
