using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Shop;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

[CSPage("pageFurnitureShopBuyTip")]
public class PageFurnitureShopBuyTip : Page
{
	protected const string IMG_GOODS_BG = "img_goods_bg";

	protected const string ACTIVE_SPECIAL_TIPS = "active_specialTips";

	protected const string BTN_CLOSE = "btn_close";

	protected const string TXT_GOODS_NAME = "txt_goods_name";

	protected const string TXT_TAG = "txt_tag";

	protected const string ACTIVE_LIMIT_TIME = "active_limit_time";

	protected const string LIST_REWARDS = "list_rewards";

	protected const string TXT_TIME = "txt_time";

	protected const string MODULE_GOODS_BUY_BTN = "module_goods_buy_btn";

	protected const string MODULE_SHOP_TAG = "module_shop_tag";

	protected LRawImageBinderWrap<string> m_imgGoodsBg;

	protected GameObjectBinderWrapBool m_activeSpecialTips;

	protected LButtonBinderWrap<UnityAction> m_btnClose;

	protected LTextMeshProUGUIBinderWrap<string> m_txtGoodsName;

	protected LTextMeshProUGUIBinderWrap<string> m_txtTag;

	protected GameObjectBinderWrapBool m_activeLimitTime;

	protected LListBinderModuleWrap<CellFurnitureShopGoodsItem> m_listRewards;

	protected LTextMeshProUGUIBinderWrap<string> m_txtTime;

	protected UIBindingBinderWrap<ModuleGoodsBuyBtn> m_moduleGoodsBuyBtn;

	protected UIBindingBinderWrap<ShopTagItem> m_moduleShopTag;

	private List<RewardData> m_rewardList = new List<RewardData>();

	private int m_shopId;

	private int m_goodsId;

	private FurnitureShopCostData m_costData;

	private double m_endTimeStamp;

	private TimerComponent m_timer;

	private ShopStore m_shopStore => StoreManager.GetStore<ShopStore>();

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgGoodsBg = new LRawImageBinderWrap<string>("img_goods_bg", bind);
		m_activeSpecialTips = new GameObjectBinderWrapBool("active_specialTips", bind);
		m_btnClose = new LButtonBinderWrap<UnityAction>("btn_close", bind);
		m_txtGoodsName = new LTextMeshProUGUIBinderWrap<string>("txt_goods_name", bind);
		m_txtTag = new LTextMeshProUGUIBinderWrap<string>("txt_tag", bind);
		m_activeLimitTime = new GameObjectBinderWrapBool("active_limit_time", bind);
		m_listRewards = new LListBinderModuleWrap<CellFurnitureShopGoodsItem>("list_rewards", bind, this);
		m_txtTime = new LTextMeshProUGUIBinderWrap<string>("txt_time", bind);
		m_moduleGoodsBuyBtn = new UIBindingBinderWrap<ModuleGoodsBuyBtn>("module_goods_buy_btn", bind, this);
		m_moduleShopTag = new UIBindingBinderWrap<ShopTagItem>("module_shop_tag", bind, this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listRewards.Dispose();
		m_moduleGoodsBuyBtn.Dispose();
		m_moduleShopTag.Dispose();
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		if (options is FurnitureShopBuyTipOptions furnitureShopBuyTipOptions)
		{
			m_shopId = furnitureShopBuyTipOptions.shopId;
			m_goodsId = furnitureShopBuyTipOptions.goodsId;
			m_endTimeStamp = furnitureShopBuyTipOptions.deadTime;
			m_costData = furnitureShopBuyTipOptions.costData;
		}
	}

	public override void Created()
	{
		m_timer = AddComponent<TimerComponent>();
		m_listRewards.SetOnAddAction(OnCellTransformAddRewardItem);
		m_btnClose.Add = OnBtnClickClose;
		m_moduleGoodsBuyBtn.Value.OnClickCallback = OnBtnClickBuy;
	}

	private void OnCellTransformAddRewardItem(GameObject go, int index, bool isNew, CellFurnitureShopGoodsItem cell)
	{
		if (index >= 0 && index <= m_rewardList.Count)
		{
			RewardData cellData = m_rewardList.get_Item(index);
			cell.SetCellData(cellData);
		}
	}

	private void OnBtnClickBuy(FurnitureShopCostData data)
	{
		if (!ChargeUtil.CheckPaidDiamondNoDebt() || !m_shopStore.CheckGoodsBuyStatusAndTip(m_shopId, m_goodsId))
		{
			return;
		}
		if (m_costData.type == DataConst.PurchaseType.money)
		{
			m_shopStore.BuyPurchaseGoods(m_shopId, m_goodsId, 1, () =>
			{
				OnBtnClickClose();
			});
		}
		else if (AzurWorld.playerMgr.myPlayerData.GetCurrencyNum(data.costId) < data.costNum)
		{
			ChargeUtil.CommonDiamondExchangeCheck(data.costNum, (bool isFreeDiamondOnly) =>
			{
				PayPurchaseGoodsByDiamond();
			});
		}
		else
		{
			PayPurchaseGoodsByDiamond();
		}
	}

	private void PayPurchaseGoodsByDiamond()
	{
		m_shopStore.ReqPayPurchaseGoodsByDiamond(m_shopId, m_goodsId, 1, () =>
		{
			OnBtnClickClose();
		});
	}

	private void OnBtnClickClose()
	{
		UIManager.Close(name);
	}

	public override void OnOpen()
	{
		Refresh();
	}

	public override void OnClose()
	{
		base.OnClose();
		m_timer?.ClearTimer();
	}

	private bool IsMallPayGoods(int goodsId)
	{
		return TDBaseTable<TDMallPayGoodsTable, TDMallPayGoods, int>.GetData(goodsId, showErrorTips: false) != null;
	}

	private void Refresh()
	{
		if (IsMallPayGoods(m_goodsId))
		{
			RefreshMallPayGoods();
		}
		else
		{
			RefreshMallGoods();
		}
		RefreshLimitTime();
		RefreshGoodsCostBtn();
		RefreshBgPic();
	}

	private void RefreshBgPic()
	{
		string[] bgPic = TDMallShopHostelTable.GetBgPic(m_goodsId, 1);
		if (bgPic != null && bgPic.Length != 0)
		{
			m_imgGoodsBg.Value = bgPic[0];
		}
	}

	private void RefreshMallGoods()
	{
		TDMallGoods data = TDBaseTable<TDMallGoodsTable, TDMallGoods, int>.GetData(m_goodsId, showErrorTips: false);
		m_txtGoodsName.Value = data.goodsName.ToString();
		RefreshSpecialTips(data.specialTips);
		RefreshRewardList(data.item);
	}

	private void RefreshMallPayGoods()
	{
		TDMallPayGoods data = TDBaseTable<TDMallPayGoodsTable, TDMallPayGoods, int>.GetData(m_goodsId, showErrorTips: false);
		m_txtGoodsName.Value = data.goodsName.ToString();
		RefreshSpecialTips(data.specialTips);
		RefreshRewardList(data.item);
	}

	private void RefreshSpecialTips(List<string> specialTips)
	{
		if (specialTips != null && specialTips.Count > 0)
		{
			m_activeSpecialTips.Value = true;
			m_moduleShopTag.Value.SetTagType(specialTips.get_Item(0), (specialTips.Count > 1) ? specialTips.get_Item(1) : null);
		}
		else
		{
			m_activeSpecialTips.Value = false;
		}
	}

	private void RefreshGoodsCostBtn()
	{
		m_moduleGoodsBuyBtn.Value.SetModuleData(m_goodsId, m_costData);
	}

	private void RefreshLimitTime()
	{
		if (m_endTimeStamp > TimeUtility.NowServer)
		{
			SetLimitTime(m_endTimeStamp);
			m_timer.AddTimer("OnTimerUpdateRemainTime", (float f) =>
			{
				SetLimitTime(m_endTimeStamp);
			}, 1f);
			m_activeLimitTime.Value = true;
		}
		else
		{
			m_activeLimitTime.Value = false;
			m_timer.RemoveTimer("OnTimerUpdateRemainTime");
		}
	}

	private void SetLimitTime(double endTime)
	{
		if (bind != null)
		{
			m_txtTime.Value = TimeUtility.GetLeftTimeString2(endTime);
		}
	}

	private void RefreshRewardList(string item)
	{
		List<RewardData> rewardDataList = RewardUtil.GetRewardDataList(item);
		if (rewardDataList != null && rewardDataList.Count > 0)
		{
			m_rewardList = new List<RewardData>(rewardDataList);
		}
		m_listRewards.Count = m_rewardList.Count;
	}
}
