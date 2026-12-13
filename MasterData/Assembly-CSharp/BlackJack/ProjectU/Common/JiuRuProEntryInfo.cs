using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class JiuRuProEntryInfo
{
	[CompilerGenerated]
	private int _0024QjA;

	[CompilerGenerated]
	private int _0024rjA;

	[CompilerGenerated]
	private int _0024RjA;

	[CompilerGenerated]
	private int _0024sjA;

	[CompilerGenerated]
	private int _0024SjA;

	public List<int> SelectAffixIds = new List<int>();

	[CompilerGenerated]
	private bool _0024tjA;

	[CompilerGenerated]
	private DateTime _0024TjA;

	[CompilerGenerated]
	private DateTime _0024ujA;

	public ConfigDataJiuRuProEntryInfo Config => ConfigDataLoader.Instance.GetConfigDataJiuRuProEntryInfo(EntryId);

	public int EntryId
	{
		[CompilerGenerated]
		get
		{
			return _0024QjA;
		}
		[CompilerGenerated]
		set
		{
			_0024QjA = value;
		}
	}

	public int TopLevel
	{
		[CompilerGenerated]
		get
		{
			return _0024rjA;
		}
		[CompilerGenerated]
		set
		{
			_0024rjA = value;
		}
	}

	public int BattleHeighLevel
	{
		[CompilerGenerated]
		get
		{
			return _0024RjA;
		}
		[CompilerGenerated]
		set
		{
			_0024RjA = value;
		}
	}

	public int BattleHeighLevelRound
	{
		[CompilerGenerated]
		get
		{
			return _0024sjA;
		}
		[CompilerGenerated]
		set
		{
			_0024sjA = value;
		}
	}

	public int TotalBattleNum
	{
		[CompilerGenerated]
		get
		{
			return _0024SjA;
		}
		[CompilerGenerated]
		set
		{
			_0024SjA = value;
		}
	}

	public bool GetRankReward
	{
		[CompilerGenerated]
		get
		{
			return _0024tjA;
		}
		[CompilerGenerated]
		set
		{
			_0024tjA = value;
		}
	}

	public DateTime StartTime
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

	public DateTime EndTime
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

	public static int _0024ejb(int _1, int _1)
	{
		return _1 * 10000 + (ConfigDataJiuRuProEntryInfo.TURNROUND_MAX - _1);
	}

	public static void _0024Ejb(int _1, ref int _1, ref int _1)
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

	public int _0024fjb()
	{
		if (BattleHeighLevel <= 0)
		{
			return 0;
		}
		return _0024ejb(BattleHeighLevel, BattleHeighLevelRound);
	}
}
