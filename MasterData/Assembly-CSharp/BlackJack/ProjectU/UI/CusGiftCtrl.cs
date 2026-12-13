using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CusGiftCtrl : UIControllerBase
{
	private GiftWareItemData itemSel;

	private bool m_canBuy;

	public CusGiftChooseItemCtrl mFixItemCtrl;

	public CusGiftChooseItemCtrl[] mChooseItemCtrls = new CusGiftChooseItemCtrl[StoreCusGiftBuyUICtrl.sMaxCount];

	public CommonItemIconUIController mItemCtrl;

	public int[] mSelIdx = new int[StoreCusGiftBuyUICtrl.sMaxCount];

	public string mcommodityID;

	[AutoBind("./ItemGroup/ItemBG1/", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goFixItemRoot;

	[AutoBind("./ItemGroup/RightSideGroup/ItemBG2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goChooseItemRoot1;

	[AutoBind("./ItemGroup/RightSideGroup/ItemBG3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goChooseItemRoot2;

	[AutoBind("./ItemGroup/RightSideGroup/ItemBG4", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goChooseItemRoot3;

	[AutoBind("./RightPart", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateBtnCtrl;

	[AutoBind("./RightPart/SelfSelectedButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnSel;

	[AutoBind("./RightPart/BuyButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnBuy;

	[AutoBind("./RightPart/ValueGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_valuestateCtrl;

	[AutoBind("./RightPart/ValueGroup/ItemValueText2", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtPrice;

	[AutoBind("./RightPart/ValueGroup/TicketIconImage/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtVoucherItem;

	[AutoBind("./RightPart/ValueGroup/SymbolText1/Image", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtPriceName;

	[AutoBind("./TitleGroup/TextGroup1/NumText1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtLimit1;

	[AutoBind("./TitleGroup/TextGroup1/NumText2", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtLimit2;

	[AutoBind("./TitleGroup/TextGroup1/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtName;

	[AutoBind("./TitleGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrlTitle;

	[AutoBind("./Sale/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtDiscountNum;

	[AutoBind("./Sale", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goDiscountLabel;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		mFixItemCtrl = GameObjectUtility.AddControllerToGameObject<CusGiftChooseItemCtrl>(m_goFixItemRoot);
		mChooseItemCtrls[0] = GameObjectUtility.AddControllerToGameObject<CusGiftChooseItemCtrl>(m_goChooseItemRoot1);
		mChooseItemCtrls[0].m_btn.AddClickListener(OnClickItemAdd);
		mChooseItemCtrls[1] = GameObjectUtility.AddControllerToGameObject<CusGiftChooseItemCtrl>(m_goChooseItemRoot2);
		mChooseItemCtrls[1].m_btn.AddClickListener(OnClickItemAdd);
		mChooseItemCtrls[2] = GameObjectUtility.AddControllerToGameObject<CusGiftChooseItemCtrl>(m_goChooseItemRoot3);
		mChooseItemCtrls[2].m_btn.AddClickListener(OnClickItemAdd);
		m_btnSel.AddClickListener(OnSel);
		m_btnBuy.AddClickListener(() =>
		{
			OnBuy();
		});
	}

	public void OnSel()
	{
		StoreCusGiftBuyUITask.StartTask(itemSel, mSelIdx, OnTaskBuy);
	}

	private bool OnBuy()
	{
		if (!m_canBuy)
		{
			m_stateBtnCtrl.SetToUIStateExtra("SelfSelected");
			return false;
		}
		int[] array = (from result in mSelIdx
			where result >= 0
			select (result)).ToArray();
		GiftStoreCollectionItemCustomParams giftStoreCollectionItemCustomParams = new GiftStoreCollectionItemCustomParams();
		int[] array2 = array;
		foreach (int item in array2)
		{
			giftStoreCollectionItemCustomParams.SelectIndexes.Add(item);
		}
		giftStoreCollectionItemCustomParams.chargeId = itemSel.ItemCfg.CommodityID;
		string text = JsonConvert.SerializeObject(giftStoreCollectionItemCustomParams);
		return GameDoPay.GiftStoreBuyReq(itemSel.ItemCfg, 1, text);
	}

	public bool OnTaskBuy(int[] _1, bool _1, string _1)
	{
		m_canBuy = true;
		Array.Copy(_1, mSelIdx, StoreCusGiftBuyUICtrl.sMaxCount);
		mcommodityID = _1;
		ConfigDataCollectionParamInfo configDataCollectionParamInfo = ConfigDataLoader.Instance.GetConfigDataCollectionParamInfo(itemSel.ItemCfg.ID);
		for (int i = 0; i < mSelIdx.Length; i++)
		{
			mChooseItemCtrls[i].ShowEmpty();
			mChooseItemCtrls[i].SetActiveSafely(_1: false);
			if (i >= configDataCollectionParamInfo.AllChoices.Count)
			{
				continue;
			}
			List<ItemInfo> list = configDataCollectionParamInfo.AllChoices.get_Item(i);
			if (mSelIdx[i] >= list.Count || list.Count == 0)
			{
				continue;
			}
			mChooseItemCtrls[i].SetActiveSafely(_1: true);
			if (mSelIdx[i] < 0 && list.Count > 0)
			{
				m_canBuy = false;
				continue;
			}
			ItemInfo itemInfo = list.get_Item(mSelIdx[i]);
			if (itemInfo != null)
			{
				mChooseItemCtrls[i].ShowItem(itemInfo.ItemType, itemInfo.ItemId, itemInfo.Count);
			}
		}
		if (m_canBuy)
		{
			m_stateBtnCtrl.SetToUIStateExtra("Buy");
		}
		else
		{
			m_stateBtnCtrl.SetToUIStateExtra("SelfSelected");
		}
		if (_1)
		{
			if (!m_canBuy)
			{
				return false;
			}
			(GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024uTD(itemSel.ItemCfg.ID, out var _2);
			if (_2 != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(_2);
				return false;
			}
			return OnBuy();
		}
		return true;
	}

	public void OnClickCusItem(UIControllerBase _1)
	{
		OnSel();
	}

	public void OnClickItemAdd()
	{
		if (itemSel.MaxCount <= itemSel.BoughtCount)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_GoodSeldOut);
		}
		else
		{
			OnSel();
		}
	}

	public void ShowItem(int _1, int _1, int _1)
	{
		itemSel.ItemCfg = ConfigDataLoader.Instance.GetConfigDataGiftStoreItemInfo(_1);
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		itemSel.StoreItem = projectUPlayerContext.GamePlayer._0024TTD(_1);
		m_txtName.SetTextSafely(ConfigDataUtils._0024kGb(itemSel.ItemCfg.NameStrKey));
		m_txtLimit1.SetTextSafely(itemSel.BoughtCount.ToString());
		m_txtLimit2.SetTextSafely(itemSel.MaxCount.ToString());
		m_goDiscountLabel.SetActiveSafely(itemSel.ItemCfg.Lable == LabelType.LabelType_Discount);
		if (m_goDiscountLabel.activeSelf)
		{
			m_txtDiscountNum.text = itemSel.ItemCfg.Discount.ToString("0.#");
		}
		if (itemSel.ItemCfg.Reward.Count > 0)
		{
			mFixItemCtrl.ShowItem(itemSel.ItemCfg.Reward.get_Item(0).ItemType, itemSel.ItemCfg.Reward.get_Item(0).ItemId, itemSel.ItemCfg.Reward.get_Item(0).Count);
		}
		for (int i = 0; i < StoreCusGiftBuyUICtrl.sMaxCount; i++)
		{
			mChooseItemCtrls[i].ShowEmpty();
			if (i < _1)
			{
				mChooseItemCtrls[i].SetActiveSafely(_1: true);
			}
			else
			{
				mChooseItemCtrls[i].SetActiveSafely(_1: false);
			}
			mSelIdx[i] = -1;
		}
		switch (_1)
		{
		case 1:
			m_stateCtrlTitle.SetToUIStateExtra("TeHui");
			break;
		case 2:
			m_stateCtrlTitle.SetToUIStateExtra("JingXuan");
			break;
		default:
			m_stateCtrlTitle.SetToUIStateExtra("ZhenCang");
			break;
		}
		if (itemSel.MaxCount <= itemSel.BoughtCount)
		{
			m_stateBtnCtrl.SetToUIStateExtra("SoldOut");
			return;
		}
		m_stateBtnCtrl.SetToUIStateExtra("SelfSelected");
		if (itemSel.ItemCfg.Price - (double)(int)itemSel.ItemCfg.Price != 0.0)
		{
			m_txtPrice.text = itemSel.ItemCfg.Price.ToString("0.##");
		}
		else
		{
			m_txtPrice.text = ((int)itemSel.ItemCfg.Price).ToString();
		}
		int num = GameDoPay.PDSDKGetGoods().FindIndex((GameDoPay.PDSDKGood pDSDKGood) => pDSDKGood.m_registerID == itemSel.ItemCfg.GoodsRegisterId);
		if (num >= 0)
		{
			GameDoPay.PDSDKGetGoods().get_Item(num);
		}
		else
		{
			m_txtPriceName.SetTextSafely("¥");
		}
		m_valuestateCtrl.SetToUIStateExtra("Monoey");
	}
}
