using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class SouShenTurnStat
{
	[CompilerGenerated]
	private int _0024lr;

	public List<FightCmd> FightCmdList = new List<FightCmd>();

	public int Turn
	{
		[CompilerGenerated]
		get
		{
			return _0024lr;
		}
		[CompilerGenerated]
		set
		{
			_0024lr = value;
		}
	}
}
