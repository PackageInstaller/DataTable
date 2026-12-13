using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class SimulationGameInfo
{
	[CompilerGenerated]
	private int _0024erA;

	[CompilerGenerated]
	private Dictionary<int, SimulationGameHallTechInfo> _0024ErA;

	[CompilerGenerated]
	private Dictionary<int, SimulationGameTuneTitleInfo> _0024frA;

	[CompilerGenerated]
	private HashSet<int> _0024FrA;

	[CompilerGenerated]
	private HashSet<int> _0024grA;

	[CompilerGenerated]
	private Dictionary<int, bool> _0024GrA;

	[CompilerGenerated]
	private int _0024hrA;

	[CompilerGenerated]
	private int _0024HrA;

	[CompilerGenerated]
	private int _0024irA;

	[CompilerGenerated]
	private int _0024IrA;

	[CompilerGenerated]
	private ConfigDataSimulationGameEntryInfo _0024jrA;

	public int EntryId
	{
		[CompilerGenerated]
		get
		{
			return _0024erA;
		}
		[CompilerGenerated]
		set
		{
			_0024erA = value;
		}
	}

	public Dictionary<int, SimulationGameHallTechInfo> HallTechs
	{
		[CompilerGenerated]
		get
		{
			return _0024ErA;
		}
		[CompilerGenerated]
		private set
		{
			_0024ErA = value;
		}
	}

	public Dictionary<int, SimulationGameTuneTitleInfo> UnlockedTuneTitles
	{
		[CompilerGenerated]
		get
		{
			return _0024frA;
		}
		[CompilerGenerated]
		private set
		{
			_0024frA = value;
		}
	}

	public HashSet<int> UnlockedActorIds
	{
		[CompilerGenerated]
		get
		{
			return _0024FrA;
		}
		[CompilerGenerated]
		private set
		{
			_0024FrA = value;
		}
	}

	public HashSet<int> RecuritActorIds
	{
		[CompilerGenerated]
		get
		{
			return _0024grA;
		}
		[CompilerGenerated]
		private set
		{
			_0024grA = value;
		}
	}

	public Dictionary<int, bool> UnlockComments
	{
		[CompilerGenerated]
		get
		{
			return _0024GrA;
		}
		[CompilerGenerated]
		private set
		{
			_0024GrA = value;
		}
	}

	public int CurFameInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024hrA;
		}
		[CompilerGenerated]
		set
		{
			_0024hrA = value;
		}
	}

	public int CurDay
	{
		[CompilerGenerated]
		get
		{
			return _0024HrA;
		}
		[CompilerGenerated]
		set
		{
			_0024HrA = value;
		}
	}

	public int CurFamePoints
	{
		[CompilerGenerated]
		get
		{
			return _0024irA;
		}
		[CompilerGenerated]
		set
		{
			_0024irA = value;
		}
	}

	public int CurInComes
	{
		[CompilerGenerated]
		get
		{
			return _0024IrA;
		}
		[CompilerGenerated]
		set
		{
			_0024IrA = value;
		}
	}

	public ConfigDataSimulationGameEntryInfo Conf
	{
		[CompilerGenerated]
		get
		{
			return _0024jrA;
		}
		[CompilerGenerated]
		private set
		{
			_0024jrA = value;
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

	public bool _0024zlb()
	{
		return CurDay >= Conf.MaxDays;
	}

	public List<int> _0024Zlb()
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
