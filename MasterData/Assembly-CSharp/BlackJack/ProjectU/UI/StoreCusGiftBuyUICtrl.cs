using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class StoreCusGiftBuyUICtrl : UIControllerBase
{
	private bool m_canBuy;

	public static int sMaxCount = 3;

	public ConfigDataGiftStoreItemInfo mCfg;

	public int[] mSelIdx = new int[sMaxCount];

	public Func<int[], bool, string, bool> OnBuyConfirm;

	public Action OnBuyRet;

	public CusGiftChooseCtrl[] mChooseItemListCtrls = new CusGiftChooseCtrl[sMaxCount];

	public CusGiftChooseItemCtrl mFixItemCtrl;

	public CusGiftChooseItemCtrl[] mChooseItemCtrls = new CusGiftChooseItemCtrl[sMaxCount];

	public CusGiftBuyButtonCtrl mBuyCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_commonUIState;

	[AutoBind("./Image", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeButton;

	[AutoBind("./RightGroup/ScrollView/Viewport/Content/", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_goItemRoot;

	[AutoBind("./LeftGroup/TitleGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtTitle;

	[AutoBind("./LeftGroup/ItemBG1/", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goFixItemRoot;

	[AutoBind("./LeftGroup/CenterGroup/ItemGroup/ItemBG1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goChooseItemRoot1;

	[AutoBind("./LeftGroup/CenterGroup/ItemGroup/ItemBG2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goChooseItemRoot2;

	[AutoBind("./LeftGroup/CenterGroup/ItemGroup/ItemBG3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goChooseItemRoot3;

	[AutoBind("./LeftGroup/ButtonGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goBuyBtn;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		for (int i = 0; i < m_goItemRoot.childCount; i++)
		{
			if (i >= sMaxCount)
			{
				break;
			}
			mChooseItemListCtrls[i] = GameObjectUtility.AddControllerToGameObject<CusGiftChooseCtrl>(m_goItemRoot.GetChild(i).gameObject);
			int idx = i;
			mChooseItemListCtrls[i].OnSelItem = (int num) =>
			{
				OnChooseItem(idx, num);
			};
		}
		mFixItemCtrl = GameObjectUtility.AddControllerToGameObject<CusGiftChooseItemCtrl>(m_goFixItemRoot);
		mChooseItemCtrls[0] = GameObjectUtility.AddControllerToGameObject<CusGiftChooseItemCtrl>(m_goChooseItemRoot1);
		mChooseItemCtrls[1] = GameObjectUtility.AddControllerToGameObject<CusGiftChooseItemCtrl>(m_goChooseItemRoot2);
		mChooseItemCtrls[2] = GameObjectUtility.AddControllerToGameObject<CusGiftChooseItemCtrl>(m_goChooseItemRoot3);
		mBuyCtrl = GameObjectUtility.AddControllerToGameObject<CusGiftBuyButtonCtrl>(m_goBuyBtn);
		mBuyCtrl.m_btn.AddClickListener(OnBuy);
	}

	private void OnChooseItem(int _1, int _1)
	{
		if (_1 >= 3 || _1 < 0)
		{
			return;
		}
		mSelIdx[_1] = _1;
		UpdateChooseContent();
		ConfigDataCollectionParamInfo configDataCollectionParamInfo = ConfigDataLoader.Instance.GetConfigDataCollectionParamInfo(mCfg.ID);
		if (configDataCollectionParamInfo != null && _1 < configDataCollectionParamInfo.AllChoices.Count && _1 < configDataCollectionParamInfo.AllChoices.get_Item(_1).Count && _1 < mChooseItemCtrls.Length)
		{
			ItemInfo itemInfo = configDataCollectionParamInfo.AllChoices.get_Item(_1).get_Item(_1);
			if (itemInfo != null)
			{
				CommonItemIconUIController.ShowDefaultItemClickDesc(itemInfo.ItemType, itemInfo.ItemId, mChooseItemCtrls[_1].gameObject);
				CommonUITask.Instance.AddPointDescComponent();
				CommonUITask.Instance.ShowReturnBgImage(_1: true);
			}
		}
	}

	public void ShowGift(GiftWareItemData _1, int[] _1)
	{
		m_commonUIState.SetToUIStateExtra("Show");
		m_txtTitle.SetTextSafely(ConfigDataUtils._0024MGb(_1.ItemCfg.NameStrKey));
		mFixItemCtrl.ShowItem(_1.ItemCfg.Reward.get_Item(0).ItemType, _1.ItemCfg.Reward.get_Item(0).ItemId, _1.ItemCfg.Reward.get_Item(0).Count, OnItemClick);
		mCfg = _1.ItemCfg;
		ConfigDataCollectionParamInfo configDataCollectionParamInfo = ConfigDataLoader.Instance.GetConfigDataCollectionParamInfo(mCfg.ID);
		for (int i = 0; i < sMaxCount; i++)
		{
			if (_1 != null)
			{
				mSelIdx[i] = _1[i];
			}
			else
			{
				mSelIdx[i] = -1;
			}
			mChooseItemListCtrls[i].SetActiveSafely(_1: false);
			if (i < configDataCollectionParamInfo.AllChoices.Count)
			{
				List<ItemInfo> list = configDataCollectionParamInfo.AllChoices.get_Item(i);
				mChooseItemListCtrls[i].SetActiveSafely(_1: true);
				mChooseItemListCtrls[i].ShowItems(list, mSelIdx[i]);
			}
		}
		UpdateChooseContent();
	}

	public void UpdateChooseContent()
	{
		ConfigDataCollectionParamInfo configDataCollectionParamInfo = ConfigDataLoader.Instance.GetConfigDataCollectionParamInfo(mCfg.ID);
		m_canBuy = true;
		for (int i = 0; i < sMaxCount; i++)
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
				mChooseItemCtrls[i].ShowItem(itemInfo.ItemType, itemInfo.ItemId, itemInfo.Count, OnItemClick);
			}
		}
		mBuyCtrl.ShowItem(mCfg, m_canBuy);
	}

	public void OnClose(Action _1, bool _1)
	{
		m_commonUIState.SetToUIStateExtra("Close", _1: false, _1: true, delegate
		{
			_1();
		});
		if (_1 && OnBuyConfirm != null)
		{
			OnBuyConfirm(mSelIdx, arg2: false, "");
		}
	}

	private void OnBuy()
	{
		if (!m_canBuy)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_CustomGiftTip1);
			return;
		}
		bool flag = true;
		if (OnBuyConfirm != null)
		{
			flag = OnBuyConfirm(mSelIdx, arg2: true, mCfg.CommodityID);
		}
		if (flag && OnBuyRet != null)
		{
			OnBuyRet();
		}
	}

	private void OnItemClick(UIControllerBase _1)
	{
		CommonItemIconUIController commonItemIconUIController = _1 as CommonItemIconUIController;
		if (!(null == commonItemIconUIController))
		{
			CommonItemIconUIController.ShowDefaultItemClickDesc(commonItemIconUIController.ItemType, commonItemIconUIController.ItemId, _1.gameObject);
			CommonUITask.Instance.AddPointDescComponent();
			CommonUITask.Instance.ShowReturnBgImage(_1: true);
		}
	}

	public override void Clear()
	{
		base.Clear();
	}
}
