using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using Sirenix.Utilities;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class SoulArrangeUIController : UIControllerBase
{
	private List<SoulItemInfo> allsoulitemtofilter = new List<SoulItemInfo>(128);

	private List<RaycastResult> mRCastResults = new List<RaycastResult>();

	public Action<ConfigDataSoulSuitInfo, List<SoulItemInfo>> EventOnWatchSoulGetApproach;

	public bool m_enableCharLst;

	public SoulArrangeUITask BelongTask;

	private bool m_chooseallstate;

	public string m_soulTipItemPool = "SoulTipItem";

	public GameObject m_iconTemplateGo;

	public int m_isAscend = 1;

	public List<SoulItemInfo> m_bagItems = new List<SoulItemInfo>();

	public int m_iTotalSoulCount;

	public List<SoulItemInfo> m_nofilterbagItems = new List<SoulItemInfo>();

	public List<CommonItemIconUIController> m_itemCtrlList = new List<CommonItemIconUIController>();

	public List<SoulTipController> m_itemTipCtrlList = new List<SoulTipController>();

	public bool m_bHasTong;

	private UIItemList<PropertyItemCtrl> m_PropItems = new UIItemList<PropertyItemCtrl>();

	private SoulItemListFilterController m_filterCtrl;

	private SoulArrangeSelUIController m_arrangeSel;

	private SoulFilterPlanUIData m_filterData = new SoulFilterPlanUIData();

	private List<int> m_selectFilterPlans = new List<int>();

	private string m_originFilterText;

	public List<InsertSoulIconUIController> m_soulIconLst = new List<InsertSoulIconUIController>();

	private HashSet<SoulItemInfo> m_selItems = new HashSet<SoulItemInfo>();

	private int m_panelToggleType = 1;

	private CommonGetInputTextUIController m_clipboardCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./Margin/InsetItemListPanel/ItemList/ChooseAllButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_allButton;

	[AutoBind("./Margin/InsetItemListPanel/ItemList/ChooseAllButton", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_chooseAllState;

	[AutoBind("./Margin/InsetItemListPanel/ItemList/ChooseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_filterSuitButton;

	[AutoBind("./Margin/InsetItemListPanel/ItemList/ChooseButton/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtfilterBtn;

	[AutoBind("./Margin/InsetItemListPanel/ItemList/OrdertButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnSortOrder;

	[AutoBind("./Margin/InsetItemListPanel/ItemList/OrdertButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_uiSortOrderState;

	public Text m_filterTitleText;

	[AutoBind("./Margin/InsetItemListPanel/ReturnBgImage", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_returnSortBtn;

	[AutoBind("./Margin/InsetItemListPanel/ItemList/ItemListScrollView/EmptyDesc", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_emptyDescText;

	[AutoBind("./Margin/InsetItemListPanel/ItemList/ItemListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_listItemPool;

	[AutoBind("./Margin/InsetItemListPanel/ItemList/ItemListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public LoopVerticalScrollRect m_loopScrollView;

	[AutoBind("./Margin/InsetItemListPanel/ItemList/ItemListScrollView/Viewport/Content/ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_soulTipObj;

	[AutoBind("./Margin/InsetItemListPanel/ItemList/ItemListScrollView/ItemRoot", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_listScrollViewItemTemplateRoot;

	[AutoBind("./Margin/InsetItemListPanel/Panel", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_panel;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_ExplainButton;

	[AutoBind("./Margin", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_marginObj;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./ButtonGroup/SoulButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_dissolveButton;

	[AutoBind("./ButtonGroup/SoulButton/Root/Hint", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_dissolveButtonHint;

	[AutoBind("./ButtonGroup/SoulButton/Root/Hint/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_dissolveButtonHintText;

	[AutoBind("./ButtonGroup/ConSoulButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_mergeButton;

	[AutoBind("./ButtonGroup/PeacifySoulButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_storeButton;

	[AutoBind("./ButtonGroup/SoulCondenseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_refineButton;

	[AutoBind("./Margin/InactivateToggleGroup/FilterButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_filterButton;

	[AutoBind("./Margin/InactivateToggleGroup/PlanButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_planButton;

	[AutoBind("./Margin/ToggleGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelStateCtrl;

	[AutoBind("./Margin/InsetItemListPanel/Panel/Detail/PlanScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_planItemPool;

	[AutoBind("./Margin/InsetItemListPanel/Panel/Detail/PlanScrollView/PlanGroup", AutoBindAttribute.InitState.Inactive, false)]
	public Transform m_planItemPrefab;

	[AutoBind("./Margin/InsetItemListPanel/Panel/Detail/PlanScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public LoopVerticalScrollRect m_planScrollView;

	[AutoBind("./Margin/InsetItemListPanel/Panel/Detail/ImportSchemeButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_importPlanBtn;

	[AutoBind("./Margin/InsetItemListPanel/Panel/Detail/ProgramManagementButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_managePlanBtn;

	[AutoBind("./Margin/InsetItemListPanel/Panel/Detail/SaveAsPlanButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_savePlanBtn;

	public List<long> GetSelIds
	{
		get
		{
			List<long> list = new List<long>();
			foreach (SoulItemInfo selItem in m_selItems)
			{
				list.Add(selItem.InstanceId);
			}
			return list;
		}
	}

	public List<int> SelectFilterPlansIdx => m_selectFilterPlans;

	public ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public event Action EventOnBackCb;

	public event Action<int, int, long> EventOnChangeCb;

	public event Action<bool> EventOnLockCb;

	public event Action<bool> EventOnDiscardCb;

	public event Action<int> EventOnLabelCb;

	public event Action<SoulFilterPlanUIData> EventOnSavePlanCb;

	public event Action<string> EventOnImportFilterPlanCb;

	public UIProcess CreateShowPanelState()
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, "Show", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView(bool _1 = true, int _1 = -1)
	{
		if (_1)
		{
			m_selectFilterPlans.Clear();
			m_filterData.ResetFilterValues();
			m_arrangeSel.SetSoulFilterPlanData(m_filterData);
			m_filterCtrl.ClearSelections();
			m_txtfilterBtn.text = m_originFilterText;
			if (_1 > 0)
			{
				m_panelToggleType = _1;
			}
		}
		if (m_isAscend == -1)
		{
			m_uiSortOrderState.SetToUIStateExtra("Up");
		}
		else
		{
			m_uiSortOrderState.SetToUIStateExtra("Down");
		}
		if (m_panelToggleType == 1)
		{
			ShowFilterTogglePanel(_1);
		}
		else
		{
			ShowFilterPlansTogglePlanel(_1);
		}
		UpdateButtonGroupState();
		bool flag = GameStaticVar.gamePlayer != null && GameStaticVar.gamePlayer._0024bUD(GameFunctionType.GameFunctionType_SoulFilter, out var _);
		flag &= UIUtility.CheckFunOtherCond(GameFunctionType.GameFunctionType_SoulFilter);
		m_filterSuitButton.SetActiveSafely(flag && m_panelToggleType == 1);
	}

	public void CleanCache()
	{
		m_selItems.Clear();
		m_returnSortBtn.SetActiveSafely(_1: false);
		m_isAscend = 1;
		m_chooseallstate = false;
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_backButton.onClick.AddListener(OnBackBtnCb);
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath));
		PrefabControllerCreater.CreateAllControllers(gameObject);
		gameObject.transform.SetParent(m_listScrollViewItemTemplateRoot.transform, worldPositionStays: false);
		m_listItemPool.GetPoolInfoByName("bagItem").prefab = gameObject;
		m_listItemPool.GetPoolInfoByName(m_soulTipItemPool).prefab = m_soulTipObj;
		m_soulTipObj.transform.SetParent(m_listScrollViewItemTemplateRoot.transform, worldPositionStays: false);
		m_soulTipObj.SetActive(value: false);
		m_listItemPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
		m_listItemPool.CreatePools();
		m_filterCtrl = SoulItemListFilterController.CreateCtrl(base.gameObject.transform);
		m_filterCtrl.OnClose = OnFilterClose;
		m_filterCtrl.OnWatch = OnFilterItemWatch;
		m_filterCtrl.SetActiveSafely(_1: false);
		m_originFilterText = m_txtfilterBtn.text;
		m_btnSortOrder.onClick.AddListener(OnOrderBtnCb);
		m_allButton.onClick.AddListener(OnChooseAllCb);
		m_filterSuitButton.onClick.AddListener(OnFilterSuitBtnCb);
		m_arrangeSel = GameObjectUtility.AddControllerToGameObject<SoulArrangeSelUIController>(m_panel);
		m_arrangeSel.OnActionSel = OnActionSel;
		m_arrangeSel.OnReset = OnArrangeReset;
		m_arrangeSel.OnLock = OnArrangeLock;
		m_arrangeSel.OnDiscard = OnArrangeDiscard;
		m_arrangeSel.OnLabelCb = OnDisLabel;
		m_filterButton.AddClickListener(() =>
		{
			ShowFilterTogglePanel(_1: false);
		});
		m_planButton.AddClickListener(() =>
		{
			ShowFilterPlansTogglePlanel(_1: false);
		});
		m_savePlanBtn.AddClickListener(() =>
		{
			if (EventOnSavePlanCb != null)
			{
				EventOnSavePlanCb(new SoulFilterPlanUIData(m_filterData.DicFilterValues, m_filterData.SoulTypeIds));
			}
		});
		m_importPlanBtn.AddClickListener(OnImportPlanBtnClick);
		m_planItemPool.CreatePools();
		m_planItemPool.EventOnPoolObjectCreated += OnPlanItemPoolObjectCreate;
	}

	public void ClearSoulTip()
	{
		for (int i = 0; i < m_itemTipCtrlList.Count; i++)
		{
			m_listItemPool.ReturnObjectToPool(m_itemTipCtrlList.get_Item(i).gameObject);
		}
		m_itemTipCtrlList.Clear();
	}

	private void ShowSoullist(bool _1 = false)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return;
		}
		ClearSoulTip();
		m_itemCtrlList.Clear();
		m_nofilterbagItems.Clear();
		IEnumerable<SoulItemInfo> enumerable = projectUPlayerContext.GamePlayer._0024lhD<SoulItemInfo>();
		m_nofilterbagItems.Clear();
		foreach (SoulItemInfo item in enumerable)
		{
			if (item.ItemConfig != null && item.Config != null)
			{
				m_nofilterbagItems.Add(item);
			}
		}
		m_iTotalSoulCount = Enumerable.Count(m_nofilterbagItems);
		m_bagItems.Clear();
		byte sortType = 1;
		if (m_panelStateCtrl.CheckCurrentUIState("Filter"))
		{
			m_filterData.SetSoulTypeIds(m_filterCtrl.GetSelectIds());
			SoulFilterPlanFilterUIUtil.GetSoulFilterItems(ref m_bagItems, m_filterData.DicFilterValues, m_filterCtrl.GetSelectIds(), enumerable);
			sortType = m_filterData.GetFilterValue(SoulFilterPlanKey.SoulFilterPlanKey_Sort);
		}
		else
		{
			m_bagItems.Clear();
			byte b = 1;
			IEnumerable<SoulFilterPlanInfo> source = projectUPlayerContext.GamePlayer._0024tcD();
			int num = source.Count();
			for (int num2 = m_selectFilterPlans.Count - 1; num2 >= 0; num2--)
			{
				if (m_selectFilterPlans.get_Item(num2) < 0 || m_selectFilterPlans.get_Item(num2) >= num)
				{
					m_selectFilterPlans.RemoveAt(num2);
				}
			}
			if (m_selectFilterPlans.Count > 0)
			{
				foreach (int selectFilterPlan in m_selectFilterPlans)
				{
					SoulFilterPlanInfo soulFilterPlanInfo = ((selectFilterPlan >= 0 && selectFilterPlan < num) ? source.ElementAt(selectFilterPlan) : null);
					if (soulFilterPlanInfo != null)
					{
						SoulFilterPlanFilterUIUtil.GetSoulFilterItems(ref m_bagItems, soulFilterPlanInfo.FilterInfos, soulFilterPlanInfo.NameIds, enumerable);
						if (soulFilterPlanInfo.FilterInfos.HaveFilterValue(SoulFilterPlanKey.SoulFilterPlanKey_Sort))
						{
							byte b2 = soulFilterPlanInfo.FilterInfos.get_Item(1u);
							b |= b2;
						}
					}
				}
			}
			else
			{
				m_bagItems.AddRange(m_nofilterbagItems);
			}
			int num3 = 0;
			byte b3 = b;
			while (b > 0)
			{
				num3 += (((b & 1) != 0) ? 1 : 0);
				b >>= 1;
			}
			sortType = (byte)((num3 > 1) ? 1 : b3);
		}
		if (m_bagItems.Count > 0)
		{
			m_bagItems.Sort((SoulItemInfo soulItemInfo, SoulItemInfo soulItemInfo2) => SoulFilterPlanFilterUIUtil.SoulListItemCompare(soulItemInfo, soulItemInfo2, sortType, m_isAscend));
		}
		if (m_bagItems.Count > 0)
		{
			m_emptyDescText.SetActiveSafely(_1: false);
		}
		else
		{
			m_emptyDescText.SetActiveSafely(_1: true);
		}
		int num4 = 20;
		int count = m_bagItems.Count;
		int num5 = ((count > num4) ? count : num4);
		m_loopScrollView.totalCount = num5;
		if (_1)
		{
			m_loopScrollView.RefillCells();
			m_loopScrollView.normalizedPosition = Vector2.one;
		}
		else
		{
			Vector2 normalizedPosition = m_loopScrollView.normalizedPosition;
			int num6 = ((m_loopScrollView.StartItemIndex < num5) ? m_loopScrollView.StartItemIndex : 0);
			m_loopScrollView.RefillCells(num6, _1: false);
			m_loopScrollView.normalizedPosition = normalizedPosition;
		}
		m_arrangeSel.ShowView(m_selItems.ToList());
	}

	private void ShowFilterTogglePanel(bool _1 = true)
	{
		m_panelToggleType = 1;
		m_panelStateCtrl.SetToUIStateExtra("Filter");
		CloseHelperPanel();
		CancelAllItem();
		ShowSoullist(_1);
	}

	private void ShowFilterPlansTogglePlanel(bool _1 = true)
	{
		m_panelToggleType = 2;
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext)
		{
			int num = projectUPlayerContext.GamePlayer._0024tcD().Count();
			CloseHelperPanel();
			CancelAllItem();
			m_panelStateCtrl.SetToUIStateExtra((num > 0) ? "PlanButton" : "None");
			UpdateFilterPlansTogglePlanel(_1);
		}
	}

	public void UpdateFilterPlansTogglePlanel(bool _1 = false)
	{
		if (m_panelToggleType == 2 && GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext)
		{
			int totalCount = projectUPlayerContext.GamePlayer._0024tcD().Count();
			m_planScrollView.totalCount = totalCount;
			if (_1)
			{
				m_planScrollView.RefillCells();
				m_planScrollView.normalizedPosition = Vector2.one;
			}
			else
			{
				Vector2 normalizedPosition = m_planScrollView.normalizedPosition;
				int num = ((m_planScrollView.StartItemIndex < m_planScrollView.totalCount) ? m_planScrollView.StartItemIndex : 0);
				m_planScrollView.RefillCells(num, _1: false);
				m_planScrollView.normalizedPosition = normalizedPosition;
			}
			UpdatePlanSimpleItemSelectState();
			ShowSoullist(_1);
		}
	}

	private void OnPlanItemPoolObjectCreate(string _1, GameObject _1)
	{
		SoulFilterPlanSimpleItemUIController soulFilterPlanSimpleItemUIController = GameObjectUtility.AddControllerToGameObject<SoulFilterPlanSimpleItemUIController>(_1);
		soulFilterPlanSimpleItemUIController.Init(soulFilterPlanSimpleItemUIController);
		soulFilterPlanSimpleItemUIController.EventOnUIItemClick = (Action<UIControllerBase>)Delegate.Combine(soulFilterPlanSimpleItemUIController.EventOnUIItemClick, new Action<UIControllerBase>(OnPlanSimpleItemClick));
		soulFilterPlanSimpleItemUIController.EventOnUIItemNeedFill = (Action<UIControllerBase>)Delegate.Combine(soulFilterPlanSimpleItemUIController.EventOnUIItemNeedFill, new Action<UIControllerBase>(OnPlanSimpleItemFill));
	}

	private void OnPlanSimpleItemClick(UIControllerBase _1)
	{
		SoulFilterPlanSimpleItemUIController soulFilterPlanSimpleItemUIController = _1 as SoulFilterPlanSimpleItemUIController;
		if (m_selectFilterPlans.Contains(soulFilterPlanSimpleItemUIController.ItemIndex))
		{
			m_selectFilterPlans.Remove(soulFilterPlanSimpleItemUIController.ItemIndex);
		}
		else
		{
			m_selectFilterPlans.Add(soulFilterPlanSimpleItemUIController.ItemIndex);
		}
		UpdatePlanSimpleItemSelectState();
		ShowSoullist();
	}

	private void OnPlanSimpleItemFill(UIControllerBase _1)
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext)
		{
			IEnumerable<SoulFilterPlanInfo> source = projectUPlayerContext.GamePlayer._0024tcD();
			SoulFilterPlanSimpleItemUIController soulFilterPlanSimpleItemUIController = _1 as SoulFilterPlanSimpleItemUIController;
			soulFilterPlanSimpleItemUIController.UpdateView(source.ElementAt(soulFilterPlanSimpleItemUIController.ItemIndex));
			soulFilterPlanSimpleItemUIController.UpdateMSelectState(m_selectFilterPlans.Contains(soulFilterPlanSimpleItemUIController.ItemIndex));
		}
	}

	private void UpdatePlanSimpleItemSelectState()
	{
		int childCount = m_planScrollView.content.transform.childCount;
		for (int i = 0; i < childCount; i++)
		{
			SoulFilterPlanSimpleItemUIController component = m_planScrollView.content.GetChild(i).GetComponent<SoulFilterPlanSimpleItemUIController>();
			component.UpdateMSelectState(m_selectFilterPlans.Contains(component.ItemIndex));
		}
	}

	private void OnImportPlanBtnClick()
	{
		if (null == m_clipboardCtrl)
		{
			m_clipboardCtrl = CommonGetInputTextUIController.CreateCtrl(transform);
			m_clipboardCtrl.EventOnConfirm += OnImportPlanCodeConfirm;
		}
		m_clipboardCtrl.ShowOrCloseEffect(_1: true);
	}

	private void OnImportPlanCodeConfirm(string _1)
	{
		if (EventOnImportFilterPlanCb != null)
		{
			EventOnImportFilterPlanCb(_1);
		}
	}

	private void ResetScrollViewToTop()
	{
		m_loopScrollView.normalizedPosition = Vector2.one;
	}

	private void OnPoolObjectCreated(string _1, GameObject _1)
	{
		if (_1 == "bagItem")
		{
			CommonItemIconUIController component = _1.gameObject.GetComponent<CommonItemIconUIController>();
			component.Init();
			component.RegisterItemClickEvent(OnBagItemClick);
			component.RegisterItemNeedFillEvent(OnBagItemNeedFill);
			m_itemCtrlList.Add(component);
		}
		else if (_1 == m_soulTipItemPool && _1.gameObject.GetComponent<SoulTipController>() == null)
		{
			GameObjectUtility.AddControllerToGameObject<SoulTipController>(_1);
		}
	}

	public SoulTipController BindTipToObj(CommonItemIconUIController _1)
	{
		Transform transform = _1.transform.Find("ItemDummy");
		if (transform == null)
		{
			SoulTipController component = m_listItemPool.GetObjectFromPool(m_soulTipItemPool).GetComponent<SoulTipController>();
			component.transform.SetParent(_1.transform);
			component.transform.localScale = Vector3.one;
			RectTransform obj = component.gameObject.transform as RectTransform;
			obj.anchorMin = new Vector2(0.5f, 0.5f);
			obj.anchorMax = new Vector2(0.5f, 0.5f);
			obj.pivot = new Vector2(0.5f, 0.5f);
			component.transform.localPosition = Vector3.zero;
			component.name = "ItemDummy";
			return component;
		}
		return transform.GetComponent<SoulTipController>();
	}

	public SoulTipController GetTipFromObj(CommonItemIconUIController _1)
	{
		Transform transform = _1.transform.Find("ItemDummy");
		if (transform != null)
		{
			return transform.GetComponent<SoulTipController>();
		}
		return null;
	}

	private void OnBagItemNeedFill(UIControllerBase _1)
	{
		CommonItemIconUIController commonItemIconUIController = _1 as CommonItemIconUIController;
		if (commonItemIconUIController == null)
		{
			return;
		}
		int itemIndex = commonItemIconUIController.ScrollItemCtrl.ItemIndex;
		if (itemIndex < m_bagItems.Count)
		{
			commonItemIconUIController.SetItemInfo(m_bagItems.get_Item(itemIndex), false);
			commonItemIconUIController.ShowCheckFrame(m_selItems.Contains(commonItemIconUIController.BagItem as SoulItemInfo));
			if (!m_itemCtrlList.Contains(commonItemIconUIController))
			{
				m_itemCtrlList.Add(commonItemIconUIController);
			}
			return;
		}
		commonItemIconUIController.SetNoItemInfo();
		commonItemIconUIController.SetNoItemState(_1: true);
		SoulTipController tipFromObj = GetTipFromObj(commonItemIconUIController);
		if (tipFromObj != null)
		{
			tipFromObj.ShowEmpty();
		}
	}

	private void OnGetSoulStonePath()
	{
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_SoulGetPathItemID);
		ItemGetApproachUITask.StartUITask(ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataConfigableConstInt).ItemType, configDataConfigableConstInt, BelongTask.CurrentIntent);
	}

	private void OnBagItemClick(UIControllerBase _1)
	{
		CommonItemIconUIController commonItemIconUIController = _1 as CommonItemIconUIController;
		if (commonItemIconUIController == null || commonItemIconUIController.BagItem == null)
		{
			return;
		}
		AudioPlayUtility.PlaySoundIndependently("UI_Character_BingRen_ZhuHunItem_Click");
		if (!(commonItemIconUIController.BagItem is SoulItemInfo soulItemInfo))
		{
			return;
		}
		if (m_selItems.Contains(soulItemInfo))
		{
			m_selItems.Remove(soulItemInfo);
		}
		else
		{
			m_selItems.Add(soulItemInfo);
		}
		foreach (CommonItemIconUIController itemCtrl in m_itemCtrlList)
		{
			itemCtrl.ShowCheckFrame(m_selItems.Contains(itemCtrl.BagItem as SoulItemInfo));
		}
		if (m_selItems.Contains(soulItemInfo))
		{
			SoulStoneDesTask soulStoneDesTask = SoulStoneDesTask.StartTask(soulItemInfo, commonItemIconUIController.gameObject, SoulStoneDesTask.ItemForgeMode.SoulArrangeMode, BelongTask.CurrentIntent);
			soulStoneDesTask.OnChange = null;
			soulStoneDesTask.OnCloseUI = OnSoulDesClose;
			soulStoneDesTask.OnDragStep = OnDesDrag;
		}
		else
		{
			m_arrangeSel.ShowView(m_selItems.ToList());
		}
	}

	public static int CommonMatID(SoulItemInfo _1)
	{
		if (_1.Config == null)
		{
			return 0;
		}
		if (_1.Config.CommonMaterialIds.Count == 0)
		{
			return 0;
		}
		return _1.Config.CommonMaterialIds.get_Item(0);
	}

	public static int CompareBool(bool _1, bool _1)
	{
		if (_1)
		{
			if (!_1)
			{
				return -1;
			}
		}
		else if (_1 && !_1)
		{
			return 1;
		}
		return 0;
	}

	private void OnFilterSuitBtnCb()
	{
		AudioPlayUtility.PlaySoundIndependently("UI_Characteri_TongHun_Show");
		m_filterCtrl.Show(null, m_nofilterbagItems);
		m_returnSortBtn.SetActiveSafely(_1: true);
	}

	private void OnChooseAllCb()
	{
		if (m_chooseallstate)
		{
			CancelAllItem();
		}
		else
		{
			ChooseAllItems();
			SetChooseAllState(_1: true);
			m_chooseallstate = true;
		}
		ShowSoullist();
	}

	public void CancelAllItem()
	{
		m_selItems.Clear();
		SetChooseAllState(_1: false);
		m_chooseallstate = false;
	}

	private void ChooseAllItems()
	{
		m_selItems.Clear();
		m_selItems.AddRange(m_bagItems);
	}

	private void SetChooseAllState(bool _1)
	{
		if (_1)
		{
			m_chooseAllState.SetToUIStateExtra("CancelAll");
		}
		else
		{
			m_chooseAllState.SetToUIStateExtra("ChooseAll");
		}
	}

	public void UpdateButtonGroupState()
	{
		List<Rarity> list = new List<Rarity>
		{
			Rarity.Rarity_R,
			Rarity.Rarity_SR
		};
		int count = m_playerContext.GamePlayer.GetCanDecomposeSouls(list, _1: true).Count;
		m_dissolveButtonHint.SetActiveSafely(count > 0);
		m_dissolveButtonHintText.SetTextSafely(count);
	}

	public void RefreshFilterContent()
	{
		ShowSoullist();
		if (m_filterCtrl.mbShow)
		{
			m_filterCtrl.RefreshContent(m_nofilterbagItems);
		}
	}

	private void OnOrderBtnCb()
	{
		m_isAscend = -m_isAscend;
		if (m_isAscend == -1)
		{
			m_uiSortOrderState.SetToUIStateExtra("Up");
		}
		else
		{
			m_uiSortOrderState.SetToUIStateExtra("Down");
		}
		ShowSoullist(_1: true);
	}

	private void OnCloseSortItemfilter(UIControllerBase _1)
	{
		CloseHelperPanel();
	}

	private void CloseHelperPanel(bool _1 = false)
	{
		if (m_filterCtrl.mbShow | _1)
		{
			m_filterCtrl.Close(_1);
		}
		m_returnSortBtn.SetActiveSafely(_1: false);
	}

	private void OnBackBtnCb()
	{
		if (EventOnBackCb != null)
		{
			EventOnBackCb();
		}
	}

	private void OnActionSel()
	{
		CancelAllItem();
		ShowSoullist(_1: true);
	}

	private void OnArrangeReset()
	{
		m_filterData.ResetFilterValues();
		ShowSoullist(_1: true);
	}

	private void OnArrangeLock(bool _1)
	{
		if (EventOnLockCb != null)
		{
			EventOnLockCb(_1);
		}
	}

	private void OnArrangeDiscard(bool _1)
	{
		if (EventOnDiscardCb != null)
		{
			EventOnDiscardCb(_1);
		}
	}

	private void OnDisLabel(int _1)
	{
		if (EventOnLabelCb != null)
		{
			EventOnLabelCb(_1);
		}
	}

	private void OnSoulDesClose(PointerEventData _1)
	{
		UpdateItemCtrlLockState();
		m_arrangeSel.ShowView(m_selItems.ToList());
		if (_1 != null && _1.pointerCurrentRaycast.gameObject != null)
		{
			StartCoroutine(DelayAutoClick(_1));
		}
		else
		{
			ShowSoullist();
		}
	}

	private IEnumerator DelayAutoClick(PointerEventData _1)
	{
		yield return 1;
		if (_1 == null || !(_1.pointerCurrentRaycast.gameObject != null))
		{
			yield break;
		}
		mRCastResults.Clear();
		EventSystem.current.RaycastAll(_1, mRCastResults);
		for (int i = 0; i < mRCastResults.Count; i++)
		{
			if (mRCastResults.get_Item(i).gameObject != null)
			{
				AutoClickComponent.Click(mRCastResults.get_Item(i).gameObject, _1);
				break;
			}
		}
		ShowSoullist();
	}

	private void OnDesDrag(PointerEventData _1, int _1)
	{
		if (_1 == null || !(_1.pointerCurrentRaycast.gameObject != null))
		{
			return;
		}
		mRCastResults.Clear();
		if (EventSystem.current != null)
		{
			EventSystem.current.RaycastAll(_1, mRCastResults);
			for (int i = 0; i < mRCastResults.Count; i++)
			{
				if (mRCastResults.get_Item(i).gameObject == m_loopScrollView.gameObject)
				{
					switch (_1)
					{
					case -1:
						ExecuteEvents.ExecuteHierarchy(m_loopScrollView.gameObject, _1, ExecuteEvents.beginDragHandler);
						break;
					case 0:
						ExecuteEvents.ExecuteHierarchy(m_loopScrollView.gameObject, _1, ExecuteEvents.dragHandler);
						break;
					case 1:
						ExecuteEvents.ExecuteHierarchy(m_loopScrollView.gameObject, _1, ExecuteEvents.endDragHandler);
						break;
					}
				}
			}
		}
		else if (_1 == 1)
		{
			ExecuteEvents.ExecuteHierarchy(m_loopScrollView.gameObject, _1, ExecuteEvents.endDragHandler);
		}
	}

	private void UpdateItemCtrlLockState()
	{
		for (int i = 0; i < m_loopScrollView.content.childCount; i++)
		{
			CommonItemIconUIController component = m_loopScrollView.content.GetChild(i).GetComponent<CommonItemIconUIController>();
			if (component != null && component.BagItem != null && component.BagItem is SoulItemInfo soulItemInfo)
			{
				component.SetLock(soulItemInfo.IsLocked);
				component.SetDiscard(soulItemInfo.PreDiscard);
				component.UpdateSoulLabel(soulItemInfo);
			}
		}
	}

	private void OnFilterClose(bool _1)
	{
		m_txtfilterBtn.text = (m_filterCtrl.IsSelectionEmpty() ? m_originFilterText : m_filterCtrl.GetShowNameString());
		m_returnSortBtn.SetActiveSafely(_1: false);
		CancelAllItem();
		if (_1)
		{
			ShowSoullist(_1: true);
		}
	}

	private void OnFilterItemWatch(ConfigDataSoulSuitInfo _1, List<SoulItemInfo> _1)
	{
		if (EventOnWatchSoulGetApproach != null)
		{
			EventOnWatchSoulGetApproach(_1, _1);
		}
	}
}
