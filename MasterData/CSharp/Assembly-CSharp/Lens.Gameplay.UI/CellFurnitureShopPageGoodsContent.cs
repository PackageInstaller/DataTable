using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.UI.Util;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellFurnitureShopPageGoodsContent : UIModule
{
	private const string IMG_SHOP_ICON = "img_shop_icon";

	private const string IMG_HERO_NAME = "img_hero_name";

	private const string IMG_GOODS_NAME = "img_goods_name";

	private const string LIST_REWARDS = "list_rewards";

	private LRawImageBinderWrap<string> m_imgShopIcon;

	private LImageBinderWrap<string> m_imgHeroName;

	private LImageBinderWrap<string> m_imgGoodsName;

	private LListBinderModuleWrap<CellFurnitureShopGoodsItem> m_listRewards;

	private TDMallShopHostel m_tdShopHostel;

	private List<RewardData> m_rewardDataList = new List<RewardData>();

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgShopIcon = new LRawImageBinderWrap<string>("img_shop_icon", bind);
		m_imgHeroName = new LImageBinderWrap<string>("img_hero_name", bind);
		m_imgGoodsName = new LImageBinderWrap<string>("img_goods_name", bind);
		m_listRewards = new LListBinderModuleWrap<CellFurnitureShopGoodsItem>("list_rewards", bind, this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listRewards.Dispose();
	}

	public override void Created()
	{
		m_listRewards.SetOnAddAction(OnRefreshRewardCell);
	}

	public override void OnClose()
	{
		base.OnClose();
	}

	private void OnRefreshRewardCell(GameObject obj, int index, bool flag, CellFurnitureShopGoodsItem cell)
	{
		if (index >= 0 && index < m_rewardDataList.Count)
		{
			RewardData cellData = m_rewardDataList.get_Item(index);
			cell.SetCellData(cellData);
		}
	}

	public void SetCellData(TDMallShopHostel data)
	{
		m_tdShopHostel = data;
		Refresh();
	}

	private void Refresh()
	{
		if (bind != null)
		{
			if (m_tdShopHostel.bgpic != null && m_tdShopHostel.bgpic.Length != 0)
			{
				m_imgShopIcon.Value = m_tdShopHostel.bgpic[0];
			}
			RefreshRewardList();
		}
	}

	private void RefreshRewardList()
	{
		m_rewardDataList.Clear();
		foreach (RewardData rewardData in RewardUtil.GetRewardDataList(TDBaseTable<TDMallPayGoodsTable, TDMallPayGoods, int>.GetData(m_tdShopHostel.goodsId, showErrorTips: false).item))
		{
			m_rewardDataList.Add(rewardData);
		}
		m_listRewards.Count = m_rewardDataList.Count;
	}
}
