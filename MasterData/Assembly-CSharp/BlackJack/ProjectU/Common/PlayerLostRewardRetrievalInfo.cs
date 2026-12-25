using System;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class PlayerLostRewardRetrievalInfo
{
	[CompilerGenerated]
	private DateTime _0024woA;

	[CompilerGenerated]
	private int _0024WoA;

	[CompilerGenerated]
	private bool _0024xoA;

	[CompilerGenerated]
	private bool _0024XoA;

	public DateTime TriggerTime
	{
		[CompilerGenerated]
		get
		{
			return _0024woA;
		}
		[CompilerGenerated]
		set
		{
			_0024woA = value;
		}
	}

	public int LostDayCount
	{
		[CompilerGenerated]
		get
		{
			return _0024WoA;
		}
		[CompilerGenerated]
		set
		{
			_0024WoA = value;
		}
	}

	public bool CommonRetrieval
	{
		[CompilerGenerated]
		get
		{
			return _0024xoA;
		}
		[CompilerGenerated]
		set
		{
			_0024xoA = value;
		}
	}

	public bool PaidRetrieval
	{
		[CompilerGenerated]
		get
		{
			return _0024XoA;
		}
		[CompilerGenerated]
		set
		{
			_0024XoA = value;
		}
	}
}
