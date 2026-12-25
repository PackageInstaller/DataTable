using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class SimulationGameHallTechInfo
{
	[CompilerGenerated]
	private int _0024CRA;

	[CompilerGenerated]
	private ConfigDataSimulationGameHallTechInfo _0024dRA;

	public int TechId => Conf.TechId;

	public int CurTech
	{
		[CompilerGenerated]
		get
		{
			return _0024CRA;
		}
		[CompilerGenerated]
		set
		{
			_0024CRA = value;
		}
	}

	public int Level => Conf.Level;

	public ConfigDataSimulationGameHallTechInfo Conf
	{
		[CompilerGenerated]
		get
		{
			return _0024dRA;
		}
		[CompilerGenerated]
		set
		{
			_0024dRA = value;
		}
	}

	public SimulationGameHallTechInfo(int p1)
	{
		CurTech = p1;
		Conf = ConfigDataLoader.Instance.GetConfigDataSimulationGameHallTechInfo(p1);
	}
}
