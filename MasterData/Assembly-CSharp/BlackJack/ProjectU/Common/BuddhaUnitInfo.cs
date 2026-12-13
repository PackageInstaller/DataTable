using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BuddhaUnitInfo
{
	[CompilerGenerated]
	private int _0024wbA;

	[CompilerGenerated]
	private DateTime _0024WbA;

	[CompilerGenerated]
	private int _0024xbA;

	public List<int> BoughtAffixIds = new List<int>();

	public Dictionary<int, BuddhaLevelGroupInfo> LevelGroupId2Infos = new Dictionary<int, BuddhaLevelGroupInfo>();

	public ConfigDataBuddhaCityInfo Config;

	private readonly int _0024XbA;

	public int Id => _0024XbA;

	public int SupportPoint
	{
		[CompilerGenerated]
		get
		{
			return _0024wbA;
		}
		[CompilerGenerated]
		set
		{
			_0024wbA = value;
		}
	}

	public DateTime NextRefreshTime
	{
		[CompilerGenerated]
		get
		{
			return _0024WbA;
		}
		[CompilerGenerated]
		set
		{
			_0024WbA = value;
		}
	}

	public int TodayDailyLevelId
	{
		[CompilerGenerated]
		get
		{
			return _0024xbA;
		}
		[CompilerGenerated]
		set
		{
			_0024xbA = value;
		}
	}

	public BuddhaUnitInfo(int _1)
	{
		_0024XbA = _1;
		NextRefreshTime = DateTime.MinValue;
		Config = ConfigDataLoader.Instance.GetConfigDataBuddhaCityInfo(_1);
	}

	public BuddhaLevelInfo _0024BFb(int _1, int _1)
	{
		if (!LevelGroupId2Infos.TryGetValue(_1, out var value))
		{
			return null;
		}
		value.LevelId2Infos.TryGetValue(_1, out var value2);
		return value2;
	}
}
