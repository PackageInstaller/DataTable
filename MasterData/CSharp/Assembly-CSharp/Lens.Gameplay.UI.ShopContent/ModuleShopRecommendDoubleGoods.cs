using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Shop;
using UnityEngine.Events;

namespace Lens.Gameplay.UI.ShopContent;

public class ModuleShopRecommendDoubleGoods : UIModule
{
	protected const string IMG_GOODS_1 = "img_goods_1";

	protected const string IMG_GOODS_2 = "img_goods_2";

	protected const string TXT_NAME_1 = "txt_name_1";

	protected const string TXT_NAME_2 = "txt_name_2";

	protected const string TXT_TIME = "txt_time";

	protected const string ACTIVE_TIME = "active_time";

	protected const string ACTIVE_BTN_GOTO = "active_btn_goto";

	protected const string ACTIVE_SOLD_OUT = "active_sold_out";

	protected const string BTN_GOTO = "btn_goto";

	protected const string BTN_GOODS1 = "btn_goods1";

	protected const string BTN_GOODS2 = "btn_goods2";

	protected const string TXT_SKIN_NAME = "txt_skin_name";

	protected const string TXT_NAME_SMALL_1 = "txt_name_small_1";

	protected const string TXT_NAME_SMALL_2 = "txt_name_small_2";

	protected const string BTN_SOLD_OUT = "btn_soldOut";

	protected LImageBinderWrap<string> m_imgGoods1;

	protected LImageBinderWrap<string> m_imgGoods2;

	protected LTextMeshProUGUIBinderWrap<string> m_txtName1;

	protected LTextMeshProUGUIBinderWrap<string> m_txtName2;

	protected LTextMeshProUGUIBinderWrap<string> m_txtTime;

	protected GameObjectBinderWrapBool m_activeTime;

	protected GameObjectBinderWrapBool m_activeBtnGoto;

	protected GameObjectBinderWrapBool m_activeSoldOut;

	protected LButtonBinderWrap<UnityAction> m_btnGoto;

	protected LButtonBinderWrap<UnityAction> m_btnGoods1;

	protected LButtonBinderWrap<UnityAction> m_btnGoods2;

	protected LTextMeshProUGUIBinderWrap<string> m_txtSkinName;

	protected LTextMeshProUGUIBinderWrap<string> m_txtNameSmall1;

	protected LTextMeshProUGUIBinderWrap<string> m_txtNameSmall2;

	protected LButtonBinderWrap<UnityAction> m_btnSoldOut;

	private int m_recommendId;

	private int m_shopId;

	private List<int> m_goodsIds;

	private bool m_isSoldOut;

	private DataConst.ResType m_resType;

	private ShopStore m_shopStore => StoreManager.GetStore<ShopStore>();

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgGoods1 = new LImageBinderWrap<string>("img_goods_1", bind);
		m_imgGoods2 = new LImageBinderWrap<string>("img_goods_2", bind);
		m_txtName1 = new LTextMeshProUGUIBinderWrap<string>("txt_name_1", bind);
		m_txtName2 = new LTextMeshProUGUIBinderWrap<string>("txt_name_2", bind);
		m_txtTime = new LTextMeshProUGUIBinderWrap<string>("txt_time", bind);
		m_activeTime = new GameObjectBinderWrapBool("active_time", bind);
		m_activeBtnGoto = new GameObjectBinderWrapBool("active_btn_goto", bind);
		m_activeSoldOut = new GameObjectBinderWrapBool("active_sold_out", bind);
		m_btnGoto = new LButtonBinderWrap<UnityAction>("btn_goto", bind);
		m_btnGoods1 = new LButtonBinderWrap<UnityAction>("btn_goods1", bind);
		m_btnGoods2 = new LButtonBinderWrap<UnityAction>("btn_goods2", bind);
		m_txtSkinName = new LTextMeshProUGUIBinderWrap<string>("txt_skin_name", bind);
		m_txtNameSmall1 = new LTextMeshProUGUIBinderWrap<string>("txt_name_small_1", bind);
		m_txtNameSmall2 = new LTextMeshProUGUIBinderWrap<string>("txt_name_small_2", bind);
		m_btnSoldOut = new LButtonBinderWrap<UnityAction>("btn_soldOut", bind);
	}

	public override void Created()
	{
		m_btnGoto.Add = OnBtnClickGoto;
		m_btnSoldOut.Add = OnBtnClickSoldOut;
		m_btnGoods1.Add = OnBtnClickGoods1;
		m_btnGoods2.Add = OnBtnClickGoods2;
		SetTimeActive(active: false);
	}

	public void SetModuleData(int recommendId, int shopId, List<int> goodsIds, DataConst.ResType resType)
	{
		m_shopId = shopId;
		m_goodsIds = goodsIds;
		m_recommendId = recommendId;
		m_resType = resType;
		RefreshModule();
	}

	private void RefreshModule()
	{
		RefreshBuyState();
		RefreshResTypeItemInfo();
	}

	private void RefreshResTypeItemInfo()
	{
		if (m_goodsIds == null || m_goodsIds.Count < 2)
		{
			return;
		}
		if (m_resType == DataConst.ResType.vehicle)
		{
			TDVehicle data = TDBaseTable<TDVehicleTable, TDVehicle, int>.GetData(GetItemIdByResTypeInGoods(m_goodsIds.get_Item(0)));
			m_txtName1.Value = data.name.ToString();
			data = TDBaseTable<TDVehicleTable, TDVehicle, int>.GetData(GetItemIdByResTypeInGoods(m_goodsIds.get_Item(1)));
			m_txtName2.Value = data.name.ToString();
		}
		else
		{
			TDPetSkin data2 = TDBaseTable<TDPetSkinTable, TDPetSkin, int>.GetData(GetItemIdByResTypeInGoods(m_goodsIds.get_Item(0)));
			string value = string.Empty;
			string text = string.Empty;
			if (data2 != null)
			{
				text = TDBaseTable<TDPetTable, TDPet, int>.GetData(data2.kiboId).name.ToString();
				value = data2.name.ToString();
			}
			m_txtName1.Value = value;
			m_txtNameSmall1.Value = "【" + text + "】";
			data2 = TDBaseTable<TDPetSkinTable, TDPetSkin, int>.GetData(GetItemIdByResTypeInGoods(m_goodsIds.get_Item(1)));
			value = string.Empty;
			text = string.Empty;
			if (data2 != null)
			{
				text = TDBaseTable<TDPetTable, TDPet, int>.GetData(data2.kiboId).name.ToString();
				value = data2.name.ToString();
			}
			m_txtName2.Value = value;
			m_txtNameSmall2.Value = "【" + text + "】";
		}
		m_txtSkinName.Value = TDBaseTable<TDMallShopRecommendTable, TDMallShopRecommend, int>.GetData(m_recommendId, showErrorTips: false).name.ToString();
	}

	private void RefreshRecommendPic()
	{
		string[] pic = TDBaseTable<TDMallShopRecommendTable, TDMallShopRecommend, int>.GetData(m_recommendId).pic;
		if (pic != null && pic.Length != 0)
		{
			m_imgGoods1.Value = pic[0];
			m_imgGoods2.Value = ((pic.Length > 1) ? pic[1] : string.Empty);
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

	public void OnBuyGoodsSuccess(int shopId, int goodsId)
	{
		RefreshBuyState();
	}

	private int GetHaveAnyStockNumGoodsId()
	{
		if (m_shopId <= 0 || m_goodsIds == null || m_goodsIds.Count == 0)
		{
			return 0;
		}
		foreach (int goodsId in m_goodsIds)
		{
			if (m_shopStore.GetGoodsHaveAnyStockNum(m_shopId, goodsId))
			{
				return goodsId;
			}
		}
		return 0;
	}

	private void UpdateSoldOutStatus()
	{
		int haveAnyStockNumGoodsId = GetHaveAnyStockNumGoodsId();
		m_isSoldOut = haveAnyStockNumGoodsId <= 0;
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
		TDMallShop data = TDBaseTable<TDMallShopTable, TDMallShop, int>.GetData(m_shopId, showErrorTips: false);
		if (!(data != null) || data.systemUnLockId <= 0 || AzurWorld.IntegrateMgr.SystemUnlockModule.CheckAndTip(data.systemUnLockId))
		{
			m_shopStore.JumpToMallStore(m_shopId);
			m_shopStore.ShopRecommendJumpClickStaticPoint(m_recommendId);
		}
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

	private void OnBtnClickGoods1()
	{
		if (m_goodsIds != null && m_goodsIds.Count > 0)
		{
			int itemIdByResTypeInGoods = GetItemIdByResTypeInGoods(m_goodsIds.get_Item(0));
			LuaShitManager.L_ItemTplManager.DoAction("showInfoTip", (int)m_resType, itemIdByResTypeInGoods);
		}
	}

	private void OnBtnClickGoods2()
	{
		if (m_goodsIds != null && m_goodsIds.Count > 1)
		{
			int itemIdByResTypeInGoods = GetItemIdByResTypeInGoods(m_goodsIds.get_Item(1));
			LuaShitManager.L_ItemTplManager.DoAction("showInfoTip", (int)m_resType, itemIdByResTypeInGoods);
		}
	}
}
