using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class SimulationGameInfo
{
	[CompilerGenerated]
	private int _0024xrA;

	[CompilerGenerated]
	private Dictionary<int, SimulationGameHallTechInfo> _0024XrA;

	[CompilerGenerated]
	private Dictionary<int, SimulationGameTuneTitleInfo> _0024yrA;

	[CompilerGenerated]
	private HashSet<int> _0024YrA;

	[CompilerGenerated]
	private HashSet<int> _0024zrA;

	[CompilerGenerated]
	private Dictionary<int, bool> _0024ZrA;

	[CompilerGenerated]
	private int _0024aRA;

	[CompilerGenerated]
	private int _0024ARA;

	[CompilerGenerated]
	private int _0024bRA;

	[CompilerGenerated]
	private int _0024BRA;

	[CompilerGenerated]
	private ConfigDataSimulationGameEntryInfo _0024cRA;

	public int EntryId
	{
		[CompilerGenerated]
		get
		{
			return _0024xrA;
		}
		[CompilerGenerated]
		set
		{
			_0024xrA = value;
		}
	}

	public Dictionary<int, SimulationGameHallTechInfo> HallTechs
	{
		[CompilerGenerated]
		get
		{
			return _0024XrA;
		}
		[CompilerGenerated]
		private set
		{
			_0024XrA = value;
		}
	}

	public Dictionary<int, SimulationGameTuneTitleInfo> UnlockedTuneTitles
	{
		[CompilerGenerated]
		get
		{
			return _0024yrA;
		}
		[CompilerGenerated]
		private set
		{
			_0024yrA = value;
		}
	}

	public HashSet<int> UnlockedActorIds
	{
		[CompilerGenerated]
		get
		{
			return _0024YrA;
		}
		[CompilerGenerated]
		private set
		{
			_0024YrA = value;
		}
	}

	public HashSet<int> RecuritActorIds
	{
		[CompilerGenerated]
		get
		{
			return _0024zrA;
		}
		[CompilerGenerated]
		private set
		{
			_0024zrA = value;
		}
	}

	public Dictionary<int, bool> UnlockComments
	{
		[CompilerGenerated]
		get
		{
			return _0024ZrA;
		}
		[CompilerGenerated]
		private set
		{
			_0024ZrA = value;
		}
	}

	public int CurFameInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024aRA;
		}
		[CompilerGenerated]
		set
		{
			_0024aRA = value;
		}
	}

	public int CurDay
	{
		[CompilerGenerated]
		get
		{
			return _0024ARA;
		}
		[CompilerGenerated]
		set
		{
			_0024ARA = value;
		}
	}

	public int CurFamePoints
	{
		[CompilerGenerated]
		get
		{
			return _0024bRA;
		}
		[CompilerGenerated]
		set
		{
			_0024bRA = value;
		}
	}

	public int CurInComes
	{
		[CompilerGenerated]
		get
		{
			return _0024BRA;
		}
		[CompilerGenerated]
		set
		{
			_0024BRA = value;
		}
	}

	public ConfigDataSimulationGameEntryInfo Conf
	{
		[CompilerGenerated]
		get
		{
			return _0024cRA;
		}
		[CompilerGenerated]
		private set
		{
			_0024cRA = value;
		}
	}

	public SimulationGameInfo(int p1)
	{
		EntryId = p1;
		Conf = ConfigDataLoader.Instance.GetConfigDataSimulationGameEntryInfo(p1);
		HallTechs = new Dictionary<int, SimulationGameHallTechInfo>();
		UnlockedTuneTitles = new Dictionary<int, SimulationGameTuneTitleInfo>();
		UnlockedActorIds = new HashSet<int>();
		RecuritActorIds = new HashSet<int>();
		UnlockComments = new Dictionary<int, bool>();
		CurDay = 1;
	}

	public bool _0024fmb()
	{
		return CurDay >= Conf.MaxDays;
	}

	public List<int> _0024Fmb()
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
