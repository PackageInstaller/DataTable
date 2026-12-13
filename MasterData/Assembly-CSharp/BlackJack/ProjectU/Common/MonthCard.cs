using System;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class MonthCard
{
	[CompilerGenerated]
	private int _0024ioA;

	[CompilerGenerated]
	private DateTime _0024IoA;

	[CompilerGenerated]
	private bool _0024joA;

	[CompilerGenerated]
	private bool _0024JoA;

	public int CardId
	{
		[CompilerGenerated]
		get
		{
			return _0024ioA;
		}
		[CompilerGenerated]
		set
		{
			_0024ioA = value;
		}
	}

	public DateTime ExpiredTime
	{
		[CompilerGenerated]
		get
		{
			return _0024IoA;
		}
		[CompilerGenerated]
		set
		{
			_0024IoA = value;
		}
	}

	public bool IsSendBeforeExpireMail
	{
		[CompilerGenerated]
		get
		{
			return _0024joA;
		}
		[CompilerGenerated]
		set
		{
			_0024joA = value;
		}
	}

	public bool IsSendAfterExpireMail
	{
		[CompilerGenerated]
		get
		{
			return _0024JoA;
		}
		[CompilerGenerated]
		set
		{
			_0024JoA = value;
		}
	}
}
