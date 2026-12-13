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
using Google.Protobuf.Collections;
using MarchingBytes;
using ProjectU.LogicBase.Common;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class SoulPackSetBuildUIController : UIControllerBase
{
	private SoulPlanInfo DefPlan = new SoulPlanInfo();

	private List<SoulItemInfo> listSouls = new List<SoulItemInfo>(3);

	private ConfigDataCharacterBaseInfo m_CfgBaseInfo;

	private Dictionary<PropertiesId, Fix64> m_lastPropMap = new Dictionary<PropertiesId, Fix64>(EqualityComparer.m_propertiesIdComparer);

	private Dictionary<PropertiesId, Fix64> m_curPropMap = new Dictionary<PropertiesId, Fix64>(EqualityComparer.m_propertiesIdComparer);

	private int m_curSuitCount;

	private List<SoulItemInfo> allsoulitemtofilter = new List<SoulItemInfo>(128);

	public static SoulPlanInfo s_LastEditPlan;

	public SoulPackSetBuildUITask BelongTask;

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

	private UIItemList<PropertyItemCtrl> m_PropItems = new UIItemList<PropertyItemCtrl>();

	private SoulItemListFilterController m_filterCtrl;

	private SoulFilterPanel_V2 m_sortAndFilterCtrl;

	private string m_originFilterText;

	public SoulItemInfo m_curListSoulItem;

	public List<InsertSoulIconUIController> m_soulIconLst = new List<InsertSoulIconUIController>();

	public int PlanInstanceID;

	public SoulPlanInfo m_planInfo;

	public SoulPlanInfo m_origplanInfo;

	public int m_slotIndex;

	private CharacterDetailDataType m_charType;

	private EquipSeparatorType m_equipType;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./Margin/InsetItemListPanel/InsetInfo/InsetResult/DescScrollView/Viewport/Content/DescGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_desstate;

	[AutoBind("./Margin/InsetItemListPanel/InsetInfo/InsetResult/DescScrollView/Viewport/Content/DescGroup/InfoItem1", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_suit2state;

	[AutoBind("./Margin/InsetItemListPanel/InsetInfo/InsetResult/DescScrollView/Viewport/Content/DescGroup/InfoItem1/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_suit2Text;

	[AutoBind("./Margin/InsetItemListPanel/InsetInfo/InsetResult/DescScrollView/Viewport/Content/DescGroup/InfoItem2", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_suit4state;

	[AutoBind("./Margin/InsetItemListPanel/InsetInfo/InsetResult/DescScrollView/Viewport/Content/DescGroup/InfoItem2/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_suit4Text;

	[AutoBind("./Margin/InsetItemListPanel/InsetInfo/InsetResult/DescScrollView/Viewport/Content/DescGroup/NameGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./Margin/InsetItemListPanel/InsetInfo/InsetResult/DescScrollView/Viewport/Content/PropertyGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_propRoot;

	[AutoBind("./Margin/InsetItemListPanel/InsetInfo/InsetResult/DescScrollView/Viewport/Content/PropertyGroup/PropItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_propItemObj;

	[AutoBind("./Margin/InsetItemListPanel/InsetInfo/InsetResult/DescScrollView/Viewport/Content/PropertyGroup/NoneText", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_propnone;

	[AutoBind("./Margin/InsetItemListPanel/InsetInfo/SlotGroup/Slot3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_slot3Obj;

	[AutoBind("./Margin/InsetItemListPanel/InsetInfo/SlotGroup/Slot2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_slot2Obj;

	[AutoBind("./Margin/InsetItemListPanel/InsetInfo/SlotGroup/Slot1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_slot1Obj;

	[AutoBind("./SortGroupPanel", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goSortPanel;

	[AutoBind("./Margin/InsetItemListPanel/InsetInfo/TitleGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtName;

	[AutoBind("./Margin/InsetItemListPanel/InsetInfo/TitleGroup/ChangeNameButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnChangeName;

	[AutoBind("./Margin/InsetItemListPanel/ItemList/SortButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_sortButton;

	[AutoBind("./Margin/InsetItemListPanel/ItemList/SortButton/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtSortBtn;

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

	[AutoBind("./TongHunList", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_filterPanel;

	[AutoBind("./SortList", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_filterItemPanel;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_ExplainButton;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./Margin/InsetItemListPanel/InsetInfo/SaveButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_saveButton;

	public ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public event Action EventOnBackCb;

	public UIProcess CreateShowPanelState()
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, "Show", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateProp(SoulPlanInfo _1)
	{
		s_LastEditPlan = (m_origplanInfo = _1);
		m_planInfo = _1._0024Imb();
		PlanInstanceID = _1.m_instanceId;
		m_slotIndex = 0;
	}

	public void RefreshProp()
	{
		m_origplanInfo = (m_planInfo = null);
		SoulPlanInfo soulPlanInfo = m_playerContext.GamePlayer._0024sae(PlanInstanceID);
		if (soulPlanInfo != null)
		{
			s_LastEditPlan = (m_origplanInfo = soulPlanInfo);
			m_planInfo = soulPlanInfo._0024Imb();
		}
	}

	public void UpdateView(SoulPlanInfo _1, CharacterDetailDataType _1, EquipSeparatorType _1)
	{
		m_charType = _1;
		m_equipType = _1;
		if (_1 == null)
		{
			_1 = DefPlan;
			_1.m_name = ConfigDataUtils._0024nGb(StringTableId.StringTableId_SoulSetDefName);
			_1.m_instanceId = 0;
			Array.Clear(_1.m_soulInstanceIds, 0, _1.m_soulInstanceIds.Length);
		}
		UpdateProp(_1);
		if (m_planInfo == null)
		{
			Debug.LogError("Missing SoulPlan");
			return;
		}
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
		ShowInsertInfo();
		ShowProp();
	}

	public void UpdateCurrentView()
	{
		if (m_planInfo == null)
		{
			Debug.LogError("Missing SoulPlan: " + PlanInstanceID);
			return;
		}
		m_curListSoulItem = null;
		ShowSoullist();
		ShowProp();
		ShowInsertInfo();
	}

	public void RefreshFilterContent()
	{
		ShowSoullist();
		ShowProp();
		ShowInsertInfo();
		if (m_filterCtrl.mbShow)
		{
			m_filterCtrl.RefreshContent(m_nofilterbagItems);
		}
	}

	public void CleanCache()
	{
		m_returnSortBtn.SetActiveSafely(_1: false);
		m_isAscend = 1;
		m_curListSoulItem = null;
		m_planInfo = null;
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
		m_listItemPool.GetPoolInfoByName("bagItem").prefab = m_iconTemplateGo;
		m_listItemPool.GetPoolInfoByName(m_soulTipItemPool).prefab = m_soulTipObj;
		m_soulTipObj.transform.SetParent(m_listScrollViewItemTemplateRoot.transform, worldPositionStays: false);
		m_soulTipObj.SetActive(value: false);
		m_listItemPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
		m_listItemPool.CreatePools();
		m_PropItems.Create(m_propRoot, m_propRoot.transform, m_propItemObj, 10);
		m_filterCtrl = SoulItemListFilterController.CreateCtrl(gameObject.transform);
		m_filterCtrl.OnClose = OnFilterClose;
		m_filterCtrl.OnWatch = OnFilterItemWatch;
		m_sortAndFilterCtrl = SoulFilterPanel_V2.CreateCtrl(gameObject.transform);
		m_sortAndFilterCtrl.OnClose = OnFilterItemClose;
		m_sortAndFilterCtrl.SetButtonClickListener("m_closeBtn", OnCloseSortItemfilter);
		m_filterItemPanel.SetActiveSafely(_1: true);
		m_filterItemPanel.SetActiveSafely(_1: false);
		m_filterCtrl.SetActiveSafely(_1: false);
		m_sortAndFilterCtrl.SetActiveSafely(_1: false);
		m_originFilterText = m_txtfilterBtn.text;
		m_saveButton.AddClickListener(OnSave);
		m_btnChangeName.AddClickListener(OnChangeName);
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
		IEnumerable<SoulItemInfo> enumerable = m_playerContext.GamePlayer._0024Rtd<SoulItemInfo>(ItemType.ItemType_Soul);
		m_iTotalSoulCount = enumerable.Count();
		m_bagItems.Clear();
		ClearSoulTip();
		m_itemCtrlList.Clear();
		m_nofilterbagItems.Clear();
		listSouls.Clear();
		for (int i = 0; i < m_planInfo.m_soulInstanceIds.Length; i++)
		{
			listSouls.Add(m_playerContext.GamePlayer._0024JhD<SoulItemInfo>(m_planInfo.m_soulInstanceIds[i]));
		}
		foreach (SoulItemInfo item in enumerable)
		{
			if (item.ItemConfig != null && !listSouls.Contains(item))
			{
				m_nofilterbagItems.Add(item);
				SoulItemInfo soulItemInfo = item;
				if ((m_filterCtrl.IsSelectionEmpty() || m_filterCtrl.CheckIsSelected(soulItemInfo.Config.SoulNameId)) && SoulFilterPlanFilterUIUtil.MatchSoulFilterPlan(soulItemInfo, m_sortAndFilterCtrl.FilterPlanData.DicFilterValues))
				{
					m_bagItems.Add(item);
				}
			}
		}
		m_nofilterbagItems.AddRange(listSouls);
		if (m_bagItems.Count > 0)
		{
			m_emptyDescText.SetActiveSafely(_1: false);
			m_bagItems.Sort((SoulItemInfo soulItemInfo2, SoulItemInfo soulItemInfo3) => SoulFilterPlanFilterUIUtil.SoulListItemCompare(soulItemInfo2, soulItemInfo3, SoulFilterPlanFilterUIUtil.GetSortType(m_sortAndFilterCtrl.FilterPlanData), m_isAscend, (SoulItemInfo soulItemInfo4, SoulItemInfo soulItemInfo5) => SoulFilterPlanFilterUIUtil.SoulTongCompareFunc(soulItemInfo4, soulItemInfo5, listSouls)));
		}
		else
		{
			m_emptyDescText.SetActiveSafely(_1: true);
		}
		m_iconTemplateGo.SetActiveSafely(_1: false);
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
		m_bHasTong = CheckTong();
		UpdateItemCtrlsState();
	}

	public bool CheckTong()
	{
		_ = GameManager.Instance.PlayerContext;
		for (int i = 0; i < m_bagItems.Count; i++)
		{
			SoulItemInfo soulItemInfo = m_bagItems.get_Item(i);
			if (SoulUIUtil.IsActiveSoulSuit(listSouls, soulItemInfo))
			{
				return true;
			}
		}
		return false;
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

	public bool CanWeaponInlaySoul(SoulItemInfo _1, int _1)
	{
		ConfigDataSoulStoneInfo configDataSoulStoneInfo = ConfigDataLoader.Instance.GetConfigDataSoulStoneInfo(_1.m_itemId);
		if (configDataSoulStoneInfo.SoulType != SoulStoneType.SoulStoneType_None)
		{
			for (int i = 0; i < listSouls.Count; i++)
			{
				if (i != _1)
				{
					SoulItemInfo soulItemInfo = listSouls.get_Item(i);
					if (soulItemInfo != null && soulItemInfo.Config.SoulType == configDataSoulStoneInfo.SoulType)
					{
						return false;
					}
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
			commonItemIconUIController.SetItemInfo(m_bagItems.get_Item(itemIndex), _1: false, m_charType);
			commonItemIconUIController.ShowFrame(m_curListSoulItem == m_bagItems.get_Item(itemIndex));
			if (!CanWeaponInlaySoul(m_bagItems.get_Item(itemIndex), m_slotIndex))
			{
				commonItemIconUIController.SetDark(_1: true);
			}
			else
			{
				commonItemIconUIController.SetDark(_1: false);
			}
			if (!m_itemCtrlList.Contains(commonItemIconUIController))
			{
				m_itemCtrlList.Add(commonItemIconUIController);
			}
			SoulTipController soulTipController = BindTipToObj(commonItemIconUIController);
			if (soulTipController != null)
			{
				if (!m_itemTipCtrlList.Contains(soulTipController))
				{
					m_itemTipCtrlList.Add(soulTipController);
				}
				soulTipController.ShowState(listSouls, m_bagItems.get_Item(itemIndex), m_bHasTong);
			}
			else
			{
				Debug.LogError("SoulInsert TipObj null");
			}
		}
		else
		{
			commonItemIconUIController.SetNoItemInfo();
			commonItemIconUIController.SetNoItemState(_1: true);
			SoulTipController tipFromObj = GetTipFromObj(commonItemIconUIController);
			if (tipFromObj != null)
			{
				tipFromObj.ShowEmpty();
			}
		}
	}

	private void OnGetSoulStonePath()
	{
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_SoulGetPathItemID);
		ItemGetApproachUITask.StartUITask(ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataConfigableConstInt).ItemType, configDataConfigableConstInt, BelongTask.CurrentIntent);
	}

	public void UpdateItemCtrlsState()
	{
		List<CommonItemIconUIController> itemCtrlList = m_itemCtrlList;
		for (int i = 0; i < itemCtrlList.Count; i++)
		{
			if (!itemCtrlList.get_Item(i).GetComponent<PoolObject>().isPooled && itemCtrlList.get_Item(i).BagItem != null)
			{
				if (!CanWeaponInlaySoul(itemCtrlList.get_Item(i).BagItem as SoulItemInfo, m_slotIndex))
				{
					itemCtrlList.get_Item(i).SetDark(_1: true);
				}
				else
				{
					itemCtrlList.get_Item(i).SetDark(_1: false);
				}
				SoulTipController tipFromObj = GetTipFromObj(itemCtrlList.get_Item(i));
				if (tipFromObj != null)
				{
					tipFromObj.ShowState(listSouls, itemCtrlList.get_Item(i).BagItem as SoulItemInfo, m_bHasTong);
				}
			}
		}
		ShowInsertInfo();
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
		SoulStoneDesTask soulStoneDesTask = SoulStoneDesTask.StartTaskPlanInsertCompare(m_planInfo, m_slotIndex, m_curListSoulItem, BelongTask.CurrentIntent, SoulStoneDesTask.ItemForgeMode.SoulPlanCompare, Pause, m_charType, m_equipType);
		soulStoneDesTask.OnChange = OnInstallSoulCb;
		soulStoneDesTask.OnCloseUI = OnSoulDesClose;
		soulStoneDesTask.OnDragStep = OnDesDrag;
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

	private void ShowInsertInfo()
	{
		GameObject[] array = new GameObject[3] { m_slot1Obj, m_slot2Obj, m_slot3Obj };
		int  = 0;
		List<SoulItemInfo> list = SoulUIUtil.ConvertSoulPlanToItems(m_planInfo);
		int soulSuitProp = SoulUIUtil.GetSoulSuitProp(list, null, ref );
		int num = -1;
		ConfigDataSoulSuitInfo configDataSoulSuitInfo = null;
		if (soulSuitProp > 0)
		{
			configDataSoulSuitInfo = ConfigDataLoader.Instance.GetConfigDataSoulSuitInfo(soulSuitProp);
			if (configDataSoulSuitInfo != null)
			{
				num = configDataSoulSuitInfo.Group;
			}
		}
		for (int i = 0; i < array.Length; i++)
		{
			GameObject gameObject = array[i];
			InsertSoulIconUIController insertSoulIconUIController = null;
			if (i < m_soulIconLst.Count)
			{
				insertSoulIconUIController = m_soulIconLst.get_Item(i);
			}
			else
			{
				insertSoulIconUIController = GameObjectUtility.AddControllerToGameObject<InsertSoulIconUIController>(gameObject);
				insertSoulIconUIController.OnEventShowOpenSlot += OnSoulItemCb;
				m_soulIconLst.Add(insertSoulIconUIController);
			}
			Rarity rarity = ((list.get_Item(i) != null) ? ((list.get_Item(i).Config.SuitGroupId == num) ? configDataSoulSuitInfo.Rarity : Rarity.Rarity_None) : Rarity.Rarity_None);
			insertSoulIconUIController.ShowInfo(list.get_Item(i), i, rarity);
			if (i == m_slotIndex)
			{
				insertSoulIconUIController.ShowFrame(_1: true);
			}
			else
			{
				insertSoulIconUIController.ShowFrame(_1: false);
			}
		}
		UpdateSortInfo();
	}

	private void UpdateSortInfo()
	{
		string text = string.Empty;
		if (m_sortAndFilterCtrl != null)
		{
			text = m_sortAndFilterCtrl.SortToggleName;
		}
		if (!string.IsNullOrEmpty(text))
		{
			m_txtSortBtn.text = text;
		}
	}

	private void ShowProp()
	{
		m_txtName.text = m_planInfo.m_name;
		List<SoulItemInfo> list = SoulUIUtil.ConvertSoulPlanToItems(m_planInfo);
		m_PropItems.ClearItem();
		m_curPropMap.Clear();
		foreach (SoulItemInfo item in list)
		{
			if (item == null)
			{
				continue;
			}
			RepeatedField<CommonPropertyInfo> baseProperties = item.Config.BaseProperties;
			Dictionary<int, ConfigDataSoulPropertyGrowInfo> dictionary = ConfigDataSoulPropertyGrowInfo.GroupLevel2Infos.get_Item(item.Config.BaseGrowGroupId);
			Fix64 fix = Fix64.One;
			if (dictionary.ContainsKey(item.Level))
			{
				fix = (Fix64)dictionary.get_Item(item.Level).GrowCoefficient / Formula.Fix64_100;
			}
			for (int i = 0; i < baseProperties.Count; i++)
			{
				if (m_curPropMap.ContainsKey(baseProperties.get_Item(i).Id))
				{
					m_curPropMap.get_Item(baseProperties.get_Item(i).Id) += (Fix64)baseProperties.get_Item(i).Value * fix;
				}
				else
				{
					m_curPropMap.Add(baseProperties.get_Item(i).Id, (Fix64)baseProperties.get_Item(i).Value * fix);
				}
			}
			ConfigDataSoulLevelInfo configDataSoulLevelInfo = ConfigDataLoader.Instance.GetConfigDataSoulLevelInfo(item.Level);
			if (configDataSoulLevelInfo == null)
			{
				continue;
			}
			for (int j = 0; j < item.AdvanceProperties.Count; j++)
			{
				if (configDataSoulLevelInfo.UnlockCount > j)
				{
					if (m_curPropMap.ContainsKey(item.AdvanceProperties.get_Item(j).Id))
					{
						m_curPropMap.get_Item(item.AdvanceProperties.get_Item(j).Id) += new Fix64(item.AdvanceProperties.get_Item(j).Value);
					}
					else
					{
						m_curPropMap.Add(item.AdvanceProperties.get_Item(j).Id, new Fix64(item.AdvanceProperties.get_Item(j).Value));
					}
				}
			}
		}
		MergerProperty();
		List<KeyValuePair<PropertiesId, Fix64>> list2 = m_curPropMap.ToList();
		list2.Sort((KeyValuePair<PropertiesId, Fix64> keyValuePair, KeyValuePair<PropertiesId, Fix64> keyValuePair2) =>
		{
			ConfigDataPropertiesInfo configDataPropertiesInfo = ConfigDataLoader.Instance.GetConfigDataPropertiesInfo((int)keyValuePair.Key);
			ConfigDataPropertiesInfo configDataPropertiesInfo2 = ConfigDataLoader.Instance.GetConfigDataPropertiesInfo((int)keyValuePair2.Key);
			if (configDataPropertiesInfo != null && configDataPropertiesInfo2 != null)
			{
				int num = configDataPropertiesInfo.SortPriority - configDataPropertiesInfo2.SortPriority;
				if (num != 0)
				{
					return num;
				}
			}
			return keyValuePair.Key - keyValuePair2.Key;
		});
		foreach (KeyValuePair<PropertiesId, Fix64> item2 in list2)
		{
			m_PropItems.CreateItem().ShowProp(item2.Key, (int)(long)item2.Value, Fix64.One, true, true);
		}
		m_curSuitCount = 0;
		int soulSuitProp = SoulUIUtil.GetSoulSuitProp(list, null, ref m_curSuitCount);
		if (soulSuitProp > 0)
		{
			m_desstate.SetToUIStateExtra("Normal");
			ConfigDataSoulSuitInfo configDataSoulSuitInfo = ConfigDataLoader.Instance.GetConfigDataSoulSuitInfo(soulSuitProp);
			if (configDataSoulSuitInfo != null)
			{
				string text = ConfigDataUtils._0024MGb(configDataSoulSuitInfo.NameStrKey);
				m_nameText.text = text;
				SoulUIUtil.ShowSuitText(m_suit2state, m_suit2Text, ConfigDataUtils._0024MGb(configDataSoulSuitInfo.TweDesStrKey), m_curSuitCount >= 2);
				SoulUIUtil.ShowSuitText(m_suit4state, m_suit4Text, ConfigDataUtils._0024MGb(configDataSoulSuitInfo.ThreeDesStrKey), m_curSuitCount >= 3);
			}
		}
		else
		{
			m_desstate.SetToUIStateExtra("None");
		}
	}

	private void MergerProperty()
	{
	}

	private SoulItemInfo GetCurSoulItem()
	{
		return m_playerContext.GamePlayer._0024JhD<SoulItemInfo>(m_planInfo.m_soulInstanceIds[m_slotIndex]);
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

	public void OnDissolve()
	{
		if (!UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_SoulDecompose))
		{
			SoulDissolveUITask.StartTask(BelongTask.CurrentIntent);
		}
	}

	public void OnSave()
	{
		if (m_planInfo != null)
		{
			DoSave(null);
		}
	}

	public void DoSave(Action _1)
	{
		int _2 = 0;
		if (!m_playerContext.GamePlayer._0024uae(m_planInfo, out _2))
		{
			TipWindowUITask.ShowTipWindow(_2, TipWindowUITask.TipType.Normal);
			return;
		}
		SoulStonePlanAddOrUpdateNetTask soulStonePlanAddOrUpdateNetTask = new SoulStonePlanAddOrUpdateNetTask(m_planInfo);
		soulStonePlanAddOrUpdateNetTask.EventOnStop += (Task task) =>
		{
			if (task is SoulStonePlanAddOrUpdateNetTask soulStonePlanAddOrUpdateNetTask2)
			{
				if (soulStonePlanAddOrUpdateNetTask2.Result != 0)
				{
					TipWindowUITask.ShowTipWindow(soulStonePlanAddOrUpdateNetTask2.Result, TipWindowUITask.TipType.Normal);
				}
				else
				{
					UpdateView(soulStonePlanAddOrUpdateNetTask2.m_plan, m_charType, m_equipType);
					if (_1 != null)
					{
						_1();
					}
					TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_SoulSetTip7), soulStonePlanAddOrUpdateNetTask2.m_plan.m_name));
				}
			}
		};
		soulStonePlanAddOrUpdateNetTask.Start();
	}

	public void OnChangeName()
	{
		InputBoxUITask.StartTask(m_planInfo.m_name, (string text) =>
		{
			if (text != null)
			{
				m_planInfo.m_name = text;
				m_txtName.text = m_planInfo.m_name;
			}
		});
	}

	public void OnSoulItemCb(InsertSoulIconUIController _1)
	{
		m_slotIndex = _1.SlotIndex;
		AudioPlayUtility.PlaySoundIndependently("UI_Character_BingRen_JingHunSlot_Click");
		UpdateItemCtrlsState();
		ShowInsertInfo();
		if (GetCurSoulItem() != null)
		{
			SoulStoneDesTask soulStoneDesTask = SoulStoneDesTask.StartTaskPlanInsertCompare(m_planInfo, m_slotIndex, null, BelongTask.CurrentIntent, SoulStoneDesTask.ItemForgeMode.SoulPlanCompare, Pause, m_charType, m_equipType);
			soulStoneDesTask.OnUnLoad = OnUninstallBtnCb;
			soulStoneDesTask.OnCloseUI = OnSoulDesClose;
			soulStoneDesTask.OnDragStep = OnDesDrag;
		}
	}

	private void Pause()
	{
	}

	private void OnBackBtnCb()
	{
		bool flag = false;
		if (m_origplanInfo.m_name != m_planInfo.m_name)
		{
			flag = true;
		}
		else
		{
			for (int i = 0; i < 3; i++)
			{
				if (m_origplanInfo.m_soulInstanceIds[i] != m_planInfo.m_soulInstanceIds[i])
				{
					flag = true;
					break;
				}
			}
		}
		if (flag)
		{
			MessageBox.Show(ConfigDataUtils._0024nGb(StringTableId.StringTableId_SoulSetTip6), () =>
			{
				DoSave(() =>
				{
					if (EventOnBackCb != null)
					{
						EventOnBackCb();
					}
				});
			}, () =>
			{
				if (EventOnBackCb != null)
				{
					EventOnBackCb();
				}
			});
		}
		else if (EventOnBackCb != null)
		{
			EventOnBackCb();
		}
	}

	private void OnInstallSoulCb()
	{
		_ = GameManager.Instance.PlayerContext;
		if (m_planInfo.m_soulInstanceIds[m_slotIndex] > 0)
		{
			OnChangeBtnCb();
		}
		else
		{
			OnInsertBtnCb();
		}
	}

	public int CheckPlanValid(int _1, SoulItemInfo _1)
	{
		for (int i = 0; i < m_planInfo.m_soulInstanceIds.Length; i++)
		{
			if (m_planInfo.m_soulInstanceIds[i] != 0L && i != _1)
			{
				SoulItemInfo soulItemInfo = m_playerContext.GamePlayer._0024JhD<SoulItemInfo>(m_planInfo.m_soulInstanceIds[i]);
				if (soulItemInfo != null && soulItemInfo.Config.SoulType == _1.Config.SoulType)
				{
					return 9005;
				}
			}
		}
		return 0;
	}

	private void OnChangeBtnCb()
	{
		AudioPlayUtility.PlaySoundIndependently("UI_Character_BingRen_ZhuHun_Install");
		if (m_curListSoulItem == null)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_Soul_insert_tip2);
			return;
		}
		int num = CheckPlanValid(m_slotIndex, m_curListSoulItem);
		if (num != 0)
		{
			TipWindowUITask.ShowTipWindow(num, TipWindowUITask.TipType.Normal);
			return;
		}
		m_planInfo.m_soulInstanceIds[m_slotIndex] = m_curListSoulItem.InstanceId;
		UpdateCurrentView();
	}

	private void OnInsertBtnCb()
	{
		AudioPlayUtility.PlaySoundIndependently("UI_Character_BingRen_ZhuHun_Install");
		if (m_curListSoulItem == null)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_Soul_insert_tip2);
			return;
		}
		int num = CheckPlanValid(m_slotIndex, m_curListSoulItem);
		if (num != 0)
		{
			TipWindowUITask.ShowTipWindow(num, TipWindowUITask.TipType.Normal);
			return;
		}
		m_planInfo.m_soulInstanceIds[m_slotIndex] = m_curListSoulItem.InstanceId;
		UpdateCurrentView();
	}

	private void OnUninstallBtnCb()
	{
		AudioPlayUtility.PlaySoundIndependently("UI_Character_BingRen_ZhuHun_Uninstall");
		if (GetCurSoulItem() == null)
		{
			Debug.LogError("in OnUninstallBtnCb , slotInfo is null !");
			return;
		}
		m_planInfo.m_soulInstanceIds[m_slotIndex] = 0L;
		UpdateCurrentView();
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
