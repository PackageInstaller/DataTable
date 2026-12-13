using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SoulMergeUICtrl : UIControllerBase
{
	public SoulMergeUITask BelongTask;

	private List<RaycastResult> mRCastResults = new List<RaycastResult>();

	public Action EventOnBackCb;

	public Action<long, long, int> EventOnMerge;

	public Action<ConfigDataSoulSuitInfo, List<SoulItemInfo>> EventOnWatchSoulGetApproach;

	public string m_soulTipItemPool = "SoulTipItem";

	public int m_isAscend = 1;

	public List<SoulItemInfo> m_bagItems = new List<SoulItemInfo>();

	public int m_iTotalSoulCount;

	public List<SoulItemInfo> m_nofilterbagItems = new List<SoulItemInfo>();

	public List<CommonItemIconUIController> m_itemCtrlList = new List<CommonItemIconUIController>();

	public List<SoulTipController> m_itemTipCtrlList = new List<SoulTipController>();

	public int m_slotIndex;

	private SoulItemInfo m_curListSoulItem;

	private SoulItemListFilterController m_filterCtrl;

	private SoulFilterPanel_V2 m_sortAndFilterCtrl;

	private SoulMergeResUICtrl m_resCtrlDummy;

	private string m_originFilterText;

	public InsertSoulIconUIController[] m_soulMatIcon = new InsertSoulIconUIController[2];

	public InsertSoulIconUIController m_soulRes;

	public MergeSoulPropUICtrl[] m_soulMatProp = new MergeSoulPropUICtrl[2];

	public int m_lockPropertieID = -1;

	public long m_resInstanceID = -1L;

	private SoulMergeUITask.SoulMergeUIType m_mergeUIType;

	[AutoBind("./SlotOpenSuccessPanel", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_slotInsertSucObj;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./Margin/InsetItemListPanel/InsetInfo/ConsumePanel/SoulIntensifyButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnMerge;

	[AutoBind("./Margin/InsetItemListPanel/InsetInfo/ConsumePanel/SoulIntensifyButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_btnMergeState;

	[AutoBind("./Margin/InsetItemListPanel/InsetInfo/ConsumePanel/CostGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtMergeMatCost;

	[AutoBind("./Margin/InsetItemListPanel/InsetInfo/ConsumePanel/CostGroup/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgMergeMat;

	[AutoBind("./Margin/InsetItemListPanel/InsetInfo/ConsumePanel/CostGroup/BGImage", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnCostMat;

	[AutoBind("./Margin/InsetItemListPanel/InsetInfo/InsetResult/DescGroup/ItemLeft", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_soulLeftProp;

	[AutoBind("./Margin/InsetItemListPanel/InsetInfo/InsetResult/DescGroup/ItemRight", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_soulRightProp;

	[AutoBind("./Margin/InsetItemListPanel/InsetInfo/BgGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mergeShowState;

	[AutoBind("./Margin/InsetItemListPanel/InsetInfo/BgGroup/SlotGroup/SlotBig", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_slotMergeObj;

	[AutoBind("./Margin/InsetItemListPanel/InsetInfo/BgGroup/SlotGroup/Slot2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_slot2Obj;

	[AutoBind("./Margin/InsetItemListPanel/InsetInfo/BgGroup/SlotGroup/Slot1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_slot1Obj;

	[AutoBind("./Margin/InsetItemListPanel/InsetInfo/BgGroup/SlotGroup/EffectGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goEffectMerge;

	[AutoBind("./Margin/InsetItemListPanel/ItemList/SortButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_sortButton;

	[AutoBind("./Margin/InsetItemListPanel/ItemList/ChooseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_filterSuitButton;

	[AutoBind("./Margin/InsetItemListPanel/ItemList/ChooseButton/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtfilterBtn;

	[AutoBind("./Margin/InsetItemListPanel/ItemList/OrdertButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnSortOrder;

	[AutoBind("./Margin/InsetItemListPanel/ItemList/OrdertButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_uiSortOrderState;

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

	[AutoBind("./ConSoulResultUIPanel", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_goResPanel;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_ExplainButton;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./Margin/ToggleGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_toggleCtrl;

	[AutoBind("./Margin/InactivateToggleGroup/HeHunButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_heHunButton;

	[AutoBind("./Margin/InactivateToggleGroup/SuHunButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_suHunButton;

	[AutoBind("./ButtonGroup/BuyButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_buyButton;

	[AutoBind("./Margin/InsetItemListPanel/SuHunInfo/ClearButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_clearSuHunSelectBtn;

	[AutoBind("./Margin/InsetItemListPanel/SuHunInfo/ClearButton", AutoBindAttribute.InitState.NotInit, false)]
	public UIGraphicGrayComponent m_clearSuHunSelectBtnGray;

	[AutoBind("./Margin/InsetItemListPanel/SuHunInfo/TitleGroup/SuHunState", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_suHunStateBtn;

	[AutoBind("./Margin/InsetItemListPanel/SuHunInfo/TitleGroup/SuHunState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_suHunStateCtrl;

	[AutoBind("./Margin/InsetItemListPanel/SuHunInfo", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_suHunPanel;

	[AutoBind("./SuHunSuccessPanel", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_suHunSuccessPanel;

	public Action<SoulMergeUITask.SoulMergeUIType> EventOnToggleBtnClick;

	public Action<int, int> EventOnItemGetApproach;

	public Action<int> EventOnBuySoulItem;

	public Action<List<long>, List<int>, List<int>, string, bool> EventOnSuHunBtnClick;

	private List<int> m_keepPropIdList;

	private SoulSuUIController m_suHunCtrl;

	private SoulSuSuccessUIController m_suSuccessCtrl;

	private SoulMergeSuHunPanelData m_suhunData = new SoulMergeSuHunPanelData();

	private SoulFilterPlanUIData m_suhunLocalFilterData;

	public ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	private SoulMergeResUICtrl m_resCtrl
	{
		get
		{
			if (null == m_resCtrlDummy)
			{
				m_resCtrlDummy = GameObjectUtility.AddControllerToGameObject<SoulMergeResUICtrl>(m_goResPanel);
				m_resCtrlDummy.SetButtonClickListener("m_btnConfirm", OnResConfirm);
			}
			return m_resCtrlDummy;
		}
	}

	private bool IsMergeUI => m_mergeUIType == SoulMergeUITask.SoulMergeUIType.Merge;

	public SoulSuUIController SuHunCtrl
	{
		get
		{
			if (null == m_suHunCtrl)
			{
				m_suHunCtrl = GameObjectUtility.AddControllerToGameObject<SoulSuUIController>(m_suHunPanel);
				m_suHunCtrl.EventOnDeleteBtnClick = DelSuHunItem;
				m_suHunCtrl.EventOnItemTipClick = OnSuhunRightItemTipClick;
				m_suHunCtrl.EventOnLockPropBtnClick = OnLockPropButtonClick;
				m_suHunCtrl.EventOnItemGetApproach = OnItemGetApproach;
				m_suHunCtrl.m_chooseButton.onClick.AddListener(OnQuickInputButtonClick);
				m_suHunCtrl.m_modeButton.onClick.AddListener(OnModeChangeButtonClick);
				SoulSuUIController suHunCtrl = m_suHunCtrl;
				suHunCtrl.EventOnSuHunBtnClick = (Action)Delegate.Combine(suHunCtrl.EventOnSuHunBtnClick, new Action(OnSuHunButtonClick));
			}
			return m_suHunCtrl;
		}
	}

	public SoulSuSuccessUIController SuHunSuccessCtrl
	{
		get
		{
			if (null == m_suSuccessCtrl)
			{
				m_suSuccessCtrl = GameObjectUtility.AddControllerToGameObject<SoulSuSuccessUIController>(m_suHunSuccessPanel);
			}
			return m_suSuccessCtrl;
		}
	}

	public UIProcess CreateShowPanelState()
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, "Show", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public UIProcess CreateStartMergeShowProcess()
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_mergeShowState, "Show", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void ShowSoulMatSlot(int _1, SoulItemInfo _1)
	{
		m_soulMatIcon[_1].ShowInfo(_1, _1, Rarity.Rarity_None);
		m_soulMatProp[_1].ShowSoulItem(_1);
		RefreshLockState();
		if (_1 != null)
		{
			int num = (_1 + 1) % 2;
			if (m_soulMatIcon[num].SlotItem == null)
			{
				SetCurrentSlot(num);
			}
		}
	}

	public void UpdateResultInfo(long _1)
	{
		bool flag = ShowCost();
		if (_1 > 0)
		{
			m_btnMergeState.SetToUIStateExtra("Grey", true);
			SoulItemInfo soulItemInfo = m_playerContext.GamePlayer._0024lcD<SoulItemInfo>(_1);
			if (soulItemInfo != null)
			{
				m_soulRes.ShowInfo(soulItemInfo, 0, Rarity.Rarity_None);
				m_btnMergeState.SetToUIStateExtra("Again", true);
				return;
			}
		}
		if (m_soulMatIcon[0].SlotItem == null || m_soulMatIcon[1].SlotItem == null)
		{
			m_soulRes.ShowInfo(null, 0, Rarity.Rarity_None);
			m_btnMergeState.SetToUIStateExtra("Grey");
			return;
		}
		ConfigDataSoulStoneInfo configDataSoulStoneInfo = ConfigDataLoader.Instance.GetConfigDataSoulStoneInfo(m_soulMatIcon[0].SlotItem.m_itemId);
		SoulItemInfo soulItemInfo2 = new SoulItemInfo(m_soulMatIcon[0].SlotItem.m_type, configDataSoulStoneInfo.BaseTemplateId, 0L);
		soulItemInfo2.InstanceId = 0L;
		soulItemInfo2.AdvanceProperties.Clear();
		m_soulRes.ShowInfo(soulItemInfo2, 0, Rarity.Rarity_None);
		if (flag)
		{
			m_btnMergeState.SetToUIStateExtra("Normal");
		}
		else
		{
			m_btnMergeState.SetToUIStateExtra("Grey");
		}
	}

	public void SetCurrentSlot(int _1)
	{
		m_slotIndex = _1;
		for (int i = 0; i < m_soulMatIcon.Length; i++)
		{
			m_soulMatIcon[i].ShowFrame(i == _1);
		}
	}

	public bool ShowCost()
	{
		KeyValuePair<int, ConfigDataSoulRemakeMaterialInfo> keyValuePair = ConfigDataHelper.ConfigDataLoader.GetAllConfigDataSoulRemakeMaterialInfo().FirstOrDefault();
		if (keyValuePair.Value == null || keyValuePair.Value.MaterialList.Count == 0)
		{
			m_txtMergeMatCost.text = "0";
			return true;
		}
		int num = m_playerContext.GamePlayer._0024MOd(keyValuePair.Value.MaterialList.get_Item(0).ItemId, keyValuePair.Value.MaterialList.get_Item(0).ItemType);
		int count = keyValuePair.Value.MaterialList.get_Item(0).Count;
		if (count > num)
		{
			m_txtMergeMatCost.text = $"{UIUtility.AddColorTag(num.ToString(), Color.red)}/{count}";
		}
		else
		{
			m_txtMergeMatCost.text = $"{num}/{count}";
		}
		UIUtility.SetItemIcon(m_imgMergeMat, keyValuePair.Value.MaterialList.get_Item(0).ItemId, keyValuePair.Value.MaterialList.get_Item(0).ItemType);
		return count <= num;
	}

	public void UpdateView(long _1, bool _1)
	{
		SaveSuhunLocalData(!IsMergeUI, _1: false);
		ChangeToggleState(_1: true);
		m_lockPropertieID = -1;
		ShowSoulMatSlot(0, null);
		ShowSoulMatSlot(1, null);
		UpdateResultInfo(_1);
		SetCurrentSlot(0);
		if (_1)
		{
			ClearSelection();
		}
		UpdateLeftPanel(_1: true);
	}

	public void RefreshFilterContent()
	{
		ShowSoullist();
		if (m_filterCtrl.mbShow)
		{
			m_filterCtrl.RefreshContent(m_nofilterbagItems);
		}
	}

	public void UpdateSuHun(bool _1, bool _1)
	{
		ChangeToggleState(_1: false);
		if (_1)
		{
			LoadSuhunLocalData();
			m_filterCtrl.SetSelectIds(m_suhunLocalFilterData.SoulTypeIds);
			m_sortAndFilterCtrl.SetFilterData(m_suhunLocalFilterData.DicFilterValues);
		}
		m_suhunData.UpdateMaterial();
		UpdateLeftPanel(_1);
		UpdateSuHunRightPanel();
	}

	public void UpdateSuHunResult(SoulItemInfo _1)
	{
		m_curListSoulItem = null;
		m_suhunData.Init();
		m_suhunData.m_resultInstanceID = _1.InstanceId;
		UpdateSuHun(true, true);
	}

	public void CleanCache()
	{
		m_returnSortBtn.SetActiveSafely(_1: false);
		m_slotIndex = 0;
		m_isAscend = 1;
		m_curListSoulItem = null;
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

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_backButton.onClick.AddListener(OnBackBtnCb);
		m_sortButton.onClick.AddListener(OnSortBtnCb);
		m_filterSuitButton.onClick.AddListener(OnFilterSuitBtnCb);
		m_btnSortOrder.onClick.AddListener(OnSortBtnOrderCb);
		m_returnSortBtn.onClick.AddListener(() =>
		{
			CloseHelperPanel();
		});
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
		m_sortAndFilterCtrl = SoulFilterPanel_V2.CreateCtrl(base.gameObject.transform);
		m_sortAndFilterCtrl.OnClose = OnFilterItemClose;
		m_sortAndFilterCtrl.SetButtonClickListener("m_closeBtn", OnCloseSortItemfilter);
		m_filterCtrl.SetActiveSafely(_1: false);
		m_sortAndFilterCtrl.SetActiveSafely(_1: false);
		m_soulMatIcon[0] = GameObjectUtility.AddControllerToGameObject<InsertSoulIconUIController>(m_slot1Obj);
		m_soulMatIcon[1] = GameObjectUtility.AddControllerToGameObject<InsertSoulIconUIController>(m_slot2Obj);
		m_soulMatIcon[0].OnEventShowOpenSlot += OnSoulItemCb;
		m_soulMatIcon[1].OnEventShowOpenSlot += OnSoulItemCb;
		m_soulRes = GameObjectUtility.AddControllerToGameObject<InsertSoulIconUIController>(m_slotMergeObj);
		m_soulRes.OnEventShowOpenSlot += OnSoulItemCb;
		m_soulMatProp[0] = GameObjectUtility.AddControllerToGameObject<MergeSoulPropUICtrl>(m_soulLeftProp);
		m_soulMatProp[1] = GameObjectUtility.AddControllerToGameObject<MergeSoulPropUICtrl>(m_soulRightProp);
		m_soulMatProp[0].onLockPropAction = OnLockPropAction;
		m_soulMatProp[1].onLockPropAction = OnLockPropAction;
		m_originFilterText = m_txtfilterBtn.text;
		m_btnMerge.AddClickListener(OnMerge);
		m_btnCostMat.AddClickListener(OnShowMat);
		NotifySuHunBindComplete();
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
		IEnumerable<SoulItemInfo> enumerable = m_playerContext.GamePlayer._0024NOd<SoulItemInfo>(ItemType.ItemType_Soul);
		m_iTotalSoulCount = enumerable.Count();
		m_bagItems.Clear();
		ClearSoulTip();
		m_itemCtrlList.Clear();
		m_nofilterbagItems.Clear();
		foreach (SoulItemInfo item in enumerable)
		{
			m_playerContext.GamePlayer._0024zCD(item.InstanceId);
			if (item.ItemConfig == null || item.Config == null)
			{
				continue;
			}
			Predicate<SoulItemInfo> predicate = CanAddToShowListOfMerge;
			if (!IsMergeUI)
			{
				predicate = CanAddToShowListOfSuHun;
			}
			if (predicate(item))
			{
				m_nofilterbagItems.Add(item);
				SoulItemInfo soulItemInfo = item;
				if ((m_filterCtrl.IsSelectionEmpty() || m_filterCtrl.CheckIsSelected(soulItemInfo.Config.SoulNameId)) && SoulFilterPlanFilterUIUtil.MatchSoulFilterPlan(soulItemInfo, m_sortAndFilterCtrl.FilterPlanData.DicFilterValues))
				{
					m_bagItems.Add(item);
				}
			}
		}
		if (m_bagItems.Count > 0)
		{
			m_emptyDescText.SetActiveSafely(_1: false);
			m_bagItems.Sort((SoulItemInfo soulItemInfo2, SoulItemInfo soulItemInfo3) =>
			{
				int num2 = CompareBool(IsCurrenOperateType(soulItemInfo2), IsCurrenOperateType(soulItemInfo3));
				return (num2 != 0) ? (m_isAscend * num2) : SoulFilterPlanFilterUIUtil.SoulListItemCompare(soulItemInfo2, soulItemInfo3, SoulFilterPlanFilterUIUtil.GetSortType(m_sortAndFilterCtrl.FilterPlanData), m_isAscend);
			});
		}
		else
		{
			m_emptyDescText.SetActiveSafely(_1: true);
		}
		if (!m_bagItems.Contains(m_curListSoulItem))
		{
			m_curListSoulItem = null;
		}
		int num = 20;
		int count = m_bagItems.Count;
		int totalCount = ((count > num) ? count : num);
		m_loopScrollView.totalCount = totalCount;
		if (_1)
		{
			m_loopScrollView.RefillCells();
		}
		else
		{
			Vector2 normalizedPosition = m_loopScrollView.normalizedPosition;
			m_loopScrollView.RefillCells(m_loopScrollView.StartItemIndex, _1: false);
			m_loopScrollView.normalizedPosition = normalizedPosition;
		}
		UpdateSortInfo();
	}

	private bool CanAddToShowListOfMerge(SoulItemInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1.ItemConfig.Rarity != Rarity.Rarity_SSR)
		{
			return false;
		}
		if (_1.Level > 1)
		{
			return false;
		}
		if (m_soulMatIcon[0].SlotItem == _1)
		{
			return false;
		}
		if (m_soulMatIcon[1].SlotItem == _1)
		{
			return false;
		}
		return true;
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

	public void OnCloseSucPanel()
	{
		UpdateItemCtrlLockState();
	}

	public void OnResConfirm(UIControllerBase _1)
	{
		SoulStoneMergeMakeResNetTask soulStoneMergeMakeResNetTask = new SoulStoneMergeMakeResNetTask(m_resCtrl.m_SoulInstanceID);
		soulStoneMergeMakeResNetTask.EventOnStop += (Task task) =>
		{
			SoulStoneMergeMakeResNetTask soulStoneMergeMakeResNetTask2 = task as SoulStoneMergeMakeResNetTask;
			if (soulStoneMergeMakeResNetTask2.Result == 0)
			{
				m_resCtrl.Close();
				if (soulStoneMergeMakeResNetTask2.m_resItems.Count > 0)
				{
					ShowRewardUITask.StartUITask(soulStoneMergeMakeResNetTask2.m_resItems, _1: false, () =>
					{
						BagUtilty.TryShowBagSoulFullWarning(BelongTask.CurrentIntent);
					});
				}
				m_resInstanceID = soulStoneMergeMakeResNetTask2.m_selinstanceId;
				UpdateView(soulStoneMergeMakeResNetTask2.m_selinstanceId, _1: false);
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(soulStoneMergeMakeResNetTask2.Result);
			}
		};
		soulStoneMergeMakeResNetTask.Start();
	}

	public void ShowResSouls(List<SoulItemInfo> _1, SoulItemInfo _1)
	{
		m_resCtrl.ShowResult(_1, _1);
	}

	public bool CanSetToCurrentSlot(SoulItemInfo _1)
	{
		for (int i = 0; i < m_soulMatIcon.Length; i++)
		{
			if (i != m_slotIndex && m_soulMatIcon[i].SlotItem != null)
			{
				if (m_soulMatIcon[i].SlotItem.Config.SuitGroupId != _1.Config.SuitGroupId)
				{
					return false;
				}
				if (m_soulMatIcon[i].SlotItem.Config.SoulType != _1.Config.SoulType)
				{
					return false;
				}
			}
		}
		return true;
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
			commonItemIconUIController.ShowFrame(m_curListSoulItem == m_bagItems.get_Item(itemIndex));
			commonItemIconUIController.SetDark(IsDark(m_bagItems.get_Item(itemIndex)));
			if (!m_itemCtrlList.Contains(commonItemIconUIController))
			{
				m_itemCtrlList.Add(commonItemIconUIController);
			}
			if (IsGenerateInstance(m_bagItems.get_Item(itemIndex).InstanceId))
			{
				SoulTipController soulTipController = BindTipToObj(commonItemIconUIController);
				if (soulTipController != null)
				{
					if (!m_itemTipCtrlList.Contains(soulTipController))
					{
						m_itemTipCtrlList.Add(soulTipController);
					}
					soulTipController.ShowNew();
				}
			}
			else
			{
				SoulTipController tipFromObj = GetTipFromObj(commonItemIconUIController);
				if (tipFromObj != null)
				{
					tipFromObj.ShowEmpty();
				}
			}
			if (!IsMergeUI)
			{
				SuHunLeftItemFillOtherInfo(commonItemIconUIController);
			}
		}
		else
		{
			commonItemIconUIController.SetNoItemInfo();
			commonItemIconUIController.SetNoItemState(_1: true);
			SoulTipController tipFromObj2 = GetTipFromObj(commonItemIconUIController);
			if (tipFromObj2 != null)
			{
				tipFromObj2.ShowEmpty();
			}
		}
	}

	private void OnBagItemClick(UIControllerBase _1)
	{
		CommonItemIconUIController commonItemIconUIController = _1 as CommonItemIconUIController;
		if (commonItemIconUIController == null || commonItemIconUIController.BagItem == null)
		{
			return;
		}
		AudioPlayUtility.PlaySoundIndependently("UI_Character_BingRen_ZhuHunItem_Click");
		if (!(commonItemIconUIController.BagItem is SoulItemInfo))
		{
			return;
		}
		if (m_curListSoulItem != commonItemIconUIController.BagItem)
		{
			foreach (CommonItemIconUIController itemCtrl in m_itemCtrlList)
			{
				itemCtrl.ShowFrame(_1: false);
			}
			commonItemIconUIController.ShowFrame(_1: true);
			m_curListSoulItem = commonItemIconUIController.BagItem as SoulItemInfo;
		}
		if (m_curListSoulItem != null && IsGenerateInstance(m_curListSoulItem.InstanceId))
		{
			ClearGenerateInstance(m_curListSoulItem.InstanceId);
			SoulTipController tipFromObj = GetTipFromObj(commonItemIconUIController);
			if (tipFromObj != null)
			{
				tipFromObj.ShowEmpty();
			}
		}
		OnLeftSoulItemClick(commonItemIconUIController);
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

	private void UpdateSortInfo()
	{
		_ = string.Empty;
		CharacterUIUtility.SetSortText(m_sortButton, m_sortAndFilterCtrl);
		m_txtfilterBtn.text = (m_filterCtrl.IsSelectionEmpty() ? m_originFilterText : m_filterCtrl.GetShowNameString());
	}

	private void OnFilterBtnCb()
	{
		m_sortAndFilterCtrl.Show();
		m_returnSortBtn.SetActiveSafely(_1: true);
	}

	private void OnFilterSuitBtnCb()
	{
		AudioPlayUtility.PlaySoundIndependently("UI_Characteri_TongHun_Show");
		m_filterCtrl.Show(null, m_nofilterbagItems);
		m_returnSortBtn.SetActiveSafely(_1: true);
	}

	private void OnSortBtnCb()
	{
		if (m_sortAndFilterCtrl.mbShow)
		{
			m_sortAndFilterCtrl.Close(_1: false);
			return;
		}
		m_sortAndFilterCtrl.Show();
		m_returnSortBtn.SetActiveSafely(_1: true);
	}

	private void OnSortBtnOrderCb()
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
		UpdateSortInfo();
	}

	private void OnCloseSortItemfilter(UIControllerBase _1)
	{
		CloseHelperPanel();
	}

	private void CloseHelperPanel(bool _1 = false)
	{
		if (m_sortAndFilterCtrl.mbShow)
		{
			m_sortAndFilterCtrl.Close(_1);
		}
		if (m_filterCtrl.mbShow)
		{
			m_filterCtrl.Close(_1);
		}
		m_returnSortBtn.SetActiveSafely(_1: false);
	}

	public void OnShowMat()
	{
		KeyValuePair<int, ConfigDataSoulRemakeMaterialInfo> keyValuePair = ConfigDataHelper.ConfigDataLoader.GetAllConfigDataSoulRemakeMaterialInfo().FirstOrDefault();
		if (keyValuePair.Value != null || keyValuePair.Value.MaterialList.Count > 0)
		{
			int num = m_playerContext.GamePlayer._0024MOd(keyValuePair.Value.MaterialList.get_Item(0).ItemId, keyValuePair.Value.MaterialList.get_Item(0).ItemType);
			int count = keyValuePair.Value.MaterialList.get_Item(0).Count;
			ItemGetApproachUITask.StartUITask(keyValuePair.Value.MaterialList.get_Item(0).ItemType, keyValuePair.Value.MaterialList.get_Item(0).ItemId, BelongTask.CurrentIntent, count - num);
		}
	}

	public void OnMerge()
	{
		if (m_btnMergeState.GetCurrentUIState() != null && m_btnMergeState.GetCurrentUIState().StateName == "Again")
		{
			m_curListSoulItem = m_soulRes.SlotItem;
			m_slotIndex = 0;
			EquipSoulItem();
		}
		else if (m_soulMatIcon[0].SlotItem != null && m_soulMatIcon[1].SlotItem != null)
		{
			if (m_soulMatIcon[0].SlotItem.Config.SuitGroupId != m_soulMatIcon[1].SlotItem.Config.SuitGroupId)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SoulMergeSuitNotMatch);
			}
			else if (m_soulMatIcon[0].SlotItem.Config.SoulType != m_soulMatIcon[1].SlotItem.Config.SoulType)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SoulMergePropNotMatch);
			}
			else if (EventOnMerge != null)
			{
				EventOnMerge(m_soulMatIcon[0].SlotItem.InstanceId, m_soulMatIcon[1].SlotItem.InstanceId, m_lockPropertieID);
			}
		}
	}

	public void OnAddMat()
	{
		KeyValuePair<int, ConfigDataSoulRemakeMaterialInfo> keyValuePair = ConfigDataHelper.ConfigDataLoader.GetAllConfigDataSoulRemakeMaterialInfo().FirstOrDefault();
		if (keyValuePair.Value != null && keyValuePair.Value.MaterialList.Count != 0)
		{
			ItemGetApproachUITask.StartUITask(keyValuePair.Value.MaterialList.get_Item(0).ItemType, keyValuePair.Value.MaterialList.get_Item(0).ItemId, BelongTask.CurrentIntent);
		}
	}

	public void OnSoulItemCb(InsertSoulIconUIController _1)
	{
		if (_1 == m_soulRes)
		{
			if (_1.SlotItem != null)
			{
				SoulStoneDesTask soulStoneDesTask = SoulStoneDesTask.StartTask(_1.SlotItem, _1.gameObject);
				if (_1.SlotItem.InstanceId > 0)
				{
					soulStoneDesTask.OnCloseUI = OnSoulDesClose;
				}
			}
			return;
		}
		SetCurrentSlot(_1.SlotIndex);
		AudioPlayUtility.PlaySoundIndependently("UI_Character_BingRen_JingHunSlot_Click");
		if (_1.SlotItem != null)
		{
			SoulStoneDesTask soulStoneDesTask2 = SoulStoneDesTask.StartTask(null, _1.SlotItem, BelongTask.CurrentIntent, SoulStoneDesTask.ItemForgeMode.SoulMergeMode);
			soulStoneDesTask2.OnUnLoad = OnUninstallBtnCb;
			soulStoneDesTask2.OnCloseUI = OnSoulDesClose;
			soulStoneDesTask2.OnDragStep = OnDesDrag;
		}
	}

	public void OnLockPropAction(PropertiesId _1)
	{
		if (m_lockPropertieID < 0)
		{
			m_lockPropertieID = (int)_1;
			m_soulMatProp[0].SetLockProp(_1);
			m_soulMatProp[1].SetLockProp(_1);
		}
		else if (_1 == (PropertiesId)m_lockPropertieID)
		{
			RefreshLockState();
		}
		else
		{
			Debug.LogWarning("InValid OnLockPropAction " + _1);
			RefreshLockState();
		}
	}

	public void RefreshLockState()
	{
		m_soulMatProp[0].UpdateLockState(m_soulMatIcon[1].SlotItem);
		m_soulMatProp[1].UpdateLockState(m_soulMatIcon[0].SlotItem);
		m_lockPropertieID = -1;
	}

	private void OnBackBtnCb()
	{
		if (EventOnBackCb != null)
		{
			EventOnBackCb();
		}
	}

	private void OnChangeBtnCb()
	{
		AudioPlayUtility.PlaySoundIndependently("UI_Character_BingRen_ZhuHun_Install");
		if (m_curListSoulItem == null)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_Soul_insert_tip2);
		}
		else if (m_playerContext.GamePlayer._0024zCD(m_curListSoulItem.InstanceId))
		{
			MessageBox.Show(ConfigDataUtils._0024KGb(StringTableId.StringTableId_SoulMergeTip1), () =>
			{
				EquipSoulItem();
			}, null);
		}
		else
		{
			EquipSoulItem();
		}
	}

	private void EquipSoulItem()
	{
		ShowSoulMatSlot(m_slotIndex, m_curListSoulItem);
		SetCurrentSlot(m_slotIndex);
		m_curListSoulItem = null;
		ShowSoullist(_1: true);
		UpdateResultInfo(0L);
	}

	private void OnUninstallBtnCb()
	{
		AudioPlayUtility.PlaySoundIndependently("UI_Character_BingRen_ZhuHun_Uninstall");
		ShowSoulMatSlot(m_slotIndex, null);
		UpdateResultInfo(0L);
		ShowSoullist(_1: true);
	}

	private void OnSoulDesClose(PointerEventData _1)
	{
		UpdateItemCtrlLockState();
		if (_1 != null && _1.pointerCurrentRaycast.gameObject != null)
		{
			StartCoroutine(DelayAutoClick(_1));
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
				component.SetDark(IsDark(soulItemInfo));
			}
		}
		if (m_mergeUIType == SoulMergeUITask.SoulMergeUIType.Su)
		{
			m_suHunStateCtrl.SetToUIStateExtra((m_suhunData.MaterialCount() != 0 && m_suhunData.GetSuhunLabelInsIdList().Count == m_suhunData.MaterialCount()) ? "Lock" : "Unlock");
			m_suHunCtrl.UpdateMaterialState(m_suhunData, m_suhunLocalFilterData);
		}
	}

	private void OnFilterClose(bool _1)
	{
		m_txtfilterBtn.text = (m_filterCtrl.IsSelectionEmpty() ? m_originFilterText : m_filterCtrl.GetShowNameString());
		m_returnSortBtn.SetActiveSafely(_1: false);
		if (_1)
		{
			ShowSoullist(_1: true);
			SaveSuhunLocalData(!IsMergeUI, _1: false);
		}
	}

	private void OnFilterItemWatch(ConfigDataSoulSuitInfo _1, List<SoulItemInfo> _1)
	{
		if (EventOnWatchSoulGetApproach != null)
		{
			EventOnWatchSoulGetApproach(_1, _1);
		}
	}

	private void OnFilterItemClose()
	{
		m_returnSortBtn.SetActiveSafely(_1: false);
		ShowSoullist(_1: true);
		if (m_mergeUIType == SoulMergeUITask.SoulMergeUIType.Su)
		{
			m_suHunCtrl.UpdateMaterialState(m_suhunData, m_suhunLocalFilterData);
			SaveSuhunLocalData(!IsMergeUI, _1: false);
		}
	}

	private void OnSortSel()
	{
		CloseHelperPanel();
		ShowSoullist(_1: true);
		UpdateSortInfo();
	}

	public static bool CanAddToShowListOfSuHun(SoulItemInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1.ItemConfig.Rarity != Rarity.Rarity_SSR)
		{
			return false;
		}
		if (_1.Level > 1)
		{
			return false;
		}
		return true;
	}

	private void UpdateLeftPanel(bool _1)
	{
		CloseHelperPanel(_1: true);
		m_returnSortBtn.SetActiveSafely(_1: false);
		if (m_isAscend == -1)
		{
			m_uiSortOrderState.SetToUIStateExtra("Up");
		}
		else
		{
			m_uiSortOrderState.SetToUIStateExtra("Down");
		}
		ShowSoullist(_1);
	}

	private void UpdateSuHunRightPanel()
	{
		m_buyButton.SetActiveSafely(m_suhunData.MaterialCount() > 0);
		m_suHunStateCtrl.SetToUIStateExtra((m_suhunData.MaterialCount() != 0 && m_suhunData.GetSuhunLabelInsIdList().Count == m_suhunData.MaterialCount()) ? "Lock" : "Unlock");
		m_clearSuHunSelectBtnGray.SetGrayState(m_suhunData.MaterialCount() == 0);
		m_clearSuHunSelectBtn.interactable = m_suhunData.MaterialCount() > 0;
		SuHunCtrl.ShowView(m_suhunData, m_suhunLocalFilterData);
	}

	private void ClearSelection()
	{
		m_sortAndFilterCtrl.OnReset();
		m_filterCtrl.ClearSelections();
		m_txtfilterBtn.text = m_originFilterText;
	}

	private void NotifySuHunBindComplete()
	{
		m_suHunButton.onClick.AddListener(OnSuHunTabButtonClick);
		m_heHunButton.onClick.AddListener(OnHeHunTabButtonClick);
		m_buyButton.onClick.AddListener(OnBuySoulBtnClick);
		m_clearSuHunSelectBtn.onClick.AddListener(OnClearSuhunSelectBtnClick);
		m_suHunStateBtn.onClick.AddListener(OnSuHunLableAllBtnClick);
	}

	private void OnLeftSoulItemClick(CommonItemIconUIController _1)
	{
		SoulItemInfo soulItemInfo = _1.BagItem as SoulItemInfo;
		bool num = IsMergeUI && CanSetToCurrentSlot(soulItemInfo);
		bool flag = !IsMergeUI && m_suhunData.MaterialCount() == 0;
		bool flag2 = !IsMergeUI && m_suhunData.MaterialCount() > 0;
		if (num)
		{
			SoulStoneDesTask soulStoneDesTask = SoulStoneDesTask.StartTask(m_curListSoulItem, m_soulMatIcon[m_slotIndex].SlotItem, BelongTask.CurrentIntent, SoulStoneDesTask.ItemForgeMode.SoulMergeMode);
			soulStoneDesTask.OnChange = OnChangeBtnCb;
			soulStoneDesTask.OnCloseUI = OnSoulDesClose;
			soulStoneDesTask.OnDragStep = OnDesDrag;
		}
		else if (flag)
		{
			SoulStoneDesTask soulStoneDesTask2 = SoulStoneDesTask.StartTask(m_curListSoulItem, null, BelongTask.CurrentIntent, SoulStoneDesTask.ItemForgeMode.SoulMergeMode);
			soulStoneDesTask2.OnChange = TryAddSuHunItem;
			soulStoneDesTask2.OnCloseUI = OnSoulDesClose;
			soulStoneDesTask2.OnDragStep = OnDesDrag;
		}
		else
		{
			SoulStoneDesTask.StartTask(m_curListSoulItem, _1.gameObject).OnCloseUI = OnSoulDesClose;
		}
		if (flag2)
		{
			TryAddSuHunItem();
		}
	}

	private void OnSuhunRightItemTipClick(CommonItemIconUIController _1)
	{
		SoulStoneDesTask.StartTask(_1.BagItem as SoulItemInfo, _1.gameObject, SoulStoneDesTask.ItemForgeMode.SoulTipRwdMode).OnCloseUI = OnSoulDesClose;
	}

	private void SuHunLeftItemFillOtherInfo(CommonItemIconUIController _1)
	{
		if (_1.BagItem is SoulItemInfo soulItemInfo)
		{
			bool num = m_suhunData.MaterialCount() > 0 && IsCurrenOperateType(soulItemInfo);
			SoulFilterPlanFilterUIUtil.GetFilterKeepPropIds(m_sortAndFilterCtrl.FilterPlanData.DicFilterValues, ref m_keepPropIdList);
			bool flag = num || m_keepPropIdList.Count > 0;
			_1.m_suHunDummy.SetActiveSafely(flag);
			if (flag)
			{
				PropertySuHunCtrl.SuHunItemFillPropGroup(_1, m_suhunData.MarkPropList, m_keepPropIdList, m_suhunData.HaveMaterial(soulItemInfo.InstanceId));
			}
		}
	}

	private void TryAddSuHunItem()
	{
		if (m_curListSoulItem == null)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_Soul_insert_tip2);
		}
		else
		{
			if (!IsCurrenOperateType(m_curListSoulItem))
			{
				return;
			}
			bool flag = !m_suhunData.HaveMaterial(m_curListSoulItem.InstanceId);
			bool flag2 = m_playerContext.GamePlayer._0024zCD(m_curListSoulItem.InstanceId);
			bool flag3 = false;
			List<SoulPlanInfo> list = null;
			if (!flag2 & flag)
			{
				list = m_playerContext.GamePlayer._0024bvD(m_curListSoulItem.InstanceId);
				if (list != null && list.Count > 0)
				{
					flag3 = true;
				}
			}
			if ((flag2 | flag3) & flag)
			{
				if (flag2)
				{
					MessageBox.Show(ConfigDataUtils._0024KGb(StringTableId.StringTableId_SoulDuanHunTip1), () =>
					{
						ChangeSuHunItem(m_curListSoulItem);
					}, null);
				}
				else if (flag3)
				{
					MessageBox.Show(string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_SoulSetTip8), list.get_Item(0).m_name), () =>
					{
						ChangeSuHunItem(m_curListSoulItem);
					}, null);
				}
			}
			else
			{
				ChangeSuHunItem(m_curListSoulItem);
			}
		}
	}

	private void ChangeSuHunItem(SoulItemInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		bool flag = false;
		if (m_suhunData.HaveMaterial(_1.InstanceId))
		{
			DelSuHunItem(_1);
		}
		else
		{
			if (m_suhunData.IsMaterialFull())
			{
				return;
			}
			AudioPlayUtility.PlaySoundIndependently("UI_Character_BingRen_ZhuHun_Install");
			flag = m_suhunData.MaterialCount() == 0;
			m_suhunData.AddMaterial(_1.InstanceId);
		}
		UpdateSuHun(_1: false, flag);
	}

	private void DelSuHunItem(SoulItemInfo _1)
	{
		if (_1 != null)
		{
			AudioPlayUtility.PlaySoundIndependently("UI_Character_BingRen_ZhuHun_Install");
			m_suhunData.DelMaterial(_1.InstanceId);
			UpdateSuHun(false, false);
		}
	}

	private void OnSuHunTabButtonClick()
	{
		if (EventOnToggleBtnClick != null)
		{
			EventOnToggleBtnClick(SoulMergeUITask.SoulMergeUIType.Su);
		}
	}

	private void OnHeHunTabButtonClick()
	{
		if (EventOnToggleBtnClick != null)
		{
			EventOnToggleBtnClick(SoulMergeUITask.SoulMergeUIType.Merge);
		}
	}

	private void OnSuHunButtonClick()
	{
		if (EventOnSuHunBtnClick != null)
		{
			EventOnSuHunBtnClick(m_suhunData.MaterialList, m_suhunData.LockPropList(), m_suhunData.StillCanLockPropList(), m_suhunData.GetUseMaterialStr(), m_suhunData.IsSlimMode);
		}
	}

	private void OnQuickInputButtonClick()
	{
		SoulSuPutQuickUITask.StartUITask(m_suhunData.SoulTemplateId, m_suhunData.MaterialList.Count, m_suhunData.IsSlimMode, null, OnQuickInputConfirm, m_suhunData.m_quickInputPropIds);
	}

	private void OnModeChangeButtonClick()
	{
		m_suhunData.ChangMode(!m_suhunData.IsSlimMode);
		UpdateSuHun(false, false);
	}

	private void OnLockPropButtonClick(PropertiesId _1)
	{
		bool flag = m_suhunData.IsPropLock(_1);
		if (!flag && m_suhunData.IsPropLockFull())
		{
			TipWindowUITask.ShowTipWindow(string.Format(StringTableId.StringTableId_SoulSuHunMaxPropCount.GetString(), m_suhunData.GetMaxLockCount()));
			return;
		}
		if (!flag && !m_suhunData.CanPropLock(_1))
		{
			if (m_suhunData.IsPropLockFull())
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_OB69SoulDuanHunErrorPropFull);
			}
			else
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_OB69SoulDuanHunErrorProp);
			}
			return;
		}
		bool flag2 = false;
		if ((!flag) ? m_suhunData.AddLockProp(_1) : m_suhunData.DelLockProp(_1))
		{
			AudioPlayUtility.PlaySoundIndependently("UI_Character_BingRen_ZhuHun_Install");
			UpdateSuHun(false, false);
		}
	}

	private void OnBuySoulBtnClick()
	{
		if (EventOnBuySoulItem != null)
		{
			EventOnBuySoulItem(m_suhunData.SoulTemplateId);
		}
	}

	private void OnClearSuhunSelectBtnClick()
	{
		m_suhunData.Init();
		UpdateSuHun(false, false);
	}

	private void OnSuHunLableAllBtnClick()
	{
		if (m_suhunData.MaterialCount() == 0)
		{
			return;
		}
		List<long> list = null;
		int label = 0;
		List<long> suhunLabelInsIdList = m_suhunData.GetSuhunLabelInsIdList();
		if (suhunLabelInsIdList.Count == m_suhunData.MaterialCount())
		{
			list = suhunLabelInsIdList;
		}
		else
		{
			list = m_suhunData.MaterialList;
			label = 6;
		}
		if (list == null || list.Count < 1)
		{
			return;
		}
		ItemLabelNetTask itemLabelNetTask = new ItemLabelNetTask(list, label);
		itemLabelNetTask.EventOnStop += (Task task) =>
		{
			if (task is ItemLabelNetTask { IsNetworkError: false } itemLabelNetTask2)
			{
				if (itemLabelNetTask2.Result == 0)
				{
					TipWindowUITask.ShowTipWindow((label != 0) ? StringTableId.StringTableId_SoulArrangeTip5 : StringTableId.StringTableId_SoulArrangeTip15);
					UpdateItemCtrlLockState();
				}
				else
				{
					CommonUtility.ShowErrorCodeStringInfo(itemLabelNetTask2.Result);
				}
			}
			else
			{
				Debug.LogError("ComposeItemNetTask is null or error !");
			}
		};
		itemLabelNetTask.Start();
	}

	private void OnItemGetApproach(int _1, int _1)
	{
		if (EventOnItemGetApproach != null)
		{
			EventOnItemGetApproach(_1, _1);
		}
	}

	private void OnQuickInputConfirm(List<SoulItemInfo> _1, List<PropertiesId> _1)
	{
		m_suhunData.QuickInputMaterialAndProp(_1, _1);
		int num = _1?.Count ?? 0;
		bool flag = false;
		for (int i = 0; i < num; i++)
		{
			if (!m_suhunData.LockPropList().Contains((int)_1.get_Item(i)))
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SoulDuanHunTip2);
		}
		m_curListSoulItem = null;
		UpdateSuHun(false, true);
	}

	private void ChangeToggleState(bool _1)
	{
		bool flag = UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_Suhun, _1: false);
		m_suHunButton.SetActiveSafely(flag);
		if (!_1 && !flag)
		{
			_1 = true;
		}
		m_mergeUIType = ((!_1) ? SoulMergeUITask.SoulMergeUIType.Su : SoulMergeUITask.SoulMergeUIType.Merge);
		m_filterCtrl.IsShowSuhunGroup = !_1;
		m_toggleCtrl.SetToUIStateExtra(_1 ? "HeHun" : "SuHun", true, false);
	}

	private bool IsGenerateInstance(long _1)
	{
		if (_1 != m_resInstanceID)
		{
			return _1 == m_suhunData.m_resultInstanceID;
		}
		return true;
	}

	private void ClearGenerateInstance(long _1)
	{
		if (m_resInstanceID == _1)
		{
			m_resInstanceID = 0L;
		}
		if (m_suhunData.m_resultInstanceID == _1)
		{
			m_suhunData.m_resultInstanceID = 0L;
		}
	}

	private bool IsDark(SoulItemInfo _1)
	{
		if (IsMergeUI)
		{
			if (IsCurrenOperateType(_1))
			{
				return GameStaticVar.gamePlayer._0024zCD(_1.InstanceId);
			}
			return true;
		}
		return !IsCurrenOperateType(_1);
	}

	private bool IsCurrenOperateType(SoulItemInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (IsMergeUI)
		{
			for (int i = 0; i < m_soulMatIcon.Length; i++)
			{
				if (m_soulMatIcon[i].SlotItem != null)
				{
					if (m_soulMatIcon[i].SlotItem.Config.SuitGroupId != _1.Config.SuitGroupId)
					{
						return false;
					}
					if (m_soulMatIcon[i].SlotItem.Config.SoulType != _1.Config.SoulType)
					{
						return false;
					}
				}
			}
		}
		else if (m_suhunData.MaterialCount() > 0)
		{
			long num = m_suhunData.MaterialList.get_Item(0);
			SoulItemInfo soulItemInfo = GameStaticVar.gamePlayer._0024lcD<SoulItemInfo>(num);
			if (soulItemInfo == null)
			{
				Debug.LogError("ERROR: suhun material insid= not in itembag " + num);
				return false;
			}
			if (soulItemInfo.Config.SuitGroupId == _1.Config.SuitGroupId)
			{
				return soulItemInfo.Config.SoulType == _1.Config.SoulType;
			}
			return false;
		}
		return true;
	}

	public void SaveSuhunLocalData(bool _1, bool _1)
	{
		if (m_suhunLocalFilterData != null)
		{
			if (_1)
			{
				m_suhunLocalFilterData.SetFilterValues(m_sortAndFilterCtrl.FilterPlanData.DicFilterValues);
				m_suhunLocalFilterData.SetSoulTypeIds(m_filterCtrl.GetSelectIds());
			}
			if (_1)
			{
				LocalUserConfig.Instance.SaveSuHunData(m_suhunData, m_suhunLocalFilterData, m_suhunLocalFilterData.SoulTypeIds);
				m_suhunLocalFilterData = null;
			}
		}
	}

	private void LoadSuhunLocalData()
	{
		if (m_suhunLocalFilterData == null)
		{
			SoulFilterPlanUIData suHunFilterData = LocalUserConfig.Instance.Data.SuHunFilterData;
			if (suHunFilterData != null)
			{
				m_suhunLocalFilterData = new SoulFilterPlanUIData(suHunFilterData.DicFilterValues, suHunFilterData.SoulTypeIds);
			}
			else
			{
				m_suhunLocalFilterData = new SoulFilterPlanUIData();
			}
			if (LocalUserConfig.Instance.Data.SuHunData != null)
			{
				m_suhunData = LocalUserConfig.Instance.Data.SuHunData.CopyData();
			}
		}
	}
}
