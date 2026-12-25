using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class JiuRuProEntryInfo
{
	[CompilerGenerated]
	private int _0024LJA;

	[CompilerGenerated]
	private int _0024mJA;

	[CompilerGenerated]
	private int _0024MJA;

	[CompilerGenerated]
	private int _0024nJA;

	[CompilerGenerated]
	private int _0024NJA;

	public List<int> SelectAffixIds = new List<int>();

	[CompilerGenerated]
	private bool _0024oJA;

	[CompilerGenerated]
	private DateTime _0024OJA;

	[CompilerGenerated]
	private DateTime _0024pJA;

	public ConfigDataJiuRuProEntryInfo Config => ConfigDataLoader.Instance.GetConfigDataJiuRuProEntryInfo(EntryId);

	public int EntryId
	{
		[CompilerGenerated]
		get
		{
			return _0024LJA;
		}
		[CompilerGenerated]
		set
		{
			_0024LJA = value;
		}
	}

	public int TopLevel
	{
		[CompilerGenerated]
		get
		{
			return _0024mJA;
		}
		[CompilerGenerated]
		set
		{
			_0024mJA = value;
		}
	}

	public int BattleHeighLevel
	{
		[CompilerGenerated]
		get
		{
			return _0024MJA;
		}
		[CompilerGenerated]
		set
		{
			_0024MJA = value;
		}
	}

	public int BattleHeighLevelRound
	{
		[CompilerGenerated]
		get
		{
			return _0024nJA;
		}
		[CompilerGenerated]
		set
		{
			_0024nJA = value;
		}
	}

	public int TotalBattleNum
	{
		[CompilerGenerated]
		get
		{
			return _0024NJA;
		}
		[CompilerGenerated]
		set
		{
			_0024NJA = value;
		}
	}

	public bool GetRankReward
	{
		[CompilerGenerated]
		get
		{
			return _0024oJA;
		}
		[CompilerGenerated]
		set
		{
			_0024oJA = value;
		}
	}

	public DateTime StartTime
	{
		[CompilerGenerated]
		get
		{
			return _0024OJA;
		}
		[CompilerGenerated]
		set
		{
			_0024OJA = value;
		}
	}

	public DateTime EndTime
	{
		[CompilerGenerated]
		get
		{
			return _0024pJA;
		}
		[CompilerGenerated]
		set
		{
			_0024pJA = value;
		}
	}

	public static int _0024MJb(int p1, int p2)
	{
		return p1 * 10000 + (ConfigDataJiuRuProEntryInfo.TURNROUND_MAX - p2);
	}

	public static void _0024nJb(int p1, ref int p2, ref int p3)
	{
		p2 = p1 / 10000;
		p3 = ConfigDataJiuRuProEntryInfo.TURNROUND_MAX - (p1 - p2 * 10000);
		if (p2 <= 0)
		{
			p2 = 1;
		}
		if (p3 <= 0)
		{
			p3 = ConfigDataJiuRuProEntryInfo.TURNROUND_MAX;
		}
	}

	public JiuRuProEntryInfo()
	{
		GetRankReward = false;
	}

	public int _0024NJb()
	{
		if (BattleHeighLevel <= 0)
		{
			return 0;
		}
		return _0024MJb(BattleHeighLevel, BattleHeighLevelRound);
	}
}
