using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class SimulationGameTuneTitleInfo
{
	[CompilerGenerated]
	private HashSet<int> _0024KrA;

	[CompilerGenerated]
	private int _0024lrA;

	[CompilerGenerated]
	private ConfigDataSimulationGameTuneTitleInfo _0024LrA;

	public int TuneTitleId => Conf.ID;

	public HashSet<int> JoinActorIds
	{
		[CompilerGenerated]
		get
		{
			return _0024KrA;
		}
		[CompilerGenerated]
		private set
		{
			_0024KrA = value;
		}
	}

	public int PlayCount
	{
		[CompilerGenerated]
		get
		{
			return _0024lrA;
		}
		[CompilerGenerated]
		set
		{
			_0024lrA = value;
		}
	}

	public ConfigDataSimulationGameTuneTitleInfo Conf
	{
		[CompilerGenerated]
		get
		{
			return _0024LrA;
		}
		[CompilerGenerated]
		private set
		{
			_0024LrA = value;
		}
	}

	public SimulationGameTuneTitleInfo(int _1)
	{
		Conf = ConfigDataLoader.Instance.GetConfigDataSimulationGameTuneTitleInfo(_1);
		JoinActorIds = new HashSet<int>();
		PlayCount = 0;
	}
}
