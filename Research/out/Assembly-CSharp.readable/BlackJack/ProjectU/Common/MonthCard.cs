using System;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class MonthCard
{
	[CompilerGenerated]
	private int _0024LpA;

	[CompilerGenerated]
	private DateTime _0024mpA;

	[CompilerGenerated]
	private bool _0024MpA;

	[CompilerGenerated]
	private bool _0024npA;

	public int CardId
	{
		[CompilerGenerated]
		get
		{
			return _0024LpA;
		}
		[CompilerGenerated]
		set
		{
			_0024LpA = value;
		}
	}

	public DateTime ExpiredTime
	{
		[CompilerGenerated]
		get
		{
			return _0024mpA;
		}
		[CompilerGenerated]
		set
		{
			_0024mpA = value;
		}
	}

	public bool IsSendBeforeExpireMail
	{
		[CompilerGenerated]
		get
		{
			return _0024MpA;
		}
		[CompilerGenerated]
		set
		{
			_0024MpA = value;
		}
	}

	public bool IsSendAfterExpireMail
	{
		[CompilerGenerated]
		get
		{
			return _0024npA;
		}
		[CompilerGenerated]
		set
		{
			_0024npA = value;
		}
	}
}
