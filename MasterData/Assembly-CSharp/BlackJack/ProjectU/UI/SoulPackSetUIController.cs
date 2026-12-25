using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.TaskNs;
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

public sealed class SoulPackSetUIController : UIControllerBase
{
	public struct PropValueCompare
	{
		public Fix64 cur;

		public Fix64 next;
	}

	public List<KeyValuePair<long, int>> equipedSoulLst = new List<KeyValuePair<long, int>>();

	private Dictionary<PropertiesId, PropValueCompare> m_PropMap = new Dictionary<PropertiesId, PropValueCompare>(EqualityComparer.m_propertiesIdComparer);

	private List<SoulItemInfo> m_PlanSouls = new List<SoulItemInfo>();

	private List<SoulItemInfo> allsoulitemtofilter = new List<SoulItemInfo>(128);

	public SoulPackSetUITask BelongTask;

	private List<RaycastResult> mRCastResults = new List<RaycastResult>();

	public Action<ConfigDataSoulSuitInfo, List<SoulItemInfo>> EventOnWatchSoulGetApproach;

	private CharacterDetailDataType m_charDataType;

	private EquipSeparatorType m_equipType;

	public WeaponInfo m_weaponInfo;

	public int m_charId;

	public int m_curChrIdx;

	public GameObject m_iconTemplateGo;

	public List<SoulItemInfo> m_SetSoulItems = new List<SoulItemInfo>();

	public List<SoulPlanInfo> m_bagItems = new List<SoulPlanInfo>();

	public int m_soulStonePackCountFromServer;

	public List<SoulPlanInfo> m_nofilterbagItems = new List<SoulPlanInfo>();

	public List<SoulPackSetItem> m_itemCtrlList = new List<SoulPackSetItem>();

	private UIItemList<PropertyCompareItemCtrl> m_PropItems = new UIItemList<PropertyCompareItemCtrl>();

	private SoulItemListFilterController m_filterCtrl;

	private SoulFilterPanel_V2 m_sortAndFilterCtrl;

	private SoulPackSetConfirmPanel m_insertTipCtrl;

	private InsertSuccessPanelUICtrl m_sucCtrl;

	public SoulPlanInfo m_curPlan;

	public int m_curPlanInstanceID;

	public SoulPlanInfo m_curActorPlan;

	public SoulPlanInfo m_curActorPlanCache = new SoulPlanInfo
	{
		m_instanceId = 0,
		m_isTop = false,
		m_name = "",
		m_soulInstanceIds = new long[3]
	};

	public GameObject[] m_curSlotsRoot = new GameObject[3];

	public GameObject[] m_nextSlotsRoot = new GameObject[3];

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./Margin/InsetItemListPanel/InsetInfo/CharGroup/TitleGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtPlanName;

	[AutoBind("./Margin/InsetItemListPanel/InsetInfo/CharGroup/CharImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgChr;

	[AutoBind("./Margin/InsetItemListPanel/InsetInfo/ButtonGroup/SaveButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnSave;

	[AutoBind("./Margin/InsetItemListPanel/InsetInfo/ButtonGroup/EditorButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnEdit;

	[AutoBind("./Margin/InsetItemListPanel/InsetInfo/ButtonGroup/DeleteButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnDel;

	[AutoBind("./Margin/InsetItemListPanel/InsetInfo/ButtonGroup/ChangeButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnChange;

	[AutoBind("./Margin/InsetItemListPanel/InsetInfo/Vertical/SlotGroup/Grid1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_curSlots;

	[AutoBind("./Margin/InsetItemListPanel/InsetInfo/Vertical/SlotGroup/ArrowGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goArrow;

	[AutoBind("./Margin/InsetItemListPanel/InsetInfo/Vertical/SlotGroup/Grid2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_nextSlots;

	[AutoBind("./Margin/InsetItemListPanel/InsetInfo/Vertical/InsetResult/DescScrollView/Viewport/Content/DescGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_desstate;

	[AutoBind("./Margin/InsetItemListPanel/InsetInfo/Vertical/InsetResult/DescScrollView/Viewport/Content/DescGroup/InfoItem1", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_suit2state;

	[AutoBind("./Margin/InsetItemListPanel/InsetInfo/Vertical/InsetResult/DescScrollView/Viewport/Content/DescGroup/InfoItem1/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_suit2Text;

	[AutoBind("./Margin/InsetItemListPanel/InsetInfo/Vertical/InsetResult/DescScrollView/Viewport/Content/DescGroup/InfoItem2", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_suit4state;

	[AutoBind("./Margin/InsetItemListPanel/InsetInfo/Vertical/InsetResult/DescScrollView/Viewport/Content/DescGroup/InfoItem2/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_suit4Text;

	[AutoBind("./Margin/InsetItemListPanel/InsetInfo/Vertical/InsetResult/DescScrollView/Viewport/Content/DescGroup/NameGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./Margin/InsetItemListPanel/InsetInfo/Vertical/InsetResult/DescScrollView/Viewport/Content/PropertyGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_propRoot;

	[AutoBind("./Margin/InsetItemListPanel/InsetInfo/Vertical/InsetResult/DescScrollView/Viewport/Content/PropertyGroup/PropretyItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_propItemObj;

	[AutoBind("./Margin/InsetItemListPanel/InsetInfo/Vertical/InsetResult/DescScrollView/Viewport/Content/PropertyGroup/NoneText", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_propnone;

	[AutoBind("./Margin/InsetItemListPanel/ItemList/SortButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_sortButton;

	[AutoBind("./Margin/InsetItemListPanel/ItemList/ChooseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_filterSuitButton;

	[AutoBind("./Margin/InsetItemListPanel/ItemList/ChooseButton/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtfilterBtn;

	[AutoBind("./Margin/InsetItemListPanel/ReturnBgImage", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_returnSortBtn;

	[AutoBind("./Margin/InsetItemListPanel/ItemList/ItemListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_listItemPool;

	[AutoBind("./Margin/InsetItemListPanel/ItemList/ItemListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public LoopVerticalScrollRect m_loopScrollView;

	[AutoBind("./Margin/InsetItemListPanel/ItemList/ItemListScrollView/Viewport", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_soulsetItemViewPort;

	[AutoBind("./Margin/InsetItemListPanel/ItemList/ItemListScrollView/Viewport/Content/Item", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_soulsetItemProtype;

	[AutoBind("./TongHunList", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_filterPanel;

	[AutoBind("./SortList", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_filterItemPanel;

	[AutoBind("./SoulInsetTipUIPrefab", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_soulInsetTipPanel;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_ExplainButton;

	[AutoBind("./SlotOpenSuccessPanel", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_slotInsertSucObj;

	public SoulPlanInfo CurrentSelectPlan
	{
		get
		{
			return m_curPlan;
		}
		set
		{
			m_curPlan = value;
			if (m_curPlan != null)
			{
				m_curPlanInstanceID = m_curPlan.m_instanceId;
			}
		}
	}

	public ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public event Action EventOnBackCb;

	public event Action<int, int, long> EventOnChangeCb;

	public event Action<int, int, long> EventOnInsertCb;

	public event Action<int, int, long> EventOnUninstallCb;

	public UIProcess CreateShowPanelState()
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_stateCtrl, "Show", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateProp(WeaponInfo p1, CharacterDetailDataType p2, EquipSeparatorType p3)
	{
		m_weaponInfo = p1;
		m_charDataType = p2;
		m_equipType = p3;
	}

	public void RefreshProp()
	{
		IStaticActor staticActor = CustomizedCharacterUIUtility.GetStaticActor(m_charDataType, m_charId);
		if (staticActor != null)
		{
			m_weaponInfo = staticActor._0024JNd();
		}
		if (CurrentSelectPlan != null)
		{
			CurrentSelectPlan = m_playerContext.GamePlayer._0024ube(m_curPlanInstanceID);
		}
	}

	public void UpdateView()
	{
		CurrentSelectPlan = null;
		m_sortAndFilterCtrl.OnReset();
		m_filterCtrl.ClearSelections();
		CloseHelperPanel(p1: true);
		m_returnSortBtn.SetActiveSafely(p2: false);
		bool flag = false;
		if (m_curActorPlan != null && SoulPackSetBuildUIController.s_LastEditPlan != null && m_curActorPlan.m_instanceId == SoulPackSetBuildUIController.s_LastEditPlan.m_instanceId)
		{
			for (int i = 0; i < SoulPackSetBuildUIController.s_LastEditPlan.m_soulInstanceIds.Length; i++)
			{
				if (SoulPackSetBuildUIController.s_LastEditPlan.m_soulInstanceIds[i] != m_weaponInfo.SoulStoneInstanceIds[i])
				{
					flag = true;
					break;
				}
			}
		}
		if (SoulPackSetBuildUIController.s_LastEditPlan != null)
		{
			CurrentSelectPlan = SoulPackSetBuildUIController.s_LastEditPlan;
		}
		SoulPackSetBuildUIController.s_LastEditPlan = null;
		ShowSoulSetlist(p1: true);
		ShowCharInfo();
		ShowSlotsInsertInfo(m_curSlotsRoot, m_weaponInfo.SoulStoneInstanceIds);
		UpdateSuitPropShow();
		if (flag)
		{
			OnChange();
		}
	}

	public void UpdateCurrentView(bool p1 = false)
	{
		if (p1)
		{
			CurrentSelectPlan = null;
		}
		RefreshProp();
		ShowSoulSetlist(p1);
		ShowSlotsInsertInfo(m_curSlotsRoot, m_weaponInfo.SoulStoneInstanceIds);
		UpdateSuitPropShow();
	}

	public void RefreshFilterContent()
	{
		UpdateCurrentView();
		if (m_filterCtrl.mbShow)
		{
			m_filterCtrl.RefreshContent(m_SetSoulItems);
		}
	}

	public void CleanCache()
	{
		m_returnSortBtn.SetActiveSafely(p2: false);
		m_weaponInfo = null;
		CurrentSelectPlan = null;
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_backButton.onClick.AddListener(OnBackBtnCb);
		m_sortButton.onClick.AddListener(OnSortBtnCb);
		m_filterSuitButton.onClick.AddListener(OnFilterSuitBtnCb);
		m_returnSortBtn.onClick.AddListener(() =>
		{
			CloseHelperPanel();
		});
		m_iconTemplateGo = m_soulsetItemProtype;
		m_iconTemplateGo.SetActiveSafely(p2: false);
		m_iconTemplateGo.SetParent(gameObject);
		PoolInfo poolInfoByName = m_listItemPool.GetPoolInfoByName("bagItem");
		GameObjectUtility.AddControllerToGameObject<SoulPackSetItem>(m_iconTemplateGo);
		poolInfoByName.prefab = m_iconTemplateGo;
		m_listItemPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
		m_listItemPool.CreatePools();
		m_PropItems.Create(m_propRoot, m_propRoot.transform, m_propItemObj, 10);
		m_filterCtrl = SoulItemListFilterController.CreateCtrl(gameObject.transform);
		m_filterCtrl.OnClose = OnFilterClose;
		m_filterCtrl.OnWatch = OnFilterItemWatch;
		m_sortAndFilterCtrl = SoulFilterPanel_V2.CreateCtrl(gameObject.transform, p2: true);
		m_sortAndFilterCtrl.OnClose = OnFilterItemClose;
		m_sortAndFilterCtrl.SetButtonClickListener("m_closeBtn", OnCloseSortItemfilter);
		m_insertTipCtrl = GameObjectUtility.AddControllerToGameObject<SoulPackSetConfirmPanel>(m_soulInsetTipPanel);
		m_insertTipCtrl.gameObject.SetActiveSafely(p2: false);
		m_filterCtrl.SetActiveSafely(p2: false);
		m_sortAndFilterCtrl.SetActiveSafely(p2: false);
		for (int num = 0; num < m_curSlots.transform.childCount; num++)
		{
			m_curSlotsRoot[num] = m_curSlots.transform.GetChild(num).gameObject;
		}
		for (int num2 = 0; num2 < m_nextSlots.transform.childCount; num2++)
		{
			m_nextSlotsRoot[num2] = m_nextSlots.transform.GetChild(num2).gameObject;
		}
		m_btnSave.AddClickListener(OnSave);
		m_btnEdit.AddClickListener(OnEdit);
		m_btnDel.AddClickListener(OnDel);
		m_btnChange.AddClickListener(OnChange);
		m_sucCtrl = GameObjectUtility.AddControllerToGameObject<InsertSuccessPanelUICtrl>(m_slotInsertSucObj);
	}

	private void ShowSoulSetlist(bool p1 = false)
	{
		List<SoulPlanInfo> list = m_playerContext.GamePlayer._0024tbe();
		m_soulStonePackCountFromServer = Enumerable.Count(list);
		m_bagItems.Clear();
		m_itemCtrlList.Clear();
		m_nofilterbagItems.Clear();
		m_curActorPlan = CustomizedCharacterUIUtility.GetSoulPlanInfoByCharId(m_charDataType, m_weaponInfo.CharacterId);
		m_weaponInfo.SoulStoneInstanceIds.CopyTo(m_curActorPlanCache.m_soulInstanceIds, 0);
		if (m_curActorPlan != null)
		{
			if (CurrentSelectPlan == null)
			{
				CurrentSelectPlan = m_curActorPlan;
			}
		}
		else
		{
			m_curActorPlan = m_curActorPlanCache;
			if (CurrentSelectPlan == null)
			{
				CurrentSelectPlan = m_curActorPlan;
			}
			m_bagItems.Add(m_curActorPlan);
			m_btnSave.SetActiveSafely(p2: true);
			m_btnEdit.SetActiveSafely(p2: false);
			m_btnDel.SetActiveSafely(p2: false);
			m_btnChange.SetActiveSafely(p2: false);
		}
		foreach (SoulPlanInfo item in list)
		{
			if (item.m_soulInstanceIds == null)
			{
				continue;
			}
			m_nofilterbagItems.Add(item);
			if (!m_filterCtrl.IsSelectionEmpty())
			{
				bool flag = false;
				for (int i = 0; i < item.m_soulInstanceIds.Length; i++)
				{
					SoulItemInfo soulItemInfo = m_playerContext.GamePlayer._0024LiD<SoulItemInfo>(item.m_soulInstanceIds[i]);
					if (soulItemInfo != null && m_filterCtrl.CheckIsSelected(soulItemInfo.Config.SoulNameId))
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					continue;
				}
			}
			bool flag2 = false;
			for (int j = 0; j < item.m_soulInstanceIds.Length; j++)
			{
				if (SoulFilterPlanFilterUIUtil.MatchSoulFilterPlan(m_playerContext.GamePlayer._0024LiD<SoulItemInfo>(item.m_soulInstanceIds[j]), m_sortAndFilterCtrl.FilterPlanData.DicFilterValues))
				{
					flag2 = true;
					break;
				}
			}
			if (flag2)
			{
				m_bagItems.Add(item);
			}
		}
		if (!m_bagItems.Contains(CurrentSelectPlan))
		{
			CurrentSelectPlan = null;
		}
		m_SetSoulItems.Clear();
		for (int k = 0; k < m_nofilterbagItems.Count; k++)
		{
			if (m_nofilterbagItems.get_Item(k).m_soulInstanceIds == null)
			{
				continue;
			}
			for (int l = 0; l < m_nofilterbagItems.get_Item(k).m_soulInstanceIds.Length; l++)
			{
				SoulItemInfo soulItemInfo2 = m_playerContext.GamePlayer._0024LiD<SoulItemInfo>(m_nofilterbagItems.get_Item(k).m_soulInstanceIds[l]);
				if (soulItemInfo2 != null)
				{
					m_SetSoulItems.Add(soulItemInfo2);
				}
			}
		}
		m_iconTemplateGo.SetActiveSafely(p2: false);
		int num = 0;
		int num2 = m_bagItems.Count + 1;
		int totalCount = ((num2 > num) ? num2 : num);
		m_loopScrollView.totalCount = totalCount;
		int num3 = 0;
		if (CurrentSelectPlan != null)
		{
			for (int m = 0; m < m_bagItems.Count; m++)
			{
				if (CurrentSelectPlan == m_bagItems.get_Item(m))
				{
					num3 = m;
					break;
				}
			}
			num3 = num3 / 2 * 2;
		}
		if (p1)
		{
			m_loopScrollView.RefillCells(num3);
		}
		else
		{
			Vector2 normalizedPosition = m_loopScrollView.normalizedPosition;
			m_loopScrollView.RefillCells(m_loopScrollView.StartItemIndex);
			m_loopScrollView.normalizedPosition = normalizedPosition;
		}
		UpdateItemCtrlsState();
	}

	private void OnPoolObjectCreated(string p1, GameObject p2)
	{
		if (p1 == "bagItem")
		{
			SoulPackSetItem component = p2.gameObject.GetComponent<SoulPackSetItem>();
			component.EventOnUIItemNeedFill = OnBagItemNeedFill;
			component.EventOnUIItemClick = OnBagItemClick;
			component.OnCreate();
			component.onTopChange = OnPlanTopChange;
			m_itemCtrlList.Add(component);
		}
	}

	private void OnBagItemNeedFill(UIControllerBase p1)
	{
		SoulPackSetItem soulPackSetItem = p1 as SoulPackSetItem;
		if (soulPackSetItem == null)
		{
			return;
		}
		int itemIndex = p1.GetComponent<ScrollItemBaseUIController>().ItemIndex;
		if (itemIndex < m_bagItems.Count)
		{
			soulPackSetItem.Show(m_bagItems.get_Item(itemIndex), m_curActorPlan == m_bagItems.get_Item(itemIndex), m_charDataType);
			soulPackSetItem.SetSelect(CurrentSelectPlan == m_bagItems.get_Item(itemIndex));
			if (!m_itemCtrlList.Contains(soulPackSetItem))
			{
				m_itemCtrlList.Add(soulPackSetItem);
			}
		}
		else
		{
			soulPackSetItem.ShowAdd();
		}
	}

	public void OnPlanTopChange()
	{
		RefreshProp();
		ShowSoulSetlist(p1: true);
		UpdateSuitPropShow();
	}

	public void UpdateItemCtrlsState()
	{
		List<SoulPackSetItem> itemCtrlList = m_itemCtrlList;
		for (int i = 0; i < itemCtrlList.Count; i++)
		{
			if (!itemCtrlList.get_Item(i).GetComponent<PoolObject>().isPooled && itemCtrlList.get_Item(i) != null && CurrentSelectPlan != itemCtrlList.get_Item(i).PlanInfo)
			{
				itemCtrlList.get_Item(i).SetSelect(p1: false);
			}
		}
	}

	private void OnBagItemClick(UIControllerBase p1)
	{
		SoulPackSetItem soulPackSetItem = p1 as SoulPackSetItem;
		if (soulPackSetItem.PlanInfo == null)
		{
			OnNew();
			return;
		}
		if (CurrentSelectPlan != soulPackSetItem.PlanInfo)
		{
			foreach (SoulPackSetItem itemCtrl in m_itemCtrlList)
			{
				itemCtrl.SetSelect(p1: false);
			}
			soulPackSetItem.SetSelect(p1: true);
			CurrentSelectPlan = soulPackSetItem.PlanInfo;
		}
		UpdateSuitPropShow();
	}

	public void UpdateSuitPropShow()
	{
		string text = "";
		text = ((m_curActorPlan == null || m_curActorPlan.m_instanceId == 0) ? ConfigDataUtils._0024thb(StringTableId.StringTableId_SoulSetTip10) : m_curActorPlan.m_name);
		string text2 = "";
		if (CurrentSelectPlan != null && CurrentSelectPlan != m_curActorPlan)
		{
			text2 = ((m_curActorPlan != null) ? $"->{CurrentSelectPlan.m_name}" : CurrentSelectPlan.m_name);
		}
		m_txtPlanName.text = text + text2;
		if (CurrentSelectPlan != null && CurrentSelectPlan != m_curActorPlan && CurrentSelectPlan.m_instanceId != 0)
		{
			m_goArrow.SetActiveSafely(p2: true);
			ShowSlotsInsertInfo(m_nextSlotsRoot, CurrentSelectPlan.m_soulInstanceIds);
			m_nextSlots.SetActiveSafely(p2: true);
			m_desstate.SetActiveSafely(p2: false);
			m_btnSave.SetActiveSafely(p2: false);
			m_btnEdit.SetActiveSafely(p2: true);
			m_btnDel.SetActiveSafely(p2: true);
			m_btnChange.SetActiveSafely(p2: true);
		}
		else
		{
			m_goArrow.SetActiveSafely(p2: false);
			m_nextSlots.SetActiveSafely(p2: false);
			m_desstate.SetActiveSafely(p2: true);
			if (CurrentSelectPlan != null)
			{
				if (CurrentSelectPlan.m_instanceId == 0)
				{
					m_btnSave.SetActiveSafely(p2: true);
					CommonUIStateController component = m_btnSave.GetComponent<CommonUIStateController>();
					m_btnSave.interactable = false;
					if (component != null)
					{
						component.SetToUIStateExtra("Gray");
					}
					for (int i = 0; i < CurrentSelectPlan.m_soulInstanceIds.Length; i++)
					{
						if (CurrentSelectPlan.m_soulInstanceIds[i] > 0)
						{
							m_btnSave.interactable = true;
							if (component != null)
							{
								component.SetToUIStateExtra("Normal");
							}
							break;
						}
					}
					m_btnEdit.SetActiveSafely(p2: false);
					m_btnDel.SetActiveSafely(p2: false);
					m_btnChange.SetActiveSafely(p2: false);
				}
				else
				{
					m_btnSave.SetActiveSafely(p2: false);
					m_btnEdit.SetActiveSafely(p2: true);
					m_btnDel.SetActiveSafely(p2: true);
					m_btnChange.SetActiveSafely(p2: false);
				}
			}
			else
			{
				m_btnSave.SetActiveSafely(p2: false);
				m_btnEdit.SetActiveSafely(p2: true);
			}
		}
		ShowProp();
	}

	public void OnNew()
	{
		if (m_curActorPlan.m_instanceId == 0)
		{
			MessageBox.Show(ConfigDataUtils._0024thb(StringTableId.StringTableId_SoulSetTip11), () =>
			{
				BelongTask.Pause();
				m_curActorPlanCache.m_name = ConfigDataUtils._0024thb(StringTableId.StringTableId_SoulSetDefName);
				SoulPackSetBuildUITask.StartTask(null, BelongTask.CurrentIntent, m_charDataType, m_equipType);
			}, () =>
			{
				OnSave();
			}, ConfigDataUtils._0024thb(StringTableId.StringTableId_New), ConfigDataUtils._0024thb(StringTableId.StringTableId_Save), MessageBoxType.Normal, p7: true);
		}
		else
		{
			BelongTask.Pause();
			SoulPackSetBuildUITask.StartTask(null, BelongTask.CurrentIntent, m_charDataType, m_equipType);
		}
	}

	public void OnSave()
	{
		if (m_curActorPlan == null)
		{
			Debug.LogError("Null actorPlan");
			return;
		}
		if (m_curActorPlan.m_instanceId > 0)
		{
			Debug.LogError("UnVliad actorPlan to save");
			return;
		}
		long num = m_curActorPlan.m_soulInstanceIds.FirstOrDefault((long num2) => num2 != 0);
		string p = string.Empty;
		if (num != 0L)
		{
			SoulItemInfo soulItemInfo = m_playerContext.GamePlayer._0024LiD<SoulItemInfo>(num);
			ConfigDataSoulSuitInfo configDataSoulSuitInfo = ConfigDataLoader.Instance.GetConfigDataSoulSuitInfo(soulItemInfo.Config.SoulNameId);
			p = ConfigDataHelper.StringTableProvider.GetStringInDefaultStringTable(configDataSoulSuitInfo.NameStrKey);
		}
		InputBoxUITask.StartTask(p, (string text) =>
		{
			if (text != null)
			{
				m_curActorPlan.m_name = text;
				int p2 = 0;
				if (!m_playerContext.GamePlayer._0024wbe(m_curActorPlan, out p2))
				{
					TipWindowUITask.ShowTipWindow(p2, TipWindowUITask.TipType.Normal);
				}
				else
				{
					SoulStonePlanAddOrUpdateNetTask soulStonePlanAddOrUpdateNetTask = new SoulStonePlanAddOrUpdateNetTask(m_curActorPlan);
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
								CurrentSelectPlan = soulStonePlanAddOrUpdateNetTask2.m_plan;
								UpdateCurrentView();
							}
						}
					};
					soulStonePlanAddOrUpdateNetTask.Start();
				}
			}
		});
	}

	public void OnEdit()
	{
		BelongTask.Pause();
		SoulPackSetBuildUITask.StartTask(CurrentSelectPlan, BelongTask.CurrentIntent, m_charDataType, m_equipType);
	}

	public void OnDel()
	{
		if (CurrentSelectPlan != null && CurrentSelectPlan.m_instanceId != 0)
		{
			MessageBox.Show(ConfigDataUtils._0024thb(StringTableId.StringTableId_SoulSetTip4), () =>
			{
				SoulPlanDelReq();
			}, () =>
			{
			});
		}
	}

	public void SoulPlanDelReq()
	{
		if (CurrentSelectPlan == null)
		{
			Debug.LogError("SoulPlanDelReq UnvalidPlan");
			return;
		}
		int p = 0;
		if (!m_playerContext.GamePlayer._0024Wbe(CurrentSelectPlan.m_instanceId, out p))
		{
			TipWindowUITask.ShowTipWindow(p, TipWindowUITask.TipType.Normal);
			return;
		}
		SoulStonePlanRemoveNetTask soulStonePlanRemoveNetTask = new SoulStonePlanRemoveNetTask(CurrentSelectPlan.m_instanceId);
		soulStonePlanRemoveNetTask.EventOnStop += (Task task) =>
		{
			if (task is SoulStonePlanRemoveNetTask soulStonePlanRemoveNetTask2)
			{
				if (soulStonePlanRemoveNetTask2.Result != 0)
				{
					TipWindowUITask.ShowTipWindow(soulStonePlanRemoveNetTask2.Result, TipWindowUITask.TipType.Normal);
				}
				else
				{
					UpdateCurrentView(p1: true);
				}
			}
		};
		soulStonePlanRemoveNetTask.Start();
	}

	public void OnChange()
	{
		if (CurrentSelectPlan == null || CurrentSelectPlan.m_instanceId == 0)
		{
			return;
		}
		equipedSoulLst.Clear();
		for (int i = 0; i < CurrentSelectPlan.m_soulInstanceIds.Length; i++)
		{
			if (CustomizedCharacterUIUtility.IsSoulInlaid2Char(m_charDataType, CurrentSelectPlan.m_soulInstanceIds[i]))
			{
				int soulInlaidCharId = CustomizedCharacterUIUtility.GetSoulInlaidCharId(m_charDataType, CurrentSelectPlan.m_soulInstanceIds[i]);
				if (soulInlaidCharId != m_weaponInfo.CharacterId)
				{
					equipedSoulLst.Add(new KeyValuePair<long, int>(CurrentSelectPlan.m_soulInstanceIds[i], soulInlaidCharId));
				}
			}
		}
		if (equipedSoulLst.Count > 0 && MessageBox.NeedConfirm(ENMessageBoxConfirmMask.SoulInLayWarning))
		{
			m_insertTipCtrl.Show(equipedSoulLst, SoulPlanApply, m_charDataType);
			return;
		}
		MessageBox.Show(ConfigDataUtils._0024thb(StringTableId.StringTableId_SoulSetTip5), () =>
		{
			SoulPlanApply();
		}, () =>
		{
		});
	}

	public void SoulPlanApply()
	{
		int p = 0;
		if (!CustomizedCharacterUIUtility.CanApplySoulPlanInfo(m_charDataType, CurrentSelectPlan.m_instanceId, m_weaponInfo.CharacterId, out p))
		{
			TipWindowUITask.ShowTipWindow(p, TipWindowUITask.TipType.Normal);
			return;
		}
		if (m_charDataType == CharacterDetailDataType.EquipSeparator)
		{
			EquipSeparatorWrapper.SendStonePlanEquipMsg(m_weaponInfo.CharacterId, CurrentSelectPlan.m_instanceId, (bool flag) =>
			{
				ShowApplySuc();
				UpdateCurrentView();
			});
			return;
		}
		SoulStonePlanEquipNetTask soulStonePlanEquipNetTask = new SoulStonePlanEquipNetTask(CurrentSelectPlan.m_instanceId, m_weaponInfo.CharacterId);
		soulStonePlanEquipNetTask.EventOnStop += (Task task) =>
		{
			if (task is SoulStonePlanEquipNetTask soulStonePlanEquipNetTask2)
			{
				if (soulStonePlanEquipNetTask2.Result != 0)
				{
					TipWindowUITask.ShowTipWindow(soulStonePlanEquipNetTask2.Result, TipWindowUITask.TipType.Normal);
				}
				else
				{
					ShowApplySuc();
					UpdateCurrentView();
				}
			}
		};
		soulStonePlanEquipNetTask.Start();
	}

	private void ShowCharInfo()
	{
		m_charId = m_weaponInfo.CharacterId;
		IStaticActor staticActor = CustomizedCharacterUIUtility.GetStaticActor(m_charDataType, m_charId);
		m_imgChr.sprite = AssetUtility.GetAsset<Sprite>(staticActor._0024Qmd().GetCharacterHeadIconPath(staticActor._0024JJC()));
	}

	private void ShowSlotsInsertInfo(GameObject[] p1, long[] p2)
	{
		List<SoulItemInfo> list = SoulUIUtil.ConvertSoulPlanToItems(p2);
		int p3 = 0;
		int soulSuitProp = SoulUIUtil.GetSoulSuitProp(list, null, ref p3);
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
		for (int i = 0; i < p2.Length; i++)
		{
			GameObject gameObject = p1[i];
			InsertSoulIconUIController insertSoulIconUIController = gameObject.GetComponent<InsertSoulIconUIController>();
			if (insertSoulIconUIController == null)
			{
				insertSoulIconUIController = GameObjectUtility.AddControllerToGameObject<InsertSoulIconUIController>(gameObject);
				insertSoulIconUIController.OnEventShowOpenSlot += OnSoulSlotItemCb;
			}
			insertSoulIconUIController.ShowInfo(p3: (list.get_Item(i) != null) ? ((list.get_Item(i).Config.SuitGroupId == num) ? configDataSoulSuitInfo.Rarity : Rarity.Rarity_None) : Rarity.Rarity_None, p1: list.get_Item(i), p2: i);
			insertSoulIconUIController.ShowFrame(p1: false);
		}
	}

	public void OnSoulSlotItemCb(InsertSoulIconUIController p1)
	{
		AudioPlayUtility.PlaySoundIndependently("UI_Character_BingRen_JingHunSlot_Click");
		if (!(p1 == null) && p1.SlotItem != null)
		{
			if (CurrentSelectPlan != null && CurrentSelectPlan != m_curActorPlan && CurrentSelectPlan.m_instanceId != 0)
			{
				SoulStoneDesTask.StartTaskPlanWeaponCompare(CurrentSelectPlan, p1.SlotIndex, m_weaponInfo, null, SoulStoneDesTask.ItemForgeMode.SoulPlanCompare, null, m_charDataType, m_equipType).OnCloseUI = OnCloseSoulDes;
			}
			else if (p1.SlotItem != null)
			{
				SoulStoneDesTask.StartTask(p1.SlotItem, null, SoulStoneDesTask.ItemForgeMode.SoulTipMode, null, m_charDataType, m_equipType).OnCloseUI = OnCloseSoulDes;
			}
		}
	}

	public void OnCloseSoulDes(PointerEventData p1)
	{
		for (int i = 0; i < m_itemCtrlList.Count; i++)
		{
			m_itemCtrlList.get_Item(i).UpdateSoulState();
		}
	}

	public void CollectProperty(List<SoulItemInfo> p1, Dictionary<PropertiesId, PropValueCompare> p2, bool p3 = false)
	{
		foreach (SoulItemInfo item in p1)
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
				PropertiesId id = baseProperties.get_Item(i).Id;
				if (p2.ContainsKey(id))
				{
					if (!p3)
					{
						p2.set_Item(id, new PropValueCompare
						{
							cur = p2.get_Item(id).cur + (Fix64)baseProperties.get_Item(i).Value * fix,
							next = p2.get_Item(id).next
						});
					}
					else
					{
						p2.set_Item(id, new PropValueCompare
						{
							cur = p2.get_Item(id).cur,
							next = p2.get_Item(id).next + (Fix64)baseProperties.get_Item(i).Value * fix
						});
					}
				}
				else if (!p3)
				{
					p2.Add(id, new PropValueCompare
					{
						cur = (Fix64)baseProperties.get_Item(i).Value * fix,
						next = Fix64.Zero
					});
				}
				else
				{
					p2.Add(id, new PropValueCompare
					{
						cur = Fix64.Zero,
						next = (Fix64)baseProperties.get_Item(i).Value * fix
					});
				}
			}
			ConfigDataSoulLevelInfo configDataSoulLevelInfo = ConfigDataLoader.Instance.GetConfigDataSoulLevelInfo(item.Level);
			if (configDataSoulLevelInfo == null)
			{
				continue;
			}
			for (int j = 0; j < item.AdvanceProperties.Count; j++)
			{
				if (configDataSoulLevelInfo.UnlockCount <= j)
				{
					continue;
				}
				PropertiesId id2 = item.AdvanceProperties.get_Item(j).Id;
				if (p2.ContainsKey(id2))
				{
					if (!p3)
					{
						p2.set_Item(id2, new PropValueCompare
						{
							cur = p2.get_Item(id2).cur + (Fix64)item.AdvanceProperties.get_Item(j).Value,
							next = p2.get_Item(id2).next
						});
					}
					else
					{
						p2.set_Item(id2, new PropValueCompare
						{
							cur = p2.get_Item(id2).cur,
							next = p2.get_Item(id2).next + (Fix64)item.AdvanceProperties.get_Item(j).Value
						});
					}
				}
				else if (!p3)
				{
					p2.Add(id2, new PropValueCompare
					{
						cur = (Fix64)item.AdvanceProperties.get_Item(j).Value,
						next = Fix64.Zero
					});
				}
				else
				{
					p2.Add(id2, new PropValueCompare
					{
						cur = Fix64.Zero,
						next = (Fix64)item.AdvanceProperties.get_Item(j).Value
					});
				}
			}
		}
	}

	private void ShowProp()
	{
		KeyValuePair<WeaponSlotStatus, SoulItemInfo>[] source = CustomizedCharacterUIUtility.GetStaticActor(m_charDataType, m_weaponInfo.CharacterId)._0024iNd();
		m_PropItems.ClearItem();
		m_PropMap.Clear();
		CollectProperty(source.Select((KeyValuePair<WeaponSlotStatus, SoulItemInfo> keyValuePair) => keyValuePair.Value).ToList(), m_PropMap);
		bool flag = false;
		if (CurrentSelectPlan != null && CurrentSelectPlan != m_curActorPlan && CurrentSelectPlan.m_instanceId != 0)
		{
			m_PlanSouls.Clear();
			for (int num = 0; num < CurrentSelectPlan.m_soulInstanceIds.Length; num++)
			{
				m_PlanSouls.Add(m_playerContext.GamePlayer._0024LiD<SoulItemInfo>(CurrentSelectPlan.m_soulInstanceIds[num]));
			}
			CollectProperty(m_PlanSouls, m_PropMap, p3: true);
			flag = true;
		}
		MergeProperty(m_PropMap);
		List<KeyValuePair<PropertiesId, PropValueCompare>> list = m_PropMap.ToList();
		list.Sort((KeyValuePair<PropertiesId, PropValueCompare> keyValuePair, KeyValuePair<PropertiesId, PropValueCompare> keyValuePair2) =>
		{
			ConfigDataPropertiesInfo configDataPropertiesInfo = ConfigDataLoader.Instance.GetConfigDataPropertiesInfo((int)keyValuePair.Key);
			ConfigDataPropertiesInfo configDataPropertiesInfo2 = ConfigDataLoader.Instance.GetConfigDataPropertiesInfo((int)keyValuePair2.Key);
			if (configDataPropertiesInfo != null && configDataPropertiesInfo2 != null)
			{
				int num2 = configDataPropertiesInfo.SortPriority - configDataPropertiesInfo2.SortPriority;
				if (num2 != 0)
				{
					return num2;
				}
			}
			return keyValuePair.Key - keyValuePair2.Key;
		});
		foreach (KeyValuePair<PropertiesId, PropValueCompare> item in list)
		{
			PropertyCompareItemCtrl propertyCompareItemCtrl = m_PropItems.CreateItem();
			if (flag)
			{
				propertyCompareItemCtrl.ShowPropCompare(item.Key, (int)(long)item.Value.cur, (int)(long)item.Value.next);
			}
			else
			{
				propertyCompareItemCtrl.ShowProp(item.Key, (int)(long)item.Value.cur);
			}
		}
		if (!m_desstate.isActiveAndEnabled)
		{
			return;
		}
		int p = 0;
		int soulSuitProp = SoulUIUtil.GetSoulSuitProp(source.Select((KeyValuePair<WeaponSlotStatus, SoulItemInfo> keyValuePair) => keyValuePair.Value).ToList(), null, ref p);
		if (soulSuitProp > 0)
		{
			m_desstate.SetToUIStateExtra("Normal");
			ConfigDataSoulSuitInfo configDataSoulSuitInfo = ConfigDataLoader.Instance.GetConfigDataSoulSuitInfo(soulSuitProp);
			if (configDataSoulSuitInfo != null)
			{
				string text = ConfigDataUtils._0024Shb(configDataSoulSuitInfo.NameStrKey);
				m_nameText.text = text;
				SoulUIUtil.ShowSuitText(m_suit2state, m_suit2Text, ConfigDataUtils._0024Shb(configDataSoulSuitInfo.TweDesStrKey), p >= 2);
				SoulUIUtil.ShowSuitText(m_suit4state, m_suit4Text, ConfigDataUtils._0024Shb(configDataSoulSuitInfo.ThreeDesStrKey), p >= 3);
			}
		}
		else
		{
			m_desstate.SetToUIStateExtra("None");
		}
	}

	public void ShowApplySuc()
	{
		IStaticActor staticActor = CustomizedCharacterUIUtility.GetStaticActor(m_charDataType, m_weaponInfo.CharacterId);
		int p = 0;
		int soulSuitProp = SoulUIUtil.GetSoulSuitProp((from keyValuePair in staticActor._0024iNd()
			select keyValuePair.Value).ToList(), null, ref p);
		string p2 = null;
		string p3 = null;
		if (soulSuitProp > 0)
		{
			m_desstate.SetToUIStateExtra("Normal");
			ConfigDataSoulSuitInfo configDataSoulSuitInfo = ConfigDataLoader.Instance.GetConfigDataSoulSuitInfo(soulSuitProp);
			if (configDataSoulSuitInfo != null)
			{
				string text = ConfigDataUtils._0024Shb(configDataSoulSuitInfo.NameStrKey);
				m_nameText.text = text;
				p2 = ConfigDataUtils._0024Shb(configDataSoulSuitInfo.TweDesStrKey);
				p3 = ConfigDataUtils._0024Shb(configDataSoulSuitInfo.ThreeDesStrKey);
			}
		}
		m_sucCtrl.ShowPropModCompare(m_PropMap, p, p2, p3);
	}

	public void MergePropertyItem(PropertiesId p1, Dictionary<PropertiesId, PropValueCompare> p2, Fix64 p3, Fix64 p4)
	{
		if (p2.ContainsKey(p1))
		{
			p2.set_Item(p1, new PropValueCompare
			{
				cur = p2.get_Item(p1).cur + p3,
				next = p2.get_Item(p1).next + p4
			});
		}
		else if ((int)(long)p3 > 0 || (int)(long)p4 > 0)
		{
			p2.Add(p1, new PropValueCompare
			{
				cur = p3,
				next = p4
			});
		}
	}

	public void MergeProperty(Dictionary<PropertiesId, PropValueCompare> p1)
	{
		List<KeyValuePair<PropertiesId, PropValueCompare>> list = p1.ToList();
		IStaticActor staticActor = CustomizedCharacterUIUtility.GetStaticActor(m_charDataType, m_weaponInfo.CharacterId);
		Fix64 zero = Fix64.Zero;
		Fix64 zero2 = Fix64.Zero;
		Fix64 zero3 = Fix64.Zero;
		Fix64 zero4 = Fix64.Zero;
		Fix64 zero5 = Fix64.Zero;
		Fix64 zero6 = Fix64.Zero;
		Fix64 zero7 = Fix64.Zero;
		Fix64 zero8 = Fix64.Zero;
		Fix64 zero9 = Fix64.Zero;
		Fix64 zero10 = Fix64.Zero;
		foreach (KeyValuePair<PropertiesId, PropValueCompare> item in list)
		{
			if (item.Key == PropertiesId.PropertiesId_AttackMult_S)
			{
				zero += staticActor._0024yOC() * item.Value.cur / new Fix64(10000);
				zero2 += staticActor._0024yOC() * item.Value.next / new Fix64(10000);
			}
			else if (item.Key == PropertiesId.PropertiesId_SpiritMult_S)
			{
				zero3 += staticActor._0024zOC() * item.Value.cur / new Fix64(10000);
				zero4 += staticActor._0024zOC() * item.Value.next / new Fix64(10000);
			}
			else if (item.Key == PropertiesId.PropertiesId_PhysicDefendMult_S)
			{
				zero5 += staticActor._0024YOC() * item.Value.cur / new Fix64(10000);
				zero6 += staticActor._0024YOC() * item.Value.next / new Fix64(10000);
			}
			else if (item.Key == PropertiesId.PropertiesId_MagicDefendMult_S)
			{
				zero7 += staticActor._0024ZOC() * item.Value.cur / new Fix64(10000);
				zero8 += staticActor._0024ZOC() * item.Value.next / new Fix64(10000);
			}
			else if (item.Key == PropertiesId.PropertiesId_HpMaxMult_S)
			{
				zero9 += staticActor._0024XOC() * item.Value.cur / new Fix64(10000);
				zero10 += staticActor._0024XOC() * item.Value.next / new Fix64(10000);
			}
		}
		MergePropertyItem(PropertiesId.PropertiesId_AttackAdditional_S, p1, zero, zero2);
		MergePropertyItem(PropertiesId.PropertiesId_SpiritAdditional_S, p1, zero3, zero4);
		MergePropertyItem(PropertiesId.PropertiesId_PhysicDefendAdditional_S, p1, zero5, zero6);
		MergePropertyItem(PropertiesId.PropertiesId_MagicDefendAdditional_S, p1, zero7, zero8);
		MergePropertyItem(PropertiesId.PropertiesId_HpAdditional_S, p1, zero9, zero10);
		p1.Remove(PropertiesId.PropertiesId_AttackMult_S);
		p1.Remove(PropertiesId.PropertiesId_SpiritMult_S);
		p1.Remove(PropertiesId.PropertiesId_PhysicDefendMult_S);
		p1.Remove(PropertiesId.PropertiesId_MagicDefendMult_S);
		p1.Remove(PropertiesId.PropertiesId_HpMaxMult_S);
	}

	private void OnFilterSuitBtnCb()
	{
		AudioPlayUtility.PlaySoundIndependently("UI_Characteri_TongHun_Show");
		m_filterCtrl.Show(m_weaponInfo, m_SetSoulItems);
		m_returnSortBtn.SetActiveSafely(p2: true);
	}

	private void OnSortBtnCb()
	{
		if (m_sortAndFilterCtrl.mbShow)
		{
			m_sortAndFilterCtrl.Close(p1: false);
			return;
		}
		m_sortAndFilterCtrl.Show();
		m_returnSortBtn.SetActiveSafely(p2: true);
	}

	private void OnCloseSortItemfilter(UIControllerBase p1)
	{
		CloseHelperPanel();
	}

	private void CloseHelperPanel(bool p1 = false)
	{
		m_insertTipCtrl.gameObject.SetActiveSafely(p2: false);
		if (m_sortAndFilterCtrl.mbShow)
		{
			m_sortAndFilterCtrl.Close(p1);
		}
		if (m_filterCtrl.mbShow)
		{
			m_filterCtrl.Close(p1);
		}
		m_returnSortBtn.SetActiveSafely(p2: false);
	}

	private void OnBackBtnCb()
	{
		SoulPackSetBuildUIController.s_LastEditPlan = null;
		if (EventOnBackCb != null)
		{
			EventOnBackCb();
		}
	}

	private void OnChangeBtnCb()
	{
		AudioPlayUtility.PlaySoundIndependently("UI_Character_BingRen_ZhuHun_Install");
	}

	private void OnInsertBtnCb()
	{
		AudioPlayUtility.PlaySoundIndependently("UI_Character_BingRen_ZhuHun_Install");
	}

	private void OnSoulDesClose(PointerEventData p1)
	{
		UpdateItemCtrlLockState();
	}

	private void OnDesDrag(PointerEventData p1, int p2)
	{
		if (p1 == null || !(p1.pointerCurrentRaycast.gameObject != null))
		{
			return;
		}
		mRCastResults.Clear();
		if (EventSystem.current != null)
		{
			EventSystem.current.RaycastAll(p1, mRCastResults);
			for (int i = 0; i < mRCastResults.Count; i++)
			{
				if (mRCastResults.get_Item(i).gameObject == m_loopScrollView.gameObject)
				{
					switch (p2)
					{
					case -1:
						ExecuteEvents.ExecuteHierarchy(m_loopScrollView.gameObject, p1, ExecuteEvents.beginDragHandler);
						break;
					case 0:
						ExecuteEvents.ExecuteHierarchy(m_loopScrollView.gameObject, p1, ExecuteEvents.dragHandler);
						break;
					case 1:
						ExecuteEvents.ExecuteHierarchy(m_loopScrollView.gameObject, p1, ExecuteEvents.endDragHandler);
						break;
					}
				}
			}
		}
		else if (p2 == 1)
		{
			ExecuteEvents.ExecuteHierarchy(m_loopScrollView.gameObject, p1, ExecuteEvents.endDragHandler);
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

	private void OnFilterClose(bool p1)
	{
		m_returnSortBtn.SetActiveSafely(p2: false);
		if (p1)
		{
			ShowSoulSetlist(p1: true);
			UpdateSuitPropShow();
		}
	}

	private void OnFilterItemWatch(ConfigDataSoulSuitInfo p1, List<SoulItemInfo> p2)
	{
		if (EventOnWatchSoulGetApproach != null)
		{
			EventOnWatchSoulGetApproach(p1, p2);
		}
	}

	private void OnFilterItemClose()
	{
		m_returnSortBtn.SetActiveSafely(p2: false);
		ShowSoulSetlist(p1: true);
		UpdateSuitPropShow();
	}
}
