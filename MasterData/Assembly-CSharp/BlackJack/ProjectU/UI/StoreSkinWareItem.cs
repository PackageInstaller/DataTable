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

	private void OnClickBuyButton(UIControllerBase _1)
	{
		UITaskBase uITaskBase = UIManager.Instance.FindUITaskWithName(typeof(StoreUITask).Name, _1: false);
		int storeItemId = m_data.GoldItemDt.storeitemId;
		if (uITaskBase != null && uITaskBase.State == Task.TaskState.Running)
		{
			CharacterSkinUITask.StartTask(m_cfgSkin, uITaskBase.CurrentIntent, (ConfigDataCharacterSkinInfo configDataCharacterSkinInfo) => BuyRet(configDataCharacterSkinInfo, storeItemId));
		}
		else
		{
			CharacterSkinUITask.StartTask(m_cfgSkin, null, (ConfigDataCharacterSkinInfo configDataCharacterSkinInfo) => BuyRet(configDataCharacterSkinInfo, storeItemId));
		}
		Debug.Log("OnClickPickButton");
	}

	private static bool BuyRet(ConfigDataCharacterSkinInfo _1, int _1)
	{
		int num = 5;
		ConfigDataStoreInfo configDataStoreInfo = ConfigDataLoader.Instance.GetConfigDataStoreInfo(num);
		if (configDataStoreInfo == null)
		{
			Debug.Log("Miss Store: StoreId_SkinHero");
			return false;
		}
		if (configDataStoreInfo.Type == StoreType.StoreType_Fixed)
		{
			ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
			FixedStore fixedStore = projectUPlayerContext.GamePlayer._0024nOD(num);
			if (fixedStore == null)
			{
				Debug.Log("Miss FixedStore:" + num);
				return false;
			}
			FixedStoreItem fixedStoreItem = fixedStore._0024Iib(_1);
			if (fixedStoreItem == null)
			{
				Debug.Log("Miss StoreItem:" + _1);
				return false;
			}
			if (fixedStoreItem._0024THb())
			{
				Debug.Log("SelOut StoreItem:" + _1);
				return false;
			}
			fixedStoreItem._0024kHb();
			int _2 = int.MinValue;
			if (projectUPlayerContext.GamePlayer._0024uRd(fixedStore, fixedStoreItem, 1, out _2))
			{
				StoreBuyFixItemNetTask storeBuyFixItemNetTask = new StoreBuyFixItemNetTask(num, _1, -1, 1);
				storeBuyFixItemNetTask.OnAck = OnSkinBuyAck;
				storeBuyFixItemNetTask.Start();
				return true;
			}
			StoreUICtrl.OnStoreError(_2, fixedStoreItem);
		}
		return false;
	}

	public static void OnSkinBuyAck(int _1, int _1, int _1, List<BagItem> _1)
	{
		if (_1 != 0)
		{
			StoreUITask.HandleNetError(_1, _1, _1);
			return;
		}
		Debug.Log("OnSkinBuyAck:" + _1);
		if (UIManager.Instance.FindUITaskWithName(typeof(StoreUITask).Name, _1: false) is StoreUITask { State: Task.TaskState.Running } storeUITask && storeUITask.m_mainCtrl != null)
		{
			storeUITask.m_mainCtrl.Refresh();
		}
		if (_1 != null && _1.Count > 0)
		{
			ShowRewardUITask.StartUITask(_1);
		}
		else
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SkinGetSucceed);
		}
	}

	public override void FillItem(SkinWareItemData _1)
	{
		base.FillItem(_1);
		m_bCanBuy = true;
		_ = GameManager.Instance.PlayerContext;
		m_cfgSkin = _1.ItemCfg;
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
			m_redComp._0024Dpb(0, m_cfgSkin.SubTabIndex, _1: false);
			m_redComp._0024Dpb(1, _1.GoldItemDt.info.ItemId);
			m_redComp._0024cpb();
			if ((bool)m_redComp.mRedpoint && _1.IsNew)
			{
				m_redComp.mRedpoint.SetActiveSafely(_1: true);
			}
		}
		m_txtPrice.text = _1.GoldItemDt.price.ToString();
		string text = BagItemHelper._0024lKB(ItemType.ItemType_Currency, (int)_1.GoldItemDt.currencyType);
		m_imgCurrency.sprite = AssetUtility.GetSprite(text);
		bool flag = _1.GoldItemDt.sellout || PlayerContext.GamePlayer._0024MhD(_1.ItemCfg.ID);
		CharacterSkinUIController.CharacterSkinItemInfo characterSkinItemInfo = new CharacterSkinUIController.CharacterSkinItemInfo(null, _1.ItemCfg);
		m_skinIcon.ShowItem(characterSkinItemInfo, flag, false, false, false, true);
		if (flag)
		{
			m_commonUIState.SetToUIStateExtra("Got");
			m_bCanBuy = false;
		}
		else if (_1.GoldItemDt.hasdiscount && !string.IsNullOrEmpty(_1.GoldItemDt.itemfix.Cfg.DiscountEndTimeStr))
		{
			m_commonUIState.SetToUIStateExtra("Surplus");
			m_goRemainCount.SetActiveSafely(_1: true);
			TimeSpan timeSpan = _1.GoldItemDt.itemfix.Cfg.DiscountEndTime - PlayerContext.GetCurrServerTime();
			m_txtRemianCount.text = Math.Ceiling(timeSpan.TotalDays).ToString();
			m_txtRemianTitle.text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_DiscountTitle);
		}
		else if (_1.GoldItemDt.showrefresh && _1.GoldItemDt.refreshType != StoreItemRefreshType.StoreItemRefreshType_Forever)
		{
			m_commonUIState.SetToUIStateExtra("Surplus");
			m_goRemainCount.SetActiveSafely(_1: true);
			TimeSpan timeSpan2 = _1.GoldItemDt.refreshTime - PlayerContext.GetCurrServerTime();
			m_txtRemianCount.text = Math.Ceiling(timeSpan2.TotalDays).ToString();
			m_txtRemianTitle.text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_Common_Remain);
		}
		else if (string.IsNullOrEmpty(_1.GoldItemDt.itemfix.Cfg.ShowEndTimeStr))
		{
			m_commonUIState.SetToUIStateExtra("Normal");
		}
		else
		{
			TimeSpan timeSpan3 = _1.EndShowTime - PlayerContext.GetCurrServerTime();
			if (timeSpan3.Days <= 99)
			{
				m_commonUIState.SetToUIStateExtra("Surplus");
				m_goRemainCount.SetActiveSafely(_1: true);
				m_txtRemianCount.text = Math.Ceiling(timeSpan3.TotalDays).ToString();
				m_txtRemianTitle.text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_Common_Remain);
			}
			else
			{
				m_commonUIState.SetToUIStateExtra("Normal");
			}
		}
		if (_1.GoldItemDt.hasdiscount)
		{
			m_discountState.SetToUIStateExtra("Discount", true);
			m_txtOriPrice.text = _1.GoldItemDt.itemfix._0024QHb().ToString();
		}
		else
		{
			m_discountState.SetToUIStateExtra("Normal", true);
		}
		switch (_1.GoldItemDt.itemfix.Cfg.StoreItemLabelType)
		{
		case StoreItemLabelType.StoreItemLabelType_LimitLabelSpec:
			m_restrictGrp.SetActiveSafely(_1: true);
			m_restrictState.SetToUIStateExtra("Restrict");
			break;
		case StoreItemLabelType.StoreItemLabelType_PeakArena:
		{
			m_restrictGrp.SetActiveSafely(_1: true);
			m_restrictState.SetToUIStateExtra("FireLimited");
			string text2 = ConfigDataUtils._0024kGb(m_data.ItemCfg.StoreLabelNameStrKey);
			m_txtRestrict.SetTextSafely(text2);
			break;
		}
		default:
			m_restrictGrp.SetActiveSafely(_1: false);
			break;
		}
		if (m_changeClrState != null)
		{
			int frame = _1.ItemCfg.Frame;
			if (frame < m_changeClrState.UIStateDescList.Count)
			{
				m_changeClrState.SetToUIStateExtra(m_changeClrState.UIStateDescList.get_Item(frame).StateName, true);
			}
		}
	}

	public void OnClick(UIControllerBase _1)
	{
		OnClickBuyButton(_1);
	}
}
