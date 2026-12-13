using System;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class SouShenActiveTaskInfo
{
	[CompilerGenerated]
	private DateTime _0024bSA;

	[CompilerGenerated]
	private int _0024BSA;

	public DateTime GetActiveTaskTime
	{
		[CompilerGenerated]
		get
		{
			return _0024bSA;
		}
		[CompilerGenerated]
		set
		{
			_0024bSA = value;
		}
	}

	public int ActiveNumWhenGetReward
	{
		[CompilerGenerated]
		get
		{
			return _0024BSA;
		}
		[CompilerGenerated]
		set
		{
			_0024BSA = value;
		}
	}

	public SouShenActiveTaskInfo()
	{
		GetActiveTaskTime = DateTime.MinValue;
		ActiveNumWhenGetReward = 0;
	}

	public bool _0024Fmb()
	{
		return GetActiveTaskTime != DateTime.MinValue;
	}
}
