using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class GDTribulationEntryInfo
{
	[CompilerGenerated]
	private readonly int _0024YFA;

	[CompilerGenerated]
	private bool _0024zFA;

	[CompilerGenerated]
	private readonly Dictionary<int, GDTribulationLevelInfo> _0024ZFA;

	[CompilerGenerated]
	private int _0024agA;

	[CompilerGenerated]
	private int _0024AgA;

	[CompilerGenerated]
	private readonly Dictionary<int, GDTribulationSPCharInfo> _0024bgA;

	[CompilerGenerated]
	private readonly List<int> _0024BgA;

	[CompilerGenerated]
	private readonly Dictionary<int, int> _0024cgA;

	[CompilerGenerated]
	private int _0024CgA;

	[CompilerGenerated]
	private int _0024dgA;

	[CompilerGenerated]
	private int _0024DgA;

	[CompilerGenerated]
	private int _0024egA;

	[CompilerGenerated]
	private DateTime _0024EgA;

	[CompilerGenerated]
	private DateTime _0024fgA;

	[CompilerGenerated]
	private int _0024FgA;

	[CompilerGenerated]
	private readonly ConfigDataGDTribulationEntryInfo _0024ggA;

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return _0024YFA;
		}
	}

	public bool ResidentConverted
	{
		[CompilerGenerated]
		get
		{
			return _0024zFA;
		}
		[CompilerGenerated]
		set
		{
			_0024zFA = value;
		}
	}

	public Dictionary<int, GDTribulationLevelInfo> LevelInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024ZFA;
		}
	}

	public int BossBattleTotalScoreMax
	{
		[CompilerGenerated]
		get
		{
			return _0024agA;
		}
		[CompilerGenerated]
		set
		{
			_0024agA = value;
		}
	}

	public int BossBattleGetCreditStage
	{
		[CompilerGenerated]
		get
		{
			return _0024AgA;
		}
		[CompilerGenerated]
		set
		{
			_0024AgA = value;
		}
	}

	public Dictionary<int, GDTribulationSPCharInfo> SPCharInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024bgA;
		}
	}

	public List<int> UnlockFaBaoSlotIds
	{
		[CompilerGenerated]
		get
		{
			return _0024BgA;
		}
	}

	public Dictionary<int, int> StrengthLevelInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024cgA;
		}
	}

	public int FaBaoPointTotal
	{
		[CompilerGenerated]
		get
		{
			return _0024CgA;
		}
		[CompilerGenerated]
		set
		{
			_0024CgA = value;
		}
	}

	public int FaBaoPointUsed
	{
		[CompilerGenerated]
		get
		{
			return _0024dgA;
		}
		[CompilerGenerated]
		set
		{
			_0024dgA = value;
		}
	}

	public int FaBaoLevel
	{
		[CompilerGenerated]
		get
		{
			return _0024DgA;
		}
		[CompilerGenerated]
		set
		{
			_0024DgA = value;
		}
	}

	public int FaBaoPointGiveTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024egA;
		}
		[CompilerGenerated]
		set
		{
			_0024egA = value;
		}
	}

	public DateTime FaBaoPointLastFreshTime
	{
		[CompilerGenerated]
		get
		{
			return _0024EgA;
		}
		[CompilerGenerated]
		set
		{
			_0024EgA = value;
		}
	}

	public DateTime StartTime
	{
		[CompilerGenerated]
		get
		{
			return _0024fgA;
		}
		[CompilerGenerated]
		set
		{
			_0024fgA = value;
		}
	}

	public int LeaderCharId
	{
		[CompilerGenerated]
		get
		{
			return _0024FgA;
		}
		[CompilerGenerated]
		set
		{
			_0024FgA = value;
		}
	}

	public ConfigDataGDTribulationEntryInfo Config
	{
		[CompilerGenerated]
		get
		{
			return _0024ggA;
		}
	}

	public GDTribulationEntryInfo(int _1)
	{
		_0024YFA = _1;
		_0024ZFA = new Dictionary<int, GDTribulationLevelInfo>();
		BossBattleTotalScoreMax = 0;
		BossBattleGetCreditStage = 0;
		_0024bgA = new Dictionary<int, GDTribulationSPCharInfo>();
		_0024BgA = new List<int>();
		FaBaoPointTotal = 0;
		FaBaoPointUsed = 0;
		FaBaoPointGiveTimes = 0;
		FaBaoLevel = 0;
		StartTime = DateTime.MinValue;
		FaBaoPointLastFreshTime = DateTime.MinValue;
		_0024cgA = new Dictionary<int, int>();
		ResidentConverted = false;
		LeaderCharId = 0;
		_0024ggA = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(Id);
		if (Config != null && Config.IsSupportLeader())
		{
			LeaderCharId = Config.DefaultLeaderId;
		}
	}

	public bool _0024Sib()
	{
		return !Config.IsResident;
	}

	public int _0024tib()
	{
		return FaBaoPointTotal - FaBaoPointUsed;
	}

	public int _0024Tib()
	{
		return FaBaoLevel;
	}

	public int _0024uib(int _1)
	{
		foreach (KeyValuePair<int, GDTribulationSPCharInfo> sPCharInfo in SPCharInfos)
		{
			GDTribulationSPCharInfo value = sPCharInfo.Value;
			if (value.TreasureIdEquiped == _1)
			{
				return value.CharId;
			}
		}
		return 0;
	}

	public int _0024Uib(IEnumerable<int> _1)
	{
		int num = 0;
		foreach (int item in _1)
		{
			if (LevelInfos.TryGetValue(item, out var value))
			{
				num += value._0024Wib();
			}
		}
		return num;
	}

	public void _0024vib(IEnumerable<int> _1, HashSet<int> _1)
	{
		foreach (int item in _1)
		{
			if (LevelInfos.TryGetValue(item, out var value))
			{
				value._0024xib(_1);
			}
		}
	}

	public int _0024Vib(int _1)
	{
		int value = 0;
		StrengthLevelInfos.TryGetValue(_1, out value);
		return value;
	}

	public void _0024wib()
	{
		UnlockFaBaoSlotIds.Clear();
		StrengthLevelInfos.Clear();
		if (SPCharInfos == null)
		{
			return;
		}
		foreach (GDTribulationSPCharInfo value in SPCharInfos.Values)
		{
			value._0024Yib();
		}
	}
}
