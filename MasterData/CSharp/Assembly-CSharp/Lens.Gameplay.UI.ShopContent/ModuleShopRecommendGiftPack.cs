using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using UnityEngine.Events;

namespace Lens.Gameplay.UI.ShopContent;

public class ModuleShopRecommendGiftPack : MoudleShopRecommendBase
{
	protected const string TXT_TIME = "txt_time";

	protected const string ACTIVE_LIMIT_TIME = "active_limit_time";

	protected const string BTN_GOTO = "btn_goto";

	protected const string CELL_GIFT_INFO_1 = "cell_giftInfo_1";

	protected const string CELL_GIFT_INFO_2 = "cell_giftInfo_2";

	protected const string CELL_GIFT_INFO_3 = "cell_giftInfo_3";

	protected const string MODULE_SHOP_TAG = "module_shop_tag";

	protected const string ACTIVE_SHOP_TAG = "active_shop_tag";

	protected const string TXT_TITLE = "txt_title";

	protected LTextMeshProUGUIBinderWrap<string> m_txtTime;

	protected GameObjectBinderWrapBool m_activeLimitTime;

	protected LButtonBinderWrap<UnityAction> m_btnGoto;

	protected UIBindingBinderWrap<CellShopRecommendGiftInfo> m_cellGiftInfo1;

	protected UIBindingBinderWrap<CellShopRecommendGiftInfo> m_cellGiftInfo2;

	protected UIBindingBinderWrap<CellShopRecommendGiftInfo> m_cellGiftInfo3;

	protected UIBindingBinderWrap<ShopTagItem> m_moduleShopTag;

	protected GameObjectBinderWrapBool m_activeShopTag;

	protected LTextMeshProUGUIBinderWrap<string> m_txtTitle;

	protected readonly List<(int id, int shopId)> m_goodsEntries = new List<(int, int)>();

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtTime = new LTextMeshProUGUIBinderWrap<string>("txt_time", bind);
		m_activeLimitTime = new GameObjectBinderWrapBool("active_limit_time", bind);
		m_btnGoto = new LButtonBinderWrap<UnityAction>("btn_goto", bind);
		m_cellGiftInfo1 = new UIBindingBinderWrap<CellShopRecommendGiftInfo>("cell_giftInfo_1", bind, this);
		m_cellGiftInfo2 = new UIBindingBinderWrap<CellShopRecommendGiftInfo>("cell_giftInfo_2", bind, this);
		m_cellGiftInfo3 = new UIBindingBinderWrap<CellShopRecommendGiftInfo>("cell_giftInfo_3", bind, this);
		m_moduleShopTag = new UIBindingBinderWrap<ShopTagItem>("module_shop_tag", bind, this);
		m_activeShopTag = new GameObjectBinderWrapBool("active_shop_tag", bind);
		m_txtTitle = new LTextMeshProUGUIBinderWrap<string>("txt_title", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_cellGiftInfo1.Dispose();
		m_cellGiftInfo2.Dispose();
		m_cellGiftInfo3.Dispose();
		m_moduleShopTag.Dispose();
	}

	public override void Created()
	{
		m_btnGoto.Add = OnBtnClickGoto;
	}

	public virtual void OnBtnClickGoto()
	{
		if (!m_shopStore.IsShopRecommendSystemOpen())
		{
			return;
		}
		if (m_goodsEntries.Count > 0)
		{
			for (int i = 0; i < m_goodsEntries.Count; i++)
			{
				var (goodsId, shopId) = m_goodsEntries.get_Item(i);
				if (m_shopStore.GetGoodsStatus(shopId, goodsId) != 2)
				{
					m_shopStore.JumpToMallStore(shopId);
					TriggerJumpClickStaticPoint();
					return;
				}
			}
		}
		AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("msg_pageshop_goodssoldout"));
	}

	public override void RefreshModule()
	{
		m_txtTitle.Value = m_tdShopRecommend.name.ToString();
		m_goodsEntries.Clear();
		List<List<int>> goodsParam = m_tdShopRecommend.goodsParam;
		if (goodsParam != null && goodsParam.Count > 0)
		{
			foreach (List<int> item in goodsParam)
			{
				if (item.Count >= 3 && m_shopStore.IsGoodsStillOnline(item.get_Item(1)))
				{
					m_shopStore.GetSingleShopGoodsList(item.get_Item(2));
					m_goodsEntries.Add((item.get_Item(1), item.get_Item(2)));
				}
			}
		}
		RefreshCellGiftInfo(m_cellGiftInfo1, 0);
		RefreshCellGiftInfo(m_cellGiftInfo2, 1);
		RefreshCellGiftInfo(m_cellGiftInfo3, 2);
		RefreshSpecialTips(m_moduleShopTag, m_tdShopRecommend.specialTips);
	}

	private void RefreshCellGiftInfo(UIBindingBinderWrap<CellShopRecommendGiftInfo> cell, int index)
	{
		if (index < 0 || index >= m_goodsEntries.Count)
		{
			cell.Value.SetActive(isActive: false);
			return;
		}
		var (goodsId, shopId) = m_goodsEntries.get_Item(index);
		cell.Value.SetCellData(goodsId, shopId);
		cell.Value.SetActive(isActive: true);
	}

	public override void SetTimeTxt(string txt)
	{
		if (bind != null)
		{
			m_txtTime.Value = txt;
		}
	}

	protected override void OnHideDateTime()
	{
		base.OnHideDateTime();
		m_activeLimitTime.Value = false;
	}

	protected override void OnShowDateTime()
	{
		base.OnShowDateTime();
		m_activeLimitTime.Value = true;
	}

	protected override void OnEventBuyGoodsSuccess(int shopId, int goodsId)
	{
		if (bind != null)
		{
			m_cellGiftInfo1.Value.BuyGoodsSuccess(shopId, goodsId);
			m_cellGiftInfo2.Value.BuyGoodsSuccess(shopId, goodsId);
			m_cellGiftInfo3.Value.BuyGoodsSuccess(shopId, goodsId);
		}
	}

	public override void OnSumTabChanged(int sumTabId)
	{
		base.OnSumTabChanged(sumTabId);
		AudioManager.Play("Play_SFX_System_UI_Shop_Tab_Switch_L3");
	}
}
