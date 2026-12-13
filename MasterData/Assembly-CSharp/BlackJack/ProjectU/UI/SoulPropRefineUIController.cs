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
using FixMath.NET;
using MarchingBytes;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class SoulPropRefineUIController : UIControllerBase
{
	private ConfigDataCharacterBaseInfo m_CfgBaseInfo;

	private List<SoulItemInfo> allsoulitemtofilter = new List<SoulItemInfo>(128);

	public SoulPropRefineUITask BelongTask;

	private List<RaycastResult> mRCastResults = new List<RaycastResult>();

	public Action<ConfigDataSoulSuitInfo, List<SoulItemInfo>> EventOnWatchSoulGetApproach;

	public string m_soulTipItemPool = "SoulTipItem";

	public GameObject m_iconTemplateGo;

	public int m_isAscend = 1;

	public List<SoulItemInfo> m_bagItems = new List<SoulItemInfo>();

	public int m_iTotalSoulCount;

	public List<SoulItemInfo> m_nofilterbagItems = new List<SoulItemInfo>();

	public List<CommonItemIconUIController> m_itemCtrlList = new List<CommonItemIconUIController>();

	public List<SoulTipController> m_itemTipCtrlList = new List<SoulTipController>();

	public bool m_bHasTong;

	private UIItemList<PropertyRefineItemCtrl> m_PropItems = new UIItemList<PropertyRefineItemCtrl>();

	private SoulItemListFilterController m_filterCtrl;

	private SoulFilterPanel_V2 m_sortAndFilterCtrl;

	private InsertSuccessPanelUICtrl m_sucCtrl;

	private string m_originFilterText;

	public SoulItemInfo m_curListSoulItem;

	public long m_soulInstanceID;

	public SoulBigIcon m_curBigIcon;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./Margin/SoulIntensifyItemListPanel/SoulIntensifyInfo/ItemGroup/TitleGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtSoulName;

	[AutoBind("./Margin/SoulIntensifyItemListPanel/SoulIntensifyInfo/ItemGroup/DescScrollView/Viewport/Content/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtSoulDes;

	[AutoBind("./Margin/SoulIntensifyItemListPanel/SoulIntensifyInfo/ItemGroup/LockState", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnLock;

	[AutoBind("./Margin/SoulIntensifyItemListPanel/SoulIntensifyInfo/ItemGroup/LockState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateLock;

	[AutoBind("./Margin/SoulIntensifyItemListPanel/SoulIntensifyInfo/ItemGroup/RefuseState", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnDiscard;

	[AutoBind("./Margin/SoulIntensifyItemListPanel/SoulIntensifyInfo/ItemGroup/RefuseState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateDiscard;

	[AutoBind("./Margin/SoulIntensifyItemListPanel/SoulIntensifyInfo/ItemGroup/Progress", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateProgress;

	[AutoBind("./Margin/SoulIntensifyItemListPanel/SoulIntensifyInfo/ItemGroup/Progress/ProgressBroup/ProgressBar", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_Progress;

	[AutoBind("./Margin/SoulIntensifyItemListPanel/SoulIntensifyInfo/ItemGroup/Progress/TextProgress", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtProgress;

	[AutoBind("./Margin/SoulIntensifyItemListPanel/SoulIntensifyInfo/ItemGroup/Progress/ProgressBroup/ProgressBarBase", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_ProgressAdd;

	[AutoBind("./Margin/SoulIntensifyItemListPanel/SoulIntensifyInfo/ItemGroup/Progress/TextPgAdd", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtProgressAdd;

	[AutoBind("./Margin/SoulIntensifyItemListPanel/SoulIntensifyInfo/ItemGroup/Progress/TextNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtLevel;

	[AutoBind("./Margin/SoulIntensifyItemListPanel/SoulIntensifyInfo/ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateItemGrp;

	[AutoBind("./Margin/SoulIntensifyItemListPanel/SoulIntensifyInfo/SoulIntensifyResult", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateItemRes;

	[AutoBind("./Margin/SoulIntensifyItemListPanel/SoulIntensifyInfo/SoulIntensifyResult/PropretyGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_propRoot;

	[AutoBind("./Margin/SoulIntensifyItemListPanel/SoulIntensifyInfo/SoulIntensifyResult/PropretyGroup/PropretyItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_propItemObj;

	[AutoBind("./Margin/SoulIntensifyItemListPanel/SoulIntensifyInfo/ConsumePanel", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goConsume;

	[AutoBind("./Margin/SoulIntensifyItemListPanel/SoulIntensifyInfo/ConsumePanel/SoulIntensifyButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnRefine;

	[AutoBind("./Margin/SoulIntensifyItemListPanel/SoulIntensifyInfo/ConsumePanel/SoulIntensifyButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateRefine;

	[AutoBind("./Margin/SoulIntensifyItemListPanel/SoulIntensifyInfo/ConsumePanel/ItemButton1", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnMat;

	[AutoBind("./Margin/SoulIntensifyItemListPanel/SoulIntensifyInfo/ConsumePanel/ItemButton1/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtMatCost;

	[AutoBind("./Margin/SoulIntensifyItemListPanel/SoulIntensifyInfo/ConsumePanel/ItemButton1/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgMatCost;

	[AutoBind("./Margin/SoulIntensifyItemListPanel/SoulIntensifyInfo/Selecting", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goSelect;

	[AutoBind("./Margin/SoulIntensifyItemListPanel/SoulIntensifyInfo/Selecting/SelectingButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnSelect;

	[AutoBind("./Margin/SoulIntensifyItemListPanel/SoulIntensifyInfo/Selecting/SelectingButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateSel;

	[AutoBind("./Margin/SoulIntensifyItemListPanel/SoulIntensifyInfo/Full", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goFull;

	[AutoBind("./Margin/SoulIntensifyItemListPanel/ItemList/ItemListScrollView/EmptyDesc", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_emptyDesc;

	[AutoBind("./Margin/SoulIntensifyItemListPanel/ItemList/ItemListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_listItemPool;

	[AutoBind("./Margin/SoulIntensifyItemListPanel/ItemList/ItemListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public LoopVerticalScrollRect m_loopScrollView;

	[AutoBind("./Margin/SoulIntensifyItemListPanel/ItemList/ItemListScrollView/ItemRoot", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_listScrollViewItemTemplateRoot;

	[AutoBind("./Margin/SoulIntensifyItemListPanel/SoulIntensifyInfo/ItemGroup/ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy1Obj;

	[AutoBind("./SortList", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_filterItemPanel;

	[AutoBind("./TongHunList", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_filterPanel;

	[AutoBind("./Margin/SoulIntensifyItemListPanel/ItemList/SortButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_sortButton;

	[AutoBind("./Margin/SoulIntensifyItemListPanel/ItemList/SortButton/TextNormal", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtsortBtn;

	[AutoBind("./Margin/SoulIntensifyItemListPanel/ItemList/ChooseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_filterSuitButton;

	[AutoBind("./Margin/SoulIntensifyItemListPanel/ItemList/ChooseButton/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtfilterBtn;

	[AutoBind("./Margin/SoulIntensifyItemListPanel/ReturnBgImage", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_returnSortBtn;

	[AutoBind("./Margin/SoulIntensifyItemListPanel/ItemList/OrdertButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnSortOrder;

	[AutoBind("./Margin/SoulIntensifyItemListPanel/ItemList/OrdertButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_uiSortOrderState;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_ExplainButton;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./Margin/SoulIntensifyItemListPanel/SoulIntensifyInfo/ConsumePanel/TextNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtRate;

	public ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public event Action EventOnBackCb;

	public event Action<long> EventOnRefineCb;

	public event Action<long, int> EventOnSelectCb;

	public UIProcess CreateShowPanelState()
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, "Show", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateProp(long _1)
	{
		m_soulInstanceID = _1;
		RefreshProp();
	}

	public void RefreshProp()
	{
		if (m_soulInstanceID > 0)
		{
			m_curListSoulItem = m_playerContext.GamePlayer._0024lcD<SoulItemInfo>(m_soulInstanceID);
		}
	}

	public void UpdateView()
	{
		m_sortAndFilterCtrl.OnReset();
		m_filterCtrl.ClearSelections();
		m_txtfilterBtn.text = m_originFilterText;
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
		ShowSoullist(_1: true);
		ShowCurItemInfo();
		ShowProp();
	}

	public void UpdateCurrentView()
	{
		ShowSoullist();
		ShowCurItemInfo();
		ShowProp();
	}

	public void RefreshCurItem()
	{
		ShowCurItemInfo();
		ShowProp();
	}

	public void CleanCache()
	{
		m_returnSortBtn.SetActiveSafely(_1: false);
		m_soulInstanceID = 0L;
		m_isAscend = 1;
		m_curListSoulItem = null;
	}

	public void RefreshFilterContent()
	{
		UpdateCurrentView();
		if (m_filterCtrl.mbShow)
		{
			m_filterCtrl.RefreshContent(m_nofilterbagItems);
		}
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
		GameObject asset = AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath);
		m_iconTemplateGo = GameObjectInstanteUtil.Instantiate(asset);
		PrefabControllerCreater.CreateAllControllers(m_iconTemplateGo);
		m_iconTemplateGo.transform.SetParent(m_listScrollViewItemTemplateRoot.transform, worldPositionStays: false);
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_soulItemResPath));
		PrefabControllerCreater.CreateAllControllers(gameObject);
		gameObject.transform.SetParent(m_itemDummy1Obj.transform, worldPositionStays: false);
		m_curBigIcon = GameObjectUtility.AddControllerToGameObject<SoulBigIcon>(gameObject);
		m_curBigIcon.SetActiveSafely(_1: false);
		m_listItemPool.GetPoolInfoByName("bagItem").prefab = m_iconTemplateGo;
		m_listItemPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
		m_listItemPool.CreatePools();
		m_PropItems.Create(m_propRoot, m_propRoot.transform, m_propItemObj, 10);
		m_filterCtrl = SoulItemListFilterController.CreateCtrl(base.gameObject.transform);
		m_filterCtrl.OnClose = OnFilterClose;
		m_filterCtrl.OnWatch = OnFilterItemWatch;
		m_sortAndFilterCtrl = SoulFilterPanel_V2.CreateCtrl(base.gameObject.transform);
		m_sortAndFilterCtrl.OnClose = OnFilterItemClose;
		m_sortAndFilterCtrl.SetButtonClickListener("m_closeBtn", OnCloseSortItemfilter);
		CloseHelperPanel(_1: true);
		m_filterCtrl.SetActiveSafely(_1: false);
		m_sortAndFilterCtrl.SetActiveSafely(_1: false);
		m_originFilterText = m_txtfilterBtn.text;
		m_btnRefine.AddClickListener(OnRefineBtnCb);
		m_btnSelect.AddClickListener(OnSelectCb);
		m_btnDiscard.AddClickListener(OnDiscard);
		m_btnLock.AddClickListener(OnLock);
		m_btnMat.AddClickListener(OnMat);
	}

	public void OnDiscard()
	{
		if (m_curListSoulItem == null)
		{
			return;
		}
		ItemDiscardNetTask itemDiscardNetTask = new ItemDiscardNetTask(m_curListSoulItem.InstanceId, !m_curListSoulItem.PreDiscard);
		itemDiscardNetTask.EventOnStop += (Task task) =>
		{
			if (task is ItemDiscardNetTask { IsNetworkError: false } itemDiscardNetTask2)
			{
				if (itemDiscardNetTask2.Result == 0)
				{
					if (isActiveAndEnabled)
					{
						UpdateLockState();
					}
					bool flag = false;
					if (itemDiscardNetTask2.m_isDiscard)
					{
						List<SoulPlanInfo> list = (GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024bvD(m_curListSoulItem.InstanceId);
						if (list != null && list.Count > 0)
						{
							TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_SoulSetTip8), list.get_Item(0).m_name));
							flag = true;
						}
					}
					if (!flag)
					{
						TipWindowUITask.ShowTipWindow(itemDiscardNetTask2.m_isDiscard ? ConfigDataUtils._0024KGb(StringTableId.StringTableId_BagDisCardTip1) : ConfigDataUtils._0024KGb(StringTableId.StringTableId_BagDisCardTip2));
					}
				}
				else
				{
					CommonUtility.ShowErrorCodeStringInfo(itemDiscardNetTask2.Result);
				}
			}
			else
			{
				Debug.LogError("SoupPropRefine::OnDiscard error!");
			}
		};
		itemDiscardNetTask.Start();
	}

	public void OnLock()
	{
		if (m_curListSoulItem == null)
		{
			return;
		}
		ItemLockNetTask itemLockNetTask = new ItemLockNetTask(m_curListSoulItem.InstanceId, !m_curListSoulItem.IsLocked);
		itemLockNetTask.EventOnStop += (Task task) =>
		{
			if (task is ItemLockNetTask { IsNetworkError: false } itemLockNetTask2)
			{
				if (itemLockNetTask2.Result == 0)
				{
					if (isActiveAndEnabled)
					{
						UpdateLockState();
					}
					if (m_curListSoulItem.IsLocked)
					{
						TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SoulLock);
					}
					else
					{
						TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SoulUnlock);
					}
				}
				else
				{
					CommonUtility.ShowErrorCodeStringInfo(itemLockNetTask2.Result);
				}
			}
			else
			{
				Debug.LogError("OnLockSwith error!");
			}
		};
		itemLockNetTask.Start();
	}

	public void OnMat()
	{
		ConfigDataSoulRedefineInfo configDataSoulRedefineInfo = ConfigDataLoader.Instance.GetConfigDataSoulRedefineInfo(1);
		if (configDataSoulRedefineInfo != null)
		{
			int num = m_playerContext.GamePlayer._0024MOd(configDataSoulRedefineInfo.MaterialList.get_Item(0).ItemId, configDataSoulRedefineInfo.MaterialList.get_Item(0).ItemType);
			int count = configDataSoulRedefineInfo.MaterialList.get_Item(0).Count;
			if (count > num)
			{
				ItemGetApproachUITask.StartUITask(configDataSoulRedefineInfo.MaterialList.get_Item(0).ItemType, configDataSoulRedefineInfo.MaterialList.get_Item(0).ItemId, BelongTask.CurrentIntent, count - num);
			}
			else
			{
				ItemGetApproachUITask.StartUITask(configDataSoulRedefineInfo.MaterialList.get_Item(0).ItemType, configDataSoulRedefineInfo.MaterialList.get_Item(0).ItemId, BelongTask.CurrentIntent);
			}
		}
	}

	private void ShowSoullist(bool _1 = false)
	{
		IEnumerable<SoulItemInfo> enumerable = m_playerContext.GamePlayer._0024NOd<SoulItemInfo>(ItemType.ItemType_Soul);
		m_iTotalSoulCount = enumerable.Count();
		m_bagItems.Clear();
		m_itemCtrlList.Clear();
		m_nofilterbagItems.Clear();
		foreach (SoulItemInfo item in enumerable)
		{
			m_playerContext.GamePlayer._0024zCD(item.InstanceId);
			if (item.ItemConfig != null && item.ItemConfig.Rarity >= Rarity.Rarity_SSR && item.Config != null)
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
			m_emptyDesc.SetActiveSafely(_1: false);
			m_bagItems.Sort((SoulItemInfo soulItemInfo2, SoulItemInfo soulItemInfo3) => SoulFilterPlanFilterUIUtil.SoulListItemCompare(soulItemInfo2, soulItemInfo3, SoulFilterPlanFilterUIUtil.GetSortType(m_sortAndFilterCtrl.FilterPlanData), m_isAscend));
		}
		else
		{
			m_emptyDesc.SetActiveSafely(_1: true);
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
			m_loopScrollView.RefillCells(m_loopScrollView.StartItemIndex);
			m_loopScrollView.normalizedPosition = normalizedPosition;
		}
		UpdateSortInfo();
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
			if (!m_itemCtrlList.Contains(commonItemIconUIController))
			{
				m_itemCtrlList.Add(commonItemIconUIController);
			}
		}
		else
		{
			commonItemIconUIController.SetNoItemInfo();
			commonItemIconUIController.SetNoItemState(_1: true);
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
		ShowCurItemInfo();
		ShowProp();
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

	private void ShowCurItemInfo()
	{
		if (m_curListSoulItem != null)
		{
			m_soulInstanceID = m_curListSoulItem.InstanceId;
			m_stateItemGrp.SetToUIStateExtra("Normal");
			m_curBigIcon.ShowSoul(m_curListSoulItem);
			m_curBigIcon.SetActiveSafely(_1: true);
			UpdateLockState();
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(m_curListSoulItem.m_itemId);
			m_txtSoulDes.text = ConfigDataUtils._0024kGb(configDataItemInfo.ItemDescStrKey);
			m_txtSoulName.text = ConfigDataUtils._0024kGb(configDataItemInfo.ItemNameStrKey);
			m_txtLevel.text = m_curListSoulItem.Level.ToString();
			UpdateRefineInfo();
		}
		else
		{
			m_stateItemGrp.SetToUIStateExtra("None");
			m_curBigIcon.SetActiveSafely(_1: true);
			m_curBigIcon.ShowSoul(null);
		}
		UpdateSortInfo();
	}

	public void UpdateRefineInfo()
	{
		int num = m_playerContext.GamePlayer._0024pCD();
		Image progress = m_Progress;
		float fillAmount = (m_ProgressAdd.fillAmount = (float)num / 100f);
		progress.fillAmount = fillAmount;
		m_txtProgress.text = $"{num}%";
		m_txtProgressAdd.text = "";
		if (num >= 100)
		{
			m_stateProgress.SetToUIStateExtra("Full");
		}
		else
		{
			m_stateProgress.SetToUIStateExtra("Normal");
		}
		ConfigDataSoulRedefineInfo configDataSoulRedefineInfo = ConfigDataLoader.Instance.GetConfigDataSoulRedefineInfo(1);
		if (configDataSoulRedefineInfo != null)
		{
			int num3 = m_playerContext.GamePlayer._0024MOd(configDataSoulRedefineInfo.MaterialList.get_Item(0).ItemId, configDataSoulRedefineInfo.MaterialList.get_Item(0).ItemType);
			int count = configDataSoulRedefineInfo.MaterialList.get_Item(0).Count;
			if (count > num3)
			{
				m_txtMatCost.text = $"{UIUtility.AddColorTag(num3.ToString(), Color.red)}/{count}";
			}
			else
			{
				m_txtMatCost.text = $"{num3}/{count}";
			}
			UIUtility.SetItemIcon(m_imgMatCost, configDataSoulRedefineInfo.MaterialList.get_Item(0).ItemId, configDataSoulRedefineInfo.MaterialList.get_Item(0).ItemType);
			if (m_curListSoulItem.m_redefineLockPropertyId > 0)
			{
				m_txtRate.text = $"{(int)Math.Round((float)(m_playerContext.GamePlayer._0024QOd(m_curListSoulItem.InstanceId) * new Fix64(100)))}%";
			}
		}
	}

	public void UpdateLockState()
	{
		if (!m_playerContext.GamePlayer._0024zCD(m_curListSoulItem.InstanceId) && !m_curListSoulItem.IsLocked)
		{
			m_stateDiscard.SetToUIStateExtra(m_curListSoulItem.PreDiscard ? "Lock" : "Unlock");
		}
		else
		{
			m_stateDiscard.SetActiveSafely(_1: false);
		}
		m_stateLock.SetToUIStateExtra(m_curListSoulItem.IsLocked ? "Lock" : "Unlock");
	}

	private void UpdateSortInfo()
	{
		_ = string.Empty;
		CharacterUIUtility.SetSortText(m_sortButton, m_sortAndFilterCtrl);
	}

	public void ShowProp()
	{
		m_PropItems.ClearItem();
		if (m_curListSoulItem == null || m_curListSoulItem.AdvanceProperties == null)
		{
			m_stateItemRes.SetToUIStateExtra("None");
			m_goFull.SetActive(value: false);
			m_goConsume.SetActive(value: false);
			m_goSelect.SetActive(value: true);
			m_stateSel.SetToUIStateExtra("Grey");
			return;
		}
		m_stateItemRes.SetToUIStateExtra("Normal");
		int redefineLockPropertyId = m_curListSoulItem.RedefineLockPropertyId;
		Dictionary<int, ConfigDataSoulLevelInfo> allConfigDataSoulLevelInfo = ConfigDataLoader.Instance.GetAllConfigDataSoulLevelInfo();
		ConfigDataSoulLevelInfo configDataSoulLevelInfo = ConfigDataLoader.Instance.GetConfigDataSoulLevelInfo(m_curListSoulItem.Level);
		IOrderedEnumerable<KeyValuePair<int, ConfigDataSoulLevelInfo>> source = allConfigDataSoulLevelInfo.OrderBy((KeyValuePair<int, ConfigDataSoulLevelInfo> keyValuePair2) => keyValuePair2.Key);
		int i;
		for (i = 0; i < m_curListSoulItem.AdvanceProperties.Count; i++)
		{
			PropertyRefineItemCtrl propertyRefineItemCtrl = m_PropItems.CreateItem();
			KeyValuePair<int, ConfigDataSoulLevelInfo> keyValuePair = source.FirstOrDefault((KeyValuePair<int, ConfigDataSoulLevelInfo> keyValuePair2) => keyValuePair2.Value.UnlockCount > i);
			if (configDataSoulLevelInfo.UnlockCount > i)
			{
				int num = m_playerContext.GamePlayer._0024SOd(m_curListSoulItem, (int)m_curListSoulItem.AdvanceProperties.get_Item(i).Id);
				if (redefineLockPropertyId > 0)
				{
					propertyRefineItemCtrl.ShowProp(m_curListSoulItem.AdvanceProperties.get_Item(i), 0, redefineLockPropertyId != (int)m_curListSoulItem.AdvanceProperties.get_Item(i).Id, num);
				}
				else
				{
					propertyRefineItemCtrl.ShowProp(m_curListSoulItem.AdvanceProperties.get_Item(i), 0, SoulUIUtil.IsPropFull(m_curListSoulItem, m_curListSoulItem.AdvanceProperties.get_Item(i).Id, m_curListSoulItem.AdvanceProperties.get_Item(i).Value), num);
				}
			}
			else if (keyValuePair.Value != null)
			{
				propertyRefineItemCtrl.ShowProp(m_curListSoulItem.AdvanceProperties.get_Item(i), keyValuePair.Value.ID);
			}
			else
			{
				propertyRefineItemCtrl.ShowProp(m_curListSoulItem.AdvanceProperties.get_Item(i));
			}
			propertyRefineItemCtrl.onSel = OnSelProp;
		}
		UpdatePropLockState();
	}

	public void UpdatePropLockState()
	{
		int redefineLockPropertyId = m_curListSoulItem.m_redefineLockPropertyId;
		int num = 0;
		bool flag = false;
		for (int i = 0; i < m_PropItems.m_ItemList.Count; i++)
		{
			if (m_PropItems.m_ItemList.get_Item(i).mPropID == (PropertiesId)redefineLockPropertyId)
			{
				m_PropItems.m_ItemList.get_Item(i).SetSelLock();
				num = m_PropItems.m_ItemList.get_Item(i).mValue;
				flag = true;
				break;
			}
		}
		m_goFull.SetActive(value: false);
		m_goConsume.SetActive(value: false);
		m_goSelect.SetActive(value: false);
		if (flag && SoulUIUtil.IsPropFull(m_curListSoulItem, (PropertiesId)redefineLockPropertyId, num))
		{
			m_goFull.SetActiveSafely(_1: true);
		}
		else if (flag)
		{
			m_goConsume.SetActiveSafely(_1: true);
			if (CheckRefineCost())
			{
				m_stateRefine.SetToUIStateExtra("Normal");
			}
			else
			{
				m_stateRefine.SetToUIStateExtra("Grey");
			}
		}
		else
		{
			m_goSelect.SetActiveSafely(_1: true);
			m_stateSel.SetToUIStateExtra("Grey");
		}
	}

	public bool CheckRefineCost()
	{
		if (m_curListSoulItem == null)
		{
			return false;
		}
		ConfigDataSoulRedefineInfo configDataSoulRedefineInfo = ConfigDataLoader.Instance.GetConfigDataSoulRedefineInfo(1);
		if (configDataSoulRedefineInfo == null)
		{
			return true;
		}
		int num = m_playerContext.GamePlayer._0024MOd(configDataSoulRedefineInfo.MaterialList.get_Item(0).ItemId, configDataSoulRedefineInfo.MaterialList.get_Item(0).ItemType);
		if (configDataSoulRedefineInfo.MaterialList.get_Item(0).Count > num)
		{
			return false;
		}
		return true;
	}

	public void OnSelProp(PropertyRefineItemCtrl _1)
	{
		if (m_curListSoulItem.m_redefineLockPropertyId <= 0)
		{
			for (int i = 0; i < m_PropItems.m_ItemList.Count; i++)
			{
				m_PropItems.m_ItemList.get_Item(i).SetSel(_1 == m_PropItems.m_ItemList.get_Item(i));
			}
			m_stateSel.SetToUIStateExtra("Normal");
		}
	}

	public void ShowRefineRes(bool _1)
	{
		UpdateRefineInfo();
		ShowProp();
		int redefineLockPropertyId = m_curListSoulItem.m_redefineLockPropertyId;
		if (redefineLockPropertyId <= 0)
		{
			return;
		}
		for (int i = 0; i < m_PropItems.m_ItemList.Count; i++)
		{
			if (redefineLockPropertyId == (int)m_PropItems.m_ItemList.get_Item(i).mPropID)
			{
				m_PropItems.m_ItemList.get_Item(i).ShowRefineRes(_1);
			}
		}
	}

	private void OnFilterBtnCb()
	{
		m_sortAndFilterCtrl.Show();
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

	private void OnFilterSuitBtnCb()
	{
		AudioPlayUtility.PlaySoundIndependently("UI_Characteri_TongHun_Show");
		m_filterCtrl.Show(null, m_nofilterbagItems);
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
		if (m_sortAndFilterCtrl.mbShow | _1)
		{
			m_sortAndFilterCtrl.Close(_1);
		}
		if (m_filterCtrl.mbShow | _1)
		{
			m_filterCtrl.Close(_1);
		}
		m_returnSortBtn.SetActiveSafely(_1: false);
	}

	private void Pause()
	{
	}

	private void OnBackBtnCb()
	{
		if (EventOnBackCb != null)
		{
			EventOnBackCb();
		}
	}

	private void OnSelectCb()
	{
		if (m_curListSoulItem == null)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_Soul_insert_tip2);
			return;
		}
		int num = -1;
		int num2 = 0;
		for (int i = 0; i < m_PropItems.m_ItemList.Count; i++)
		{
			if (m_PropItems.m_ItemList.get_Item(i).mbSel)
			{
				num = (int)m_PropItems.m_ItemList.get_Item(i).mPropID;
				num2 = m_PropItems.m_ItemList.get_Item(i).mValue;
				break;
			}
		}
		if (num < 0)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SoulPropRefineWarning2);
		}
		else if (SoulUIUtil.IsPropFull(m_curListSoulItem, (PropertiesId)num, num2))
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SoulPropRefineWarning3);
		}
		else if (EventOnSelectCb != null)
		{
			EventOnSelectCb(m_curListSoulItem.InstanceId, num);
		}
	}

	private void OnRefineBtnCb()
	{
		if (m_curListSoulItem == null)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_Soul_insert_tip2);
			return;
		}
		ConfigDataSoulRedefineInfo configDataSoulRedefineInfo = ConfigDataLoader.Instance.GetConfigDataSoulRedefineInfo(1);
		if (configDataSoulRedefineInfo != null)
		{
			int num = m_playerContext.GamePlayer._0024MOd(configDataSoulRedefineInfo.MaterialList.get_Item(0).ItemId, configDataSoulRedefineInfo.MaterialList.get_Item(0).ItemType);
			int count = configDataSoulRedefineInfo.MaterialList.get_Item(0).Count;
			if (count > num)
			{
				ItemGetApproachUITask.StartUITask(configDataSoulRedefineInfo.MaterialList.get_Item(0).ItemType, configDataSoulRedefineInfo.MaterialList.get_Item(0).ItemId, BelongTask.CurrentIntent, count - num);
				return;
			}
		}
		if (EventOnRefineCb != null)
		{
			EventOnRefineCb(m_curListSoulItem.InstanceId);
		}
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
			}
		}
	}

	private void OnFilterClose(bool _1)
	{
		m_txtfilterBtn.text = (m_filterCtrl.IsSelectionEmpty() ? m_originFilterText : m_filterCtrl.GetShowNameString());
		m_returnSortBtn.SetActiveSafely(_1: false);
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

	private void OnFilterItemClose()
	{
		m_returnSortBtn.SetActiveSafely(_1: false);
		ShowSoullist(_1: true);
	}

	private void OnSortSel()
	{
		CloseHelperPanel();
		ShowSoullist(_1: true);
		UpdateSortInfo();
	}
}
