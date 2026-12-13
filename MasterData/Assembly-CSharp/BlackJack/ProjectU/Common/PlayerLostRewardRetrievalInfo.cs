using System;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class PlayerLostRewardRetrievalInfo
{
	[CompilerGenerated]
	private DateTime _0024SnA;

	[CompilerGenerated]
	private int _0024tnA;

	[CompilerGenerated]
	private bool _0024TnA;

	[CompilerGenerated]
	private bool _0024unA;

	public DateTime TriggerTime
	{
		[CompilerGenerated]
		get
		{
			return _0024SnA;
		}
		[CompilerGenerated]
		set
		{
			_0024SnA = value;
		}
	}

	public int LostDayCount
	{
		[CompilerGenerated]
		get
		{
			return _0024tnA;
		}
		[CompilerGenerated]
		set
		{
			_0024tnA = value;
		}
	}

	public bool CommonRetrieval
	{
		[CompilerGenerated]
		get
		{
			return _0024TnA;
		}
		[CompilerGenerated]
		set
		{
			_0024TnA = value;
		}
	}

	public bool PaidRetrieval
	{
		[CompilerGenerated]
		get
		{
			return _0024unA;
		}
		[CompilerGenerated]
		set
		{
			_0024unA = value;
		}
	}
}
