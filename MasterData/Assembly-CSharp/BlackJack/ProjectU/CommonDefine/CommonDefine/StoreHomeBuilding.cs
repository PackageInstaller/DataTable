using System;

namespace BlackJack.ProjectU.CommonDefine.CommonDefine;

public class StoreHomeBuilding : HomeBuilding, IStoreHomeBuilding, IHomeBuilding
{
	public StoreHomeBuilding(int _1, int _1, DateTime _1)
		: base(_1, _1, _1)
	{
	}

	public StoreHomeBuilding()
		: base(0, 0, new DateTime(0L))
	{
	}
}
