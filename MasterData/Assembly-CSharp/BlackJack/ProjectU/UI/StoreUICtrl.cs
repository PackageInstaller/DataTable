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

	[AutoBind("./BottomTabGroup/MonthCardAndPackageBottomGroup/TabScrollView", AutoBindAttribute.InitState.NotInit, false)]
	private ScrollRect m_scrollGiftTab;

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
		SetButtonClickListener("m_toggleRecharge", (UIControllerBase p2) =>
		{
			ShowRechargeShop(StoreId.StoreId_Recharge, p2);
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
		m_uiStateDlg.SetToUIStateExtra("Close", p2: true);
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
			int p = ((num < m_filterSubTabIds.Length) ? m_filterSubTabIds[num] : 0);
			obj.GetComponent<RedPointComponent>()._0024OPb(0, p);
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
			UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_commonUIState, "Show", p3: false, p4: true);
			return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
		}
		return UIProcessFactory.CreateExecutorProcess(UIProcess.ProcessExecMode.Serial, (Action<bool> p1) =>
		{
			gameObject.SetActive(value: true);
			p1(obj: true);
		});
	}

	public UIProcess CreateHideUIProcess()
	{
		return UIProcessFactory.CreateExecutorProcess(UIProcess.ProcessExecMode.Serial, (Action<bool> p1) =>
		{
			gameObject.SetActive(value: false);
			p1(obj: true);
		});
	}

	public void InitPanel()
	{
		foreach (GameObject child in m_panelUIState.gameObject.GetChildren())
		{
			child.SetActiveSafely(p2: false);
		}
		m_giftandpri.ResetGiftFilter();
	}

	public void OnShowEnd(int p1, StoreId p2)
	{
		if (p1 == 0)
		{
			return;
		}
		if (m_goldStoreCtrl.isActiveAndEnabled && p1 > 0)
		{
			if (!m_goldStoreCtrl.TrySelectGoods(p1) && p2 == StoreId.StoreId_OldWorldClassic && m_taskBelong != null && m_taskBelong.TryGetInitStoreNeedInfo(out var p3, out var _))
			{
				m_goldStoreCtrl.TrySelectGoodsByItemId(p3);
			}
		}
		else if (m_giftandpri.giftPanel.isActiveAndEnabled)
		{
			if (p1 > 0)
			{
				m_giftandpri.giftPanel.SelectGoods(p1);
			}
			else if (StoreGiftUtility.ShowFilterStoreIds.Contains(p2))
			{
				int num = StoreGiftUtility.GetFilterIndexWhichContainItem(Math.Abs(p1)) + 1;
				m_giftFilterUICtrl.UpdateFilter(p1: true, p2: true, num);
				if (num > 0)
				{
					OnGiftStoreFilter(new HashSet<int> { Math.Abs(p1) });
				}
			}
		}
		else if (m_exchangeStoreCtrl.isActiveAndEnabled && p1 > 0)
		{
			m_exchangeStoreCtrl.SelectGoods(p1);
		}
	}

	public void ShowStore(StoreId p1, bool p2 = false, int p3 = 0)
	{
		switch (p1)
		{
		case StoreId.StoreId_Gift:
		case StoreId.StoreId_Privilege:
		case StoreId.StoreId_SpGift:
		case StoreId.StoreId_BackGift:
		case StoreId.StoreId_GiftFree:
		case StoreId.StoreId_LevelGift:
		case StoreId.StoreId_LevelGiftFree:
		case StoreId.StoreId_NewPlayerLimitGiftFree:
		case StoreId.StoreId_NewPlayerLimitGift:
		case StoreId.StoreId_EveryStore:
			ShowGiftShop(p1, p2);
			break;
		case StoreId.StoreId_Recharge:
		case StoreId.StoreId_RechargeActivity:
			ShowRechargeShop(p1, null);
			break;
		case StoreId.StoreId_SkinHero:
			if (p2)
			{
				m_subTabId = p3;
			}
			else
			{
				m_subTabId = null;
			}
			ShowSkinShop(null);
			break;
		default:
			if (StoreExchangePanel2.ContainStoreType.Contains(p1))
			{
				ShowExchangeShop(p1);
			}
			else
			{
				ShowGoldShop(p1);
			}
			break;
		}
		m_prevBagSoulCount = GameStaticVar.gamePlayer._0024niD<SoulItemInfo>().Count();
	}

	public UIProcess CreatePanelUIProcess(string p1, bool p2 = false)
	{
		return UIProcessFactory.CreateExecutorProcess(UIProcess.ProcessExecMode.Parallel, (Action<bool> action) =>
		{
			m_giftFilterUICtrl.UpdateFilter(p1: false);
			action(obj: true);
		}, (Action<bool> p3) =>
		{
			m_panelUIState.SetToUIStateExtra(p1, p2, p3: true, p3);
		});
	}

	private void ShowRechargeShop(StoreId p1, UIControllerBase p2)
	{
		if (!(p2 != null) || !(m_curToggle == m_toggleRecharge))
		{
			m_taskBelong.PlayUIProcessSafe(CreatePanelUIProcess("Recharge"), p2: false);
			m_rechargeStoreCtrl.Show(p1);
			m_toggleRecharge.GetComponent<CommonUIStateController>().SetToUIStateExtra("Select");
			m_toggleGift.GetComponent<CommonUIStateController>().SetToUIStateExtra("Unselect");
			m_toggleShop.GetComponent<CommonUIStateController>().SetToUIStateExtra("Unselect");
			m_toggleSkin.GetComponent<CommonUIStateController>().SetToUIStateExtra("Unselect");
			m_curToggle = m_toggleRecharge;
			m_goShopTab.SetActiveSafely(p2: false);
			m_goGiftTab.SetActiveSafely(p2: false);
			m_goSkinTab.SetActiveSafely(p2: false);
			m_storeCurrencyCtrl.Show(null, p2: true);
		}
	}

	private void ShowGiftShop(UIControllerBase p1)
	{
		if (!(p1 != null) || !(m_curToggle == m_toggleGift))
		{
			ShowGiftShop(StoreId.StoreId_SpGift);
		}
	}

	private void ShowGiftShop(StoreId p1, bool p2 = false)
	{
		if (p1 == StoreId.StoreId_GiftFree)
		{
			p1 = StoreId.StoreId_EveryStore;
		}
		m_giftandpri.UpdateContent(p1);
		if (m_giftandpri.m_showStoreId != StoreId.StoreId_Privilege)
		{
			m_taskBelong.PlayUIProcessSafe(CreatePanelUIProcess("Package"), p2: false);
			bool flag = StoreUtil.IsNewVersion();
			int num = (flag ? (-1) : 0);
			p2 = flag | p2;
			m_giftFilterUICtrl.UpdateFilter(StoreGiftUtility.ShowFilterStoreIds.Contains(m_giftandpri.m_showStoreId), p2, num);
			if (num < 0)
			{
				StoreUtil.ClearNewVersion();
			}
		}
		else
		{
			m_taskBelong.PlayUIProcessSafe(CreatePanelUIProcess("MonthCard"), p2: false);
		}
		m_toggleRecharge.GetComponent<CommonUIStateController>().SetToUIStateExtra("Unselect");
		m_toggleGift.GetComponent<CommonUIStateController>().SetToUIStateExtra("Select");
		m_toggleShop.GetComponent<CommonUIStateController>().SetToUIStateExtra("Unselect");
		m_toggleSkin.GetComponent<CommonUIStateController>().SetToUIStateExtra("Unselect");
		m_curToggle = m_toggleGift;
		m_goShopTab.SetActiveSafely(p2: false);
		m_goGiftTab.SetActiveSafely(p2: true);
		m_goRechargeTab.SetActiveSafely(p2: false);
		m_goSkinTab.SetActiveSafely(p2: false);
		Canvas.ForceUpdateCanvases();
		m_scrollGiftTab.StopMovement();
		m_scrollGiftTab.horizontalNormalizedPosition = 0f;
		m_storeCurrencyCtrl.Show(null, p2: true);
	}

	private void ShowGoldShop(UIControllerBase p1)
	{
		if (!(p1 != null) || !(m_curToggle == m_toggleShop))
		{
			ShowGoldShop(StoreId.StoreId_Crystal);
		}
	}

	private void ShowGoldShop(StoreId p1)
	{
		m_taskBelong.PlayUIProcessSafe(CreatePanelUIProcess("Shop", m_exchangeStoreCtrl.isActiveAndEnabled), p2: false);
		m_goldStoreCtrl.UpdateContent(p1);
		m_toggleRecharge.GetComponent<CommonUIStateController>().SetToUIStateExtra("Unselect");
		m_toggleGift.GetComponent<CommonUIStateController>().SetToUIStateExtra("Unselect");
		m_toggleShop.GetComponent<CommonUIStateController>().SetToUIStateExtra("Select");
		m_toggleSkin.GetComponent<CommonUIStateController>().SetToUIStateExtra("Unselect");
		m_curToggle = m_toggleShop;
		m_goShopTab.SetActiveSafely(p2: true);
		m_goGiftTab.SetActiveSafely(p2: false);
		m_goRechargeTab.SetActiveSafely(p2: false);
		m_goSkinTab.SetActiveSafely(p2: false);
		m_storeCurrencyCtrl.Show(m_goldStoreCtrl.useCurrency);
	}

	private void ShowExchangeShop(StoreId p1)
	{
		m_taskBelong.PlayUIProcessSafe(CreatePanelUIProcess("Exchange", m_goldStoreCtrl.isActiveAndEnabled), p2: false);
		m_exchangeStoreCtrl.UpdateContent(p1);
		m_toggleRecharge.GetComponent<CommonUIStateController>().SetToUIStateExtra("Unselect");
		m_toggleGift.GetComponent<CommonUIStateController>().SetToUIStateExtra("Unselect");
		m_toggleShop.GetComponent<CommonUIStateController>().SetToUIStateExtra("Select");
		m_toggleSkin.GetComponent<CommonUIStateController>().SetToUIStateExtra("Unselect");
		m_curToggle = m_toggleShop;
		m_goShopTab.SetActiveSafely(p2: true);
		m_goGiftTab.SetActiveSafely(p2: false);
		m_goRechargeTab.SetActiveSafely(p2: false);
		m_goSkinTab.SetActiveSafely(p2: false);
		m_storeCurrencyCtrl.ShowItems(m_exchangeStoreCtrl.UseItemList);
	}

	private void ShowSkinShop(UIControllerBase p1)
	{
		if (!(p1 != null) || !(m_curToggle == m_toggleSkin))
		{
			m_taskBelong.PlayUIProcessSafe(CreatePanelUIProcess("Skin"), p2: false);
			int p2;
			if (p1 == null)
			{
				p2 = ((m_subTabId.HasValue && m_filterSubTabIds.Contains(m_subTabId.Value)) ? m_subTabId.Value : m_skinStoreCtrl.filterTabId);
			}
			else
			{
				p2 = m_filterSubTabIds.FirstOrDefault();
			}
			p2 = UpdateSkinTabSelectState(p2, p2: true);
			m_skinStoreCtrl.UpdateContent(p2);
			m_toggleRecharge.GetComponent<CommonUIStateController>().SetToUIStateExtra("Unselect");
			m_toggleGift.GetComponent<CommonUIStateController>().SetToUIStateExtra("Unselect");
			m_toggleShop.GetComponent<CommonUIStateController>().SetToUIStateExtra("Unselect");
			m_toggleSkin.GetComponent<CommonUIStateController>().SetToUIStateExtra("Select");
			m_curToggle = m_toggleSkin;
			m_goShopTab.SetActiveSafely(p2: false);
			m_goGiftTab.SetActiveSafely(p2: false);
			m_goRechargeTab.SetActiveSafely(p2: false);
			m_goSkinTab.SetActiveSafely(p2: true);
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

	private void OnChangeShowStore(StoreId p1)
	{
		ShowStore(p1);
	}

	private int UpdateSkinTabSelectState(int p1, bool p2 = false)
	{
		for (int i = 0; i < m_skinTabBtns.Length; i++)
		{
			if (i >= m_filterSubTabIds.Length)
			{
				continue;
			}
			int num = m_filterSubTabIds[i];
			ButtonEx buttonEx = m_skinTabBtns[i];
			if (p2 && !StoreSkinPanel.HasAnyValidGoods(num))
			{
				buttonEx.SetActiveSafely(p2: false);
				if (num == p1)
				{
					p1 = 0;
				}
			}
			else
			{
				buttonEx.SetActiveSafely(p2: true);
				buttonEx.GetComponent<CommonUIStateController>().SetToUIStateExtra((num == p1) ? "Select" : "Unselect");
			}
		}
		return p1;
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

	private void OnGiftStoreFilter(HashSet<int> p1)
	{
		m_giftandpri.RefreshGiftPanelWithFilter(p1);
	}

	private void OnRandStoreItemBuyAck(int p1, List<BagItem> p2)
	{
		if (p1 != 0)
		{
			TipWindowUITask.ShowTipWindow(p1, TipWindowUITask.TipType.Normal);
			return;
		}
		Refresh();
		if (p2 != null && p2.Count > 0)
		{
			bool rewardContainSoulStone = p2.Any((BagItem bagItem) => bagItem.m_type == ItemType.ItemType_Soul);
			ShowRewardUITask.StartUITask(p2, p2: false, () =>
			{
				CheckBagSoulFull(rewardContainSoulStone);
			});
		}
	}

	private void OnFixedStoreBuytemAck(int p1, int p2, int p3, List<BagItem> p4)
	{
		if (p1 != 0)
		{
			StoreUITask.HandleNetError(p2, p3, p1);
			return;
		}
		Debug.Log("OnBuyItemAck:" + p1);
		Refresh();
		if (p4 != null && p4.Count > 0)
		{
			bool rewardContainSoulStone = p4.Any((BagItem bagItem) => bagItem.m_type == ItemType.ItemType_Soul);
			ShowRewardUITask.StartUITask(p4, p2: false, () =>
			{
				CheckBagSoulFull(rewardContainSoulStone);
			});
		}
		else
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SkinGetSucceed);
		}
	}

	private void OnBuyGoldGoods(int p1, GoldWareItemData p2)
	{
		ConfigDataStoreInfo configDataStoreInfo = ConfigDataLoader.Instance.GetConfigDataStoreInfo(p1);
		if (configDataStoreInfo == null)
		{
			Debug.Log("Miss Store:" + p1);
			return;
		}
		if (configDataStoreInfo.Type == StoreType.StoreType_Fixed)
		{
			FixedStore fixedStore = PlayerContext.GamePlayer._0024fvD(p1);
			if (fixedStore == null)
			{
				Debug.Log("Miss FixedStore:" + p1);
				return;
			}
			FixedStoreItem fixedStoreItem = fixedStore._0024rIb(p2.storeitemId);
			if (fixedStoreItem == null)
			{
				Debug.Log("Miss StoreItem:" + p2.storeitemId);
				return;
			}
			if (fixedStoreItem._0024cIb())
			{
				Debug.Log("SelOut StoreItem:" + p2.storeitemId);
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
			ItemInfo itemInfo = fixedStoreItem._0024Sib();
			if (UIUtility.GetItemFunType(itemInfo.ItemId, itemInfo.ItemType) == ItemFunType.ItemFunType_SelfSelectedBox)
			{
				BagItem bagit = new BagItem(itemInfo.ItemType, itemInfo.ItemId, 1);
				BuyFuncParam.Clear();
				BuyFuncParam.Add(p1);
				BuyFuncParam.Add(p2);
				bagGiftTask = BagGiftUITask.StartUITask(bagit, OnSelectTreasureItem, BagGiftUITask.ItemUseType.Store, null, 0, 1, 0, null, (bool flag) =>
				{
					TrySelectTreasureItem(p2.storeitemId, bagit);
				});
			}
			else
			{
				GoldItemBuyReq(p1, p2);
			}
			return;
		}
		PlayerContext.GamePlayer._0024maD(p1, out var p3, out var _);
		if (p3 == null)
		{
			Debug.Log("Miss RStore" + p1);
			return;
		}
		RandomStoreItem randomStoreItem = p3._0024ZKb(p2.storeitemIdx);
		if (randomStoreItem == null)
		{
			Debug.Log("Miss RStoreItem" + p2.storeitemIdx);
			return;
		}
		if (randomStoreItem.Bought)
		{
			Debug.Log("Bought RStoreItem" + p2.storeitemIdx);
			return;
		}
		ItemInfo itemInfo2 = randomStoreItem._0024elb();
		if (UIUtility.GetItemFunType(itemInfo2.ItemId, itemInfo2.ItemType) == ItemFunType.ItemFunType_SelfSelectedBox)
		{
			BuyFuncParam.Clear();
			BuyFuncParam.Add(p1);
			BuyFuncParam.Add(p2);
			BagItem bagit2 = new BagItem(itemInfo2.ItemType, itemInfo2.ItemId, 1);
			bagGiftTask = BagGiftUITask.StartUITask(bagit2, OnSelectTreasureItem, BagGiftUITask.ItemUseType.Store, null, 0, 1, 0, null, (bool flag) =>
			{
				TrySelectTreasureItem(p2.storeitemId, bagit2);
			});
		}
		else
		{
			GoldItemBuyReq(p1, p2);
		}
	}

	private void OnBuyExchangeGoods(int p1, StoreExchangeItemData2 p2)
	{
		if (p2.useItem)
		{
			PlayerContext.GamePlayer._0024fvD(p1);
			BuyFuncParam.Clear();
			BuyFuncParam.Add(p1);
			BuyFuncParam.Add(p2);
			int maxExchangeCount = GetMaxExchangeCount(p2.itemfix);
			ExchangeItemBuyUITask.StartTask(p2.itemfix, maxExchangeCount, OnBuyCtrlRet);
			return;
		}
		FixedStoreItem itemfix = p2.itemfix;
		GoldWareItemData p3 = new GoldWareItemData
		{
			currencyType = itemfix._0024tib(),
			info = itemfix._0024Sib(),
			price = itemfix._0024Tib(GameStaticVar.gamePlayer._0024PUd()),
			storeitemId = itemfix._0024sib(),
			storeitemIdx = p2.index,
			showrefresh = itemfix._0024DIb(),
			refreshTime = itemfix._0024eIb(),
			limittimes = itemfix._0024Zib(),
			maxtimes = itemfix._0024aIb(),
			refreshType = itemfix.RefreshType,
			resetParam = itemfix.ResetParam,
			lockedType = itemfix.LockType,
			lockParam1 = itemfix._0024jIb(),
			lockLevel = itemfix._0024JIb(),
			normalprice = itemfix._0024zib(),
			hasdiscount = itemfix._0024Vib(GameStaticVar.gamePlayer._0024PUd()),
			itemrandom = null,
			itemfix = itemfix
		};
		OnBuyGoldGoods(p1, p3);
	}

	private int GetMaxExchangeCount(FixedStoreItem p1)
	{
		long num = ((p1._0024aIb() == 0) ? int.MaxValue : p1._0024aIb());
		foreach (ItemInfo item in p1._0024yib())
		{
			num = Math.Min(BagUtilty.GetItemNum(item.ItemId, item.ItemType) / item.Count, num);
		}
		return (int)num;
	}

	private void OnBuyGiftGoods(GiftWareItemData p1)
	{
		if (!p1.CanBuy)
		{
			return;
		}
		if (p1.IsLevelGift || p1.IsNewPlayerLimitGift)
		{
			int num = PlayerContext.GamePlayer._0024wjD();
			int playerBuyMinLevel = p1.PlayerBuyMinLevel;
			if (num < playerBuyMinLevel)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_LevelGiftStore1, TipWindowUITask.TipType.Normal, playerBuyMinLevel);
				return;
			}
		}
		if (p1.IsFixStoreItem)
		{
			if (UIUtility.GetItemFunType(p1.ItemGold.info.ItemId, p1.ItemGold.info.ItemType) == ItemFunType.ItemFunType_SelfSelectedBox)
			{
				BagItem p2 = new BagItem(p1.ItemGold.info.ItemType, p1.ItemGold.info.ItemId, 1);
				BuyFuncParam.Clear();
				BuyFuncParam.Add(28);
				BuyFuncParam.Add(p1.ItemGold);
				bagGiftTask = BagGiftUITask.StartUITask(p2, OnSelectTreasureItem, BagGiftUITask.ItemUseType.Store);
				return;
			}
			StoreId storeId = p1.ItemGold.itemfix.Cfg.StoreID;
			ConfigDataStoreInfo configDataStoreInfo = ConfigDataLoader.Instance.GetAllConfigDataStoreInfo().Values.FirstOrDefault((ConfigDataStoreInfo configDataStoreInfo2) => configDataStoreInfo2.StoreID == storeId);
			if (configDataStoreInfo != null)
			{
				GoldItemBuyReq(configDataStoreInfo.ID, p1.ItemGold);
			}
		}
		else
		{
			BuyFuncParam.Clear();
			BuyFuncParam.Add(0);
			BuyFuncParam.Add(p1);
			if (p1.ItemCfg.GiftType == GiftType.GiftType_Collection)
			{
				StoreCusGiftBuyUITask.StartTask(p1, null, OnBuyCusGiftRet);
			}
			else
			{
				itemBuyTask = StoreItemBuyUITask.StartTask(p1, null, OnBuyCtrlRet);
			}
		}
	}

	private void OnBuyPrivilegeGoods(StorePrivilegeWareItem p1)
	{
		BuyFuncParam.Clear();
		BuyFuncParam.Add(0);
		BuyFuncParam.Add(p1.m_data);
		itemBuyTask = StoreItemBuyUITask.StartTask(p1.m_data, null, OnBuyCtrlRet);
	}

	private bool OnBuySkinGoods(StoreSkinWareItem p1)
	{
		int p2 = 5;
		ConfigDataStoreInfo configDataStoreInfo = ConfigDataLoader.Instance.GetConfigDataStoreInfo(p2);
		if (configDataStoreInfo == null)
		{
			Debug.Log("Miss Store: StoreId_SkinHero");
			return false;
		}
		if (configDataStoreInfo.Type == StoreType.StoreType_Fixed)
		{
			FixedStore fixedStore = PlayerContext.GamePlayer._0024fvD(p2);
			if (fixedStore == null)
			{
				Debug.Log("Miss FixedStore:" + p2);
				return false;
			}
			FixedStoreItem fixedStoreItem = fixedStore._0024rIb(p1.m_data.GoldItemDt.storeitemId);
			if (fixedStoreItem == null)
			{
				Debug.Log("Miss StoreItem:" + p1.m_data.GoldItemDt.storeitemId);
				return false;
			}
			if (fixedStoreItem._0024cIb())
			{
				Debug.Log("SelOut StoreItem:" + p1.m_data.GoldItemDt.storeitemId);
				return false;
			}
			fixedStoreItem._0024Sib();
			int p3 = int.MinValue;
			if (PlayerContext.GamePlayer._0024aXd(fixedStore, fixedStoreItem, 1, out p3))
			{
				StoreBuyFixItemNetTask storeBuyFixItemNetTask = new StoreBuyFixItemNetTask(p2, p1.m_data.GoldItemDt.storeitemId, -1, 1);
				storeBuyFixItemNetTask.OnAck = OnFixedStoreBuytemAck;
				storeBuyFixItemNetTask.Start();
				return true;
			}
			OnStoreError(p3, fixedStoreItem);
		}
		return false;
	}

	private void OnSelectTreasureItem(BagItem p1, BagItem p2, int p3)
	{
		if (BuyFuncParam.Count > 1)
		{
			if (BuyFuncParam.Count > 2)
			{
				BuyFuncParam.set_Item(2, (object)p3);
			}
			else
			{
				BuyFuncParam.Add(p3);
			}
			itemBuyTask = StoreItemBuyUITask.StartTask(BuyFuncParam.get_Item(1), p2, OnBuyCtrlRet, p1.m_count);
		}
	}

	private void TrySelectTreasureItem(int p1, BagItem p2)
	{
		if (p2.ItemConfig.FunType != ItemFunType.ItemFunType_SelfSelectedBox || !m_taskBelong.TryConsumeInitStoreNeedInfo(p1, out var materialId, out var p3))
		{
			return;
		}
		List<BagItem> p4 = new List<BagItem>();
		if (p2.ItemConfig.FunParams.Count > 0)
		{
			ConfigDataSelfSelectedBoxInfo configDataSelfSelectedBoxInfo = ConfigDataLoader.Instance.GetConfigDataSelfSelectedBoxInfo(p2.ItemConfig.FunParams.get_Item(0));
			if (configDataSelfSelectedBoxInfo != null)
			{
				CommonLogicUtil.ConvertItemsToBagItemBase(configDataSelfSelectedBoxInfo.InnerItems, out p4);
			}
		}
		if (p4 != null && p4.Count != 0)
		{
			BagItem bagItem = p4.Find((BagItem bagItem2) => bagItem2.m_itemId == materialId);
			if (bagItem != null && bagItem.m_count > 0)
			{
				int num = Mathf.Max(0, p3 - GameStaticVar.gamePlayer._0024tud(bagItem.m_type, bagItem.m_itemId));
				int b = ((num <= 0) ? 1 : ((num + bagItem.m_count - 1) / bagItem.m_count));
				p2.m_count = Mathf.Max(1, b);
				OnSelectTreasureItem(p2, bagItem, p4.IndexOf(bagItem));
			}
		}
	}

	private int GetAutoBuyCountFromGetPath(int p1, GoldWareItemData p2)
	{
		if (p1 != 158 || p2.itemfix == null)
		{
			return 1;
		}
		if (m_taskBelong == null || !m_taskBelong.TryGetInitStoreNeedInfo(out var p3, out var p4))
		{
			return 1;
		}
		ItemInfo info = p2.info;
		if (info == null || info.ItemId != p3 || info.Count <= 0)
		{
			return 1;
		}
		m_taskBelong.ClearInitStoreNeedInfo();
		long num = ((info.ItemType == ItemType.ItemType_Currency) ? GameStaticVar.gamePlayer._0024ckD((CurrencyType)info.ItemId) : GameStaticVar.gamePlayer._0024tud(info.ItemType, info.ItemId));
		long num2 = Math.Max(0L, p4 - num);
		if (num2 <= 0)
		{
			return 1;
		}
		int p5 = (int)Math.Min(2147483647L, (num2 + info.Count - 1) / info.Count);
		return ClampAutoBuyCount(p1, p2.itemfix, p5);
	}

	private int ClampAutoBuyCount(int p1, FixedStoreItem p2, int p3)
	{
		if (p2 == null)
		{
			return 1;
		}
		int val = ((p2._0024AIb() <= 0) ? 1 : p2._0024AIb());
		int val2 = ((p2._0024aIb() > 0) ? (p2._0024aIb() - p2._0024Zib()) : int.MaxValue);
		int num = Math.Max(1, Math.Min(p3, Math.Min(val, val2)));
		FixedStore fixedStore = GameStaticVar.gamePlayer._0024fvD(p1);
		if (fixedStore == null)
		{
			return num;
		}
		for (int num2 = num; num2 >= 1; num2--)
		{
			if (GameStaticVar.gamePlayer._0024aXd(fixedStore, p2, num2, out var _))
			{
				return num2;
			}
		}
		return 1;
	}

	public void GoldItemBuyReq(int p1, GoldWareItemData p2)
	{
		ConfigDataStoreInfo configDataStoreInfo = ConfigDataLoader.Instance.GetConfigDataStoreInfo(p1);
		if (configDataStoreInfo == null)
		{
			return;
		}
		if (configDataStoreInfo.Type == StoreType.StoreType_Fixed)
		{
			FixedStore fixedStore = PlayerContext.GamePlayer._0024fvD(p1);
			if (fixedStore != null)
			{
				FixedStoreItem fixedStoreItem = fixedStore._0024rIb(p2.storeitemId);
				if (fixedStoreItem != null && !fixedStoreItem._0024cIb())
				{
					BuyFuncParam.Clear();
					BuyFuncParam.Add(p1);
					BuyFuncParam.Add(p2);
					int autoBuyCountFromGetPath = GetAutoBuyCountFromGetPath(p1, p2);
					itemBuyTask = StoreItemBuyUITask.StartTask(p2, null, OnBuyCtrlRet, autoBuyCountFromGetPath);
				}
			}
			return;
		}
		PlayerContext.GamePlayer._0024maD(p1, out var p3, out var _);
		if (p3 != null)
		{
			RandomStoreItem randomStoreItem = p3._0024ZKb(p2.storeitemIdx);
			if (randomStoreItem != null && !randomStoreItem.Bought)
			{
				BuyFuncParam.Clear();
				BuyFuncParam.Add(p1);
				BuyFuncParam.Add(p2);
				itemBuyTask = StoreItemBuyUITask.StartTask(p2, null, OnBuyCtrlRet);
			}
		}
	}

	public static void OnStoreError(int p1, FixedStoreItem p2)
	{
		switch (p1)
		{
		case 2006:
		case 3001:
			CommonUtility.ShowErrorCodeStringInfo(p1);
			break;
		case 5002:
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo((int)p2._0024tib());
			if (configDataItemInfo != null)
			{
				TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_NotEnough), ConfigDataUtils._0024Shb(configDataItemInfo.ItemNameStrKey)));
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(p1);
			}
			break;
		}
		default:
			StoreUITask.HandleNetError(p2, p1);
			break;
		}
	}

	public static void OnStoreError(int p1, RandomStoreItem p2)
	{
		switch (p1)
		{
		case 2006:
		case 3001:
			CommonUtility.ShowErrorCodeStringInfo(p1);
			break;
		case 5002:
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo((int)p2._0024dlb());
			if (configDataItemInfo != null)
			{
				TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_NotEnough), ConfigDataUtils._0024Shb(configDataItemInfo.ItemNameStrKey)));
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(p1);
			}
			break;
		}
		default:
			CommonUtility.ShowErrorCodeStringInfo(p1);
			break;
		}
	}

	public bool OnBuyCtrlRet(int p1)
	{
		bool flag = true;
		if (BuyFuncParam.Count > 1)
		{
			int p2 = (int)BuyFuncParam.get_Item(0);
			object obj = BuyFuncParam.get_Item(1);
			int p3 = -1;
			if (BuyFuncParam.Count > 2)
			{
				p3 = (int)BuyFuncParam.get_Item(2);
			}
			if (obj is GoldWareItemData goldWareItemData)
			{
				flag = OnGoldBuyConfirm(p2, goldWareItemData.storeitemId, goldWareItemData.storeitemIdx, p3, p1);
			}
			else if (obj is GiftWareItemData giftWareItemData)
			{
				if (p1 > 1)
				{
					(GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024Nae(giftWareItemData.ItemCfg.ID, out var p4);
					if (p4 != 0)
					{
						CommonUtility.ShowErrorCodeStringInfo(p4);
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
					flag = GameDoPay.GiftStoreBuyReq(giftWareItemData.ItemCfg, p1);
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
					int p5 = int.MinValue;
					if (GameStaticVar.gamePlayer._0024pae(privilegeItem.ItemCfg.ID, out p5))
					{
						MessageBox.Show(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_MonthCardBuyTip), itemInfo?.Count ?? 0, monthCardConfig.Name), () =>
						{
							GiftStoreItemExchangeNetTask giftStoreItemExchangeNetTask = new GiftStoreItemExchangeNetTask(privilegeItem.ItemCfg.ID);
							giftStoreItemExchangeNetTask.EventOnStop += (Task task) =>
							{
								if (task is GiftStoreItemExchangeNetTask { Result: 0 } giftStoreItemExchangeNetTask2)
								{
									if (giftStoreItemExchangeNetTask2.RewardList != null && giftStoreItemExchangeNetTask2.RewardList.Count > 0)
									{
										bool rewardContainSoulStone = giftStoreItemExchangeNetTask2.RewardList.Any((BagItem bagItem) => bagItem.m_type == ItemType.ItemType_Soul);
										ShowRewardUITask.StartUITask(giftStoreItemExchangeNetTask2.RewardList, p2: false, () =>
										{
											CheckBagSoulFull(rewardContainSoulStone);
										});
									}
									TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_MonthCardGetTip), monthCardConfig.Name));
									Refresh();
								}
							};
							giftStoreItemExchangeNetTask.Start();
						}, null);
					}
					else
					{
						flag = false;
						if (p5 == 5002)
						{
							ItemGetApproachUITask.NotEnoughToPay(ItemType.ItemType_Currency, (CurrencyType)itemInfo.ItemId, m_taskBelong.CurrentIntent, CloseWndBuy);
						}
					}
				}
			}
			else if (obj is StoreExchangeItemData storeExchangeItemData)
			{
				flag = OnGoldBuyConfirm(p2, storeExchangeItemData.itemfix._0024sib(), 0, p3, p1);
			}
			else if (obj is StoreExchangeItemData2 storeExchangeItemData2)
			{
				flag = OnGoldBuyConfirm(p2, storeExchangeItemData2.itemfix._0024sib(), 0, p3, p1);
			}
		}
		if (flag && bagGiftTask != null)
		{
			bagGiftTask.Pause();
			bagGiftTask = null;
		}
		return flag;
	}

	public bool OnBuyCusGiftRet(int[] p1, bool p2, string p3)
	{
		if (!p2)
		{
			return true;
		}
		bool result = true;
		if (BuyFuncParam.Count > 1)
		{
			_ = (int)BuyFuncParam.get_Item(0);
			if (BuyFuncParam.get_Item(1) is GiftWareItemData giftWareItemData)
			{
				int[] array = (from result2 in p1
					where result2 >= 0
					select (result2)).ToArray();
				GiftStoreCollectionItemCustomParams giftStoreCollectionItemCustomParams = new GiftStoreCollectionItemCustomParams();
				int[] array2 = array;
				foreach (int item in array2)
				{
					giftStoreCollectionItemCustomParams.SelectIndexes.Add(item);
				}
				giftStoreCollectionItemCustomParams.chargeId = p3;
				string p4 = JsonConvert.SerializeObject(giftStoreCollectionItemCustomParams);
				result = GameDoPay.GiftStoreBuyReq(giftWareItemData.ItemCfg, 1, p4);
			}
		}
		return result;
	}

	private bool OnGoldBuyConfirm(int p1, int p2, int p3, int p4 = -1, int p5 = 1)
	{
		ConfigDataStoreInfo configDataStoreInfo = ConfigDataLoader.Instance.GetConfigDataStoreInfo(p1);
		if (configDataStoreInfo == null)
		{
			return false;
		}
		if (configDataStoreInfo.Type == StoreType.StoreType_Fixed)
		{
			FixedStore fixedStore = PlayerContext.GamePlayer._0024fvD(p1);
			if (fixedStore == null)
			{
				return false;
			}
			FixedStoreItem fixedStoreItem = fixedStore._0024rIb(p2);
			if (fixedStoreItem == null)
			{
				return false;
			}
			int p6 = int.MinValue;
			if (PlayerContext.GamePlayer._0024aXd(fixedStore, fixedStoreItem, p5, out p6))
			{
				StoreBuyFixItemNetTask storeBuyFixItemNetTask = new StoreBuyFixItemNetTask(p1, p2, p4, p5);
				storeBuyFixItemNetTask.OnAck = OnFixedStoreBuytemAck;
				storeBuyFixItemNetTask.Start();
				return true;
			}
			OnStoreError(p6, fixedStoreItem);
			if (p6 == 5002)
			{
				ItemGetApproachUITask.NotEnoughToPay(ItemType.ItemType_Currency, fixedStoreItem._0024tib(), m_taskBelong.CurrentIntent, CloseWndBuy);
			}
		}
		else
		{
			PlayerContext.GamePlayer._0024maD(p1, out var p7, out var p8);
			if (p7 == null)
			{
				return false;
			}
			RandomStoreItem randomStoreItem = p7._0024ZKb(p3);
			if (randomStoreItem == null)
			{
				return false;
			}
			if (PlayerContext.GamePlayer._0024WYD(randomStoreItem, out p8))
			{
				StoreBuyRandomItemNetTask storeBuyRandomItemNetTask = new StoreBuyRandomItemNetTask(p1, p3, p4);
				storeBuyRandomItemNetTask.OnAck = OnRandStoreItemBuyAck;
				storeBuyRandomItemNetTask.Start();
				return true;
			}
			OnStoreError(p8, randomStoreItem);
			if (p8 == 5002)
			{
				ItemGetApproachUITask.NotEnoughToPay(ItemType.ItemType_Currency, randomStoreItem._0024dlb(), m_taskBelong.CurrentIntent, CloseWndBuy);
			}
		}
		return false;
	}

	public static void CloseWndBuy()
	{
		UITaskBase uITaskBase = UIManager.Instance.FindUITaskWithName(typeof(StoreItemBuyUITask).Name, p2: false);
		if (uITaskBase != null && uITaskBase.State == Task.TaskState.Running)
		{
			uITaskBase.Pause();
		}
		uITaskBase = UIManager.Instance.FindUITaskWithName(typeof(BagGiftUITask).Name, p2: false);
		if (uITaskBase != null && uITaskBase.State == Task.TaskState.Running)
		{
			uITaskBase.Pause();
		}
	}

	public void OnShowStoreEnd(IStore p1)
	{
		m_taskBelong.m_curStoreId = p1.GetStoreID();
		if (p1.GoodsCount() > 0)
		{
			m_goNoneGroupState.SetActiveSafely(p2: false);
			m_noFilterResult.SetActiveSafely(p2: false);
			return;
		}
		if (m_goNoneGroupState != null)
		{
			m_goNoneGroupState.SetToUIStateExtra("Show");
		}
		if (StoreGiftUtility.ShowFilterStoreIds.Contains(p1.GetStoreID()))
		{
			m_noFilterResult.SetActiveSafely(p2: true);
		}
	}

	public void OnNPCClick()
	{
	}

	public void CheckBagSoulFull(bool p1 = false)
	{
		if (p1 || m_taskBelong.m_curStoreId == StoreId.StoreId_SoulStone)
		{
			int num = GameStaticVar.gamePlayer._0024niD<SoulItemInfo>().Count();
			if (num > m_prevBagSoulCount)
			{
				BagUtilty.TryShowBagSoulFullWarning(m_taskBelong.CurrentIntent);
			}
			m_prevBagSoulCount = num;
		}
	}

	private void OnSkinTabBtnClick(int p1)
	{
		for (int i = 0; i < m_skinTabBtns.Length; i++)
		{
			ButtonEx buttonEx = m_skinTabBtns[i];
			bool flag = p1 == i;
			if (buttonEx.gameObject.activeSelf)
			{
				buttonEx.GetComponent<CommonUIStateController>().SetToUIStateExtra(flag ? "Select" : "Unselect");
				if (flag && p1 < m_filterSubTabIds.Length)
				{
					m_skinStoreCtrl.UpdateContent(m_filterSubTabIds[p1]);
				}
			}
		}
	}

	private void LateUpdate()
	{
		UITaskBase uITaskBase = UIManager.Instance.FindUITaskWithName(typeof(CharacterSkinUITask).Name, p2: false);
		if (uITaskBase == null || uITaskBase.State != Task.TaskState.Running)
		{
			Singleton<GuideManager>.Instance.CheckConditionTriggerableByUiTaskStart(m_taskBelong);
		}
	}
}
