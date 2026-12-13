using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BuddhaUnitInfo
{
	[CompilerGenerated]
	private int _0024tbA;

	[CompilerGenerated]
	private DateTime _0024TbA;

	[CompilerGenerated]
	private int _0024ubA;

	public List<int> BoughtAffixIds = new List<int>();

	public Dictionary<int, BuddhaLevelGroupInfo> LevelGroupId2Infos = new Dictionary<int, BuddhaLevelGroupInfo>();

	public ConfigDataBuddhaCityInfo Config;

	private readonly int _0024UbA;

	public int Id => _0024UbA;

	public int SupportPoint
	{
		[CompilerGenerated]
		get
		{
			return _0024tbA;
		}
		[CompilerGenerated]
		set
		{
			_0024tbA = value;
		}
	}

	public DateTime NextRefreshTime
	{
		[CompilerGenerated]
		get
		{
			return _0024TbA;
		}
		[CompilerGenerated]
		set
		{
			_0024TbA = value;
		}
	}

	public int TodayDailyLevelId
	{
		[CompilerGenerated]
		get
		{
			return _0024ubA;
		}
		[CompilerGenerated]
		set
		{
			_0024ubA = value;
		}
	}

	public BuddhaUnitInfo(int _1)
	{
		_0024UbA = _1;
		NextRefreshTime = DateTime.MinValue;
		Config = ConfigDataLoader.Instance.GetConfigDataBuddhaCityInfo(_1);
	}

	public BuddhaLevelInfo _0024aFb(int _1, int _1)
	{
		if (!LevelGroupId2Infos.TryGetValue(_1, out var value))
		{
			return null;
		}
		value.LevelId2Infos.TryGetValue(_1, out var value2);
		return value2;
	}
}
