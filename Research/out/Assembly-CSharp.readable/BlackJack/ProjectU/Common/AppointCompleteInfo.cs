using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class AppointCompleteInfo
{
	[CompilerGenerated]
	private int _0024fY;

	[CompilerGenerated]
	private GameFunctionType _0024FY;

	public List<BagItem> Rewards = new List<BagItem>();

	public DateTime NextStartTime = DateTime.MinValue;

	[CompilerGenerated]
	private int _0024gY;

	[CompilerGenerated]
	private int _0024GY;

	public int AppointInfoId
	{
		[CompilerGenerated]
		get
		{
			return _0024fY;
		}
		[CompilerGenerated]
		set
		{
			_0024fY = value;
		}
	}

	public GameFunctionType UseDailyRewardFunctionType
	{
		[CompilerGenerated]
		get
		{
			return _0024FY;
		}
		[CompilerGenerated]
		set
		{
			_0024FY = value;
		}
	}

	public int AutoUseEnergyFishCount
	{
		[CompilerGenerated]
		get
		{
			return _0024gY;
		}
		[CompilerGenerated]
		set
		{
			_0024gY = value;
		}
	}

	public int AutoUseBoxEnergyCount
	{
		[CompilerGenerated]
		get
		{
			return _0024GY;
		}
		[CompilerGenerated]
		set
		{
			_0024GY = value;
		}
	}
}
