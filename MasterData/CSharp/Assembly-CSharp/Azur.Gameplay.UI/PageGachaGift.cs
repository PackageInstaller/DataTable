using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Shop;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Azur.Gameplay.UI;

[CSPage("pageGachaGift")]
public class PageGachaGift : Page, ICheckable
{
	protected const string LIST_GOODS = "list_goods";

	protected const string GO_SHORT_CUTS = "go_shortCuts";

	protected const string TAB_GOODS = "tab_goods";

	protected const string TAB_SELECT = "tab_select";

	protected const string MODULE_MALL_BUY_TIP = "moduleMallBuyTip";

	protected LListBinderModuleWrap<CellGachaGfit> m_listGoods;

	protected GameObjectBinderWrapBool m_goShortCuts;

	protected LTabGroupBinderWrap<UnityAction<int>> m_tabGoods;

	protected LTabGroupBinderWrapInt m_tabSelect;

	protected UIBindingBinderWrap<ModuleMallBuyTip> m_moduleMallBuyTip;

	protected const string TAB_GROUP = "tabGroup";

	protected const string LAYOUT = "layout";

	protected const string MALL_TIP_ANIM = "mallTipAnim";

	protected LTabGroup m_tabGroup;

	protected RectTransform m_layout;

	protected Animation m_mallTipAnim;

	private List<int> m_goodsIds;

	private int m_selectedIndex;

	private List<int> m_allGoodsIds;

	private ShopStore m_ShopStore => StoreManager.GetStore<ShopStore>();

	public override void BindComponent()
	{
		base.BindComponent();
		m_tabGroup = bind.GetComponent<LTabGroup>("tabGroup");
		m_layout = bind.GetComponent<RectTransform>("layout");
		m_mallTipAnim = bind.GetComponent<Animation>("mallTipAnim");
		m_listGoods = new LListBinderModuleWrap<CellGachaGfit>("list_goods", bind, this);
		m_goShortCuts = new GameObjectBinderWrapBool("go_shortCuts", bind);
		m_tabGoods = new LTabGroupBinderWrap<UnityAction<int>>("tab_goods", bind);
		m_tabSelect = new LTabGroupBinderWrapInt("tab_select", bind);
		m_moduleMallBuyTip = new UIBindingBinderWrap<ModuleMallBuyTip>("moduleMallBuyTip", bind, this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listGoods.Dispose();
		m_moduleMallBuyTip.Dispose();
	}

	public override void Created()
	{
		m_listGoods.SetOnAddAction(OnAddCellGachaGfit);
		m_tabGoods.Add = OnSelectTab;
		EventAdapter<EShopEvent>.instance.RegisterEvent(EShopEvent.BuyGoods, OnBuyGoods);
		EventAdapter<EShopEvent>.instance.RegisterEvent(EShopEvent.BuyPurchaseGoods, OnBuyGoods);
		InputManager.AddKeyListener(EInputKeyType.EPageGachaGiftLeft, OnKeyLeft);
		InputManager.AddKeyListener(EInputKeyType.EPageGachaGiftRight, OnKeyRight);
		InputManager.AddKeyListener(EInputKeyType.EGamepadUI_L1, OnKeyLeft);
		InputManager.AddKeyListener(EInputKeyType.EGamepadUI_R1, OnKeyRight);
	}

	public override void Destroy()
	{
		m_tabGoods.Remove = OnSelectTab;
		EventAdapter<EShopEvent>.instance.UnregisterEvent(EShopEvent.BuyGoods, OnBuyGoods);
		EventAdapter<EShopEvent>.instance.UnregisterEvent(EShopEvent.BuyPurchaseGoods, OnBuyGoods);
		InputManager.RemoveKeyListener(EInputKeyType.EPageGachaGiftLeft, OnKeyLeft);
		InputManager.RemoveKeyListener(EInputKeyType.EPageGachaGiftRight, OnKeyRight);
		InputManager.RemoveKeyListener(EInputKeyType.EGamepadUI_L1, OnKeyLeft);
		InputManager.RemoveKeyListener(EInputKeyType.EGamepadUI_R1, OnKeyRight);
		base.Destroy();
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		if (options is PageGachaGiftOptions { goodsIds: not null } pageGachaGiftOptions && pageGachaGiftOptions.goodsIds.Count > 0)
		{
			RefreshGoodsIdList(options);
			RefreshGoodsIds();
		}
	}

	private void RefreshGoodsIds()
	{
		m_layout.gameObject.SetActive(m_goodsIds.Count > 1);
		m_listGoods.Count = m_goodsIds.Count;
		LayoutRebuilder.ForceRebuildLayoutImmediate(m_layout);
		bool active = m_goodsIds.Count > 1;
		(m_listGoods.bindData.obj as Component).gameObject.SetActive(active);
		m_goShortCuts.Value = !AppConfigManager.IsMobilePlatformForUI && m_goodsIds.Count > 1;
		m_tabSelect.Value = 0;
		OnSelectTab(0);
	}

	private void OnBuyGoods(EShopEvent id, VarList args)
	{
		if (args != null && m_allGoodsIds != null)
		{
			RefreshGoodsIds();
		}
	}

	private void OnAddCellGachaGfit(GameObject go, int index, bool isNew, CellGachaGfit item)
	{
		TDMallPayGoods data = TDBaseTable<TDMallPayGoodsTable, TDMallPayGoods, int>.GetData(m_goodsIds.get_Item(index));
		string icon = ((data != null && data.icon.Length != 0) ? data.icon[0] : "");
		item.SetData(icon, index, m_tabGroup);
	}

	private void OnSelectTab(int index)
	{
		if (m_goodsIds != null && index >= 0 && index < m_goodsIds.Count)
		{
			m_selectedIndex = index;
			int goodsId = m_goodsIds.get_Item(index);
			int shopIdByGoodsId = TDMallShopTable.GetShopIdByGoodsId(goodsId);
			ulong goodsEndtime = m_ShopStore.GetGoodsEndtime(goodsId);
			ulong goodsResetTime = m_ShopStore.GetGoodsResetTime(goodsId);
			int goodsStockNum = m_ShopStore.GetGoodsStockNum(shopIdByGoodsId, goodsId);
			ShopBuyTipOptions shopOpts = ClassManager.Get<ShopBuyTipOptions>().Init(goodsId, 1, shopIdByGoodsId, isPurchase: true, isNoneMallGoods: false, soldOutMask: false, lockActive: false, goodsStockNum, goodsEndtime, goodsResetTime);
			m_moduleMallBuyTip.Value.StopCountdown();
			m_moduleMallBuyTip.Value.SetOptionData(shopOpts, OnClickClose);
			m_mallTipAnim.Play("anim_mall_buytip_change");
		}
	}

	private void OnKeyLeft(bool isPress)
	{
		if (m_goodsIds != null && m_goodsIds.Count > 1)
		{
			int num = ((m_selectedIndex > 0) ? (m_selectedIndex - 1) : m_selectedIndex);
			OnSelectTab(num);
			m_tabGroup.SelectItemById(num);
		}
	}

	private void OnKeyRight(bool isPress)
	{
		if (m_goodsIds != null && m_goodsIds.Count > 1)
		{
			int num = ((m_selectedIndex < m_goodsIds.Count - 1) ? (m_selectedIndex + 1) : m_selectedIndex);
			OnSelectTab(num);
			m_tabGroup.SelectItemById(num);
		}
	}

	private void OnClickClose()
	{
		UIManager.Close(name);
	}

	private void RefreshGoodsIdList(UIOptions options)
	{
		if (options is PageGachaGiftOptions { goodsIds: not null } pageGachaGiftOptions && pageGachaGiftOptions.goodsIds.Count > 0)
		{
			m_allGoodsIds = new List<int>(pageGachaGiftOptions.goodsIds);
		}
		m_goodsIds = new List<int>();
		for (int i = 0; i < m_allGoodsIds.Count; i++)
		{
			if (m_ShopStore.CheckGiftPackageCanShow(m_allGoodsIds.get_Item(i)))
			{
				m_goodsIds.Add(m_allGoodsIds.get_Item(i));
			}
		}
	}

	public bool Check(UIOptions options)
	{
		RefreshGoodsIdList(options);
		if (m_goodsIds.Count == 0)
		{
			return false;
		}
		return true;
	}
}
