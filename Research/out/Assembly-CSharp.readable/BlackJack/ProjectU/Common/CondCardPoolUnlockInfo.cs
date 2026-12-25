using System;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class CondCardPoolUnlockInfo
{
	[CompilerGenerated]
	private DateTime _0024wpA;

	[CompilerGenerated]
	private DateTime _0024WpA;

	public DateTime StartTime
	{
		[CompilerGenerated]
		get
		{
			return _0024wpA;
		}
		[CompilerGenerated]
		set
		{
			_0024wpA = value;
		}
	}

	public DateTime EndTime
	{
		[CompilerGenerated]
		get
		{
			return _0024WpA;
		}
		[CompilerGenerated]
		set
		{
			_0024WpA = value;
		}
	}
}
