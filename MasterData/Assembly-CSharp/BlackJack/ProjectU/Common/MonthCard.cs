using System;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class MonthCard
{
	[CompilerGenerated]
	private int _0024SOA;

	[CompilerGenerated]
	private DateTime _0024tOA;

	[CompilerGenerated]
	private bool _0024TOA;

	[CompilerGenerated]
	private bool _0024uOA;

	public int CardId
	{
		[CompilerGenerated]
		get
		{
			return _0024SOA;
		}
		[CompilerGenerated]
		set
		{
			_0024SOA = value;
		}
	}

	public DateTime ExpiredTime
	{
		[CompilerGenerated]
		get
		{
			return _0024tOA;
		}
		[CompilerGenerated]
		set
		{
			_0024tOA = value;
		}
	}

	public bool IsSendBeforeExpireMail
	{
		[CompilerGenerated]
		get
		{
			return _0024TOA;
		}
		[CompilerGenerated]
		set
		{
			_0024TOA = value;
		}
	}

	public bool IsSendAfterExpireMail
	{
		[CompilerGenerated]
		get
		{
			return _0024uOA;
		}
		[CompilerGenerated]
		set
		{
			_0024uOA = value;
		}
	}
}
