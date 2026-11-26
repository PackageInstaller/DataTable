using System;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class CellSoulEssenceRecommendItemParams : UIOptions
{
	public ulong heroGuid;

	public int itemType;

	public int itemId;

	public bool bRecommend;

	public Action<int, int> onClickItem;

	public override void OnReset()
	{
		base.OnReset();
		itemType = 0;
		itemId = 0;
		bRecommend = false;
		onClickItem = null;
	}
}
