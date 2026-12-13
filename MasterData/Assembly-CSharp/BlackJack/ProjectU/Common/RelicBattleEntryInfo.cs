using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class RelicBattleEntryInfo
{
	[CompilerGenerated]
	private readonly int _0024AOA;

	[CompilerGenerated]
	private readonly Dictionary<int, RelicBattleLevelInfo> _0024bOA;

	[CompilerGenerated]
	private readonly Dictionary<int, int> _0024BOA;

	[CompilerGenerated]
	private int _0024cOA;

	[CompilerGenerated]
	private readonly Dictionary<int, int> _0024COA;

	[CompilerGenerated]
	private int _0024dOA;

	[CompilerGenerated]
	private int _0024DOA;

	[CompilerGenerated]
	private readonly Dictionary<int, int> _0024eOA;

	[CompilerGenerated]
	private int _0024EOA;

	[CompilerGenerated]
	private int _0024fOA;

	[CompilerGenerated]
	private DateTime _0024FOA;

	[CompilerGenerated]
	private DateTime _0024gOA;

	[CompilerGenerated]
	private readonly ConfigDataRelicBattleEntryInfo _0024GOA;

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return _0024AOA;
		}
	}

	public Dictionary<int, RelicBattleLevelInfo> LevelInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024bOA;
		}
	}

	public Dictionary<int, int> HisTotalDamage
	{
		[CompilerGenerated]
		get
		{
			return _0024BOA;
		}
	}

	public int HisTotalDamageRank
	{
		[CompilerGenerated]
		get
		{
			return _0024cOA;
		}
		[CompilerGenerated]
		set
		{
			_0024cOA = value;
		}
	}

	public Dictionary<int, int> HisDamage
	{
		[CompilerGenerated]
		get
		{
			return _0024COA;
		}
	}

	public int HisDamageRank
	{
		[CompilerGenerated]
		get
		{
			return _0024dOA;
		}
		[CompilerGenerated]
		set
		{
			_0024dOA = value;
		}
	}

	public int HisDamageRankCharId
	{
		[CompilerGenerated]
		get
		{
			return _0024DOA;
		}
		[CompilerGenerated]
		set
		{
			_0024DOA = value;
		}
	}

	public Dictionary<int, int> HisSkillDamage
	{
		[CompilerGenerated]
		get
		{
			return _0024eOA;
		}
	}

	public int HisSkillRank
	{
		[CompilerGenerated]
		get
		{
			return _0024EOA;
		}
		[CompilerGenerated]
		set
		{
			_0024EOA = value;
		}
	}

	public int HisSkillRankCharId
	{
		[CompilerGenerated]
		get
		{
			return _0024fOA;
		}
		[CompilerGenerated]
		set
		{
			_0024fOA = value;
		}
	}

	public DateTime StartTime
	{
		[CompilerGenerated]
		get
		{
			return _0024FOA;
		}
		[CompilerGenerated]
		set
		{
			_0024FOA = value;
		}
	}

	public DateTime EndTime
	{
		[CompilerGenerated]
		get
		{
			return _0024gOA;
		}
		[CompilerGenerated]
		set
		{
			_0024gOA = value;
		}
	}

	public ConfigDataRelicBattleEntryInfo Config
	{
		[CompilerGenerated]
		get
		{
			return _0024GOA;
		}
	}

	public RelicBattleEntryInfo(int _1)
	{
		_0024AOA = _1;
		_0024bOA = new Dictionary<int, RelicBattleLevelInfo>();
		_0024BOA = new Dictionary<int, int>();
		HisTotalDamageRank = 0;
		_0024COA = new Dictionary<int, int>();
		HisDamageRank = 0;
		_0024eOA = new Dictionary<int, int>();
		HisSkillRank = 0;
		StartTime = DateTime.MinValue;
		EndTime = DateTime.MinValue;
		_0024GOA = ConfigDataLoader.Instance.GetConfigDataRelicBattleEntryInfo(_1);
	}

	public bool _0024iKb(DateTime _1)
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

	public int _0024IKb(IEnumerable<int> _1)
	{
		int num = 0;
		foreach (int item in _1)
		{
			if (LevelInfos.TryGetValue(item, out var value))
			{
				num += value._0024KKb();
			}
		}
		return num;
	}

	public int _0024jKb(int _1)
	{
		if (!HisTotalDamage.TryGetValue(_1, out var value))
		{
			return 0;
		}
		return value;
	}

	public int _0024JKb(int _1)
	{
		if (!HisDamage.TryGetValue(_1, out var value))
		{
			return 0;
		}
		return value;
	}

	public int _0024kKb(int _1)
	{
		if (!HisSkillDamage.TryGetValue(_1, out var value))
		{
			return 0;
		}
		return value;
	}
}
