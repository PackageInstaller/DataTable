using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Shop;
using Lens.Gameplay.UI.Util;

namespace Lens.Gameplay.UI;

public class GoodsCell_PlayerFashion : GoodsCell_Fashion
{
	private int m_clothingItemId;

	private TDClothingItem m_clothingCfg;

	public override void SetPetTag()
	{
	}

	protected override string GetHeroNameText()
	{
		m_clothingItemId = -1;
		TDMallPayGoods data = TDBaseTable<TDMallPayGoodsTable, TDMallPayGoods, int>.GetData(m_goodsId);
		if (data.item == null)
		{
			return string.Empty;
		}
		foreach (RewardData rewardData in RewardUtil.GetRewardDataList(data.item))
		{
			if (rewardData.itemType == 34)
			{
				m_clothingItemId = rewardData.itemId;
				break;
			}
		}
		if (m_clothingItemId == -1)
		{
			return string.Empty;
		}
		m_clothingCfg = TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetData(m_clothingItemId);
		if (m_clothingCfg == null)
		{
			return string.Empty;
		}
		return m_clothingCfg.typeDesc.value;
	}

	protected override string GetIllustrationPic(TDMallPayGoods data)
	{
		if (data.illustrationPic == null || data.illustrationPic.Count == 0 || data.illustrationPic.get_Item(0).Count == 0)
		{
			return string.Empty;
		}
		int index = ((AzurWorld.playerMgr.myPlayerData.baseInfoData.sex == EPlayerSexType.Male) ? 1 : 0);
		return data.illustrationPic.get_Item(index).get_Item(0);
	}

	protected override void OnItemClicked()
	{
		ShopStore store = StoreManager.GetStore<ShopStore>();
		store.OpenFashionBuyPreviewPage(m_goodsId);
		store.ClickMallGiftStaticPoint(m_goodsId);
		SetLocalKey();
	}
}
