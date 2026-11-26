using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Shop;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI.ShopContent;

public class ModuleShopRecommendSingleGoods : UIModule
{
	protected const string IMG_GOODS = "img_goods";

	protected const string TXT_SKIN_NAME = "txt_skinName";

	protected const string TXT_NAME = "txt_name";

	protected const string LIST_REWARDS = "list_rewards";

	protected const string TXT_TIME = "txt_time";

	protected const string GOODS_COST_INFO = "goods_cost_info";

	protected const string ACTIVE_BTN_GOTO = "active_btn_goto";

	protected const string ACTIVE_SOLD_OUT = "active_sold_out";

	protected const string BTN_GOTO = "btn_goto";

	protected const string ACTIVE_TIME = "active_time";

	protected const string BTN_SOLD_OUT = "btn_soldOut";

	protected const string BTN_GOODS = "btn_goods";

	protected LImageBinderWrap<string> m_imgGoods;

	protected LTextMeshProUGUIBinderWrap<string> m_txtSkinName;

	protected LTextMeshProUGUIBinderWrap<string> m_txtName;

	protected LListBinderModuleWrap<CellShopRecommendReward> m_listRewards;

	protected LTextMeshProUGUIBinderWrap<string> m_txtTime;

	protected UIBindingBinderWrap<CellShopRecommendGoodsCostInfo> m_goodsCostInfo;

	protected GameObjectBinderWrapBool m_activeBtnGoto;

	protected GameObjectBinderWrapBool m_activeSoldOut;

	protected LButtonBinderWrap<UnityAction> m_btnGoto;

	protected GameObjectBinderWrapBool m_activeTime;

	protected LButtonBinderWrap<UnityAction> m_btnSoldOut;

	protected LButtonBinderWrap<UnityAction> m_btnGoods;

	private List<RewardData> m_showRewardList = new List<RewardData>();

	private int m_recommendId;

	private int m_goodsId;

	private int m_shopId;

	private bool m_isSoldOut;

	private DataConst.ResType m_resType;

	private ShopStore m_shopStore => StoreManager.GetStore<ShopStore>();

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgGoods = new LImageBinderWrap<string>("img_goods", bind);
		m_txtSkinName = new LTextMeshProUGUIBinderWrap<string>("txt_skinName", bind);
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		m_listRewards = new LListBinderModuleWrap<CellShopRecommendReward>("list_rewards", bind, this);
		m_txtTime = new LTextMeshProUGUIBinderWrap<string>("txt_time", bind);
		m_goodsCostInfo = new UIBindingBinderWrap<CellShopRecommendGoodsCostInfo>("goods_cost_info", bind, this);
		m_activeBtnGoto = new GameObjectBinderWrapBool("active_btn_goto", bind);
		m_activeSoldOut = new GameObjectBinderWrapBool("active_sold_out", bind);
		m_btnGoto = new LButtonBinderWrap<UnityAction>("btn_goto", bind);
		m_activeTime = new GameObjectBinderWrapBool("active_time", bind);
		m_btnSoldOut = new LButtonBinderWrap<UnityAction>("btn_soldOut", bind);
		m_btnGoods = new LButtonBinderWrap<UnityAction>("btn_goods", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listRewards.Dispose();
		m_goodsCostInfo.Dispose();
	}

	public override void Created()
	{
		m_btnGoto.Add = OnBtnClickGoto;
		m_btnSoldOut.Add = OnBtnClickSoldOut;
		m_btnGoods.Add = OnBtnGoods;
		m_listRewards.SetOnAddAction(OnCellTransformAddRewardItem);
		SetTimeActive(active: false);
	}

	public override void OnClose()
	{
		m_listRewards.Count = 0;
		base.OnClose();
	}

	public void SetModuleData(int recommendId, int shopId, int goodsId, DataConst.ResType resType)
	{
		m_recommendId = recommendId;
		m_shopId = shopId;
		m_goodsId = goodsId;
		m_resType = resType;
		RefreshModule();
	}

	public void RefreshModule()
	{
		m_goodsCostInfo.Value.SetCellData(m_goodsId);
		RefreshBuyState();
		RefreshResTypeItemInfo();
		RefreshRecommendPic();
	}

	private void RefreshResTypeItemInfo()
	{
		TDMallPayGoods data = TDBaseTable<TDMallPayGoodsTable, TDMallPayGoods, int>.GetData(m_goodsId, showErrorTips: false);
		string value = string.Empty;
		if (data != null)
		{
			RewardData rewardDataByItemType = data.GetRewardDataByItemType((int)m_resType);
			if (rewardDataByItemType.itemId > 0)
			{
				if (m_resType == DataConst.ResType.vehicle)
				{
					value = TDBaseTable<TDVehicleTable, TDVehicle, int>.GetData(rewardDataByItemType.itemId).name.ToString();
				}
				else
				{
					TDPetSkin data2 = TDBaseTable<TDPetSkinTable, TDPetSkin, int>.GetData(rewardDataByItemType.itemId);
					if (data2 != null)
					{
						value = TDBaseTable<TDPetTable, TDPet, int>.GetData(data2.kiboId).name.ToString();
					}
				}
			}
		}
		m_txtName.Value = value;
		m_txtSkinName.Value = data.goodsName.value;
	}

	private void RefreshRecommendPic()
	{
		string[] pic = TDBaseTable<TDMallShopRecommendTable, TDMallShopRecommend, int>.GetData(m_recommendId).pic;
		if (pic != null && pic.Length != 0)
		{
			m_imgGoods.Value = pic[0];
		}
	}

	public void OnBuyGoodsSuccess(int shopId, int goodsId)
	{
		RefreshBuyState();
	}

	private void UpdateSoldOutStatus()
	{
		bool goodsHaveAnyStockNum = m_shopStore.GetGoodsHaveAnyStockNum(m_shopId, m_goodsId);
		m_isSoldOut = !goodsHaveAnyStockNum;
	}

	private void RefreshBuyState()
	{
		UpdateSoldOutStatus();
		if (bind != null)
		{
			m_activeBtnGoto.Value = !m_isSoldOut;
			m_activeSoldOut.Value = m_isSoldOut;
		}
	}

	private void RefreshRewardList()
	{
		m_showRewardList = RewardUtil.GetRewardDataList(TDBaseTable<TDMallPayGoodsTable, TDMallPayGoods, int>.GetData(m_goodsId).item);
		m_listRewards.Count = m_showRewardList.Count;
	}

	private void OnCellTransformAddRewardItem(GameObject go, int index, bool isNew, CellShopRecommendReward cell)
	{
		if (index >= 0 && index < m_showRewardList.Count)
		{
			RewardData cellData = m_showRewardList.get_Item(index);
			cell.SetCellData(cellData);
		}
	}

	private void OnBtnClickGoto()
	{
		JumpToMallShop();
	}

	private void OnBtnClickSoldOut()
	{
		JumpToMallShop();
	}

	private void JumpToMallShop()
	{
		if (m_shopId <= 0)
		{
			return;
		}
		TDMallShop data = TDBaseTable<TDMallShopTable, TDMallShop, int>.GetData(m_shopId, showErrorTips: false);
		if (!(data != null) || data.systemUnLockId <= 0 || AzurWorld.IntegrateMgr.SystemUnlockModule.CheckAndTip(data.systemUnLockId))
		{
			if (!m_shopStore.IsGoodsStillOnline(m_goodsId))
			{
				WorldAdapter.ShowFlyMsg(TDWordsTable.GetValue("ui_goods_01"));
				return;
			}
			m_shopStore.OpenMallStoreByGoodsIdThenBuy(m_goodsId);
			m_shopStore.ShopRecommendJumpClickStaticPoint(m_recommendId);
		}
	}

	private void OnBtnGoods()
	{
		if (m_goodsId > 0)
		{
			int itemIdByResTypeInGoods = GetItemIdByResTypeInGoods(m_goodsId);
			LuaShitManager.L_ItemTplManager.DoAction("showInfoTip", (int)m_resType, itemIdByResTypeInGoods);
		}
	}

	private int GetItemIdByResTypeInGoods(int goodsId)
	{
		TDMallPayGoods data = TDBaseTable<TDMallPayGoodsTable, TDMallPayGoods, int>.GetData(goodsId, showErrorTips: false);
		if (data != null)
		{
			return data.GetRewardDataByItemType((int)m_resType).itemId;
		}
		return 0;
	}

	public void SetTimeTxt(string time)
	{
		if (bind != null)
		{
			m_txtTime.Value = time;
		}
	}

	public void SetTimeActive(bool active)
	{
		if (bind != null)
		{
			m_activeTime.Value = active;
		}
	}
}
