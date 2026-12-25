using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class GuildCreateInfo
{
	[CompilerGenerated]
	private ulong _0024siA;

	[CompilerGenerated]
	private string _0024SiA;

	[CompilerGenerated]
	private string _0024tiA;

	[CompilerGenerated]
	private bool _0024TiA;

	[CompilerGenerated]
	private GuildMemberInfo _0024uiA;

	public ulong GuildId
	{
		[CompilerGenerated]
		get
		{
			return _0024siA;
		}
		[CompilerGenerated]
		set
		{
			_0024siA = value;
		}
	}

	public string GuildName
	{
		[CompilerGenerated]
		get
		{
			return _0024SiA;
		}
		[CompilerGenerated]
		set
		{
			_0024SiA = value;
		}
	}

	public string Announcement
	{
		[CompilerGenerated]
		get
		{
			return _0024tiA;
		}
		[CompilerGenerated]
		set
		{
			_0024tiA = value;
		}
	}

	public bool AutoJoin
	{
		[CompilerGenerated]
		get
		{
			return _0024TiA;
		}
		[CompilerGenerated]
		set
		{
			_0024TiA = value;
		}
	}

	public GuildMemberInfo Creator
	{
		[CompilerGenerated]
		get
		{
			return _0024uiA;
		}
		[CompilerGenerated]
		set
		{
			_0024uiA = value;
		}
	}
}
