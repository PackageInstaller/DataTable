using System;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public abstract class GuildMomentInfo
{
	[CompilerGenerated]
	private string _0024diA;

	[CompilerGenerated]
	private DateTime _0024DiA;

	[CompilerGenerated]
	private ulong _0024eiA;

	[CompilerGenerated]
	private GuildMomentType _0024EiA;

	public string UserId
	{
		[CompilerGenerated]
		get
		{
			return _0024diA;
		}
		[CompilerGenerated]
		set
		{
			_0024diA = value;
		}
	}

	public DateTime SendTime
	{
		[CompilerGenerated]
		get
		{
			return _0024DiA;
		}
		[CompilerGenerated]
		set
		{
			_0024DiA = value;
		}
	}

	public ulong Seq
	{
		[CompilerGenerated]
		get
		{
			return _0024eiA;
		}
		[CompilerGenerated]
		set
		{
			_0024eiA = value;
		}
	}

	public GuildMomentType MomentType
	{
		[CompilerGenerated]
		get
		{
			return _0024EiA;
		}
		[CompilerGenerated]
		set
		{
			_0024EiA = value;
		}
	}
}
