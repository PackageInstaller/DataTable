using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class SouShenTurnStat
{
	[CompilerGenerated]
	private int _0024br;

	public List<FightCmd> FightCmdList = new List<FightCmd>();

	public int Turn
	{
		[CompilerGenerated]
		get
		{
			return _0024br;
		}
		[CompilerGenerated]
		set
		{
			_0024br = value;
		}
	}
}
