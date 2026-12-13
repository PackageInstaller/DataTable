using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Guide;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class StoreUICtrl : UIControllerBase
{
	public struct StoreRechageItemUIData
	{
		public ConfigDataRechargeStoreItemInfo rechargeitem;

		public int goodsdkidx;
	}

	private BagGiftUITask bagGiftTask;

	private StoreItemBuyUITask itemBuyTask;

	private List<object> BuyFuncParam = new List<object>(3);

	public List<CurrencyType> m_useCurrency = new List<CurrencyType>();

	public StoreGoldPanel m_goldStoreCtrl;

	public StoreExchangePanel2 m_exchangeStoreCtrl;

	public StoreGiftAndPrivilegePanel m_giftandpri;

	public StoreRechargePanel m_rechargeStoreCtrl;

	public StoreSkinPanel m_skinStoreCtrl;

	public StoreCurrencyBar m_storeCurrencyCtrl;

	public StoreGiftFilterUIController m_giftFilterUICtrl;

	public StoreUITask m_taskBelong;

	public ButtonEx m_curToggle;

	private int m_prevBagSoulCount;

	private ButtonEx[] m_skinTabBtns;

	private int? m_subTabId;

	private readonly int[] m_filterSubTabIds = new int[3] { 2, 1, 0 };

	public CommonUIStateController m_commonUIState;

	[AutoBind("./Panel", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelUIState;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeButton;

	[AutoBind("./PlayerCurrency", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goCurrency;

	[AutoBind("./Panel/Shop", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goGold;

	[AutoBind("./Panel/Exchange", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goExchange;

	[AutoBind("./Panel/Skin", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goSkin;

	[AutoBind("./Panel/MonthCardAndPackage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goGiftAndPrivRoot;

	[AutoBind("./Panel/MonthCardAndPackage/MonthCard", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goPrivilege;

	[AutoBind("./Panel/MonthCardAndPackage/Package", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goGift;

	[AutoBind("./Panel/Recharge", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goRecharge;

	[AutoBind("./Panel/NoneTagGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_goNoneGroupState;

	[AutoBind("./BottomTabGroup/ShopBottomGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goShopTab;

	[AutoBind("./BottomTabGroup/ShopBottomGroup/DiamondGroup/CountText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtRefreshCost;

	[AutoBind("./BottomTabGroup/ShopBottomGroup/DiamondGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goRefreshcost;

	[AutoBind("./BottomTabGroup/ShopBottomGroup/RefreshButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnRefresh;

	[AutoBind("./BottomTabGroup/ShopBottomGroup/RefreshButton/TimesText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtRefreshtime;

	[AutoBind("./BottomTabGroup/ShopBottomGroup/RefreshButton/RefreshTimeText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtRefrescount;

	[AutoBind("./BottomTabGroup/ShopBottomGroup/ExchangeButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnExchange;

	[AutoBind("./BottomTabGroup/ShopBottomGroup/TabScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_srcollGoldTab;

	[AutoBind("./BottomTabGroup/ShopBottomGroup/TabScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_goShopTabRoot;

	[AutoBind("./BottomTabGroup/MonthCardAndPackageBottomGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goGiftTab;

	[AutoBind("./BottomTabGroup/MonthCardAndPackageBottomGroup/TabScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_goGiftTabRoot;

	[AutoBind("./BottomTabGroup/RechargeBottomGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goRechargeTab;

	[AutoBind("./BottomTabGroup/RechargeBottomGroup/TabScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_goRechargeTabRoot;

	[AutoBind("./BottomTabGroup/RechargeBottomGroup/TabScrollView/Viewport/Content/TabItem2/CountDown", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goActivityRechargeStoreTime;

	[AutoBind("./BottomTabGroup/RechargeBottomGroup/TabScrollView/Viewport/Content/TabItem2/CountDown/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtActivityRechargeStoreTime;

	[AutoBind("./BottomTabGroup/SkinBottomGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_goSkinTab;

	[AutoBind("./MainButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_mainButton;

	[AutoBind("./Margin/TabGroup/RechargeButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_toggleRecharge;

	[AutoBind("./Margin/TabGroup/GiftBagButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_toggleGift;

	[AutoBind("./Margin/TabGroup/ShopButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_toggleShop;

	[AutoBind("./Margin/TabGroup/SkinButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_toggleSkin;

	[AutoBind("./BuyPanel", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_buyPanel;

	[AutoBind("./Char/CharBtn", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_btnChr;

	[AutoBind("./DialogGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_uiStateDlg;

	[AutoBind("./DialogGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtDlgContent;

	[AutoBind("./Char", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_npcRoot;

	[AutoBind("./BottomTabGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_bottomFilterRoot;

	[AutoBind("./Panel/NoneGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_noFilterResult;

	public ProjectUPlayerContext PlayerContext => GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_toggleRecharge", (UIControllerBase uIControllerBase) =>
		{
			ShowRechargeShop(StoreId.StoreId_Recharge, uIControllerBase);
		});
		SetButtonClickListener("m_toggleGift", ShowGiftShop);
		SetButtonClickListener("m_toggleShop", ShowGoldShop);
		SetButtonClickListener("m_toggleSkin", ShowSkinShop);
		m_giftFilterUICtrl = GameObjectUtility.AddControllerToGameObject<StoreGiftFilterUIController>(m_bottomFilterRoot);
		m_giftFilterUICtrl.ActionOnFilter = OnGiftStoreFilter;
		m_giftandpri = new StoreGiftAndPrivilegePanel();
		m_storeCurrencyCtrl = GameObjectUtility.AddControllerToGameObject<StoreCurrencyBar>(m_goCurrency);
		m_giftandpri.rootPanel = m_goGiftAndPrivRoot;
		m_giftandpri.giftPanel = GameObjectUtility.AddControllerToGameObject<StoreGiftPanel>(m_goGift);
		m_giftandpri.privilegePanel = GameObjectUtility.AddControllerToGameObject<StorePrivilegePanel>(m_goPrivilege);
		m_giftandpri.giftFilterUICtrl = m_giftFilterUICtrl;
		m_giftandpri.m_commonUIState = m_panelUIState;
		m_giftandpri.tabBtnsLayout = m_goGiftTabRoot;
		m_giftandpri.giftPanel.OnStoreChange = OnShowStoreEnd;
		m_giftandpri.privilegePanel.OnStoreChange = OnShowStoreEnd;
		m_goldStoreCtrl = GameObjectUtility.AddControllerToGameObject<StoreGoldPanel>(m_goGold);
		m_goldStoreCtrl.OnContentChange = OnGoldStoreContentChange;
		m_goldStoreCtrl.OnStoreChange = OnShowStoreEnd;
		m_goldStoreCtrl.m_txtRefreshcost = m_txtRefreshCost;
		m_goldStoreCtrl.m_goRefreshcost = m_goRefreshcost;
		m_goldStoreCtrl.m_btnRefresh = m_btnRefresh;
		m_goldStoreCtrl.m_txtRefreshtime = m_txtRefreshtime;
		m_goldStoreCtrl.m_txtRefrescount = m_txtRefrescount;
		m_goldStoreCtrl.m_btnExchange = m_btnExchange;
		m_goldStoreCtrl.Init(4);
		m_exchangeStoreCtrl = GameObjectUtility.AddControllerToGameObject<StoreExchangePanel2>(m_goExchange);
		m_exchangeStoreCtrl.OnContentChange = OnExchangeStoreContentChange;
		m_exchangeStoreCtrl.OnStoreChange = OnShowStoreEnd;
		m_exchangeStoreCtrl.m_txtRefreshcost = m_txtRefreshCost;
		m_exchangeStoreCtrl.m_goRefreshcost = m_goRefreshcost;
		m_exchangeStoreCtrl.m_btnRefresh = m_btnRefresh;
		m_exchangeStoreCtrl.m_txtRefreshtime = m_txtRefreshtime;
		m_exchangeStoreCtrl.m_txtRefrescount = m_txtRefrescount;
		m_exchangeStoreCtrl.m_btnExchange = m_btnExchange;
		m_exchangeStoreCtrl.Init(4);
		m_rechargeStoreCtrl = GameObjectUtility.AddControllerToGameObject<StoreRechargePanel>(m_goRecharge);
		m_rechargeStoreCtrl.CreateTabBtn(m_goRechargeTabRoot);
		m_rechargeStoreCtrl.mtxtActivityStoreTime = m_txtActivityRechargeStoreTime;
		m_rechargeStoreCtrl.mgoActivityStoreTime = m_goActivityRechargeStoreTime;
		m_skinStoreCtrl = GameObjectUtility.AddControllerToGameObject<StoreSkinPanel>(m_goSkin);
		m_rechargeStoreCtrl.OnStoreChange = OnShowStoreEnd;
		m_skinStoreCtrl.OnStoreChange = OnShowStoreEnd;
		m_giftandpri.CreateTabBtn();
		m_goldStoreCtrl.CreateTabBtn(m_srcollGoldTab, m_goShopTabRoot.transform);
		m_goldStoreCtrl.BuyOperation = OnBuyGoldGoods;
		m_goldStoreCtrl.EventOnChangeShowStore += OnChangeShowStore;
		m_exchangeStoreCtrl.CreateTabBtn(m_srcollGoldTab, m_goShopTabRoot.transform);
		m_exchangeStoreCtrl.BuyOperation = OnBuyExchangeGoods;
		m_exchangeStoreCtrl.EventOnChangeShowStore += OnChangeShowStore;
		m_giftandpri.giftPanel.BuyOperation = OnBuyGiftGoods;
		m_giftandpri.privilegePanel.BuyOperation = OnBuyPrivilegeGoods;
		m_btnChr.onClick.AddListener(OnNPCClick);
		m_uiStateDlg.SetToUIStateExtra("Close", true);
		m_skinTabBtns = m_goSkinTab.GetComponentsInChildren<ButtonEx>();
		for (int num = 0; num < m_skinTabBtns.Length; num++)
		{
			ButtonEx obj = m_skinTabBtns[num];
			int tabIdx = num;
			obj.AddClickListener(() =>
			{
				OnSkinTabBtnClick(tabIdx);
			});
			obj.GetComponent<CommonUIStateController>().SetToUIStateExtra((tabIdx == 0) ? "Select" : "Unselect");
			int num2 = ((num < m_filterSubTabIds.Length) ? m_filterSubTabIds[num] : 0);
			obj.GetComponent<RedPointComponent>()._0024hpb(0, num2);
		}
	}

	public override void Clear()
	{
		base.Clear();
		StopAllCoroutines();
	}

	public UIProcess CreateShowUIProcess()
	{
		if (m_commonUIState != null)
		{
			UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_commonUIState, "Show", false, true);
			return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
		}
		return UIProcessFactory.CreateExecutorProcess(UIProcess.ProcessExecMode.Serial, (Action<bool> action) =>
		{
			gameObject.SetActive(value: true);
			action(obj: true);
		});
	}

	public UIProcess CreateHideUIProcess()
	{
		return UIProcessFactory.CreateExecutorProcess(UIProcess.ProcessExecMode.Serial, (Action<bool> action) =>
		{
			gameObject.SetActive(value: false);
			action(obj: true);
		});
	}

	public void InitPanel()
	{
		foreach (GameObject child in m_panelUIState.gameObject.GetChildren())
		{
			child.SetActiveSafely(_1: false);
		}
		m_giftandpri.ResetGiftFilter();
	}

	public void OnShowEnd(int _1, StoreId _1)
	{
		if (_1 == 0)
		{
			return;
		}
		if (m_goldStoreCtrl.isActiveAndEnabled && _1 > 0)
		{
			if (!m_goldStoreCtrl.TrySelectGoods(_1) && _1 == StoreId.StoreId_OldWorldClassic && m_taskBelong != null && m_taskBelong.TryGetInitStoreNeedInfo(out var _2, out var _))
			{
				m_goldStoreCtrl.TrySelectGoodsByItemId(_2);
			}
		}
		else if (m_giftandpri.giftPanel.isActiveAndEnabled)
		{
			if (_1 > 0)
			{
				m_giftandpri.giftPanel.SelectGoods(_1);
			}
			else if (StoreGiftUtility.ShowFilterStoreIds.Contains(_1))
			{
				int num = StoreGiftUtility.GetFilterIndexWhichContainItem(Math.Abs(_1)) + 1;
				m_giftFilterUICtrl.UpdateFilter(_1: true, _1: true, num);
				if (num > 0)
				{
					OnGiftStoreFilter(new HashSet<int> { Math.Abs(_1) });
				}
			}
		}
		else if (m_exchangeStoreCtrl.isActiveAndEnabled && _1 > 0)
		{
			m_exchangeStoreCtrl.SelectGoods(_1);
		}
	}

	public void ShowStore(StoreId _1, bool _1 = false, int _1 = 0)
	{
		switch (_1)
		{
		case StoreId.StoreId_Gift:
		case StoreId.StoreId_Privilege:
		case StoreId.StoreId_SpGift:
		case StoreId.StoreId_BackGift:
		case StoreId.StoreId_LevelGift:
		case StoreId.StoreId_LevelGiftFree:
		case StoreId.StoreId_NewPlayerLimitGiftFree:
		case StoreId.StoreId_NewPlayerLimitGift:
			ShowGiftShop(_1, _1);
			break;
		case StoreId.StoreId_Recharge:
		case StoreId.StoreId_RechargeActivity:
			ShowRechargeShop(_1, null);
			break;
		case StoreId.StoreId_SkinHero:
			if (_1)
			{
				m_subTabId = _1;
			}
			else
			{
				m_subTabId = null;
			}
			ShowSkinShop(null);
			break;
		default:
			if (StoreExchangePanel2.ContainStoreType.Contains(_1))
			{
				ShowExchangeShop(_1);
			}
			else
			{
				ShowGoldShop(_1);
			}
			break;
		}
		m_prevBagSoulCount = GameStaticVar.gamePlayer._0024lhD<SoulItemInfo>().Count();
	}

	public UIProcess CreatePanelUIProcess(string _1, bool _1 = false)
	{
		return UIProcessFactory.CreateExecutorProcess(UIProcess.ProcessExecMode.Parallel, (Action<bool> action) =>
		{
			m_giftFilterUICtrl.UpdateFilter(false);
			action(obj: true);
		}, (Action<bool> action) =>
		{
			m_panelUIState.SetToUIStateExtra(_1, _1, _1: true, action);
		});
	}

	private void ShowRechargeShop(StoreId _1, UIControllerBase _1)
	{
		if (!(_1 != null) || !(m_curToggle == m_toggleRecharge))
		{
			m_taskBelong.PlayUIProcessSafe(CreatePanelUIProcess("Recharge"), false);
			m_rechargeStoreCtrl.Show(_1);
			m_toggleRecharge.GetComponent<CommonUIStateController>().SetToUIStateExtra("Select");
			m_toggleGift.GetComponent<CommonUIStateController>().SetToUIStateExtra("Unselect");
			m_toggleShop.GetComponent<CommonUIStateController>().SetToUIStateExtra("Unselect");
			m_toggleSkin.GetComponent<CommonUIStateController>().SetToUIStateExtra("Unselect");
			m_curToggle = m_toggleRecharge;
			m_goShopTab.SetActiveSafely(_1: false);
			m_goGiftTab.SetActiveSafely(_1: false);
			m_goSkinTab.SetActiveSafely(_1: false);
			m_storeCurrencyCtrl.Show(null, _1: true);
		}
	}

	private void ShowGiftShop(UIControllerBase _1)
	{
		if (!(_1 != null) || !(m_curToggle == m_toggleGift))
		{
			ShowGiftShop(StoreId.StoreId_SpGift);
		}
	}

	private void ShowGiftShop(StoreId _1, bool _1 = false)
	{
		m_giftandpri.UpdateContent(_1);
		if (m_giftandpri.m_showStoreId != StoreId.StoreId_Privilege)
		{
			m_taskBelong.PlayUIProcessSafe(CreatePanelUIProcess("Package"), false);
			bool flag = StoreUtil.IsNewVersion();
			int num = (flag ? (-1) : 0);
			_1 = flag | _1;
			m_giftFilterUICtrl.UpdateFilter(_1: true, _1, num);
			if (num < 0)
			{
				StoreUtil.ClearNewVersion();
			}
		}
		else
		{
			m_taskBelong.PlayUIProcessSafe(CreatePanelUIProcess("MonthCard"), false);
		}
		m_toggleRecharge.GetComponent<CommonUIStateController>().SetToUIStateExtra("Unselect");
		m_toggleGift.GetComponent<CommonUIStateController>().SetToUIStateExtra("Select");
		m_toggleShop.GetComponent<CommonUIStateController>().SetToUIStateExtra("Unselect");
		m_toggleSkin.GetComponent<CommonUIStateController>().SetToUIStateExtra("Unselect");
		m_curToggle = m_toggleGift;
		m_goShopTab.SetActiveSafely(_1: false);
		m_goGiftTab.SetActiveSafely(_1: true);
		m_goRechargeTab.SetActiveSafely(_1: false);
		m_goSkinTab.SetActiveSafely(_1: false);
		m_storeCurrencyCtrl.Show(null, _1: true);
	}

	private void ShowGoldShop(UIControllerBase _1)
	{
		if (!(_1 != null) || !(m_curToggle == m_toggleShop))
		{
			ShowGoldShop(StoreId.StoreId_Crystal);
		}
	}

	private void ShowGoldShop(StoreId _1)
	{
		m_taskBelong.PlayUIProcessSafe(CreatePanelUIProcess("Shop", m_exchangeStoreCtrl.isActiveAndEnabled), false);
		m_goldStoreCtrl.UpdateContent(_1);
		m_toggleRecharge.GetComponent<CommonUIStateController>().SetToUIStateExtra("Unselect");
		m_toggleGift.GetComponent<CommonUIStateController>().SetToUIStateExtra("Unselect");
		m_toggleShop.GetComponent<CommonUIStateController>().SetToUIStateExtra("Select");
		m_toggleSkin.GetComponent<CommonUIStateController>().SetToUIStateExtra("Unselect");
		m_curToggle = m_toggleShop;
		m_goShopTab.SetActiveSafely(_1: true);
		m_goGiftTab.SetActiveSafely(_1: false);
		m_goRechargeTab.SetActiveSafely(_1: false);
		m_goSkinTab.SetActiveSafely(_1: false);
		m_storeCurrencyCtrl.Show(m_goldStoreCtrl.useCurrency);
	}

	private void ShowExchangeShop(StoreId _1)
	{
		m_taskBelong.PlayUIProcessSafe(CreatePanelUIProcess("Exchange", m_goldStoreCtrl.isActiveAndEnabled), false);
		m_exchangeStoreCtrl.UpdateContent(_1);
		m_toggleRecharge.GetComponent<CommonUIStateController>().SetToUIStateExtra("Unselect");
		m_toggleGift.GetComponent<CommonUIStateController>().SetToUIStateExtra("Unselect");
		m_toggleShop.GetComponent<CommonUIStateController>().SetToUIStateExtra("Select");
		m_toggleSkin.GetComponent<CommonUIStateController>().SetToUIStateExtra("Unselect");
		m_curToggle = m_toggleShop;
		m_goShopTab.SetActiveSafely(_1: true);
		m_goGiftTab.SetActiveSafely(_1: false);
		m_goRechargeTab.SetActiveSafely(_1: false);
		m_goSkinTab.SetActiveSafely(_1: false);
		m_storeCurrencyCtrl.ShowItems(m_exchangeStoreCtrl.UseItemList);
	}

	private void ShowSkinShop(UIControllerBase _1)
	{
		if (!(_1 != null) || !(m_curToggle == m_toggleSkin))
		{
			m_taskBelong.PlayUIProcessSafe(CreatePanelUIProcess("Skin"), false);
			int num;
			if (_1 == null)
			{
				num = ((m_subTabId.HasValue && m_filterSubTabIds.Contains(m_subTabId.Value)) ? m_subTabId.Value : m_skinStoreCtrl.filterTabId);
			}
			else
			{
				num = m_filterSubTabIds.FirstOrDefault();
			}
			num = UpdateSkinTabSelectState(num, _1: true);
			m_skinStoreCtrl.UpdateContent(num);
			m_toggleRecharge.GetComponent<CommonUIStateController>().SetToUIStateExtra("Unselect");
			m_toggleGift.GetComponent<CommonUIStateController>().SetToUIStateExtra("Unselect");
			m_toggleShop.GetComponent<CommonUIStateController>().SetToUIStateExtra("Unselect");
			m_toggleSkin.GetComponent<CommonUIStateController>().SetToUIStateExtra("Select");
			m_curToggle = m_toggleSkin;
			m_goShopTab.SetActiveSafely(_1: false);
			m_goGiftTab.SetActiveSafely(_1: false);
			m_goRechargeTab.SetActiveSafely(_1: false);
			m_goSkinTab.SetActiveSafely(_1: true);
			m_storeCurrencyCtrl.Show(new List<CurrencyType>
			{
				CurrencyType.CurrencyType_SkinTicket,
				CurrencyType.CurrencyType_PVPSkinTicket,
				CurrencyType.CurrencyType_QiNianSkinTicket
			});
		}
	}

	private void OnGoldStoreContentChange()
	{
		m_storeCurrencyCtrl.Show(m_goldStoreCtrl.useCurrency);
	}

	private void OnExchangeStoreContentChange()
	{
		m_storeCurrencyCtrl.ShowItems(m_exchangeStoreCtrl.UseItemList);
	}

	private void OnChangeShowStore(StoreId _1)
	{
		ShowStore(_1);
	}

	private int UpdateSkinTabSelectState(int _1, bool _1 = false)
	{
		for (int i = 0; i < m_skinTabBtns.Length; i++)
		{
			if (i >= m_filterSubTabIds.Length)
			{
				continue;
			}
			int num = m_filterSubTabIds[i];
			ButtonEx buttonEx = m_skinTabBtns[i];
			if (_1 && !StoreSkinPanel.HasAnyValidGoods(num))
			{
				buttonEx.SetActiveSafely(_1: false);
				if (num == _1)
				{
					_1 = 0;
				}
			}
			else
			{
				buttonEx.SetActiveSafely(_1: true);
				buttonEx.GetComponent<CommonUIStateController>().SetToUIStateExtra((num == _1) ? "Select" : "Unselect");
			}
		}
		return _1;
	}

	public void Refresh()
	{
		m_giftandpri.Refresh();
		m_goldStoreCtrl.Refresh();
		m_rechargeStoreCtrl.Refresh();
		m_skinStoreCtrl.Refresh();
		m_storeCurrencyCtrl.Refresh();
		m_exchangeStoreCtrl.Refresh();
		StoreUITask.UpdateRedPoint();
	}

	private void OnGiftStoreFilter(HashSet<int> _1)
	{
		m_giftandpri.RefreshGiftPanelWithFilter(_1);
	}

	private void OnRandStoreItemBuyAck(int _1, List<BagItem> _1)
	{
		if (_1 != 0)
		{
			TipWindowUITask.ShowTipWindow(_1, TipWindowUITask.TipType.Normal);
			return;
		}
		Refresh();
		if (_1 != null && _1.Count > 0)
		{
			bool rewardContainSoulStone = _1.Any((BagItem bagItem) => bagItem.m_type == ItemType.ItemType_Soul);
			ShowRewardUITask.StartUITask(_1, _1: false, () =>
			{
				CheckBagSoulFull(rewardContainSoulStone);
			});
		}
	}

	private void OnFixedStoreBuytemAck(int _1, int _1, int _1, List<BagItem> _1)
	{
		if (_1 != 0)
		{
			StoreUITask.HandleNetError(_1, _1, _1);
			return;
		}
		Debug.Log("OnBuyItemAck:" + _1);
		Refresh();
		if (_1 != null && _1.Count > 0)
		{
			bool rewardContainSoulStone = _1.Any((BagItem bagItem) => bagItem.m_type == ItemType.ItemType_Soul);
			ShowRewardUITask.StartUITask(_1, _1: false, () =>
			{
				CheckBagSoulFull(rewardContainSoulStone);
			});
		}
		else
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SkinGetSucceed);
		}
	}

	private void OnBuyGoldGoods(int _1, GoldWareItemData _1)
	{
		ConfigDataStoreInfo configDataStoreInfo = ConfigDataLoader.Instance.GetConfigDataStoreInfo(_1);
		if (configDataStoreInfo == null)
		{
			Debug.Log("Miss Store:" + _1);
			return;
		}
		if (configDataStoreInfo.Type == StoreType.StoreType_Fixed)
		{
			FixedStore fixedStore = PlayerContext.GamePlayer._0024duD(_1);
			if (fixedStore == null)
			{
				Debug.Log("Miss FixedStore:" + _1);
				return;
			}
			FixedStoreItem fixedStoreItem = fixedStore._0024lib(_1.storeitemId);
			if (fixedStoreItem == null)
			{
				Debug.Log("Miss StoreItem:" + _1.storeitemId);
				return;
			}
			if (fixedStoreItem._0024wHb())
			{
				Debug.Log("SelOut StoreItem:" + _1.storeitemId);
				return;
			}
			if (fixedStoreItem.LockType == StoreItemUnlockType.StoreItemUnlockType_PrestigeLevel)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_PrestigeLevelNoReach);
			}
			else if (fixedStoreItem.LockType == StoreItemUnlockType.StoreItemUnlockType_WayPointEvent)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_WayPointLock);
			}
			else if (fixedStoreItem.LockType == StoreItemUnlockType.StoreItemUnlockType_BuildingLevel)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_HomeStoreLevelWarning1);
			}
			ItemInfo itemInfo = fixedStoreItem._0024MHb();
			if (UIUtility.GetItemFunType(itemInfo.ItemId, itemInfo.ItemType) == ItemFunType.ItemFunType_SelfSelectedBox)
			{
				BagItem bagit = new BagItem(itemInfo.ItemType, itemInfo.ItemId, 1);
				BuyFuncParam.Clear();
				BuyFuncParam.Add(_1);
				BuyFuncParam.Add(_1);
				bagGiftTask = BagGiftUITask.StartUITask(bagit, OnSelectTreasureItem, BagGiftUITask.ItemUseType.Store, null, 0, 1, 0, null, delegate
				{
					TrySelectTreasureItem(_1.storeitemId, bagit);
				});
			}
			else
			{
				GoldItemBuyReq(_1, _1);
			}
			return;
		}
		PlayerContext.GamePlayer._0024kzd(_1, out var _2, out var _);
		if (_2 == null)
		{
			Debug.Log("Miss RStore" + _1);
			return;
		}
		RandomStoreItem randomStoreItem = _2._0024Tkb(_1.storeitemIdx);
		if (randomStoreItem == null)
		{
			Debug.Log("Miss RStoreItem" + _1.storeitemIdx);
			return;
		}
		if (randomStoreItem.Bought)
		{
			Debug.Log("Bought RStoreItem" + _1.storeitemIdx);
			return;
		}
		ItemInfo itemInfo2 = randomStoreItem._0024ykb();
		if (UIUtility.GetItemFunType(itemInfo2.ItemId, itemInfo2.ItemType) == ItemFunType.ItemFunType_SelfSelectedBox)
		{
			BuyFuncParam.Clear();
			BuyFuncParam.Add(_1);
			BuyFuncParam.Add(_1);
			BagItem bagit2 = new BagItem(itemInfo2.ItemType, itemInfo2.ItemId, 1);
			bagGiftTask = BagGiftUITask.StartUITask(bagit2, OnSelectTreasureItem, BagGiftUITask.ItemUseType.Store, null, 0, 1, 0, null, delegate
			{
				TrySelectTreasureItem(_1.storeitemId, bagit2);
			});
		}
		else
		{
			GoldItemBuyReq(_1, _1);
		}
	}

	private void OnBuyExchangeGoods(int _1, StoreExchangeItemData2 _1)
	{
		if (_1.useItem)
		{
			PlayerContext.GamePlayer._0024duD(_1);
			BuyFuncParam.Clear();
			BuyFuncParam.Add(_1);
			BuyFuncParam.Add(_1);
			int maxExchangeCount = GetMaxExchangeCount(_1.itemfix);
			ExchangeItemBuyUITask.StartTask(_1.itemfix, maxExchangeCount, OnBuyCtrlRet);
			return;
		}
		FixedStoreItem itemfix = _1.itemfix;
		GoldWareItemData goldWareItemData = new GoldWareItemData
		{
			currencyType = itemfix._0024nHb(),
			info = itemfix._0024MHb(),
			price = itemfix._0024NHb(GameStaticVar.gamePlayer._0024NTd()),
			storeitemId = itemfix._0024mHb(),
			storeitemIdx = _1.index,
			showrefresh = itemfix._0024XHb(),
			refreshTime = itemfix._0024yHb(),
			limittimes = itemfix._0024THb(),
			maxtimes = itemfix._0024uHb(),
			refreshType = itemfix.RefreshType,
			resetParam = itemfix.ResetParam,
			lockedType = itemfix.LockType,
			lockParam1 = itemfix._0024dib(),
			lockLevel = itemfix._0024Dib(),
			normalprice = itemfix._0024tHb(),
			hasdiscount = itemfix._0024PHb(GameStaticVar.gamePlayer._0024NTd()),
			itemrandom = null,
			itemfix = itemfix
		};
		OnBuyGoldGoods(_1, goldWareItemData);
	}

	private int GetMaxExchangeCount(FixedStoreItem _1)
	{
		long num = ((_1._0024uHb() == 0) ? int.MaxValue : _1._0024uHb());
		foreach (ItemInfo item in _1._0024sHb())
		{
			num = Math.Min(BagUtilty.GetItemNum(item.ItemId, item.ItemType) / item.Count, num);
		}
		return (int)num;
	}

	private void OnBuyGiftGoods(GiftWareItemData _1)
	{
		if (!_1.CanBuy)
		{
			return;
		}
		if (_1.IsLevelGift || _1.IsNewPlayerLimitGift)
		{
			int num = PlayerContext.GamePlayer._0024uiD();
			int playerBuyMinLevel = _1.PlayerBuyMinLevel;
			if (num < playerBuyMinLevel)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_LevelGiftStore1, TipWindowUITask.TipType.Normal, playerBuyMinLevel);
				return;
			}
		}
		if (_1.IsFixStoreItem)
		{
			if (UIUtility.GetItemFunType(_1.ItemGold.info.ItemId, _1.ItemGold.info.ItemType) == ItemFunType.ItemFunType_SelfSelectedBox)
			{
				BagItem bagItem = new BagItem(_1.ItemGold.info.ItemType, _1.ItemGold.info.ItemId, 1);
				BuyFuncParam.Clear();
				BuyFuncParam.Add(28);
				BuyFuncParam.Add(_1.ItemGold);
				bagGiftTask = BagGiftUITask.StartUITask(bagItem, OnSelectTreasureItem, BagGiftUITask.ItemUseType.Store);
				return;
			}
			StoreId storeId = _1.ItemGold.itemfix.Cfg.StoreID;
			ConfigDataStoreInfo configDataStoreInfo = ConfigDataLoader.Instance.GetAllConfigDataStoreInfo().Values.FirstOrDefault((ConfigDataStoreInfo configDataStoreInfo2) => configDataStoreInfo2.StoreID == storeId);
			if (configDataStoreInfo != null)
			{
				GoldItemBuyReq(configDataStoreInfo.ID, _1.ItemGold);
			}
		}
		else
		{
			BuyFuncParam.Clear();
			BuyFuncParam.Add(0);
			BuyFuncParam.Add(_1);
			if (_1.ItemCfg.GiftType == GiftType.GiftType_Collection)
			{
				StoreCusGiftBuyUITask.StartTask(_1, null, OnBuyCusGiftRet);
			}
			else
			{
				itemBuyTask = StoreItemBuyUITask.StartTask(_1, null, OnBuyCtrlRet);
			}
		}
	}

	private void OnBuyPrivilegeGoods(StorePrivilegeWareItem _1)
	{
		BuyFuncParam.Clear();
		BuyFuncParam.Add(0);
		BuyFuncParam.Add(_1.m_data);
		itemBuyTask = StoreItemBuyUITask.StartTask(_1.m_data, null, OnBuyCtrlRet);
	}

	private bool OnBuySkinGoods(StoreSkinWareItem _1)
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
			FixedStore fixedStore = PlayerContext.GamePlayer._0024duD(num);
			if (fixedStore == null)
			{
				Debug.Log("Miss FixedStore:" + num);
				return false;
			}
			FixedStoreItem fixedStoreItem = fixedStore._0024lib(_1.m_data.GoldItemDt.storeitemId);
			if (fixedStoreItem == null)
			{
				Debug.Log("Miss StoreItem:" + _1.m_data.GoldItemDt.storeitemId);
				return false;
			}
			if (fixedStoreItem._0024wHb())
			{
				Debug.Log("SelOut StoreItem:" + _1.m_data.GoldItemDt.storeitemId);
				return false;
			}
			fixedStoreItem._0024MHb();
			int _2 = int.MinValue;
			if (PlayerContext.GamePlayer._0024ywd(fixedStore, fixedStoreItem, 1, out _2))
			{
				StoreBuyFixItemNetTask storeBuyFixItemNetTask = new StoreBuyFixItemNetTask(num, _1.m_data.GoldItemDt.storeitemId, -1, 1);
				storeBuyFixItemNetTask.OnAck = OnFixedStoreBuytemAck;
				storeBuyFixItemNetTask.Start();
				return true;
			}
			OnStoreError(_2, fixedStoreItem);
		}
		return false;
	}

	private void OnSelectTreasureItem(BagItem _1, BagItem _1, int _1)
	{
		if (BuyFuncParam.Count > 1)
		{
			if (BuyFuncParam.Count > 2)
			{
				BuyFuncParam.set_Item(2, (object)_1);
			}
			else
			{
				BuyFuncParam.Add(_1);
			}
			itemBuyTask = StoreItemBuyUITask.StartTask(BuyFuncParam.get_Item(1), _1, OnBuyCtrlRet, _1.m_count);
		}
	}

	private void TrySelectTreasureItem(int _1, BagItem _1)
	{
		if (_1.ItemConfig.FunType != ItemFunType.ItemFunType_SelfSelectedBox || !m_taskBelong.TryConsumeInitStoreNeedInfo(_1, out var materialId, out var _2))
		{
			return;
		}
		List<BagItem> _3 = new List<BagItem>();
		if (_1.ItemConfig.FunParams.Count > 0)
		{
			ConfigDataSelfSelectedBoxInfo configDataSelfSelectedBoxInfo = ConfigDataLoader.Instance.GetConfigDataSelfSelectedBoxInfo(_1.ItemConfig.FunParams.get_Item(0));
			if (configDataSelfSelectedBoxInfo != null)
			{
				CommonLogicUtil.ConvertItemsToBagItemBase(configDataSelfSelectedBoxInfo.InnerItems, out _3);
			}
		}
		if (_3 != null && _3.Count != 0)
		{
			BagItem bagItem = _3.Find((BagItem bagItem2) => bagItem2.m_itemId == materialId);
			if (bagItem != null && bagItem.m_count > 0)
			{
				int num = Mathf.Max(0, _2 - GameStaticVar.gamePlayer._0024rtd(bagItem.m_type, bagItem.m_itemId));
				int b = ((num <= 0) ? 1 : ((num + bagItem.m_count - 1) / bagItem.m_count));
				_1.m_count = Mathf.Max(1, b);
				OnSelectTreasureItem(_1, bagItem, _3.IndexOf(bagItem));
			}
		}
	}

	private int GetAutoBuyCountFromGetPath(int _1, GoldWareItemData _1)
	{
		if (_1 != 158 || _1.itemfix == null)
		{
			return 1;
		}
		if (m_taskBelong == null || !m_taskBelong.TryGetInitStoreNeedInfo(out var _2, out var _3))
		{
			return 1;
		}
		ItemInfo info = _1.info;
		if (info == null || info.ItemId != _2 || info.Count <= 0)
		{
			return 1;
		}
		m_taskBelong.ClearInitStoreNeedInfo();
		long num = ((info.ItemType == ItemType.ItemType_Currency) ? GameStaticVar.gamePlayer._0024ajD((CurrencyType)info.ItemId) : GameStaticVar.gamePlayer._0024rtd(info.ItemType, info.ItemId));
		long num2 = Math.Max(0L, _3 - num);
		if (num2 <= 0)
		{
			return 1;
		}
		int num3 = (int)Math.Min(2147483647L, (num2 + info.Count - 1) / info.Count);
		return ClampAutoBuyCount(_1, _1.itemfix, num3);
	}

	private int ClampAutoBuyCount(int _1, FixedStoreItem _1, int _1)
	{
		if (_1 == null)
		{
			return 1;
		}
		int val = ((_1._0024UHb() <= 0) ? 1 : _1._0024UHb());
		int val2 = ((_1._0024uHb() > 0) ? (_1._0024uHb() - _1._0024THb()) : int.MaxValue);
		int num = Math.Max(1, Math.Min(_1, Math.Min(val, val2)));
		FixedStore fixedStore = GameStaticVar.gamePlayer._0024duD(_1);
		if (fixedStore == null)
		{
			return num;
		}
		for (int num2 = num; num2 >= 1; num2--)
		{
			if (GameStaticVar.gamePlayer._0024ywd(fixedStore, _1, num2, out var _))
			{
				return num2;
			}
		}
		return 1;
	}

	public void GoldItemBuyReq(int _1, GoldWareItemData _1)
	{
		ConfigDataStoreInfo configDataStoreInfo = ConfigDataLoader.Instance.GetConfigDataStoreInfo(_1);
		if (configDataStoreInfo == null)
		{
			return;
		}
		if (configDataStoreInfo.Type == StoreType.StoreType_Fixed)
		{
			FixedStore fixedStore = PlayerContext.GamePlayer._0024duD(_1);
			if (fixedStore != null)
			{
				FixedStoreItem fixedStoreItem = fixedStore._0024lib(_1.storeitemId);
				if (fixedStoreItem != null && !fixedStoreItem._0024wHb())
				{
					BuyFuncParam.Clear();
					BuyFuncParam.Add(_1);
					BuyFuncParam.Add(_1);
					int autoBuyCountFromGetPath = GetAutoBuyCountFromGetPath(_1, _1);
					itemBuyTask = StoreItemBuyUITask.StartTask(_1, null, OnBuyCtrlRet, autoBuyCountFromGetPath);
				}
			}
			return;
		}
		PlayerContext.GamePlayer._0024kzd(_1, out var _2, out var _);
		if (_2 != null)
		{
			RandomStoreItem randomStoreItem = _2._0024Tkb(_1.storeitemIdx);
			if (randomStoreItem != null && !randomStoreItem.Bought)
			{
				BuyFuncParam.Clear();
				BuyFuncParam.Add(_1);
				BuyFuncParam.Add(_1);
				itemBuyTask = StoreItemBuyUITask.StartTask(_1, null, OnBuyCtrlRet);
			}
		}
	}

	public static void OnStoreError(int _1, FixedStoreItem _1)
	{
		switch (_1)
		{
		case 2006:
		case 3001:
			CommonUtility.ShowErrorCodeStringInfo(_1);
			break;
		case 5002:
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo((int)_1._0024nHb());
			if (configDataItemInfo != null)
			{
				TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_NotEnough), ConfigDataUtils._0024MGb(configDataItemInfo.ItemNameStrKey)));
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(_1);
			}
			break;
		}
		default:
			StoreUITask.HandleNetError(_1, _1);
			break;
		}
	}

	public static void OnStoreError(int _1, RandomStoreItem _1)
	{
		switch (_1)
		{
		case 2006:
		case 3001:
			CommonUtility.ShowErrorCodeStringInfo(_1);
			break;
		case 5002:
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo((int)_1._0024xkb());
			if (configDataItemInfo != null)
			{
				TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_NotEnough), ConfigDataUtils._0024MGb(configDataItemInfo.ItemNameStrKey)));
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(_1);
			}
			break;
		}
		default:
			CommonUtility.ShowErrorCodeStringInfo(_1);
			break;
		}
	}

	public bool OnBuyCtrlRet(int _1)
	{
		bool flag = true;
		if (BuyFuncParam.Count > 1)
		{
			int num = (int)BuyFuncParam.get_Item(0);
			object obj = BuyFuncParam.get_Item(1);
			int num2 = -1;
			if (BuyFuncParam.Count > 2)
			{
				num2 = (int)BuyFuncParam.get_Item(2);
			}
			if (obj is GoldWareItemData goldWareItemData)
			{
				flag = OnGoldBuyConfirm(num, goldWareItemData.storeitemId, goldWareItemData.storeitemIdx, num2, _1);
			}
			else if (obj is GiftWareItemData giftWareItemData)
			{
				if (_1 > 1)
				{
					(GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024LzD(giftWareItemData.ItemCfg.ID, out var _2);
					if (_2 != 0)
					{
						CommonUtility.ShowErrorCodeStringInfo(_2);
						flag = false;
					}
					else
					{
						ConfigDataGiftStoreItemInfo configDataGiftStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataGiftStoreItemInfo(giftWareItemData.ItemCfg.Group);
						if (configDataGiftStoreItemInfo == null)
						{
							flag = false;
							Debug.LogError("InValid Gift Group:" + giftWareItemData.ItemCfg.Group);
						}
						else
						{
							flag = GameDoPay.GiftStoreBuyReq(giftWareItemData.ItemCfg.ID, configDataGiftStoreItemInfo, 1);
						}
					}
				}
				else
				{
					flag = GameDoPay.GiftStoreBuyReq(giftWareItemData.ItemCfg, _1);
				}
			}
			else if (obj is PrivilegeWareItemData)
			{
				PrivilegeWareItemData privilegeItem = (PrivilegeWareItemData)obj;
				if (Math.Abs(privilegeItem.ItemCfg.Price) > 0.0001)
				{
					GameDoPay.GiftStoreBuyReq(((PrivilegeWareItemData)obj).ItemCfg, 1);
				}
				else
				{
					ConfigDataMonthCardInfo monthCardConfig = ConfigDataLoader.Instance.GetConfigDataMonthCardInfo(privilegeItem.ItemCfg.GiftParams1);
					ItemInfo itemInfo = monthCardConfig.NeedItems.First();
					int _3 = int.MinValue;
					if (GameStaticVar.gamePlayer._0024nzD(privilegeItem.ItemCfg.ID, out _3))
					{
						MessageBox.Show(string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_MonthCardBuyTip), itemInfo?.Count ?? 0, monthCardConfig.Name), () =>
						{
							GiftStoreItemExchangeNetTask giftStoreItemExchangeNetTask = new GiftStoreItemExchangeNetTask(privilegeItem.ItemCfg.ID);
							giftStoreItemExchangeNetTask.EventOnStop += (Task task) =>
							{
								if (task is GiftStoreItemExchangeNetTask { Result: 0 } giftStoreItemExchangeNetTask2)
								{
									if (giftStoreItemExchangeNetTask2.RewardList != null && giftStoreItemExchangeNetTask2.RewardList.Count > 0)
									{
										bool rewardContainSoulStone = giftStoreItemExchangeNetTask2.RewardList.Any((BagItem bagItem) => bagItem.m_type == ItemType.ItemType_Soul);
										ShowRewardUITask.StartUITask(giftStoreItemExchangeNetTask2.RewardList, _1: false, () =>
										{
											CheckBagSoulFull(rewardContainSoulStone);
										});
									}
									TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_MonthCardGetTip), monthCardConfig.Name));
									Refresh();
								}
							};
							giftStoreItemExchangeNetTask.Start();
						}, null);
					}
					else
					{
						flag = false;
						if (_3 == 5002)
						{
							ItemGetApproachUITask.NotEnoughToPay(ItemType.ItemType_Currency, (CurrencyType)itemInfo.ItemId, m_taskBelong.CurrentIntent, CloseWndBuy);
						}
					}
				}
			}
			else if (obj is StoreExchangeItemData storeExchangeItemData)
			{
				flag = OnGoldBuyConfirm(num, storeExchangeItemData.itemfix._0024mHb(), 0, num2, _1);
			}
			else if (obj is StoreExchangeItemData2 storeExchangeItemData2)
			{
				flag = OnGoldBuyConfirm(num, storeExchangeItemData2.itemfix._0024mHb(), 0, num2, _1);
			}
		}
		if (flag && bagGiftTask != null)
		{
			bagGiftTask.Pause();
			bagGiftTask = null;
		}
		return flag;
	}

	public bool OnBuyCusGiftRet(int[] _1, bool _1, string _1)
	{
		if (!_1)
		{
			return true;
		}
		bool result = true;
		if (BuyFuncParam.Count > 1)
		{
			_ = (int)BuyFuncParam.get_Item(0);
			if (BuyFuncParam.get_Item(1) is GiftWareItemData giftWareItemData)
			{
				int[] array = (from result2 in _1
					where result2 >= 0
					select (result2)).ToArray();
				GiftStoreCollectionItemCustomParams giftStoreCollectionItemCustomParams = new GiftStoreCollectionItemCustomParams();
				int[] array2 = array;
				foreach (int item in array2)
				{
					giftStoreCollectionItemCustomParams.SelectIndexes.Add(item);
				}
				giftStoreCollectionItemCustomParams.chargeId = _1;
				string text = JsonConvert.SerializeObject(giftStoreCollectionItemCustomParams);
				result = GameDoPay.GiftStoreBuyReq(giftWareItemData.ItemCfg, 1, text);
			}
		}
		return result;
	}

	private bool OnGoldBuyConfirm(int _1, int _1, int _1, int _1 = -1, int _1 = 1)
	{
		ConfigDataStoreInfo configDataStoreInfo = ConfigDataLoader.Instance.GetConfigDataStoreInfo(_1);
		if (configDataStoreInfo == null)
		{
			return false;
		}
		if (configDataStoreInfo.Type == StoreType.StoreType_Fixed)
		{
			FixedStore fixedStore = PlayerContext.GamePlayer._0024duD(_1);
			if (fixedStore == null)
			{
				return false;
			}
			FixedStoreItem fixedStoreItem = fixedStore._0024lib(_1);
			if (fixedStoreItem == null)
			{
				return false;
			}
			int _2 = int.MinValue;
			if (PlayerContext.GamePlayer._0024ywd(fixedStore, fixedStoreItem, _1, out _2))
			{
				StoreBuyFixItemNetTask storeBuyFixItemNetTask = new StoreBuyFixItemNetTask(_1, _1, _1, _1);
				storeBuyFixItemNetTask.OnAck = OnFixedStoreBuytemAck;
				storeBuyFixItemNetTask.Start();
				return true;
			}
			OnStoreError(_2, fixedStoreItem);
			if (_2 == 5002)
			{
				ItemGetApproachUITask.NotEnoughToPay(ItemType.ItemType_Currency, fixedStoreItem._0024nHb(), m_taskBelong.CurrentIntent, CloseWndBuy);
			}
		}
		else
		{
			PlayerContext.GamePlayer._0024kzd(_1, out var _3, out var _4);
			if (_3 == null)
			{
				return false;
			}
			RandomStoreItem randomStoreItem = _3._0024Tkb(_1);
			if (randomStoreItem == null)
			{
				return false;
			}
			if (PlayerContext.GamePlayer._0024UXD(randomStoreItem, out _4))
			{
				StoreBuyRandomItemNetTask storeBuyRandomItemNetTask = new StoreBuyRandomItemNetTask(_1, _1, _1);
				storeBuyRandomItemNetTask.OnAck = OnRandStoreItemBuyAck;
				storeBuyRandomItemNetTask.Start();
				return true;
			}
			OnStoreError(_4, randomStoreItem);
			if (_4 == 5002)
			{
				ItemGetApproachUITask.NotEnoughToPay(ItemType.ItemType_Currency, randomStoreItem._0024xkb(), m_taskBelong.CurrentIntent, CloseWndBuy);
			}
		}
		return false;
	}

	public static void CloseWndBuy()
	{
		UITaskBase uITaskBase = UIManager.Instance.FindUITaskWithName(typeof(StoreItemBuyUITask).Name, _1: false);
		if (uITaskBase != null && uITaskBase.State == Task.TaskState.Running)
		{
			uITaskBase.Pause();
		}
		uITaskBase = UIManager.Instance.FindUITaskWithName(typeof(BagGiftUITask).Name, _1: false);
		if (uITaskBase != null && uITaskBase.State == Task.TaskState.Running)
		{
			uITaskBase.Pause();
		}
	}

	public void OnShowStoreEnd(IStore _1)
	{
		m_taskBelong.m_curStoreId = _1.GetStoreID();
		if (_1.GoodsCount() > 0)
		{
			m_goNoneGroupState.SetActiveSafely(_1: false);
			m_noFilterResult.SetActiveSafely(_1: false);
			return;
		}
		if (m_goNoneGroupState != null)
		{
			m_goNoneGroupState.SetToUIStateExtra("Show");
		}
		if (StoreGiftUtility.ShowFilterStoreIds.Contains(_1.GetStoreID()))
		{
			m_noFilterResult.SetActiveSafely(_1: true);
		}
	}

	public void OnNPCClick()
	{
	}

	public void CheckBagSoulFull(bool _1 = false)
	{
		if (_1 || m_taskBelong.m_curStoreId == StoreId.StoreId_SoulStone)
		{
			int num = GameStaticVar.gamePlayer._0024lhD<SoulItemInfo>().Count();
			if (num > m_prevBagSoulCount)
			{
				BagUtilty.TryShowBagSoulFullWarning(m_taskBelong.CurrentIntent);
			}
			m_prevBagSoulCount = num;
		}
	}

	private void OnSkinTabBtnClick(int _1)
	{
		for (int i = 0; i < m_skinTabBtns.Length; i++)
		{
			ButtonEx buttonEx = m_skinTabBtns[i];
			bool flag = _1 == i;
			if (buttonEx.gameObject.activeSelf)
			{
				buttonEx.GetComponent<CommonUIStateController>().SetToUIStateExtra(flag ? "Select" : "Unselect");
				if (flag && _1 < m_filterSubTabIds.Length)
				{
					m_skinStoreCtrl.UpdateContent(m_filterSubTabIds[_1]);
				}
			}
		}
	}

	private void LateUpdate()
	{
		UITaskBase uITaskBase = UIManager.Instance.FindUITaskWithName(typeof(CharacterSkinUITask).Name, _1: false);
		if (uITaskBase == null || uITaskBase.State != Task.TaskState.Running)
		{
			Singleton<GuideManager>.Instance.CheckConditionTriggerableByUiTaskStart(m_taskBelong);
		}
	}
}
