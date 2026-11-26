using Azur.Gameplay.UI;
using Lens.Gameplay.UI.Home;
using Lens.Gameplay.UI.Util;

namespace Lens.Gameplay.UI;

public class CellHomeExchangeHistoryReward : UIModule
{
	private const string CELL_ITEM = "cellItem";

	private UIBindingBinderWrap<CellBasicItem> m_cellItem;

	private HomeExchangeProductPriceInfo m_data;

	public override void BindComponent()
	{
		base.BindComponent();
		m_cellItem = new UIBindingBinderWrap<CellBasicItem>("cellItem", bind, this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_cellItem.Dispose();
	}

	public override void Created()
	{
	}

	public void Refresh(RewardData rewardData)
	{
		CellBasicItemParams data = new CellBasicItemParams
		{
			itemType = rewardData.itemType,
			itemId = rewardData.itemId,
			itemNum = rewardData.itemNum,
			noReddot = true,
			noTip = false,
			bIgnoreFoodBuff = true
		};
		m_cellItem.Value.SetDataContent(data, -1);
	}
}
