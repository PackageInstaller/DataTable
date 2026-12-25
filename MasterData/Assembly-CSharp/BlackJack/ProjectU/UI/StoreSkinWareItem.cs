using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class StoreSkinWareItem : StoreItem<SkinWareItemData>
{
	private ConfigDataCharacterSkinInfo m_cfgSkin;

	private CharacterSkinItemUIController m_skinIcon;

	public bool m_bCanBuy;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_commonUIState;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_pickButton;

	[AutoBind("./BuyGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtPrice;

	[AutoBind("./BuyGroup/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgCurrency;

	[AutoBind("./HeroSkinItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_goItemRoot;

	[AutoBind("./SurplusGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goRemainCount;

	[AutoBind("./SurplusGroup/SurplusTitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtRemianTitle;

	[AutoBind("./SurplusGroup/SurplusValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtRemianCount;

	[AutoBind("./DiscountState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_discountState;

	[AutoBind("./ChangeColorState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_changeClrState;

	[AutoBind("./BuyGroup/OldValueGroup/OldText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtOriPrice;

	[AutoBind("./RestrictGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_restrictGrp;

	[AutoBind("./RestrictGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_restrictState;

	[AutoBind("./RestrictGroup/TitleText1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtRestrict;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public RedPointComponent m_redComp;

	public bool IsWaitRefresh => m_data.IsWaitRefresh;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_pickButton", OnClickBuyButton);
	}

	private void OnClickBuyButton(UIControllerBase p1)
	{
		UITaskBase uITaskBase = UIManager.Instance.FindUITaskWithName(typeof(StoreUITask).Name, p2: false);
		int storeItemId = m_data.GoldItemDt.storeitemId;
		if (uITaskBase != null && uITaskBase.State == Task.TaskState.Running)
		{
			CharacterSkinUITask.StartTask(m_cfgSkin, uITaskBase.CurrentIntent, (ConfigDataCharacterSkinInfo p2) => BuyRet(p2, storeItemId));
		}
		else
		{
			CharacterSkinUITask.StartTask(m_cfgSkin, null, (ConfigDataCharacterSkinInfo p2) => BuyRet(p2, storeItemId));
		}
		Debug.Log("OnClickPickButton");
	}

	private static bool BuyRet(ConfigDataCharacterSkinInfo p1, int p2)
	{
		int p3 = 5;
		ConfigDataStoreInfo configDataStoreInfo = ConfigDataLoader.Instance.GetConfigDataStoreInfo(p3);
		if (configDataStoreInfo == null)
		{
			Debug.Log("Miss Store: StoreId_SkinHero");
			return false;
		}
		if (configDataStoreInfo.Type == StoreType.StoreType_Fixed)
		{
			ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
			FixedStore fixedStore = projectUPlayerContext.GamePlayer._0024fvD(p3);
			if (fixedStore == null)
			{
				Debug.Log("Miss FixedStore:" + p3);
				return false;
			}
			FixedStoreItem fixedStoreItem = fixedStore._0024rIb(p2);
			if (fixedStoreItem == null)
			{
				Debug.Log("Miss StoreItem:" + p2);
				return false;
			}
			if (fixedStoreItem._0024cIb())
			{
				Debug.Log("SelOut StoreItem:" + p2);
				return false;
			}
			fixedStoreItem._0024Sib();
			int p4 = int.MinValue;
			if (projectUPlayerContext.GamePlayer._0024aXd(fixedStore, fixedStoreItem, 1, out p4))
			{
				StoreBuyFixItemNetTask storeBuyFixItemNetTask = new StoreBuyFixItemNetTask(p3, p2, -1, 1);
				storeBuyFixItemNetTask.OnAck = OnSkinBuyAck;
				storeBuyFixItemNetTask.Start();
				return true;
			}
			StoreUICtrl.OnStoreError(p4, fixedStoreItem);
		}
		return false;
	}

	public static void OnSkinBuyAck(int p1, int p2, int p3, List<BagItem> p4)
	{
		if (p1 != 0)
		{
			StoreUITask.HandleNetError(p2, p3, p1);
			return;
		}
		Debug.Log("OnSkinBuyAck:" + p1);
		if (UIManager.Instance.FindUITaskWithName(typeof(StoreUITask).Name, p2: false) is StoreUITask { State: Task.TaskState.Running } storeUITask && storeUITask.m_mainCtrl != null)
		{
			storeUITask.m_mainCtrl.Refresh();
		}
		if (p4 != null && p4.Count > 0)
		{
			ShowRewardUITask.StartUITask(p4);
		}
		else
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SkinGetSucceed);
		}
	}

	public override void FillItem(SkinWareItemData p1)
	{
		base.FillItem(p1);
		m_bCanBuy = true;
		_ = GameManager.Instance.PlayerContext;
		m_cfgSkin = p1.ItemCfg;
		if (m_skinIcon == null)
		{
			GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_characterSkinItemResPath));
			PrefabControllerCreater.CreateAllControllers(gameObject);
			gameObject.transform.SetParent(m_goItemRoot, worldPositionStays: false);
			gameObject.transform.transform.localPosition = Vector3.zero;
			m_skinIcon = GameObjectUtility.AddControllerToGameObject<CharacterSkinItemUIController>(gameObject);
			m_skinIcon.EventOnItemClick += OnClick;
		}
		if ((bool)m_redComp)
		{
			m_redComp._0024OPb(0, m_cfgSkin.SubTabIndex, p3: false);
			m_redComp._0024OPb(1, p1.GoldItemDt.info.ItemId);
			m_redComp._0024nPb();
			if ((bool)m_redComp.mRedpoint && p1.IsNew)
			{
				m_redComp.mRedpoint.SetActiveSafely(p2: true);
			}
		}
		m_txtPrice.text = p1.GoldItemDt.price.ToString();
		string p2 = BagItemHelper._0024SmB(ItemType.ItemType_Currency, (int)p1.GoldItemDt.currencyType);
		m_imgCurrency.sprite = AssetUtility.GetSprite(p2);
		bool flag = p1.GoldItemDt.sellout || PlayerContext.GamePlayer._0024END(p1.ItemCfg.ID);
		CharacterSkinUIController.CharacterSkinItemInfo p3 = new CharacterSkinUIController.CharacterSkinItemInfo(null, p1.ItemCfg);
		m_skinIcon.ShowItem(p3, flag, p3: false, p4: false, p5: false, p6: true);
		if (flag)
		{
			m_commonUIState.SetToUIStateExtra("Got");
			m_bCanBuy = false;
		}
		else if (p1.GoldItemDt.hasdiscount && !string.IsNullOrEmpty(p1.GoldItemDt.itemfix.Cfg.DiscountEndTimeStr))
		{
			m_commonUIState.SetToUIStateExtra("Surplus");
			m_goRemainCount.SetActiveSafely(p2: true);
			TimeSpan timeSpan = p1.GoldItemDt.itemfix.Cfg.DiscountEndTime - PlayerContext.GetCurrServerTime();
			m_txtRemianCount.text = Math.Ceiling(timeSpan.TotalDays).ToString();
			m_txtRemianTitle.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_DiscountTitle);
		}
		else if (p1.GoldItemDt.showrefresh && p1.GoldItemDt.refreshType != StoreItemRefreshType.StoreItemRefreshType_Forever)
		{
			m_commonUIState.SetToUIStateExtra("Surplus");
			m_goRemainCount.SetActiveSafely(p2: true);
			TimeSpan timeSpan2 = p1.GoldItemDt.refreshTime - PlayerContext.GetCurrServerTime();
			m_txtRemianCount.text = Math.Ceiling(timeSpan2.TotalDays).ToString();
			m_txtRemianTitle.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_Common_Remain);
		}
		else if (string.IsNullOrEmpty(p1.GoldItemDt.itemfix.Cfg.ShowEndTimeStr))
		{
			m_commonUIState.SetToUIStateExtra("Normal");
		}
		else
		{
			TimeSpan timeSpan3 = p1.EndShowTime - PlayerContext.GetCurrServerTime();
			if (timeSpan3.Days <= 99)
			{
				m_commonUIState.SetToUIStateExtra("Surplus");
				m_goRemainCount.SetActiveSafely(p2: true);
				m_txtRemianCount.text = Math.Ceiling(timeSpan3.TotalDays).ToString();
				m_txtRemianTitle.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_Common_Remain);
			}
			else
			{
				m_commonUIState.SetToUIStateExtra("Normal");
			}
		}
		if (p1.GoldItemDt.hasdiscount)
		{
			m_discountState.SetToUIStateExtra("Discount", p2: true);
			m_txtOriPrice.text = p1.GoldItemDt.itemfix._0024zib().ToString();
		}
		else
		{
			m_discountState.SetToUIStateExtra("Normal", p2: true);
		}
		switch (p1.GoldItemDt.itemfix.Cfg.StoreItemLabelType)
		{
		case StoreItemLabelType.StoreItemLabelType_LimitLabelSpec:
			m_restrictGrp.SetActiveSafely(p2: true);
			m_restrictState.SetToUIStateExtra("Restrict");
			break;
		case StoreItemLabelType.StoreItemLabelType_PeakArena:
		{
			m_restrictGrp.SetActiveSafely(p2: true);
			m_restrictState.SetToUIStateExtra("FireLimited");
			string p4 = ConfigDataUtils._0024Shb(m_data.ItemCfg.StoreLabelNameStrKey);
			m_txtRestrict.SetTextSafely(p4);
			break;
		}
		default:
			m_restrictGrp.SetActiveSafely(p2: false);
			break;
		}
		if (m_changeClrState != null)
		{
			int frame = p1.ItemCfg.Frame;
			if (frame < m_changeClrState.UIStateDescList.Count)
			{
				m_changeClrState.SetToUIStateExtra(m_changeClrState.UIStateDescList.get_Item(frame).StateName, p2: true);
			}
		}
	}

	public void OnClick(UIControllerBase p1)
	{
		OnClickBuyButton(p1);
	}
}
