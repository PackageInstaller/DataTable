using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class SimulationGameTuneTitleInfo
{
	[CompilerGenerated]
	private HashSet<int> _0024DRA;

	[CompilerGenerated]
	private int _0024eRA;

	[CompilerGenerated]
	private ConfigDataSimulationGameTuneTitleInfo _0024ERA;

	public int TuneTitleId => Conf.ID;

	public HashSet<int> JoinActorIds
	{
		[CompilerGenerated]
		get
		{
			return _0024DRA;
		}
		[CompilerGenerated]
		private set
		{
			_0024DRA = value;
		}
	}

	public int PlayCount
	{
		[CompilerGenerated]
		get
		{
			return _0024eRA;
		}
		[CompilerGenerated]
		set
		{
			_0024eRA = value;
		}
	}

	public ConfigDataSimulationGameTuneTitleInfo Conf
	{
		[CompilerGenerated]
		get
		{
			return _0024ERA;
		}
		[CompilerGenerated]
		private set
		{
			_0024ERA = value;
		}
	}

	public SimulationGameTuneTitleInfo(int p1)
	{
		Conf = ConfigDataLoader.Instance.GetConfigDataSimulationGameTuneTitleInfo(p1);
		JoinActorIds = new HashSet<int>();
		PlayCount = 0;
	}
}
