using System;

namespace BlackJack.ProjectU.CommonDefine.CommonDefine;

public class StoreHomeBuilding : HomeBuilding, IStoreHomeBuilding, IHomeBuilding
{
	public StoreHomeBuilding(int p1, int p2, DateTime p3)
		: base(p1, p2, p3)
	{
	}

	public StoreHomeBuilding()
		: base(0, 0, new DateTime(0L))
	{
	}
}
