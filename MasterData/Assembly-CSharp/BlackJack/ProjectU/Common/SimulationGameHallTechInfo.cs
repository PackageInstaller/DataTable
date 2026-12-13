using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class SimulationGameHallTechInfo
{
	[CompilerGenerated]
	private int _0024zqA;

	[CompilerGenerated]
	private ConfigDataSimulationGameHallTechInfo _0024ZqA;

	public int TechId => Conf.TechId;

	public int CurTech
	{
		[CompilerGenerated]
		get
		{
			return _0024zqA;
		}
		[CompilerGenerated]
		set
		{
			_0024zqA = value;
		}
	}

	public int Level => Conf.Level;

	public ConfigDataSimulationGameHallTechInfo Conf
	{
		[CompilerGenerated]
		get
		{
			return _0024ZqA;
		}
		[CompilerGenerated]
		set
		{
			_0024ZqA = value;
		}
	}

	public SimulationGameHallTechInfo(int _1)
	{
		CurTech = _1;
		Conf = ConfigDataLoader.Instance.GetConfigDataSimulationGameHallTechInfo(_1);
	}
}
