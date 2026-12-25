using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class GDTribulationEntryInfo
{
	[CompilerGenerated]
	private readonly int _0024TgA;

	[CompilerGenerated]
	private bool _0024ugA;

	[CompilerGenerated]
	private readonly Dictionary<int, GDTribulationLevelInfo> _0024UgA;

	[CompilerGenerated]
	private int _0024vgA;

	[CompilerGenerated]
	private int _0024VgA;

	[CompilerGenerated]
	private readonly Dictionary<int, GDTribulationSPCharInfo> _0024wgA;

	[CompilerGenerated]
	private readonly List<int> _0024WgA;

	[CompilerGenerated]
	private readonly Dictionary<int, int> _0024xgA;

	[CompilerGenerated]
	private int _0024XgA;

	[CompilerGenerated]
	private int _0024ygA;

	[CompilerGenerated]
	private int _0024YgA;

	[CompilerGenerated]
	private int _0024zgA;

	[CompilerGenerated]
	private DateTime _0024ZgA;

	[CompilerGenerated]
	private DateTime _0024aGA;

	[CompilerGenerated]
	private int _0024AGA;

	[CompilerGenerated]
	private readonly ConfigDataGDTribulationEntryInfo _0024bGA;

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return _0024TgA;
		}
	}

	public bool ResidentConverted
	{
		[CompilerGenerated]
		get
		{
			return _0024ugA;
		}
		[CompilerGenerated]
		set
		{
			_0024ugA = value;
		}
	}

	public Dictionary<int, GDTribulationLevelInfo> LevelInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024UgA;
		}
	}

	public int BossBattleTotalScoreMax
	{
		[CompilerGenerated]
		get
		{
			return _0024vgA;
		}
		[CompilerGenerated]
		set
		{
			_0024vgA = value;
		}
	}

	public int BossBattleGetCreditStage
	{
		[CompilerGenerated]
		get
		{
			return _0024VgA;
		}
		[CompilerGenerated]
		set
		{
			_0024VgA = value;
		}
	}

	public Dictionary<int, GDTribulationSPCharInfo> SPCharInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024wgA;
		}
	}

	public List<int> UnlockFaBaoSlotIds
	{
		[CompilerGenerated]
		get
		{
			return _0024WgA;
		}
	}

	public Dictionary<int, int> StrengthLevelInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024xgA;
		}
	}

	public int FaBaoPointTotal
	{
		[CompilerGenerated]
		get
		{
			return _0024XgA;
		}
		[CompilerGenerated]
		set
		{
			_0024XgA = value;
		}
	}

	public int FaBaoPointUsed
	{
		[CompilerGenerated]
		get
		{
			return _0024ygA;
		}
		[CompilerGenerated]
		set
		{
			_0024ygA = value;
		}
	}

	public int FaBaoLevel
	{
		[CompilerGenerated]
		get
		{
			return _0024YgA;
		}
		[CompilerGenerated]
		set
		{
			_0024YgA = value;
		}
	}

	public int FaBaoPointGiveTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024zgA;
		}
		[CompilerGenerated]
		set
		{
			_0024zgA = value;
		}
	}

	public DateTime FaBaoPointLastFreshTime
	{
		[CompilerGenerated]
		get
		{
			return _0024ZgA;
		}
		[CompilerGenerated]
		set
		{
			_0024ZgA = value;
		}
	}

	public DateTime StartTime
	{
		[CompilerGenerated]
		get
		{
			return _0024aGA;
		}
		[CompilerGenerated]
		set
		{
			_0024aGA = value;
		}
	}

	public int LeaderCharId
	{
		[CompilerGenerated]
		get
		{
			return _0024AGA;
		}
		[CompilerGenerated]
		set
		{
			_0024AGA = value;
		}
	}

	public ConfigDataGDTribulationEntryInfo Config
	{
		[CompilerGenerated]
		get
		{
			return _0024bGA;
		}
	}

	public GDTribulationEntryInfo(int p1)
	{
		_0024TgA = p1;
		_0024UgA = new Dictionary<int, GDTribulationLevelInfo>();
		BossBattleTotalScoreMax = 0;
		BossBattleGetCreditStage = 0;
		_0024wgA = new Dictionary<int, GDTribulationSPCharInfo>();
		_0024WgA = new List<int>();
		FaBaoPointTotal = 0;
		FaBaoPointUsed = 0;
		FaBaoPointGiveTimes = 0;
		FaBaoLevel = 0;
		StartTime = DateTime.MinValue;
		FaBaoPointLastFreshTime = DateTime.MinValue;
		_0024xgA = new Dictionary<int, int>();
		ResidentConverted = false;
		LeaderCharId = 0;
		_0024bGA = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(Id);
		if (Config != null && Config.IsSupportLeader())
		{
			LeaderCharId = Config.DefaultLeaderId;
		}
	}

	public bool _0024bjb()
	{
		return !Config.IsResident;
	}

	public int _0024Bjb()
	{
		return FaBaoPointTotal - FaBaoPointUsed;
	}

	public int _0024cjb()
	{
		return FaBaoLevel;
	}

	public int _0024Cjb(int p1)
	{
		foreach (KeyValuePair<int, GDTribulationSPCharInfo> sPCharInfo in SPCharInfos)
		{
			GDTribulationSPCharInfo value = sPCharInfo.Value;
			if (value.TreasureIdEquiped == p1)
			{
				return value.CharId;
			}
		}
		return 0;
	}

	public int _0024djb(IEnumerable<int> p1)
	{
		int num = 0;
		foreach (int item in p1)
		{
			if (LevelInfos.TryGetValue(item, out var value))
			{
				num += value._0024fjb();
			}
		}
		return num;
	}

	public void _0024Djb(IEnumerable<int> p1, HashSet<int> p2)
	{
		foreach (int item in p1)
		{
			if (LevelInfos.TryGetValue(item, out var value))
			{
				value._0024Fjb(p2);
			}
		}
	}

	public int _0024ejb(int p1)
	{
		int value = 0;
		StrengthLevelInfos.TryGetValue(p1, out value);
		return value;
	}

	public void _0024Ejb()
	{
		UnlockFaBaoSlotIds.Clear();
		StrengthLevelInfos.Clear();
		if (SPCharInfos == null)
		{
			return;
		}
		foreach (GDTribulationSPCharInfo value in SPCharInfos.Values)
		{
			value._0024hjb();
		}
	}
}
