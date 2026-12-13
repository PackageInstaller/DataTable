using System;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class SouShenActiveTaskInfo
{
	[CompilerGenerated]
	private DateTime _0024QRA;

	[CompilerGenerated]
	private int _0024rRA;

	public DateTime GetActiveTaskTime
	{
		[CompilerGenerated]
		get
		{
			return _0024QRA;
		}
		[CompilerGenerated]
		set
		{
			_0024QRA = value;
		}
	}

	public int ActiveNumWhenGetReward
	{
		[CompilerGenerated]
		get
		{
			return _0024rRA;
		}
		[CompilerGenerated]
		set
		{
			_0024rRA = value;
		}
	}

	public SouShenActiveTaskInfo()
	{
		GetActiveTaskTime = DateTime.MinValue;
		ActiveNumWhenGetReward = 0;
	}

	public bool _0024cmb()
	{
		return GetActiveTaskTime != DateTime.MinValue;
	}
}
