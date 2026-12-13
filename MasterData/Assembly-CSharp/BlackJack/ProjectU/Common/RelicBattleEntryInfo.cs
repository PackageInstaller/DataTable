using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class RelicBattleEntryInfo
{
	[CompilerGenerated]
	private readonly int _0024qNA;

	[CompilerGenerated]
	private readonly Dictionary<int, RelicBattleLevelInfo> _0024QNA;

	[CompilerGenerated]
	private readonly Dictionary<int, int> _0024rNA;

	[CompilerGenerated]
	private int _0024RNA;

	[CompilerGenerated]
	private readonly Dictionary<int, int> _0024sNA;

	[CompilerGenerated]
	private int _0024SNA;

	[CompilerGenerated]
	private int _0024tNA;

	[CompilerGenerated]
	private readonly Dictionary<int, int> _0024TNA;

	[CompilerGenerated]
	private int _0024uNA;

	[CompilerGenerated]
	private int _0024UNA;

	[CompilerGenerated]
	private DateTime _0024vNA;

	[CompilerGenerated]
	private DateTime _0024VNA;

	[CompilerGenerated]
	private readonly ConfigDataRelicBattleEntryInfo _0024wNA;

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return _0024qNA;
		}
	}

	public Dictionary<int, RelicBattleLevelInfo> LevelInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024QNA;
		}
	}

	public Dictionary<int, int> HisTotalDamage
	{
		[CompilerGenerated]
		get
		{
			return _0024rNA;
		}
	}

	public int HisTotalDamageRank
	{
		[CompilerGenerated]
		get
		{
			return _0024RNA;
		}
		[CompilerGenerated]
		set
		{
			_0024RNA = value;
		}
	}

	public Dictionary<int, int> HisDamage
	{
		[CompilerGenerated]
		get
		{
			return _0024sNA;
		}
	}

	public int HisDamageRank
	{
		[CompilerGenerated]
		get
		{
			return _0024SNA;
		}
		[CompilerGenerated]
		set
		{
			_0024SNA = value;
		}
	}

	public int HisDamageRankCharId
	{
		[CompilerGenerated]
		get
		{
			return _0024tNA;
		}
		[CompilerGenerated]
		set
		{
			_0024tNA = value;
		}
	}

	public Dictionary<int, int> HisSkillDamage
	{
		[CompilerGenerated]
		get
		{
			return _0024TNA;
		}
	}

	public int HisSkillRank
	{
		[CompilerGenerated]
		get
		{
			return _0024uNA;
		}
		[CompilerGenerated]
		set
		{
			_0024uNA = value;
		}
	}

	public int HisSkillRankCharId
	{
		[CompilerGenerated]
		get
		{
			return _0024UNA;
		}
		[CompilerGenerated]
		set
		{
			_0024UNA = value;
		}
	}

	public DateTime StartTime
	{
		[CompilerGenerated]
		get
		{
			return _0024vNA;
		}
		[CompilerGenerated]
		set
		{
			_0024vNA = value;
		}
	}

	public DateTime EndTime
	{
		[CompilerGenerated]
		get
		{
			return _0024VNA;
		}
		[CompilerGenerated]
		set
		{
			_0024VNA = value;
		}
	}

	public ConfigDataRelicBattleEntryInfo Config
	{
		[CompilerGenerated]
		get
		{
			return _0024wNA;
		}
	}

	public RelicBattleEntryInfo(int _1)
	{
		_0024qNA = _1;
		_0024QNA = new Dictionary<int, RelicBattleLevelInfo>();
		_0024rNA = new Dictionary<int, int>();
		HisTotalDamageRank = 0;
		_0024sNA = new Dictionary<int, int>();
		HisDamageRank = 0;
		_0024TNA = new Dictionary<int, int>();
		HisSkillRank = 0;
		StartTime = DateTime.MinValue;
		EndTime = DateTime.MinValue;
		_0024wNA = ConfigDataLoader.Instance.GetConfigDataRelicBattleEntryInfo(_1);
	}

	public bool _0024EKb(DateTime _1)
	{
		if (EndTime > _1)
		{
			return false;
		}
		if (HisTotalDamageRank == 0 || HisDamageRank == 0 || HisSkillRank == 0)
		{
			return true;
		}
		return false;
	}

	public int _0024fKb(IEnumerable<int> _1)
	{
		int num = 0;
		foreach (int item in _1)
		{
			if (LevelInfos.TryGetValue(item, out var value))
			{
				num += value._0024hKb();
			}
		}
		return num;
	}

	public int _0024FKb(int _1)
	{
		if (!HisTotalDamage.TryGetValue(_1, out var value))
		{
			return 0;
		}
		return value;
	}

	public int _0024gKb(int _1)
	{
		if (!HisDamage.TryGetValue(_1, out var value))
		{
			return 0;
		}
		return value;
	}

	public int _0024GKb(int _1)
	{
		if (!HisSkillDamage.TryGetValue(_1, out var value))
		{
			return 0;
		}
		return value;
	}
}
