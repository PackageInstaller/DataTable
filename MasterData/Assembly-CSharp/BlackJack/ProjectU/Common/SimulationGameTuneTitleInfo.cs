using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class SimulationGameTuneTitleInfo
{
	[CompilerGenerated]
	private HashSet<int> _0024aQA;

	[CompilerGenerated]
	private int _0024AQA;

	[CompilerGenerated]
	private ConfigDataSimulationGameTuneTitleInfo _0024bQA;

	public int TuneTitleId => Conf.ID;

	public HashSet<int> JoinActorIds
	{
		[CompilerGenerated]
		get
		{
			return _0024aQA;
		}
		[CompilerGenerated]
		private set
		{
			_0024aQA = value;
		}
	}

	public int PlayCount
	{
		[CompilerGenerated]
		get
		{
			return _0024AQA;
		}
		[CompilerGenerated]
		set
		{
			_0024AQA = value;
		}
	}

	public ConfigDataSimulationGameTuneTitleInfo Conf
	{
		[CompilerGenerated]
		get
		{
			return _0024bQA;
		}
		[CompilerGenerated]
		private set
		{
			_0024bQA = value;
		}
	}

	public SimulationGameTuneTitleInfo(int _1)
	{
		Conf = ConfigDataLoader.Instance.GetConfigDataSimulationGameTuneTitleInfo(_1);
		JoinActorIds = new HashSet<int>();
		PlayCount = 0;
	}
}
