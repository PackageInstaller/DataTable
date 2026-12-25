using System;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class SouShenActiveTaskInfo
{
	[CompilerGenerated]
	private DateTime _0024uSA;

	[CompilerGenerated]
	private int _0024USA;

	public DateTime GetActiveTaskTime
	{
		[CompilerGenerated]
		get
		{
			return _0024uSA;
		}
		[CompilerGenerated]
		set
		{
			_0024uSA = value;
		}
	}

	public int ActiveNumWhenGetReward
	{
		[CompilerGenerated]
		get
		{
			return _0024USA;
		}
		[CompilerGenerated]
		set
		{
			_0024USA = value;
		}
	}

	public SouShenActiveTaskInfo()
	{
		GetActiveTaskTime = DateTime.MinValue;
		ActiveNumWhenGetReward = 0;
	}

	public bool _0024LMb()
	{
		return GetActiveTaskTime != DateTime.MinValue;
	}
}
