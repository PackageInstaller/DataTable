using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.CommonDefine.CommonDefine;

public class WareHouseHomeBuilding : HomeBuilding, IWareHouseHomeBuilding, IHomeBuilding
{
	public WareHouseHomeBuilding()
	{
	}

	public WareHouseHomeBuilding(int p1, int p2, DateTime p3)
		: base(p1, p2, p3)
	{
	}

	public override IEnumerable<RectificationParam> GetRectificationParams()
	{
		List<RectificationParam> list = new List<RectificationParam>();
		ConfigDataHomeWareHouseMaxCountFixInfo configDataHomeWareHouseMaxCountFixInfo = ConfigDataLoader.Instance.GetConfigDataHomeWareHouseMaxCountFixInfo(Level);
		if (configDataHomeWareHouseMaxCountFixInfo == null)
		{
			return list;
		}
		foreach (ItemCountLimitFixInfo item2 in configDataHomeWareHouseMaxCountFixInfo.ItemCountLimitFix)
		{
			RectificationParam item = new RectificationParam
			{
				Type = RectificationFunctionType.AddBagItemCountLimit,
				P1 = item2.ItemId,
				P2 = item2.FixCount
			};
			list.Add(item);
		}
		return list;
	}
}
