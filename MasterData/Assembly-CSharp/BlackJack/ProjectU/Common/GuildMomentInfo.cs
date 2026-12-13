using System;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public abstract class GuildMomentInfo
{
	[CompilerGenerated]
	private string _0024iHA;

	[CompilerGenerated]
	private DateTime _0024IHA;

	[CompilerGenerated]
	private ulong _0024jHA;

	[CompilerGenerated]
	private GuildMomentType _0024JHA;

	public string UserId
	{
		[CompilerGenerated]
		get
		{
			return _0024iHA;
		}
		[CompilerGenerated]
		set
		{
			_0024iHA = value;
		}
	}

	public DateTime SendTime
	{
		[CompilerGenerated]
		get
		{
			return _0024IHA;
		}
		[CompilerGenerated]
		set
		{
			_0024IHA = value;
		}
	}

	public ulong Seq
	{
		[CompilerGenerated]
		get
		{
			return _0024jHA;
		}
		[CompilerGenerated]
		set
		{
			_0024jHA = value;
		}
	}

	public GuildMomentType MomentType
	{
		[CompilerGenerated]
		get
		{
			return _0024JHA;
		}
		[CompilerGenerated]
		set
		{
			_0024JHA = value;
		}
	}
}
