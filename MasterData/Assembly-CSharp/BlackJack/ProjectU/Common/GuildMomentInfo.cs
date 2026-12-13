using System;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public abstract class GuildMomentInfo
{
	[CompilerGenerated]
	private string _0024lHA;

	[CompilerGenerated]
	private DateTime _0024LHA;

	[CompilerGenerated]
	private ulong _0024mHA;

	[CompilerGenerated]
	private GuildMomentType _0024MHA;

	public string UserId
	{
		[CompilerGenerated]
		get
		{
			return _0024lHA;
		}
		[CompilerGenerated]
		set
		{
			_0024lHA = value;
		}
	}

	public DateTime SendTime
	{
		[CompilerGenerated]
		get
		{
			return _0024LHA;
		}
		[CompilerGenerated]
		set
		{
			_0024LHA = value;
		}
	}

	public ulong Seq
	{
		[CompilerGenerated]
		get
		{
			return _0024mHA;
		}
		[CompilerGenerated]
		set
		{
			_0024mHA = value;
		}
	}

	public GuildMomentType MomentType
	{
		[CompilerGenerated]
		get
		{
			return _0024MHA;
		}
		[CompilerGenerated]
		set
		{
			_0024MHA = value;
		}
	}
}
