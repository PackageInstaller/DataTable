using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class RelicBattleEntryInfo
{
	[CompilerGenerated]
	private readonly int _0024TOA;

	[CompilerGenerated]
	private readonly Dictionary<int, RelicBattleLevelInfo> _0024uOA;

	[CompilerGenerated]
	private readonly Dictionary<int, int> _0024UOA;

	[CompilerGenerated]
	private int _0024vOA;

	[CompilerGenerated]
	private readonly Dictionary<int, int> _0024VOA;

	[CompilerGenerated]
	private int _0024wOA;

	[CompilerGenerated]
	private int _0024WOA;

	[CompilerGenerated]
	private readonly Dictionary<int, int> _0024xOA;

	[CompilerGenerated]
	private int _0024XOA;

	[CompilerGenerated]
	private int _0024yOA;

	[CompilerGenerated]
	private DateTime _0024YOA;

	[CompilerGenerated]
	private DateTime _0024zOA;

	[CompilerGenerated]
	private readonly ConfigDataRelicBattleEntryInfo _0024ZOA;

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return _0024TOA;
		}
	}

	public Dictionary<int, RelicBattleLevelInfo> LevelInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024uOA;
		}
	}

	public Dictionary<int, int> HisTotalDamage
	{
		[CompilerGenerated]
		get
		{
			return _0024UOA;
		}
	}

	public int HisTotalDamageRank
	{
		[CompilerGenerated]
		get
		{
			return _0024vOA;
		}
		[CompilerGenerated]
		set
		{
			_0024vOA = value;
		}
	}

	public Dictionary<int, int> HisDamage
	{
		[CompilerGenerated]
		get
		{
			return _0024VOA;
		}
	}

	public int HisDamageRank
	{
		[CompilerGenerated]
		get
		{
			return _0024wOA;
		}
		[CompilerGenerated]
		set
		{
			_0024wOA = value;
		}
	}

	public int HisDamageRankCharId
	{
		[CompilerGenerated]
		get
		{
			return _0024WOA;
		}
		[CompilerGenerated]
		set
		{
			_0024WOA = value;
		}
	}

	public Dictionary<int, int> HisSkillDamage
	{
		[CompilerGenerated]
		get
		{
			return _0024xOA;
		}
	}

	public int HisSkillRank
	{
		[CompilerGenerated]
		get
		{
			return _0024XOA;
		}
		[CompilerGenerated]
		set
		{
			_0024XOA = value;
		}
	}

	public int HisSkillRankCharId
	{
		[CompilerGenerated]
		get
		{
			return _0024yOA;
		}
		[CompilerGenerated]
		set
		{
			_0024yOA = value;
		}
	}

	public DateTime StartTime
	{
		[CompilerGenerated]
		get
		{
			return _0024YOA;
		}
		[CompilerGenerated]
		set
		{
			_0024YOA = value;
		}
	}

	public DateTime EndTime
	{
		[CompilerGenerated]
		get
		{
			return _0024zOA;
		}
		[CompilerGenerated]
		set
		{
			_0024zOA = value;
		}
	}

	public ConfigDataRelicBattleEntryInfo Config
	{
		[CompilerGenerated]
		get
		{
			return _0024ZOA;
		}
	}

	public RelicBattleEntryInfo(int p1)
	{
		_0024TOA = p1;
		_0024uOA = new Dictionary<int, RelicBattleLevelInfo>();
		_0024UOA = new Dictionary<int, int>();
		HisTotalDamageRank = 0;
		_0024VOA = new Dictionary<int, int>();
		HisDamageRank = 0;
		_0024xOA = new Dictionary<int, int>();
		HisSkillRank = 0;
		StartTime = DateTime.MinValue;
		EndTime = DateTime.MinValue;
		_0024ZOA = ConfigDataLoader.Instance.GetConfigDataRelicBattleEntryInfo(p1);
	}

	public bool _0024olb(DateTime p1)
	{
		if (EndTime > p1)
		{
			return false;
		}
		if (HisTotalDamageRank == 0 || HisDamageRank == 0 || HisSkillRank == 0)
		{
			return true;
		}
		return false;
	}

	public int _0024Olb(IEnumerable<int> p1)
	{
		int num = 0;
		foreach (int item in p1)
		{
			if (LevelInfos.TryGetValue(item, out var value))
			{
				num += value._0024Qlb();
			}
		}
		return num;
	}

	public int _0024plb(int p1)
	{
		if (!HisTotalDamage.TryGetValue(p1, out var value))
		{
			return 0;
		}
		return value;
	}

	public int _0024Plb(int p1)
	{
		if (!HisDamage.TryGetValue(p1, out var value))
		{
			return 0;
		}
		return value;
	}

	public int _0024qlb(int p1)
	{
		if (!HisSkillDamage.TryGetValue(p1, out var value))
		{
			return 0;
		}
		return value;
	}
}
