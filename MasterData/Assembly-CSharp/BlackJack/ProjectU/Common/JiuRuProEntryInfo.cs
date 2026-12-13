using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class JiuRuProEntryInfo
{
	[CompilerGenerated]
	private int _0024TjA;

	[CompilerGenerated]
	private int _0024ujA;

	[CompilerGenerated]
	private int _0024UjA;

	[CompilerGenerated]
	private int _0024vjA;

	[CompilerGenerated]
	private int _0024VjA;

	public List<int> SelectAffixIds = new List<int>();

	[CompilerGenerated]
	private bool _0024wjA;

	[CompilerGenerated]
	private DateTime _0024WjA;

	[CompilerGenerated]
	private DateTime _0024xjA;

	public ConfigDataJiuRuProEntryInfo Config => ConfigDataLoader.Instance.GetConfigDataJiuRuProEntryInfo(EntryId);

	public int EntryId
	{
		[CompilerGenerated]
		get
		{
			return _0024TjA;
		}
		[CompilerGenerated]
		set
		{
			_0024TjA = value;
		}
	}

	public int TopLevel
	{
		[CompilerGenerated]
		get
		{
			return _0024ujA;
		}
		[CompilerGenerated]
		set
		{
			_0024ujA = value;
		}
	}

	public int BattleHeighLevel
	{
		[CompilerGenerated]
		get
		{
			return _0024UjA;
		}
		[CompilerGenerated]
		set
		{
			_0024UjA = value;
		}
	}

	public int BattleHeighLevelRound
	{
		[CompilerGenerated]
		get
		{
			return _0024vjA;
		}
		[CompilerGenerated]
		set
		{
			_0024vjA = value;
		}
	}

	public int TotalBattleNum
	{
		[CompilerGenerated]
		get
		{
			return _0024VjA;
		}
		[CompilerGenerated]
		set
		{
			_0024VjA = value;
		}
	}

	public bool GetRankReward
	{
		[CompilerGenerated]
		get
		{
			return _0024wjA;
		}
		[CompilerGenerated]
		set
		{
			_0024wjA = value;
		}
	}

	public DateTime StartTime
	{
		[CompilerGenerated]
		get
		{
			return _0024WjA;
		}
		[CompilerGenerated]
		set
		{
			_0024WjA = value;
		}
	}

	public DateTime EndTime
	{
		[CompilerGenerated]
		get
		{
			return _0024xjA;
		}
		[CompilerGenerated]
		set
		{
			_0024xjA = value;
		}
	}

	public static int _0024Gjb(int _1, int _1)
	{
		return _1 * 10000 + (ConfigDataJiuRuProEntryInfo.TURNROUND_MAX - _1);
	}

	public static void _0024hjb(int _1, ref int _1, ref int _1)
	{
		_1 /= 10000;
		_1 = ConfigDataJiuRuProEntryInfo.TURNROUND_MAX - (_1 - _1 * 10000);
		if (_1 <= 0)
		{
			_1 = 1;
		}
		if (_1 <= 0)
		{
			_1 = ConfigDataJiuRuProEntryInfo.TURNROUND_MAX;
		}
	}

	public JiuRuProEntryInfo()
	{
		GetRankReward = false;
	}

	public int _0024Hjb()
	{
		if (BattleHeighLevel <= 0)
		{
			return 0;
		}
		return _0024Gjb(BattleHeighLevel, BattleHeighLevelRound);
	}
}
