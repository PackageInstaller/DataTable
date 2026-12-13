using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class AppointCompleteInfo
{
	[CompilerGenerated]
	private int _0024Ly;

	[CompilerGenerated]
	private GameFunctionType _0024my;

	public List<BagItem> Rewards = new List<BagItem>();

	public DateTime NextStartTime = DateTime.MinValue;

	[CompilerGenerated]
	private int _0024My;

	[CompilerGenerated]
	private int _0024ny;

	public int AppointInfoId
	{
		[CompilerGenerated]
		get
		{
			return _0024Ly;
		}
		[CompilerGenerated]
		set
		{
			_0024Ly = value;
		}
	}

	public GameFunctionType UseDailyRewardFunctionType
	{
		[CompilerGenerated]
		get
		{
			return _0024my;
		}
		[CompilerGenerated]
		set
		{
			_0024my = value;
		}
	}

	public int AutoUseEnergyFishCount
	{
		[CompilerGenerated]
		get
		{
			return _0024My;
		}
		[CompilerGenerated]
		set
		{
			_0024My = value;
		}
	}

	public int AutoUseBoxEnergyCount
	{
		[CompilerGenerated]
		get
		{
			return _0024ny;
		}
		[CompilerGenerated]
		set
		{
			_0024ny = value;
		}
	}
}
