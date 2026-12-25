using System;

namespace BlackJack.ProjectU.CommonDefine.CommonDefine;

public sealed class RegretHomeBuilding : HomeBuilding, IRegretHomeBuilding, IHomeBuilding
{
	public RegretHomeBuilding(int p1, int p2, DateTime p3)
		: base(p1, p2, p3)
	{
	}

	public RegretHomeBuilding()
	{
	}
}
