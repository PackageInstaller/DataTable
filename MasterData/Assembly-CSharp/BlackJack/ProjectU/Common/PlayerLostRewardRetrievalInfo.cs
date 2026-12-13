using System;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class PlayerLostRewardRetrievalInfo
{
	[CompilerGenerated]
	private DateTime _0024doA;

	[CompilerGenerated]
	private int _0024DoA;

	[CompilerGenerated]
	private bool _0024eoA;

	[CompilerGenerated]
	private bool _0024EoA;

	public DateTime TriggerTime
	{
		[CompilerGenerated]
		get
		{
			return _0024doA;
		}
		[CompilerGenerated]
		set
		{
			_0024doA = value;
		}
	}

	public int LostDayCount
	{
		[CompilerGenerated]
		get
		{
			return _0024DoA;
		}
		[CompilerGenerated]
		set
		{
			_0024DoA = value;
		}
	}

	public bool CommonRetrieval
	{
		[CompilerGenerated]
		get
		{
			return _0024eoA;
		}
		[CompilerGenerated]
		set
		{
			_0024eoA = value;
		}
	}

	public bool PaidRetrieval
	{
		[CompilerGenerated]
		get
		{
			return _0024EoA;
		}
		[CompilerGenerated]
		set
		{
			_0024EoA = value;
		}
	}
}
