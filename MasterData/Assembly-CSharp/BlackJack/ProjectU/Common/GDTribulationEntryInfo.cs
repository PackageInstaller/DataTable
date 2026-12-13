using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class GDTribulationEntryInfo
{
	[CompilerGenerated]
	private readonly int _0024BgA;

	[CompilerGenerated]
	private bool _0024cgA;

	[CompilerGenerated]
	private readonly Dictionary<int, GDTribulationLevelInfo> _0024CgA;

	[CompilerGenerated]
	private int _0024dgA;

	[CompilerGenerated]
	private int _0024DgA;

	[CompilerGenerated]
	private readonly Dictionary<int, GDTribulationSPCharInfo> _0024egA;

	[CompilerGenerated]
	private readonly List<int> _0024EgA;

	[CompilerGenerated]
	private readonly Dictionary<int, int> _0024fgA;

	[CompilerGenerated]
	private int _0024FgA;

	[CompilerGenerated]
	private int _0024ggA;

	[CompilerGenerated]
	private int _0024GgA;

	[CompilerGenerated]
	private int _0024hgA;

	[CompilerGenerated]
	private DateTime _0024HgA;

	[CompilerGenerated]
	private DateTime _0024igA;

	[CompilerGenerated]
	private int _0024IgA;

	[CompilerGenerated]
	private readonly ConfigDataGDTribulationEntryInfo _0024jgA;

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return _0024BgA;
		}
	}

	public bool ResidentConverted
	{
		[CompilerGenerated]
		get
		{
			return _0024cgA;
		}
		[CompilerGenerated]
		set
		{
			_0024cgA = value;
		}
	}

	public Dictionary<int, GDTribulationLevelInfo> LevelInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024CgA;
		}
	}

	public int BossBattleTotalScoreMax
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

	public int BossBattleGetCreditStage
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

	public Dictionary<int, GDTribulationSPCharInfo> SPCharInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024egA;
		}
	}

	public List<int> UnlockFaBaoSlotIds
	{
		[CompilerGenerated]
		get
		{
			return _0024EgA;
		}
	}

	public Dictionary<int, int> StrengthLevelInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024fgA;
		}
	}

	public int FaBaoPointTotal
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

	public int FaBaoPointUsed
	{
		[CompilerGenerated]
		get
		{
			return _0024ggA;
		}
		[CompilerGenerated]
		set
		{
			_0024ggA = value;
		}
	}

	public int FaBaoLevel
	{
		[CompilerGenerated]
		get
		{
			return _0024GgA;
		}
		[CompilerGenerated]
		set
		{
			_0024GgA = value;
		}
	}

	public int FaBaoPointGiveTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024hgA;
		}
		[CompilerGenerated]
		set
		{
			_0024hgA = value;
		}
	}

	public DateTime FaBaoPointLastFreshTime
	{
		[CompilerGenerated]
		get
		{
			return _0024HgA;
		}
		[CompilerGenerated]
		set
		{
			_0024HgA = value;
		}
	}

	public DateTime StartTime
	{
		[CompilerGenerated]
		get
		{
			return _0024igA;
		}
		[CompilerGenerated]
		set
		{
			_0024igA = value;
		}
	}

	public int LeaderCharId
	{
		[CompilerGenerated]
		get
		{
			return _0024IgA;
		}
		[CompilerGenerated]
		set
		{
			_0024IgA = value;
		}
	}

	public ConfigDataGDTribulationEntryInfo Config
	{
		[CompilerGenerated]
		get
		{
			return _0024jgA;
		}
	}

	public GDTribulationEntryInfo(int _1)
	{
		_0024BgA = _1;
		_0024CgA = new Dictionary<int, GDTribulationLevelInfo>();
		BossBattleTotalScoreMax = 0;
		BossBattleGetCreditStage = 0;
		_0024egA = new Dictionary<int, GDTribulationSPCharInfo>();
		_0024EgA = new List<int>();
		FaBaoPointTotal = 0;
		FaBaoPointUsed = 0;
		FaBaoPointGiveTimes = 0;
		FaBaoLevel = 0;
		StartTime = DateTime.MinValue;
		FaBaoPointLastFreshTime = DateTime.MinValue;
		_0024fgA = new Dictionary<int, int>();
		ResidentConverted = false;
		LeaderCharId = 0;
		_0024jgA = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(Id);
		if (Config != null && Config.IsSupportLeader())
		{
			LeaderCharId = Config.DefaultLeaderId;
		}
	}

	public bool _0024vib()
	{
		return !Config.IsResident;
	}

	public int _0024Vib()
	{
		return FaBaoPointTotal - FaBaoPointUsed;
	}

	public int _0024wib()
	{
		return FaBaoLevel;
	}

	public int _0024Wib(int _1)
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

	public int _0024xib(IEnumerable<int> _1)
	{
		int num = 0;
		foreach (int item in _1)
		{
			if (LevelInfos.TryGetValue(item, out var value))
			{
				num += value._0024zib();
			}
		}
		return num;
	}

	public void _0024Xib(IEnumerable<int> _1, HashSet<int> _1)
	{
		foreach (int item in _1)
		{
			if (LevelInfos.TryGetValue(item, out var value))
			{
				value._0024Zib(_1);
			}
		}
	}

	public int _0024yib(int _1)
	{
		int value = 0;
		StrengthLevelInfos.TryGetValue(_1, out value);
		return value;
	}

	public void _0024Yib()
	{
		UnlockFaBaoSlotIds.Clear();
		StrengthLevelInfos.Clear();
		if (SPCharInfos == null)
		{
			return;
		}
		foreach (GDTribulationSPCharInfo value in SPCharInfos.Values)
		{
			value._0024bIb();
		}
	}
}
