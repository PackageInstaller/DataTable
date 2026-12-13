using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class AppointCompleteInfo
{
	[CompilerGenerated]
	private int _0024Oy;

	[CompilerGenerated]
	private GameFunctionType _0024py;

	public List<BagItem> Rewards = new List<BagItem>();

	public DateTime NextStartTime = DateTime.MinValue;

	[CompilerGenerated]
	private int _0024Py;

	[CompilerGenerated]
	private int _0024qy;

	public int AppointInfoId
	{
		[CompilerGenerated]
		get
		{
			return _0024Oy;
		}
		[CompilerGenerated]
		set
		{
			_0024Oy = value;
		}
	}

	public GameFunctionType UseDailyRewardFunctionType
	{
		[CompilerGenerated]
		get
		{
			return _0024py;
		}
		[CompilerGenerated]
		set
		{
			_0024py = value;
		}
	}

	public int AutoUseEnergyFishCount
	{
		[CompilerGenerated]
		get
		{
			return _0024Py;
		}
		[CompilerGenerated]
		set
		{
			_0024Py = value;
		}
	}

	public int AutoUseBoxEnergyCount
	{
		[CompilerGenerated]
		get
		{
			return _0024qy;
		}
		[CompilerGenerated]
		set
		{
			_0024qy = value;
		}
	}
}
