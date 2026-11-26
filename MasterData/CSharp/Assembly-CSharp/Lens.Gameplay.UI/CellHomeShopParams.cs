using System.Collections.Generic;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class CellHomeShopParams : UIOptions
{
	public bool isCellGroup;

	public int groupId;

	public int shopId;

	public List<(int shopId, int goodsId)> shopGoodsList;

	public override void OnReset()
	{
		isCellGroup = false;
		groupId = 0;
		shopId = 0;
		shopGoodsList = null;
	}
}
