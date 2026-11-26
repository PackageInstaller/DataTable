using Azur.Gameplay.Table;
using Lens.Gameplay.UI.Shop;
using Lens.Gameplay.UI.Util;

namespace Lens.Gameplay.UI;

public class GoodsCell_PetFashion : GoodsCell_Fashion
{
	private const string TXT_TYPE = "txt_type";

	private int m_skinItemId;

	private LTextMeshProUGUIBinderWrap<string> m_txtType;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtType = new LTextMeshProUGUIBinderWrap<string>("txt_type", bind);
	}

	public override void SetPetTag()
	{
		foreach (RewardData rewardData in RewardUtil.GetRewardDataList(TDBaseTable<TDMallPayGoodsTable, TDMallPayGoods, int>.GetData(m_goodsId).item))
		{
			if (rewardData.itemType == 37)
			{
				m_skinItemId = rewardData.itemId;
				break;
			}
		}
		TDPet data = TDBaseTable<TDPetTable, TDPet, int>.GetData(TDBaseTable<TDPetSkinTable, TDPetSkin, int>.GetData(m_skinItemId, showErrorTips: false).kiboId);
		m_txtType.Value = data.name.value;
	}

	protected override void OnItemClicked()
	{
		ShopStore store = StoreManager.GetStore<ShopStore>();
		store.OpenFashionBuyPreviewPage(m_goodsId);
		store.ClickMallGiftStaticPoint(m_goodsId);
		SetLocalKey();
	}
}
