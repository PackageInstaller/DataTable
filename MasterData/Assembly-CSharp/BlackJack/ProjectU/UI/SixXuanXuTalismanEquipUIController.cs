using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SixXuanXuTalismanEquipUIController : UIControllerBase
{
	private enum TalismanFilterType
	{
		All,
		SSR,
		SR,
		R
	}

	private const string FilterPanelStateShow = "Show";

	private const string FilterPanelStateClose = "Close";

	private const string FilterStateSelected = "Select";

	private const string FilterStateUnselected = "Unselect";

	private bool m_isFilterPanelShown;

	private TalismanFilterType m_filterType;

	private readonly List<int> m_allTalismanIds = new List<int>();

	private readonly List<ButtonEx> m_filterOptionButtons = new List<ButtonEx>();

	[AutoBind("./ListGroup/SortList", AutoBindAttribute.InitState.Inactive, false)]
	public Transform m_filterPanel;

	[AutoBind("./ListGroup/SortList", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_filterPanelStateCtrl;

	[AutoBind("./ListGroup/SortButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_filterButton;

	[AutoBind("./ListGroup/SortButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_filterCtrl;

	[AutoBind("./ListGroup/SortList/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_filterCloseButton;

	[AutoBind("./ListGroup/SortButton/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_filterButtonText;

	[AutoBind("./ListGroup/SortList/List/All", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_filterAllItem;

	[AutoBind("./ListGroup/SortList/List/All", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_filterAllStateCtrl;

	[AutoBind("./ListGroup/SortList/List/SSR", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_filterSsrItem;

	[AutoBind("./ListGroup/SortList/List/SSR", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_filterSsrStateCtrl;

	[AutoBind("./ListGroup/SortList/List/SR", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_filterSrItem;

	[AutoBind("./ListGroup/SortList/List/SR", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_filterSrStateCtrl;

	[AutoBind("./ListGroup/SortList/List/R", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_filterRItem;

	[AutoBind("./ListGroup/SortList/List/R", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_filterRStateCtrl;

	private const int PageItemCount = 6;

	private const int InvalidSlotIndex = -1;

	private int m_entryId;

	private int m_unlockedSlotCount;

	private int m_currentPageIndex;

	private readonly List<int> m_talismanIds = new List<int>();

	private readonly List<int> m_equippedTalismanIds = new List<int>();

	private readonly List<SixXuanXuTalismanEquipItemUIController> m_itemCtrls = new List<SixXuanXuTalismanEquipItemUIController>();

	private readonly List<SixXuanXuTalismanEquipSlotUIController> m_slotCtrls = new List<SixXuanXuTalismanEquipSlotUIController>();

	private readonly List<SixXuanXuTalismanSlotViewData> m_slotViewDataList = new List<SixXuanXuTalismanSlotViewData>();

	private GameObject m_dragItemGo;

	private RectTransform m_dragItemRect;

	private Transform m_dragRoot;

	private Camera m_dragCamera;

	private SixXuanXuTalismanItemUIController m_dragItemCtrl;

	private int m_draggingTalismanId;

	[AutoBind("./CarryGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController StateCtrl1;

	[AutoBind("./ListGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController StateCtrl2;

	[AutoBind("./ListGroup/BackButton", AutoBindAttribute.InitState.NotInit, true)]
	public Button m_backButton;

	[AutoBind("./HelpButton", AutoBindAttribute.InitState.NotInit, true)]
	public Button m_helpButton;

	[AutoBind("./ListGroup/BottomGroup/LeftButton", AutoBindAttribute.InitState.NotInit, true)]
	public Button m_leftPageButton;

	[AutoBind("./ListGroup/BottomGroup/RightButton", AutoBindAttribute.InitState.NotInit, true)]
	public Button m_rightPageButton;

	[AutoBind("./ListGroup/BottomGroup/CountText", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_pageText;

	[AutoBind("./ListGroup/ScrollViewList/Viewport/Content", AutoBindAttribute.InitState.NotInit, true)]
	public Transform m_itemRoot;

	[AutoBind("./ListGroup/ScrollViewList/Viewport/Content/Item", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_itemTemplate;

	[AutoBind("./CarryGroup/ItemGroup/Item1", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_slotItem1;

	[AutoBind("./CarryGroup/ItemGroup/Item2", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_slotItem2;

	[AutoBind("./CarryGroup/ItemGroup/Item3", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_slotItem3;

	[AutoBind("./CarryGroup/ItemGroup/Item4", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_slotItem4;

	[AutoBind("./CarryGroup/ItemGroup/Item5", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_slotItem5;

	public event Action<List<int>> EventOnEquipChanged;

	public void ToggleFilterPanel()
	{
		SetFilterPanelVisible(!m_isFilterPanelShown, p2: false);
	}

	private void InitFilterView()
	{
		m_filterType = TalismanFilterType.All;
		m_isFilterPanelShown = false;
		InitFilterOptionButton(m_filterAllItem, OnFilterAllButtonClick);
		InitFilterOptionButton(m_filterSsrItem, OnFilterSsrButtonClick);
		InitFilterOptionButton(m_filterSrItem, OnFilterSrButtonClick);
		InitFilterOptionButton(m_filterRItem, OnFilterRButtonClick);
		UpdateFilterView();
		SetFilterPanelVisible(p1: false, p2: true);
	}

	private void InitFilterOptionButton(Transform p1, UnityAction p2)
	{
		if (p1 == null || p2 == null)
		{
			return;
		}
		ButtonEx component = p1.GetComponent<ButtonEx>();
		if (!(component == null))
		{
			component.onClick.RemoveListener(p2);
			component.onClick.AddListener(p2);
			if (!m_filterOptionButtons.Contains(component))
			{
				m_filterOptionButtons.Add(component);
			}
		}
	}

	private void ClearFilterOptionButtons()
	{
		for (int i = 0; i < m_filterOptionButtons.Count; i++)
		{
			ButtonEx buttonEx = m_filterOptionButtons.get_Item(i);
			if (!(buttonEx == null))
			{
				buttonEx.onClick.RemoveListener(OnFilterAllButtonClick);
				buttonEx.onClick.RemoveListener(OnFilterSsrButtonClick);
				buttonEx.onClick.RemoveListener(OnFilterSrButtonClick);
				buttonEx.onClick.RemoveListener(OnFilterRButtonClick);
			}
		}
		m_filterOptionButtons.Clear();
	}

	private void OnFilterAllButtonClick()
	{
		SetFilterType(TalismanFilterType.All);
	}

	private void OnFilterSsrButtonClick()
	{
		SetFilterType(TalismanFilterType.SSR);
	}

	private void OnFilterSrButtonClick()
	{
		SetFilterType(TalismanFilterType.SR);
	}

	private void OnFilterRButtonClick()
	{
		SetFilterType(TalismanFilterType.R);
	}

	private void SetFilterType(TalismanFilterType p1)
	{
		m_filterType = p1;
		m_currentPageIndex = 0;
		ApplyFilterToItemList();
		UpdateFilterView();
		SetFilterPanelVisible(p1: false, p2: false);
	}

	private void UpdateItemList(IList<int> p1)
	{
		m_allTalismanIds.Clear();
		if (p1 != null)
		{
			m_allTalismanIds.AddRange(p1);
		}
		ApplyFilterToItemList();
	}

	private void ApplyFilterToItemList()
	{
		m_talismanIds.Clear();
		for (int i = 0; i < m_allTalismanIds.Count; i++)
		{
			int num = m_allTalismanIds.get_Item(i);
			if (IsMatchFilter(num))
			{
				m_talismanIds.Add(num);
			}
		}
		m_currentPageIndex = Math.Max(0, Math.Min(m_currentPageIndex, GetMaxPageIndex()));
		UpdatePageItems();
		UpdatePageState();
	}

	private bool IsMatchFilter(int p1)
	{
		if (m_filterType == TalismanFilterType.All)
		{
			return true;
		}
		ConfigDataSixXuanXuTalismanInfo configDataSixXuanXuTalismanInfo = ConfigDataLoader.Instance.GetConfigDataSixXuanXuTalismanInfo(p1);
		if (configDataSixXuanXuTalismanInfo == null)
		{
			return false;
		}
		return m_filterType switch
		{
			TalismanFilterType.SSR => configDataSixXuanXuTalismanInfo.Rarity == Rarity.Rarity_SSR, 
			TalismanFilterType.SR => configDataSixXuanXuTalismanInfo.Rarity == Rarity.Rarity_SR, 
			TalismanFilterType.R => configDataSixXuanXuTalismanInfo.Rarity == Rarity.Rarity_R, 
			_ => true, 
		};
	}

	private void UpdateFilterView()
	{
		SetFilterOptionState(m_filterAllStateCtrl, m_filterType == TalismanFilterType.All);
		SetFilterOptionState(m_filterSsrStateCtrl, m_filterType == TalismanFilterType.SSR);
		SetFilterOptionState(m_filterSrStateCtrl, m_filterType == TalismanFilterType.SR);
		SetFilterOptionState(m_filterRStateCtrl, m_filterType == TalismanFilterType.R);
		m_filterButtonText.SetTextSafely(GetFilterDisplayText(m_filterType));
		if (null != m_filterCtrl)
		{
			m_filterCtrl.SetToUIStateExtra((m_filterType == TalismanFilterType.All) ? "Normal" : "Sort");
		}
	}

	private static void SetFilterOptionState(CommonUIStateController p1, bool p2)
	{
		if (!(p1 == null))
		{
			p1.SetToUIStateExtra(p2 ? "Select" : "Unselect", p2: true, p3: false);
		}
	}

	private void SetFilterPanelVisible(bool p1, bool p2)
	{
		m_isFilterPanelShown = p1;
		if (m_filterPanel == null)
		{
			return;
		}
		if (p1)
		{
			m_filterPanel.gameObject.SetActiveSafely(p2: true);
		}
		if (m_filterPanelStateCtrl != null)
		{
			m_filterPanelStateCtrl.SetToUIStateExtra(p1 ? "Show" : "Close", p2, p3: false, (bool flag) =>
			{
				if (!m_isFilterPanelShown && m_filterPanel != null)
				{
					m_filterPanel.gameObject.SetActiveSafely(p2: false);
				}
			});
		}
		else
		{
			m_filterPanel.gameObject.SetActiveSafely(p1);
		}
		if (!p1 & p2)
		{
			m_filterPanel.gameObject.SetActiveSafely(p2: false);
		}
	}

	private static string GetFilterDisplayText(TalismanFilterType p1)
	{
		if (p1 == TalismanFilterType.All)
		{
			return StringTableId.StringTableId_Character_All.GetString();
		}
		return StringTableId.StringTableId_HuanShouTip9.GetString();
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		InitItemCtrls();
		InitSlotCtrls();
		InitFilterView();
	}

	public override void Clear()
	{
		foreach (SixXuanXuTalismanEquipItemUIController itemCtrl in m_itemCtrls)
		{
			UnbindItemCtrl(itemCtrl);
		}
		foreach (SixXuanXuTalismanEquipSlotUIController slotCtrl in m_slotCtrls)
		{
			UnbindSlotCtrl(slotCtrl);
		}
		m_itemCtrls.Clear();
		m_allTalismanIds.Clear();
		m_talismanIds.Clear();
		m_slotCtrls.Clear();
		m_slotViewDataList.Clear();
		m_draggingTalismanId = 0;
		ClearFilterOptionButtons();
		m_filterType = TalismanFilterType.All;
		m_isFilterPanelShown = false;
		EventOnEquipChanged = null;
		base.Clear();
	}

	public void UpdateView(int p1, IList<int> p2, IList<int> p3)
	{
		m_entryId = p1;
		m_unlockedSlotCount = SixXuanXuUtil.GetUnlockedSlotCount(m_entryId);
		m_equippedTalismanIds.Clear();
		if (p3 != null)
		{
			m_equippedTalismanIds.AddRange(p3);
		}
		UpdateSlotList();
		UpdateItemList(p2);
	}

	public void ShowPrevPage()
	{
		if (m_currentPageIndex > 0)
		{
			m_currentPageIndex--;
			UpdatePageItems();
			UpdatePageState();
		}
	}

	public void ShowNextPage()
	{
		int maxPageIndex = GetMaxPageIndex();
		if (m_currentPageIndex < maxPageIndex)
		{
			m_currentPageIndex++;
			UpdatePageItems();
			UpdatePageState();
		}
	}

	public void ResetPageIndex()
	{
		m_currentPageIndex = 0;
	}

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(StateCtrl1, p1 ? "Show" : "Close", p3: false, p4: true);
		UIPlayingEffectInfo uIPlayingEffectInfo2 = new UIPlayingEffectInfo(StateCtrl2, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo, uIPlayingEffectInfo2);
	}

	private void InitItemCtrls()
	{
		m_itemCtrls.Clear();
		if (m_itemTemplate == null)
		{
			return;
		}
		Transform transform = ((m_itemRoot != null) ? m_itemRoot : m_itemTemplate.transform.parent);
		List<GameObject> list = new List<GameObject> { m_itemTemplate };
		for (int i = 1; i < 6; i++)
		{
			if (transform == null)
			{
				break;
			}
			list.Add(GameObjectUtility.CloneGameObject(m_itemTemplate, transform));
		}
		foreach (GameObject item in list)
		{
			AddItemCtrl(item);
		}
	}

	private void AddItemCtrl(GameObject p1)
	{
		if (!(p1 == null))
		{
			SixXuanXuTalismanEquipItemUIController sixXuanXuTalismanEquipItemUIController = p1.GetComponent<SixXuanXuTalismanEquipItemUIController>();
			if (sixXuanXuTalismanEquipItemUIController == null)
			{
				sixXuanXuTalismanEquipItemUIController = GameObjectUtility.AddControllerToGameObject<SixXuanXuTalismanEquipItemUIController>(p1);
			}
			if (!(sixXuanXuTalismanEquipItemUIController == null))
			{
				UnbindItemCtrl(sixXuanXuTalismanEquipItemUIController);
				BindItemCtrl(sixXuanXuTalismanEquipItemUIController);
				sixXuanXuTalismanEquipItemUIController.UpdateView(m_entryId, 0);
				m_itemCtrls.Add(sixXuanXuTalismanEquipItemUIController);
			}
		}
	}

	private void InitSlotCtrls()
	{
		m_slotCtrls.Clear();
		AddSlotCtrl(m_slotItem1);
		AddSlotCtrl(m_slotItem2);
		AddSlotCtrl(m_slotItem3);
		AddSlotCtrl(m_slotItem4);
		AddSlotCtrl(m_slotItem5);
	}

	private void AddSlotCtrl(GameObject p1)
	{
		if (!(p1 == null))
		{
			SixXuanXuTalismanEquipSlotUIController sixXuanXuTalismanEquipSlotUIController = p1.GetComponent<SixXuanXuTalismanEquipSlotUIController>();
			if (sixXuanXuTalismanEquipSlotUIController == null)
			{
				sixXuanXuTalismanEquipSlotUIController = GameObjectUtility.AddControllerToGameObject<SixXuanXuTalismanEquipSlotUIController>(p1);
			}
			if (!(sixXuanXuTalismanEquipSlotUIController == null))
			{
				UnbindSlotCtrl(sixXuanXuTalismanEquipSlotUIController);
				BindSlotCtrl(sixXuanXuTalismanEquipSlotUIController);
				m_slotCtrls.Add(sixXuanXuTalismanEquipSlotUIController);
			}
		}
	}

	private void UpdatePageItems()
	{
		int num = m_currentPageIndex * 6;
		bool flag = HasEquippedDisableOthersTalisman();
		for (int i = 0; i < m_itemCtrls.Count; i++)
		{
			SixXuanXuTalismanEquipItemUIController sixXuanXuTalismanEquipItemUIController = m_itemCtrls.get_Item(i);
			if (!(sixXuanXuTalismanEquipItemUIController == null))
			{
				int num2 = num + i;
				int num3 = ((num2 >= 0 && num2 < m_talismanIds.Count) ? m_talismanIds.get_Item(num2) : 0);
				bool flag2 = IsEquippedTalisman(num3);
				bool p = ((num3 > 0) & flag) && !flag2;
				sixXuanXuTalismanEquipItemUIController.UpdateView(m_entryId, num3, flag2, p);
			}
		}
		RefreshDraggingDarkMask();
	}

	private void UpdatePageState()
	{
		int maxPageIndex = GetMaxPageIndex();
		m_leftPageButton.SetActiveSafely(m_currentPageIndex > 0);
		m_rightPageButton.SetActiveSafely(m_currentPageIndex < maxPageIndex);
		m_pageText.SetTextSafely((m_talismanIds.Count > 0) ? $"<color=#DF8626>{m_currentPageIndex + 1}</color>/{maxPageIndex + 1}" : "0/0");
	}

	private int GetMaxPageIndex()
	{
		if (m_talismanIds.Count <= 0)
		{
			return 0;
		}
		return (m_talismanIds.Count - 1) / 6;
	}

	private void UpdateSlotList()
	{
		SixXuanXuUtil.FillTalismanSlotViewDataList(m_entryId, m_equippedTalismanIds, m_slotViewDataList);
		for (int i = 0; i < m_slotCtrls.Count; i++)
		{
			SixXuanXuTalismanEquipSlotUIController sixXuanXuTalismanEquipSlotUIController = m_slotCtrls.get_Item(i);
			if (!(sixXuanXuTalismanEquipSlotUIController == null))
			{
				sixXuanXuTalismanEquipSlotUIController.UpdateView((i < m_slotViewDataList.Count) ? m_slotViewDataList.get_Item(i) : null);
			}
		}
		RefreshDraggingDarkMask();
	}

	private void BindItemCtrl(SixXuanXuTalismanEquipItemUIController p1)
	{
		if (!(p1 == null))
		{
			p1.EventOnBeginDrag += OnItemBeginDrag;
			p1.EventOnDrag += OnItemDrag;
			p1.EventOnEndDrag += OnItemEndDrag;
		}
	}

	private void UnbindItemCtrl(SixXuanXuTalismanEquipItemUIController p1)
	{
		if (!(p1 == null))
		{
			p1.EventOnBeginDrag -= OnItemBeginDrag;
			p1.EventOnDrag -= OnItemDrag;
			p1.EventOnEndDrag -= OnItemEndDrag;
		}
	}

	private void BindSlotCtrl(SixXuanXuTalismanEquipSlotUIController p1)
	{
		if (!(p1 == null))
		{
			p1.EventOnBeginDrag += OnSlotBeginDrag;
			p1.EventOnDrag += OnSlotDrag;
			p1.EventOnEndDrag += OnSlotEndDrag;
		}
	}

	private void UnbindSlotCtrl(SixXuanXuTalismanEquipSlotUIController p1)
	{
		if (!(p1 == null))
		{
			p1.EventOnBeginDrag -= OnSlotBeginDrag;
			p1.EventOnDrag -= OnSlotDrag;
			p1.EventOnEndDrag -= OnSlotEndDrag;
		}
	}

	private void OnItemBeginDrag(SixXuanXuTalismanEquipItemUIController p1, PointerEventData p2)
	{
		if (!(p1 == null) && p1.TalismanId > 0 && p1.IsUnlocked)
		{
			ShowDragItem(p1.TalismanId, p2);
		}
	}

	private void OnItemDrag(SixXuanXuTalismanEquipItemUIController p1, PointerEventData p2)
	{
		UpdateDragItemPosition(p2);
	}

	private void OnItemEndDrag(SixXuanXuTalismanEquipItemUIController p1, PointerEventData p2)
	{
		HideDragItem();
		if (!(p1 == null) && p1.TalismanId > 0 && p1.IsUnlocked && TryFindTargetSlot(p2, out var p3, out var p4) && p3.ViewData != null && p3.ViewData.IsUnlocked)
		{
			HandleTalismanDrop(p1.TalismanId, -1, p4);
		}
	}

	private void OnSlotBeginDrag(SixXuanXuTalismanEquipSlotUIController p1, PointerEventData p2)
	{
		if (!(p1 == null) && p1.ViewData != null && p1.ViewData.TalismanId > 0)
		{
			ShowDragItem(p1.ViewData.TalismanId, p2);
		}
	}

	private void OnSlotDrag(SixXuanXuTalismanEquipSlotUIController p1, PointerEventData p2)
	{
		UpdateDragItemPosition(p2);
	}

	private void OnSlotEndDrag(SixXuanXuTalismanEquipSlotUIController p1, PointerEventData p2)
	{
		HideDragItem();
		if (p1 == null || p1.ViewData == null || p1.ViewData.TalismanId <= 0)
		{
			return;
		}
		int slotCtrlIndex = GetSlotCtrlIndex(p1);
		if (slotCtrlIndex >= 0)
		{
			if (!TryFindTargetSlot(p2, out var p3, out var p4))
			{
				HandleTalismanDrop(p1.ViewData.TalismanId, slotCtrlIndex, -1);
			}
			else if (p3.ViewData != null && p3.ViewData.IsUnlocked)
			{
				HandleTalismanDrop(p1.ViewData.TalismanId, slotCtrlIndex, p4);
			}
		}
	}

	private void ShowDragItem(int p1, PointerEventData p2)
	{
		if (p1 > 0)
		{
			if (m_dragItemCtrl == null)
			{
				m_dragItemCtrl = CreateDragItemCtrl();
			}
			if (!(m_dragItemCtrl == null) && !(m_dragItemGo == null))
			{
				m_dragItemCtrl.UpdateView(p1);
				m_dragItemCtrl.SetDarkMaskVisible(p1: false);
				m_dragItemGo.transform.SetAsLastSibling();
				m_dragItemGo.SetActiveSafely(p2: true);
				m_draggingTalismanId = p1;
				RefreshDraggingDarkMask();
				UpdateDragItemPosition(p2);
			}
		}
	}

	private void UpdateDragItemPosition(PointerEventData p1)
	{
		if (!(m_dragItemRect == null) && p1 != null)
		{
			RectTransform rectTransform = transform as RectTransform;
			if (!(rectTransform == null) && RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform, p1.position, GetDragCamera(p1), out var localPoint))
			{
				m_dragItemRect.anchoredPosition = localPoint;
			}
		}
	}

	private void HideDragItem()
	{
		if (m_dragItemGo != null)
		{
			m_dragItemGo.SetActiveSafely(p2: false);
		}
		if (m_draggingTalismanId > 0)
		{
			m_draggingTalismanId = 0;
			RefreshDraggingDarkMask();
		}
	}

	private void RefreshDraggingDarkMask()
	{
		for (int i = 0; i < m_itemCtrls.Count; i++)
		{
			SixXuanXuTalismanEquipItemUIController sixXuanXuTalismanEquipItemUIController = m_itemCtrls.get_Item(i);
			if (!(sixXuanXuTalismanEquipItemUIController == null))
			{
				sixXuanXuTalismanEquipItemUIController.SetDarkMaskVisible(ShouldShowDraggingDarkMask(sixXuanXuTalismanEquipItemUIController.TalismanId));
			}
		}
		for (int j = 0; j < m_slotCtrls.Count; j++)
		{
			SixXuanXuTalismanEquipSlotUIController sixXuanXuTalismanEquipSlotUIController = m_slotCtrls.get_Item(j);
			if (!(sixXuanXuTalismanEquipSlotUIController == null))
			{
				int p = ((sixXuanXuTalismanEquipSlotUIController.ViewData != null) ? sixXuanXuTalismanEquipSlotUIController.ViewData.TalismanId : 0);
				sixXuanXuTalismanEquipSlotUIController.SetDarkMaskVisible(ShouldShowDraggingDarkMask(p));
			}
		}
	}

	private bool ShouldShowDraggingDarkMask(int p1)
	{
		if (m_draggingTalismanId > 0)
		{
			return p1 == m_draggingTalismanId;
		}
		return false;
	}

	private SixXuanXuTalismanItemUIController CreateDragItemCtrl()
	{
		Transform p = transform;
		GameObject asset = AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/OB71LiuDaoGuiXuPrefab/OB71LiuDaoXuanJiFuItem.prefab");
		if (asset == null)
		{
			Debug.LogWarningFormat("SixXuanXu talisman drag item prefab is null, path:{0}.", "Assets/GameProject/RuntimeAssets/UI/UIPrefab/OB71LiuDaoGuiXuPrefab/OB71LiuDaoXuanJiFuItem.prefab");
			return null;
		}
		m_dragItemGo = GameObjectUtility.CloneGameObject(asset, p);
		m_dragItemGo.name = "SixXuanXuTalismanDragItem";
		m_dragItemRect = m_dragItemGo.transform as RectTransform;
		SixXuanXuTalismanItemUIController result = GameObjectUtility.AddControllerToGameObject<SixXuanXuTalismanItemUIController>(m_dragItemGo);
		m_dragItemGo.SetActiveSafely(p2: false);
		return result;
	}

	private Camera GetDragCamera(PointerEventData p1)
	{
		if (p1 != null && p1.pressEventCamera != null)
		{
			return p1.pressEventCamera;
		}
		if (m_dragCamera == null)
		{
			Canvas componentInParent = GetComponentInParent<Canvas>();
			m_dragCamera = ((componentInParent != null && componentInParent.worldCamera != null) ? componentInParent.worldCamera : GetComponentInParent<Camera>());
		}
		return m_dragCamera;
	}

	private bool TryFindTargetSlot(PointerEventData p1, out SixXuanXuTalismanEquipSlotUIController p2, out int p3)
	{
		p2 = null;
		p3 = -1;
		if (p1 == null)
		{
			return false;
		}
		Camera pressEventCamera = p1.pressEventCamera;
		Vector2 position = p1.position;
		for (int i = 0; i < m_slotCtrls.Count; i++)
		{
			SixXuanXuTalismanEquipSlotUIController sixXuanXuTalismanEquipSlotUIController = m_slotCtrls.get_Item(i);
			if (sixXuanXuTalismanEquipSlotUIController != null && sixXuanXuTalismanEquipSlotUIController.ContainsScreenPoint(position, pressEventCamera))
			{
				p2 = sixXuanXuTalismanEquipSlotUIController;
				p3 = i;
				return true;
			}
		}
		return false;
	}

	private int GetSlotCtrlIndex(SixXuanXuTalismanEquipSlotUIController p1)
	{
		if (p1 == null)
		{
			return -1;
		}
		for (int i = 0; i < m_slotCtrls.Count; i++)
		{
			if (m_slotCtrls.get_Item(i) == p1)
			{
				return i;
			}
		}
		return -1;
	}

	private bool IsEquippedTalisman(int p1)
	{
		if (p1 <= 0)
		{
			return false;
		}
		for (int i = 0; i < m_equippedTalismanIds.Count; i++)
		{
			if (m_equippedTalismanIds.get_Item(i) == p1)
			{
				return true;
			}
		}
		return false;
	}

	private bool HasEquippedDisableOthersTalisman()
	{
		for (int i = 0; i < m_equippedTalismanIds.Count; i++)
		{
			if (IsDisableOthersTalisman(m_equippedTalismanIds.get_Item(i)))
			{
				return true;
			}
		}
		return false;
	}

	private void HandleTalismanDrop(int p1, int p2, int p3)
	{
		if (p1 <= 0)
		{
			return;
		}
		bool flag = p2 >= 0;
		int num = (flag ? p2 : GetEquippedTalismanIndex(p1));
		bool flag2 = num >= 0;
		if (p3 < 0)
		{
			if (flag && p2 < m_equippedTalismanIds.Count)
			{
				m_equippedTalismanIds.RemoveAt(p2);
				SubmitChangedEquipList();
			}
		}
		else
		{
			if (p3 >= m_unlockedSlotCount || (flag2 && num == p3))
			{
				return;
			}
			bool flag3 = IsDisableOthersTalisman(p1);
			if ((flag3 && HasOtherEquippedTalisman(num)) || (!flag3 && HasEquippedDisableOthersTalisman()))
			{
				TipWindowUITask.ShowTipWindow(16114, TipWindowUITask.TipType.Normal);
			}
			else if (flag2)
			{
				if (num < m_equippedTalismanIds.Count)
				{
					if (p3 < m_equippedTalismanIds.Count)
					{
						int value = m_equippedTalismanIds.get_Item(p3);
						m_equippedTalismanIds.set_Item(p3, m_equippedTalismanIds.get_Item(num));
						m_equippedTalismanIds.set_Item(num, value);
					}
					else
					{
						int item = m_equippedTalismanIds.get_Item(num);
						m_equippedTalismanIds.RemoveAt(num);
						m_equippedTalismanIds.Add(item);
					}
					SubmitChangedEquipList();
				}
			}
			else
			{
				if (p3 < m_equippedTalismanIds.Count)
				{
					m_equippedTalismanIds.set_Item(p3, p1);
				}
				else
				{
					m_equippedTalismanIds.Add(p1);
				}
				SubmitChangedEquipList();
			}
		}
	}

	private int GetEquippedTalismanIndex(int p1)
	{
		if (p1 <= 0)
		{
			return -1;
		}
		for (int i = 0; i < m_equippedTalismanIds.Count; i++)
		{
			if (m_equippedTalismanIds.get_Item(i) == p1)
			{
				return i;
			}
		}
		return -1;
	}

	private bool HasOtherEquippedTalisman(int p1)
	{
		for (int i = 0; i < m_equippedTalismanIds.Count; i++)
		{
			if (i != p1 && m_equippedTalismanIds.get_Item(i) > 0)
			{
				return true;
			}
		}
		return false;
	}

	private static bool IsDisableOthersTalisman(int p1)
	{
		return ConfigDataLoader.Instance.GetConfigDataSixXuanXuTalismanInfo(p1)?.DisableOthers ?? false;
	}

	private void SubmitChangedEquipList()
	{
		if (m_equippedTalismanIds.Count > m_unlockedSlotCount)
		{
			Debug.LogErrorFormat("Equipped talisman count {0} exceeds unlocked slot count {1}.", m_equippedTalismanIds.Count, m_unlockedSlotCount);
			m_equippedTalismanIds.RemoveRange(m_unlockedSlotCount, m_equippedTalismanIds.Count - m_unlockedSlotCount);
		}
		if (EventOnEquipChanged != null)
		{
			EventOnEquipChanged(new List<int>(m_equippedTalismanIds));
		}
	}
}
