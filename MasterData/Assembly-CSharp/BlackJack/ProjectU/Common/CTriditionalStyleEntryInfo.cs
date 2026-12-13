using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class CTriditionalStyleEntryInfo
{
	[CompilerGenerated]
	private readonly int _0024ZbA;

	[CompilerGenerated]
	private readonly Dictionary<int, CTriditionalStyleLevelInfo> _0024aBA;

	[CompilerGenerated]
	private int _0024ABA;

	public Dictionary<int, int> ExtInfTopDamage = new Dictionary<int, int>();

	[CompilerGenerated]
	private int _0024bBA;

	[CompilerGenerated]
	private readonly Dictionary<int, int> _0024BBA;

	[CompilerGenerated]
	private DateTime _0024cBA;

	[CompilerGenerated]
	private readonly ConfigDataCTriditionalStyleEntryInfo _0024CBA;

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return _0024ZbA;
		}
	}

	public Dictionary<int, CTriditionalStyleLevelInfo> LevelInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024aBA;
		}
	}

	public int InfinitTopDamage
	{
		[CompilerGenerated]
		get
		{
			return _0024ABA;
		}
		[CompilerGenerated]
		set
		{
			_0024ABA = value;
		}
	}

	public int ExtRewardRank
	{
		[CompilerGenerated]
		get
		{
			return _0024bBA;
		}
		[CompilerGenerated]
		set
		{
			_0024bBA = value;
		}
	}

	public Dictionary<int, int> TotalProps
	{
		[CompilerGenerated]
		get
		{
			return _0024BBA;
		}
	}

	public DateTime StartTime
	{
		[CompilerGenerated]
		get
		{
			return _0024cBA;
		}
		[CompilerGenerated]
		set
		{
			_0024cBA = value;
		}
	}

	public ConfigDataCTriditionalStyleEntryInfo Config
	{
		[CompilerGenerated]
		get
		{
			return _0024CBA;
		}
	}

	public CTriditionalStyleEntryInfo(int _1)
	{
		_0024ZbA = _1;
		_0024aBA = new Dictionary<int, CTriditionalStyleLevelInfo>();
		StartTime = DateTime.MinValue;
		_0024BBA = new Dictionary<int, int>();
		_0024CBA = ConfigDataLoader.Instance.GetConfigDataCTriditionalStyleEntryInfo(_1);
		ExtRewardRank = -1;
	}
}
