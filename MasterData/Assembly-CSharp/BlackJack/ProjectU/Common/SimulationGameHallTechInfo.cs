using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class SimulationGameHallTechInfo
{
	[CompilerGenerated]
	private int _0024JrA;

	[CompilerGenerated]
	private ConfigDataSimulationGameHallTechInfo _0024krA;

	public int TechId => Conf.TechId;

	public int CurTech
	{
		[CompilerGenerated]
		get
		{
			return _0024JrA;
		}
		[CompilerGenerated]
		set
		{
			_0024JrA = value;
		}
	}

	public int Level => Conf.Level;

	public ConfigDataSimulationGameHallTechInfo Conf
	{
		[CompilerGenerated]
		get
		{
			return _0024krA;
		}
		[CompilerGenerated]
		set
		{
			_0024krA = value;
		}
	}

	public SimulationGameHallTechInfo(int _1)
	{
		CurTech = _1;
		Conf = ConfigDataLoader.Instance.GetConfigDataSimulationGameHallTechInfo(_1);
	}
}
