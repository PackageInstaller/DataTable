using Azur.Gameplay.Table;
using Lens.Framework.UI;
using Lens.Gameplay.UI.Util;

namespace Lens.Gameplay.UI;

public class GoodsCell_VehicleFashion : GoodsCell_Fashion
{
	protected const string CTRL_WIDE = "ctrl_wide";

	protected LUIStateController m_ctrlWide;

	public override void BindComponent()
	{
		base.BindComponent();
		m_ctrlWide = bind.GetComponent<LUIStateController>("ctrl_wide");
		if (m_ctrlWide != null)
		{
			m_ctrlWide.Bind(bind);
		}
	}

	protected override string GetHeroNameText()
	{
		TDMallPayGoods data = TDBaseTable<TDMallPayGoodsTable, TDMallPayGoods, int>.GetData(m_goodsId);
		if (data.item == null)
		{
			return string.Empty;
		}
		foreach (RewardData rewardData in RewardUtil.GetRewardDataList(data.item))
		{
			if (rewardData.itemType == 41)
			{
				return TDBaseTable<TDVehicleTable, TDVehicle, int>.GetData(rewardData.itemId).shopdesc.value;
			}
		}
		return string.Empty;
	}

	protected override void SetWideStatus()
	{
		if (m_data.wideType >= 1)
		{
			m_ctrlWide.ChangeStatus(m_data.wideType - 1);
		}
	}
}
