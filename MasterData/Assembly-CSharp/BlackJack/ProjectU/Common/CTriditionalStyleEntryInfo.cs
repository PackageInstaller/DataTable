using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class CTriditionalStyleEntryInfo
{
	[CompilerGenerated]
	private readonly int _0024CBA;

	[CompilerGenerated]
	private readonly Dictionary<int, CTriditionalStyleLevelInfo> _0024dBA;

	[CompilerGenerated]
	private int _0024DBA;

	public Dictionary<int, int> ExtInfTopDamage = new Dictionary<int, int>();

	[CompilerGenerated]
	private int _0024eBA;

	[CompilerGenerated]
	private readonly Dictionary<int, int> _0024EBA;

	[CompilerGenerated]
	private DateTime _0024fBA;

	[CompilerGenerated]
	private readonly ConfigDataCTriditionalStyleEntryInfo _0024FBA;

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return _0024CBA;
		}
	}

	public Dictionary<int, CTriditionalStyleLevelInfo> LevelInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024dBA;
		}
	}

	public int InfinitTopDamage
	{
		[CompilerGenerated]
		get
		{
			return _0024DBA;
		}
		[CompilerGenerated]
		set
		{
			_0024DBA = value;
		}
	}

	public int ExtRewardRank
	{
		[CompilerGenerated]
		get
		{
			return _0024eBA;
		}
		[CompilerGenerated]
		set
		{
			_0024eBA = value;
		}
	}

	public Dictionary<int, int> TotalProps
	{
		[CompilerGenerated]
		get
		{
			return _0024EBA;
		}
	}

	public DateTime StartTime
	{
		[CompilerGenerated]
		get
		{
			return _0024fBA;
		}
		[CompilerGenerated]
		set
		{
			_0024fBA = value;
		}
	}

	public ConfigDataCTriditionalStyleEntryInfo Config
	{
		[CompilerGenerated]
		get
		{
			return _0024FBA;
		}
	}

	public CTriditionalStyleEntryInfo(int _1)
	{
		_0024CBA = _1;
		_0024dBA = new Dictionary<int, CTriditionalStyleLevelInfo>();
		StartTime = DateTime.MinValue;
		_0024EBA = new Dictionary<int, int>();
		_0024FBA = ConfigDataLoader.Instance.GetConfigDataCTriditionalStyleEntryInfo(_1);
		ExtRewardRank = -1;
	}
}
