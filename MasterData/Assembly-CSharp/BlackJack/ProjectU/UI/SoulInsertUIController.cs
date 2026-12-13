using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using FixMath.NET;
using Google.Protobuf.Collections;
using MarchingBytes;
using ProjectU.LogicBase.Common;
using ProjectU.LogicComp.DataStruct;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class SoulInsertUIController : UIControllerBase
{
	private static int s_iSoulGetPathPlayerLv = 25;

	private static int s_iSoulGetPathCount = 30;

	private List<SoulItemInfo> listSouls = new List<SoulItemInfo>(3);

	private ConfigDataCharacterBaseInfo m_CfgBaseInfo;

	private Dictionary<PropertiesId, Fix64> m_lastPropMap = new Dictionary<PropertiesId, Fix64>(EqualityComparer.m_propertiesIdComparer);

	private Dictionary<PropertiesId, Fix64> m_curPropMap = new Dictionary<PropertiesId, Fix64>(EqualityComparer.m_propertiesIdComparer);

	private int m_curSuitCount;

	private List<SoulItemInfo> allsoulitemtofilter = new List<SoulItemInfo>(128);

	public SoulInsertUITask BelongTask;

	private List<RaycastResult> mRCastResults = new List<RaycastResult>();

	public Action<ConfigDataSoulSuitInfo, List<SoulItemInfo>> EventOnWatchSoulGetApproach;

	public bool m_enableCharLst;

	public CharacterDetailDataType m_charDataType;

	public WeaponInfo m_weaponInfo;

	public IStaticActor m_staticActor;

	public int m_CharId;

	public int m_slotIndex;

	public List<CharacterShowInfo> mChrList;

	public int m_curChrIdx;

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

	private InsertSuccessPanelUICtrl m_sucCtrl;

	private string m_originFilterText;

	public SoulItemInfo m_curListSoulItem;

	public List<InsertSoulIconUIController> m_soulIconLst = new List<InsertSoulIconUIController>();

	[AutoBind("./SlotOpenSuccessPanel", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_slotInsertSucObj;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./Margin/InsetItemListPanel/InsetInfo/CharGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtChrName;

	[AutoBind("./Margin/InsetItemListPanel/InsetInfo/CharGroup/NameText/QualityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_qualityImgChr;

	[AutoBind("./Margin/InsetItemListPanel/InsetInfo/CharGroup/CharImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgChr;

	[AutoBind("./Margin/InsetItemListPanel/InsetInfo/CharGroup/LeftButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnLeft;

	[AutoBind("./Margin/InsetItemListPanel/InsetInfo/CharGroup/RightButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnRight;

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

	[AutoBind("./SortList", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_filterItemPanel;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_ExplainButton;

	[AutoBind("./Margin", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_marginObj;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./ButtonGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_buttonGroupRoot;

	[AutoBind("./ButtonGroup/SoulButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_dissolveButton;

	[AutoBind("./ButtonGroup/SoulPlanButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_planButton;

	[AutoBind("./ButtonGroup/ConSoulButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_mergeButton;

	[AutoBind("./ButtonGroup/ConSoulButton/Root/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_mergeButtonTxt;

	[AutoBind("./ButtonGroup/PeacifySoulButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_storeButton;

	[AutoBind("./ButtonGroup/SoulCondenseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_refineButton;

	[AutoBind("./ButtonGroup/ArrangeButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_arrangeButton;

	public ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public event Action EventOnBackCb;

	public event Action<int, int, long> EventOnChangeCb;

	public event Action<int, int, long> EventOnInsertCb;

	public event Action<int, int, long> EventOnUninstallCb;

	public UIProcess CreateShowPanelState()
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, "Show", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateProp(WeaponInfo _1, int _1, bool _1 = true, CharacterDetailDataType _1 = CharacterDetailDataType.Normal)
	{
		m_weaponInfo = _1;
		m_slotIndex = _1;
		m_enableCharLst = _1;
		m_charDataType = _1;
		m_staticActor = CustomizedCharacterUIUtility.GetStaticActor(m_charDataType, m_weaponInfo.CharacterId);
		m_CfgBaseInfo = ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(m_weaponInfo.CharacterId);
		m_btnLeft.SetActiveSafely(m_enableCharLst);
		m_btnRight.SetActiveSafely(m_enableCharLst);
	}

	public void RefreshProp()
	{
		m_staticActor = CustomizedCharacterUIUtility.GetStaticActor(m_charDataType, m_CharId);
		if (m_staticActor != null)
		{
			m_weaponInfo = m_staticActor._0024HMd();
		}
	}

	public void UpdateShowState()
	{
	}

	public void UpdateView()
	{
		CharacterUtil.UpdateSoulStoneRedPoint(m_staticActor as StaticActor);
		mChrList = null;
		if (CharacterListUITask.s_Instance != null && m_enableCharLst)
		{
			mChrList = CharacterListUITask.s_Instance.CurShowList;
		}
		m_curChrIdx = -1;
		if (mChrList != null)
		{
			for (int i = 0; i < mChrList.Count; i++)
			{
				if (mChrList.get_Item(i).m_confInfo.ID == m_weaponInfo.CharacterId)
				{
					m_curChrIdx = i;
					break;
				}
			}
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
		m_buttonGroupRoot.SetActiveSafely(m_charDataType == CharacterDetailDataType.Normal);
		m_arrangeButton.SetActiveSafely(UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_SoulArrage, _1: false));
		StringTableId stringTableId = (UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_Suhun, _1: false) ? StringTableId.StringTableId_Duanhun : StringTableId.StringTableId_HeHun);
		m_mergeButtonTxt.SetTextSafely(ConfigDataUtils._0024nGb(stringTableId));
		ShowSoullist(_1: true);
		ShowCharInfo();
		ShowInsertInfo();
		ShowProp();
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

	public void UpdateViewAftInsert()
	{
		m_curListSoulItem = null;
		CharacterUtil.UpdateSoulStoneRedPoint(m_staticActor as StaticActor);
		ShowSoullist();
		m_lastPropMap.Clear();
		foreach (KeyValuePair<PropertiesId, Fix64> item in m_curPropMap)
		{
			m_lastPropMap.Add(item.Key, item.Value);
		}
		ShowProp();
		if (GetCurSoulItem() != null)
		{
			m_sucCtrl.ShowPropMod(m_lastPropMap, m_curPropMap, m_curSuitCount, m_suit2Text.text, m_suit4Text.text);
		}
		ShowInsertInfo(_1: true);
	}

	public void UpdateCurrentView()
	{
		m_curListSoulItem = null;
		CharacterUtil.UpdateSoulStoneRedPoint(m_staticActor as StaticActor);
		ShowSoullist();
		ShowProp();
		ShowInsertInfo();
	}

	public void CleanCache()
	{
		m_returnSortBtn.SetActiveSafely(_1: false);
		m_staticActor = null;
		m_weaponInfo = null;
		m_slotIndex = 0;
		m_isAscend = 1;
		m_curListSoulItem = null;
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
		m_btnLeft.onClick.AddListener(OnCharLeft);
		m_btnRight.onClick.AddListener(OnCharRight);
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
		m_filterItemPanel.SetActiveSafely(_1: false);
		m_sortAndFilterCtrl = SoulFilterPanel_V2.CreateCtrl(gameObject.transform);
		m_sortAndFilterCtrl.OnClose = OnFilterItemClose;
		m_sortAndFilterCtrl.SetButtonClickListener("m_closeBtn", OnCloseSortItemfilter);
		m_filterItemPanel.SetActiveSafely(_1: true);
		CloseHelperPanel(_1: true);
		m_filterItemPanel.SetActiveSafely(_1: false);
		m_filterCtrl.SetActiveSafely(_1: false);
		m_sortAndFilterCtrl.SetActiveSafely(_1: false);
		m_sucCtrl = GameObjectUtility.AddControllerToGameObject<InsertSuccessPanelUICtrl>(m_slotInsertSucObj);
		m_originFilterText = m_txtfilterBtn.text;
		s_iSoulGetPathPlayerLv = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_ShowSoulAccessWayPlayerLevel);
		s_iSoulGetPathCount = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_ShowSoulAccessWaySoulOwned);
		m_planButton.AddClickListener(OnPlan);
	}

	public void ClearSoulTip()
	{
		for (int i = 0; i < m_itemTipCtrlList.Count; i++)
		{
			m_listItemPool.ReturnObjectToPool(m_itemTipCtrlList.get_Item(i).gameObject);
		}
		m_itemTipCtrlList.Clear();
	}

	private bool IsShowAdd()
	{
		if (m_iTotalSoulCount >= s_iSoulGetPathCount)
		{
			return m_playerContext.GamePlayer._0024uiD() <= s_iSoulGetPathPlayerLv;
		}
		return true;
	}

	private void ShowSoullist(bool _1 = false)
	{
		IEnumerable<SoulItemInfo> enumerable = m_playerContext.GamePlayer._0024Rtd<SoulItemInfo>(ItemType.ItemType_Soul);
		m_iTotalSoulCount = enumerable.Count();
		m_bagItems.Clear();
		ClearSoulTip();
		m_itemCtrlList.Clear();
		m_nofilterbagItems.Clear();
		foreach (SoulItemInfo item in enumerable)
		{
			int soulInlaidCharId = CustomizedCharacterUIUtility.GetSoulInlaidCharId(m_charDataType, item.InstanceId);
			if ((soulInlaidCharId == 0 || soulInlaidCharId != m_weaponInfo.CharacterId) && item.ItemConfig != null)
			{
				m_nofilterbagItems.Add(item);
				SoulItemInfo soulItemInfo = item;
				if ((m_filterCtrl.IsSelectionEmpty() || m_filterCtrl.CheckIsSelected(soulItemInfo.Config.SoulNameId)) && SoulFilterPlanFilterUIUtil.MatchSoulFilterPlan(soulItemInfo, m_sortAndFilterCtrl.FilterPlanData.DicFilterValues))
				{
					m_bagItems.Add(item);
				}
			}
		}
		KeyValuePair<WeaponSlotStatus, SoulItemInfo>[] source = m_staticActor._0024gMd();
		listSouls = source.Select((KeyValuePair<WeaponSlotStatus, SoulItemInfo> keyValuePair) => keyValuePair.Value).ToList();
		m_nofilterbagItems.AddRange(listSouls);
		if (m_bagItems.Count > 0)
		{
			List<int> recommendSoulGroupId = ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(m_weaponInfo.CharacterId)?.RecommendSoulSuitGroupIds;
			m_emptyDescText.SetActiveSafely(_1: false);
			m_bagItems.Sort((SoulItemInfo soulItemInfo2, SoulItemInfo soulItemInfo3) => SoulFilterPlanFilterUIUtil.SoulListItemCompare(soulItemInfo2, soulItemInfo3, SoulFilterPlanFilterUIUtil.GetSortType(m_sortAndFilterCtrl.FilterPlanData), m_isAscend, (SoulItemInfo soulItemInfo4, SoulItemInfo soulItemInfo5) => SoulFilterPlanFilterUIUtil.SoulTongCompareFunc(soulItemInfo4, soulItemInfo5, listSouls, recommendSoulGroupId), _1: true));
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
		bool flag = IsShowAdd();
		int num = 20;
		int num2 = m_bagItems.Count;
		if (flag)
		{
			num2++;
		}
		int totalCount = ((num2 > num) ? num2 : num);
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
		IStaticActor staticActor = m_staticActor;
		CareerType item = staticActor._0024eFC();
		KeyValuePair<WeaponSlotStatus, SoulItemInfo>[] source = staticActor._0024gMd();
		for (int i = 0; i < m_bagItems.Count; i++)
		{
			SoulItemInfo soulItemInfo = m_bagItems.get_Item(i);
			if (soulItemInfo.Config.Careers.Contains(item) && SoulUIUtil.IsActiveSoulSuit(source.Select((KeyValuePair<WeaponSlotStatus, SoulItemInfo> keyValuePair) => keyValuePair.Value).ToList(), soulItemInfo))
			{
				return true;
			}
		}
		return false;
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
			commonItemIconUIController.SetItemInfo(m_bagItems.get_Item(itemIndex), _1: false, m_charDataType);
			commonItemIconUIController.ShowFrame(m_curListSoulItem == m_bagItems.get_Item(itemIndex));
			if (!CustomizedCharacterUIUtility.CanWeaponInlaySoul(m_charDataType, m_weaponInfo.CharacterId, m_bagItems.get_Item(itemIndex).InstanceId, m_slotIndex, out var _))
			{
				commonItemIconUIController.SetDark(_1: true);
			}
			else
			{
				commonItemIconUIController.SetDark(_1: false);
			}
			commonItemIconUIController.SetUpImage(m_charDataType == CharacterDetailDataType.Normal && SoulIntensifyUITask.IsShowUpgrade(m_bagItems.get_Item(itemIndex)));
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
				soulTipController.ShowState(m_weaponInfo, m_slotIndex, m_bagItems.get_Item(itemIndex), m_bHasTong, m_staticActor);
			}
			else
			{
				Debug.LogError("SoulInsert TipObj null");
			}
			return;
		}
		commonItemIconUIController.SetNoItemInfo();
		commonItemIconUIController.SetNoItemState(_1: true);
		if (itemIndex == m_bagItems.Count && IsShowAdd())
		{
			SoulTipController soulTipController2 = BindTipToObj(commonItemIconUIController);
			if (soulTipController2 != null)
			{
				if (!m_itemTipCtrlList.Contains(soulTipController2))
				{
					m_itemTipCtrlList.Add(soulTipController2);
				}
				soulTipController2.ShowGetWay();
				soulTipController2.m_btnGetWay.onClick.RemoveAllListeners();
				soulTipController2.m_btnGetWay.onClick.AddListener(OnGetSoulStonePath);
			}
			else
			{
				Debug.LogError("SoulInsert TipObj null");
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
			if (itemCtrlList.get_Item(i).GetComponent<PoolObject>().isPooled || itemCtrlList.get_Item(i).BagItem == null)
			{
				continue;
			}
			if (!CustomizedCharacterUIUtility.CanWeaponInlaySoul(m_charDataType, m_weaponInfo.CharacterId, itemCtrlList.get_Item(i).BagItem.InstanceId, m_slotIndex, out var _))
			{
				itemCtrlList.get_Item(i).SetDark(_1: true);
				if (m_curListSoulItem != null && m_curListSoulItem == itemCtrlList.get_Item(i).BagItem)
				{
					itemCtrlList.get_Item(i).ShowFrame(_1: false);
					m_curListSoulItem = null;
				}
			}
			else
			{
				itemCtrlList.get_Item(i).SetDark(_1: false);
			}
			SoulTipController tipFromObj = GetTipFromObj(itemCtrlList.get_Item(i));
			if (tipFromObj != null)
			{
				tipFromObj.ShowState(m_weaponInfo, m_slotIndex, itemCtrlList.get_Item(i).BagItem as SoulItemInfo, m_bHasTong, m_staticActor);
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
		SoulStoneDesTask soulStoneDesTask = SoulStoneDesTask.StartTask(m_weaponInfo, m_slotIndex, m_curListSoulItem, BelongTask.CurrentIntent, Pause, m_charDataType);
		soulStoneDesTask.OnChange = OnInstallSoulCb;
		soulStoneDesTask.OnCloseUI = OnSoulDesClose;
		soulStoneDesTask.OnDragStep = OnDesDrag;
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

	private void ShowCharInfo()
	{
		m_CharId = m_weaponInfo.CharacterId;
		IStaticActor staticActor = m_staticActor;
		m_txtChrName.text = ConfigDataUtils._0024MGb(staticActor._0024Old().NameStrKey);
		UIUtility.SetRareImg(m_qualityImgChr, staticActor._0024EFC(), staticActor._0024MIC());
		m_imgChr.sprite = AssetUtility.GetAsset<Sprite>(staticActor._0024Old().GetCharacterHeadIconPath(staticActor._0024NIC()));
	}

	private void ShowInsertInfo(bool _1 = false)
	{
		GameObject[] array = new GameObject[3] { m_slot1Obj, m_slot2Obj, m_slot3Obj };
		long[] soulStoneInstanceIds = m_weaponInfo.SoulStoneInstanceIds;
		IStaticActor staticActor = m_staticActor;
		KeyValuePair<WeaponSlotStatus, SoulItemInfo>[] source = staticActor._0024gMd();
		int _2 = 0;
		List<SoulItemInfo> list = source.Select((KeyValuePair<WeaponSlotStatus, SoulItemInfo> keyValuePair) => keyValuePair.Value).ToList();
		int soulSuitProp = SoulUIUtil.GetSoulSuitProp(list, null, ref _2);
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
		for (int num2 = 0; num2 < soulStoneInstanceIds.Length; num2++)
		{
			GameObject gameObject = array[num2];
			InsertSoulIconUIController insertSoulIconUIController = null;
			if (num2 < m_soulIconLst.Count)
			{
				insertSoulIconUIController = m_soulIconLst.get_Item(num2);
			}
			else
			{
				insertSoulIconUIController = GameObjectUtility.AddControllerToGameObject<InsertSoulIconUIController>(gameObject);
				insertSoulIconUIController.OnEventShowOpenSlot += OnSoulItemCb;
				m_soulIconLst.Add(insertSoulIconUIController);
			}
			Rarity rarity = ((list.get_Item(num2) != null) ? ((list.get_Item(num2).Config.SuitGroupId == num) ? configDataSoulSuitInfo.Rarity : Rarity.Rarity_None) : Rarity.Rarity_None);
			insertSoulIconUIController.ShowInfo(m_weaponInfo, num2, _1 && num2 == m_slotIndex, rarity, staticActor);
			if (num2 == m_slotIndex)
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
		_ = string.Empty;
		CharacterUIUtility.SetSortText(m_sortButton, m_sortAndFilterCtrl);
	}

	private void ShowProp()
	{
		KeyValuePair<WeaponSlotStatus, SoulItemInfo>[] array = m_staticActor._0024gMd();
		m_PropItems.ClearItem();
		m_curPropMap.Clear();
		KeyValuePair<WeaponSlotStatus, SoulItemInfo>[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			KeyValuePair<WeaponSlotStatus, SoulItemInfo> keyValuePair = array2[i];
			if (keyValuePair.Value == null)
			{
				continue;
			}
			RepeatedField<CommonPropertyInfo> baseProperties = keyValuePair.Value.Config.BaseProperties;
			Dictionary<int, ConfigDataSoulPropertyGrowInfo> dictionary = ConfigDataSoulPropertyGrowInfo.GroupLevel2Infos.get_Item(keyValuePair.Value.Config.BaseGrowGroupId);
			Fix64 fix = Fix64.One;
			if (dictionary.ContainsKey(keyValuePair.Value.Level))
			{
				fix = (Fix64)dictionary.get_Item(keyValuePair.Value.Level).GrowCoefficient / Formula.Fix64_100;
			}
			for (int j = 0; j < baseProperties.Count; j++)
			{
				if (m_curPropMap.ContainsKey(baseProperties.get_Item(j).Id))
				{
					m_curPropMap.get_Item(baseProperties.get_Item(j).Id) += (Fix64)baseProperties.get_Item(j).Value * fix;
				}
				else
				{
					m_curPropMap.Add(baseProperties.get_Item(j).Id, (Fix64)baseProperties.get_Item(j).Value * fix);
				}
			}
			ConfigDataSoulLevelInfo configDataSoulLevelInfo = ConfigDataLoader.Instance.GetConfigDataSoulLevelInfo(keyValuePair.Value.Level);
			if (configDataSoulLevelInfo == null)
			{
				continue;
			}
			for (int k = 0; k < keyValuePair.Value.AdvanceProperties.Count; k++)
			{
				if (configDataSoulLevelInfo.UnlockCount > k)
				{
					if (m_curPropMap.ContainsKey(keyValuePair.Value.AdvanceProperties.get_Item(k).Id))
					{
						m_curPropMap.get_Item(keyValuePair.Value.AdvanceProperties.get_Item(k).Id) += new Fix64(keyValuePair.Value.AdvanceProperties.get_Item(k).Value);
					}
					else
					{
						m_curPropMap.Add(keyValuePair.Value.AdvanceProperties.get_Item(k).Id, new Fix64(keyValuePair.Value.AdvanceProperties.get_Item(k).Value));
					}
				}
			}
		}
		MergerProperty();
		List<KeyValuePair<PropertiesId, Fix64>> list = m_curPropMap.ToList();
		list.Sort((KeyValuePair<PropertiesId, Fix64> keyValuePair2, KeyValuePair<PropertiesId, Fix64> keyValuePair3) =>
		{
			ConfigDataPropertiesInfo configDataPropertiesInfo = ConfigDataLoader.Instance.GetConfigDataPropertiesInfo((int)keyValuePair2.Key);
			ConfigDataPropertiesInfo configDataPropertiesInfo2 = ConfigDataLoader.Instance.GetConfigDataPropertiesInfo((int)keyValuePair3.Key);
			if (configDataPropertiesInfo != null && configDataPropertiesInfo2 != null)
			{
				int num = configDataPropertiesInfo.SortPriority - configDataPropertiesInfo2.SortPriority;
				if (num != 0)
				{
					return num;
				}
			}
			return keyValuePair2.Key - keyValuePair3.Key;
		});
		foreach (KeyValuePair<PropertiesId, Fix64> item in list)
		{
			m_PropItems.CreateItem().ShowProp(item.Key, (int)(long)item.Value, Fix64.One, true, true);
		}
		m_curSuitCount = 0;
		int soulSuitProp = SoulUIUtil.GetSoulSuitProp(array.Select((KeyValuePair<WeaponSlotStatus, SoulItemInfo> keyValuePair2) => keyValuePair2.Value).ToList(), null, ref m_curSuitCount);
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
		List<KeyValuePair<PropertiesId, Fix64>> list = m_curPropMap.ToList();
		IStaticActor staticActor = m_staticActor;
		Fix64 zero = Fix64.Zero;
		Fix64 zero2 = Fix64.Zero;
		Fix64 zero3 = Fix64.Zero;
		Fix64 zero4 = Fix64.Zero;
		Fix64 zero5 = Fix64.Zero;
		foreach (KeyValuePair<PropertiesId, Fix64> item in list)
		{
			if (item.Key == PropertiesId.PropertiesId_AttackMult_S)
			{
				zero += staticActor._0024ZNC() * item.Value / new Fix64(10000);
			}
			else if (item.Key == PropertiesId.PropertiesId_SpiritMult_S)
			{
				zero2 += staticActor._0024AoC() * item.Value / new Fix64(10000);
			}
			else if (item.Key == PropertiesId.PropertiesId_PhysicDefendMult_S)
			{
				zero3 += staticActor._0024aoC() * item.Value / new Fix64(10000);
			}
			else if (item.Key == PropertiesId.PropertiesId_MagicDefendMult_S)
			{
				zero4 += staticActor._0024boC() * item.Value / new Fix64(10000);
			}
			else if (item.Key == PropertiesId.PropertiesId_HpMaxMult_S)
			{
				zero5 += staticActor._0024zNC() * item.Value / new Fix64(10000);
			}
		}
		if (m_curPropMap.ContainsKey(PropertiesId.PropertiesId_AttackAdditional_S))
		{
			m_curPropMap.get_Item(PropertiesId.PropertiesId_AttackAdditional_S) += zero;
		}
		else if ((int)(long)zero > 0)
		{
			m_curPropMap.Add(PropertiesId.PropertiesId_AttackAdditional_S, zero);
		}
		if (m_curPropMap.ContainsKey(PropertiesId.PropertiesId_SpiritAdditional_S))
		{
			m_curPropMap.get_Item(PropertiesId.PropertiesId_SpiritAdditional_S) += zero2;
		}
		else if ((int)(long)zero2 > 0)
		{
			m_curPropMap.Add(PropertiesId.PropertiesId_SpiritAdditional_S, zero2);
		}
		if (m_curPropMap.ContainsKey(PropertiesId.PropertiesId_PhysicDefendAdditional_S))
		{
			m_curPropMap.get_Item(PropertiesId.PropertiesId_PhysicDefendAdditional_S) += zero3;
		}
		else if ((int)(long)zero3 > 0)
		{
			m_curPropMap.Add(PropertiesId.PropertiesId_PhysicDefendAdditional_S, zero3);
		}
		if (m_curPropMap.ContainsKey(PropertiesId.PropertiesId_MagicDefendAdditional_S))
		{
			m_curPropMap.get_Item(PropertiesId.PropertiesId_MagicDefendAdditional_S) += zero4;
		}
		else if ((int)(long)zero4 > 0)
		{
			m_curPropMap.Add(PropertiesId.PropertiesId_MagicDefendAdditional_S, zero4);
		}
		if (m_curPropMap.ContainsKey(PropertiesId.PropertiesId_HpAdditional_S))
		{
			m_curPropMap.get_Item(PropertiesId.PropertiesId_HpAdditional_S) += zero5;
		}
		else if ((int)(long)zero5 > 0)
		{
			m_curPropMap.Add(PropertiesId.PropertiesId_HpAdditional_S, zero5);
		}
		m_curPropMap.Remove(PropertiesId.PropertiesId_AttackMult_S);
		m_curPropMap.Remove(PropertiesId.PropertiesId_SpiritMult_S);
		m_curPropMap.Remove(PropertiesId.PropertiesId_PhysicDefendMult_S);
		m_curPropMap.Remove(PropertiesId.PropertiesId_MagicDefendMult_S);
		m_curPropMap.Remove(PropertiesId.PropertiesId_HpMaxMult_S);
	}

	public SoulItemInfo GetCurSoulItem()
	{
		KeyValuePair<WeaponSlotStatus, SoulItemInfo> keyValuePair = m_staticActor._0024gMd()[m_slotIndex];
		return keyValuePair.Value;
	}

	private void OnFilterBtnCb()
	{
		m_sortAndFilterCtrl.Show();
		m_returnSortBtn.SetActiveSafely(_1: true);
	}

	private void OnFilterSuitBtnCb()
	{
		AudioPlayUtility.PlaySoundIndependently("UI_Characteri_TongHun_Show");
		m_filterCtrl.Show(m_weaponInfo, m_nofilterbagItems);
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

	public void OnCharLeft()
	{
		if (mChrList != null)
		{
			m_curChrIdx = (m_curChrIdx - 1 + mChrList.Count) % mChrList.Count;
			WeaponInfo weaponInfo = mChrList.get_Item(m_curChrIdx).m_info._0024HMd();
			if (weaponInfo != null)
			{
				UpdateProp(weaponInfo, m_slotIndex);
				UpdateView();
			}
		}
	}

	public void OnCharRight()
	{
		if (mChrList != null)
		{
			m_curChrIdx++;
			m_curChrIdx %= mChrList.Count;
			WeaponInfo weaponInfo = mChrList.get_Item(m_curChrIdx).m_info._0024HMd();
			if (weaponInfo != null)
			{
				UpdateProp(weaponInfo, m_slotIndex);
				UpdateView();
			}
		}
	}

	public void OnPlan()
	{
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_SoulSetChange) || !UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_SoulSetChange))
		{
			return;
		}
		KeyValuePair<WeaponSlotStatus, SoulItemInfo>[] array = m_staticActor._0024gMd();
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].Key == WeaponSlotStatus.CantUnlock || array[i].Key == WeaponSlotStatus.CanUnlock)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SoulSetTip1);
				return;
			}
		}
		SoulPackSetUITask.StartTask(m_weaponInfo, BelongTask.CurrentIntent, CharacterDetailDataType.Normal, EquipSeparatorType.EquipSeparatorType_Unknow, (bool flag) =>
		{
			if (flag)
			{
				BelongTask.Pause();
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
			SoulStoneDesTask soulStoneDesTask = SoulStoneDesTask.StartTask(m_weaponInfo, m_slotIndex, BelongTask.CurrentIntent, SoulStoneDesTask.ItemForgeMode.WeaponSoulInsertMode, Pause, m_charDataType);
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
		if (EventOnBackCb != null)
		{
			EventOnBackCb();
		}
	}

	private void OnInstallSoulCb()
	{
		KeyValuePair<WeaponSlotStatus, SoulItemInfo> keyValuePair = m_staticActor._0024gMd()[m_slotIndex];
		if (keyValuePair.Key == WeaponSlotStatus.Inlayed)
		{
			OnChangeBtnCb();
		}
		else
		{
			OnInsertBtnCb();
		}
	}

	private void OnChangeBtnCb()
	{
		AudioPlayUtility.PlaySoundIndependently("UI_Character_BingRen_ZhuHun_Install");
		if (m_curListSoulItem == null)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_Soul_insert_tip2);
		}
		else
		{
			if (!CheckCanInsert())
			{
				return;
			}
			if (CustomizedCharacterUIUtility.IsSoulInlaid2Char(m_charDataType, m_curListSoulItem.InstanceId) && MessageBox.NeedConfirm(ENMessageBoxConfirmMask.SoulInLayWarning))
			{
				MessageBox.Show(ConfigDataUtils._0024nGb(StringTableId.StringTableId_SoulInLay), () =>
				{
					if (EventOnChangeCb != null)
					{
						EventOnChangeCb(m_weaponInfo.CharacterId, m_slotIndex, m_curListSoulItem.InstanceId);
					}
				}, null, (bool flag) =>
				{
					MessageBox.SetConfirmMask(ENMessageBoxConfirmMask.SoulInLayWarning, !flag);
				});
			}
			else if (EventOnChangeCb != null)
			{
				EventOnChangeCb(m_weaponInfo.CharacterId, m_slotIndex, m_curListSoulItem.InstanceId);
			}
		}
	}

	private bool CheckCanInsert()
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_WeaponInlaySoul))
		{
			return false;
		}
		int  = 0;
		if (!CustomizedCharacterUIUtility.CanWeaponInlaySoul(m_charDataType, m_weaponInfo.CharacterId, m_curListSoulItem.InstanceId, m_slotIndex, out ))
		{
			CommonUtility.ShowErrorCodeStringInfo();
			return false;
		}
		return true;
	}

	private void OnInsertBtnCb()
	{
		AudioPlayUtility.PlaySoundIndependently("UI_Character_BingRen_ZhuHun_Install");
		if (m_curListSoulItem == null)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_Soul_insert_tip2);
		}
		else
		{
			if (!CheckCanInsert())
			{
				return;
			}
			if (CustomizedCharacterUIUtility.IsSoulInlaid2Char(m_charDataType, m_curListSoulItem.InstanceId) && MessageBox.NeedConfirm(ENMessageBoxConfirmMask.SoulInLayWarning))
			{
				MessageBox.Show(ConfigDataUtils._0024nGb(StringTableId.StringTableId_SoulInLay), () =>
				{
					if (EventOnInsertCb != null)
					{
						EventOnInsertCb(m_weaponInfo.CharacterId, m_slotIndex, m_curListSoulItem.InstanceId);
					}
				}, null, (bool flag) =>
				{
					MessageBox.SetConfirmMask(ENMessageBoxConfirmMask.SoulInLayWarning, !flag);
				});
			}
			else if (EventOnInsertCb != null)
			{
				EventOnInsertCb(m_weaponInfo.CharacterId, m_slotIndex, m_curListSoulItem.InstanceId);
			}
		}
	}

	private void OnUninstallBtnCb()
	{
		AudioPlayUtility.PlaySoundIndependently("UI_Character_BingRen_ZhuHun_Uninstall");
		SoulItemInfo curSoulItem = GetCurSoulItem();
		if (curSoulItem == null)
		{
			Debug.LogError("in OnUninstallBtnCb , slotInfo is null !");
		}
		else if (EventOnUninstallCb != null)
		{
			EventOnUninstallCb(m_weaponInfo.CharacterId, m_slotIndex, curSoulItem.InstanceId);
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
