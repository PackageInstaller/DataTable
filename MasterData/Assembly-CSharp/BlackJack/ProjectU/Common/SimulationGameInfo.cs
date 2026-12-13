using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class SimulationGameInfo
{
	[CompilerGenerated]
	private int _0024TqA;

	[CompilerGenerated]
	private Dictionary<int, SimulationGameHallTechInfo> _0024uqA;

	[CompilerGenerated]
	private Dictionary<int, SimulationGameTuneTitleInfo> _0024UqA;

	[CompilerGenerated]
	private HashSet<int> _0024vqA;

	[CompilerGenerated]
	private HashSet<int> _0024VqA;

	[CompilerGenerated]
	private Dictionary<int, bool> _0024wqA;

	[CompilerGenerated]
	private int _0024WqA;

	[CompilerGenerated]
	private int _0024xqA;

	[CompilerGenerated]
	private int _0024XqA;

	[CompilerGenerated]
	private int _0024yqA;

	[CompilerGenerated]
	private ConfigDataSimulationGameEntryInfo _0024YqA;

	public int EntryId
	{
		[CompilerGenerated]
		get
		{
			return _0024TqA;
		}
		[CompilerGenerated]
		set
		{
			_0024TqA = value;
		}
	}

	public Dictionary<int, SimulationGameHallTechInfo> HallTechs
	{
		[CompilerGenerated]
		get
		{
			return _0024uqA;
		}
		[CompilerGenerated]
		private set
		{
			_0024uqA = value;
		}
	}

	public Dictionary<int, SimulationGameTuneTitleInfo> UnlockedTuneTitles
	{
		[CompilerGenerated]
		get
		{
			return _0024UqA;
		}
		[CompilerGenerated]
		private set
		{
			_0024UqA = value;
		}
	}

	public HashSet<int> UnlockedActorIds
	{
		[CompilerGenerated]
		get
		{
			return _0024vqA;
		}
		[CompilerGenerated]
		private set
		{
			_0024vqA = value;
		}
	}

	public HashSet<int> RecuritActorIds
	{
		[CompilerGenerated]
		get
		{
			return _0024VqA;
		}
		[CompilerGenerated]
		private set
		{
			_0024VqA = value;
		}
	}

	public Dictionary<int, bool> UnlockComments
	{
		[CompilerGenerated]
		get
		{
			return _0024wqA;
		}
		[CompilerGenerated]
		private set
		{
			_0024wqA = value;
		}
	}

	public int CurFameInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024WqA;
		}
		[CompilerGenerated]
		set
		{
			_0024WqA = value;
		}
	}

	public int CurDay
	{
		[CompilerGenerated]
		get
		{
			return _0024xqA;
		}
		[CompilerGenerated]
		set
		{
			_0024xqA = value;
		}
	}

	public int CurFamePoints
	{
		[CompilerGenerated]
		get
		{
			return _0024XqA;
		}
		[CompilerGenerated]
		set
		{
			_0024XqA = value;
		}
	}

	public int CurInComes
	{
		[CompilerGenerated]
		get
		{
			return _0024yqA;
		}
		[CompilerGenerated]
		set
		{
			_0024yqA = value;
		}
	}

	public ConfigDataSimulationGameEntryInfo Conf
	{
		[CompilerGenerated]
		get
		{
			return _0024YqA;
		}
		[CompilerGenerated]
		private set
		{
			_0024YqA = value;
		}
	}

	public SimulationGameInfo(int _1)
	{
		EntryId = _1;
		Conf = ConfigDataLoader.Instance.GetConfigDataSimulationGameEntryInfo(_1);
		HallTechs = new Dictionary<int, SimulationGameHallTechInfo>();
		UnlockedTuneTitles = new Dictionary<int, SimulationGameTuneTitleInfo>();
		UnlockedActorIds = new HashSet<int>();
		RecuritActorIds = new HashSet<int>();
		UnlockComments = new Dictionary<int, bool>();
		CurDay = 1;
	}

	public bool _0024Vlb()
	{
		return CurDay >= Conf.MaxDays;
	}

	public List<int> _0024wlb()
	{
		List<int> list = new List<int>();
		foreach (int unlockedActorId in UnlockedActorIds)
		{
			if (!RecuritActorIds.Contains(unlockedActorId))
			{
				list.Add(unlockedActorId);
			}
		}
		return list;
	}
}
