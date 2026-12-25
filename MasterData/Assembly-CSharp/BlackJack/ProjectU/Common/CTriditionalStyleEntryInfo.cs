using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class CTriditionalStyleEntryInfo
{
	[CompilerGenerated]
	private readonly int _0024UBA;

	[CompilerGenerated]
	private readonly Dictionary<int, CTriditionalStyleLevelInfo> _0024vBA;

	[CompilerGenerated]
	private int _0024VBA;

	public Dictionary<int, int> ExtInfTopDamage = new Dictionary<int, int>();

	[CompilerGenerated]
	private int _0024wBA;

	[CompilerGenerated]
	private readonly Dictionary<int, int> _0024WBA;

	[CompilerGenerated]
	private DateTime _0024xBA;

	[CompilerGenerated]
	private readonly ConfigDataCTriditionalStyleEntryInfo _0024XBA;

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return _0024UBA;
		}
	}

	public Dictionary<int, CTriditionalStyleLevelInfo> LevelInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024vBA;
		}
	}

	public int InfinitTopDamage
	{
		[CompilerGenerated]
		get
		{
			return _0024VBA;
		}
		[CompilerGenerated]
		set
		{
			_0024VBA = value;
		}
	}

	public int ExtRewardRank
	{
		[CompilerGenerated]
		get
		{
			return _0024wBA;
		}
		[CompilerGenerated]
		set
		{
			_0024wBA = value;
		}
	}

	public Dictionary<int, int> TotalProps
	{
		[CompilerGenerated]
		get
		{
			return _0024WBA;
		}
	}

	public DateTime StartTime
	{
		[CompilerGenerated]
		get
		{
			return _0024xBA;
		}
		[CompilerGenerated]
		set
		{
			_0024xBA = value;
		}
	}

	public ConfigDataCTriditionalStyleEntryInfo Config
	{
		[CompilerGenerated]
		get
		{
			return _0024XBA;
		}
	}

	public CTriditionalStyleEntryInfo(int p1)
	{
		_0024UBA = p1;
		_0024vBA = new Dictionary<int, CTriditionalStyleLevelInfo>();
		StartTime = DateTime.MinValue;
		_0024WBA = new Dictionary<int, int>();
		_0024XBA = ConfigDataLoader.Instance.GetConfigDataCTriditionalStyleEntryInfo(p1);
		ExtRewardRank = -1;
	}
}
