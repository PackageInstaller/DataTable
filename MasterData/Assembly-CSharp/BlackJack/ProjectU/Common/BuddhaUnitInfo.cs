using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BuddhaUnitInfo
{
	[CompilerGenerated]
	private int _0024oBA;

	[CompilerGenerated]
	private DateTime _0024OBA;

	[CompilerGenerated]
	private int _0024pBA;

	public List<int> BoughtAffixIds = new List<int>();

	public Dictionary<int, BuddhaLevelGroupInfo> LevelGroupId2Infos = new Dictionary<int, BuddhaLevelGroupInfo>();

	public ConfigDataBuddhaCityInfo Config;

	private readonly int _0024PBA;

	public int Id => _0024PBA;

	public int SupportPoint
	{
		[CompilerGenerated]
		get
		{
			return _0024oBA;
		}
		[CompilerGenerated]
		set
		{
			_0024oBA = value;
		}
	}

	public DateTime NextRefreshTime
	{
		[CompilerGenerated]
		get
		{
			return _0024OBA;
		}
		[CompilerGenerated]
		set
		{
			_0024OBA = value;
		}
	}

	public int TodayDailyLevelId
	{
		[CompilerGenerated]
		get
		{
			return _0024pBA;
		}
		[CompilerGenerated]
		set
		{
			_0024pBA = value;
		}
	}

	public BuddhaUnitInfo(int p1)
	{
		_0024PBA = p1;
		NextRefreshTime = DateTime.MinValue;
		Config = ConfigDataLoader.Instance.GetConfigDataBuddhaCityInfo(p1);
	}

	public BuddhaLevelInfo _0024Hgb(int p1, int p2)
	{
		if (!LevelGroupId2Infos.TryGetValue(p1, out var value))
		{
			return null;
		}
		value.LevelId2Infos.TryGetValue(p2, out var value2);
		return value2;
	}
}
