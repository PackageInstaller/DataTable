using System;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class CondCardPoolUnlockInfo
{
	[CompilerGenerated]
	private DateTime _0024SoA;

	[CompilerGenerated]
	private DateTime _0024toA;

	public DateTime StartTime
	{
		[CompilerGenerated]
		get
		{
			return _0024SoA;
		}
		[CompilerGenerated]
		set
		{
			_0024SoA = value;
		}
	}

	public DateTime EndTime
	{
		[CompilerGenerated]
		get
		{
			return _0024toA;
		}
		[CompilerGenerated]
		set
		{
			_0024toA = value;
		}
	}
}
