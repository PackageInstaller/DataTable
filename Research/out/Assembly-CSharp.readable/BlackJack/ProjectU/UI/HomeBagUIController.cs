using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class HomeBagUIController : UIControllerBase
{
	private ItemType m_itemType;

	private StateToggleGroup m_toggleGroup = new StateToggleGroup();

	private List<HomeBagUIItemController> m_itemCtrlList = new List<HomeBagUIItemController>();

	private BagItem m_curbagItem;

	private GameObjectPool<HomeBagMatItemUIController> m_matPool = new GameObjectPool<HomeBagMatItemUIController>();

	private List<BagItem> m_bagCache = new List<BagItem>();

	private GameObjectPoolIns m_pattenLeftImgInsPool = new GameObjectPoolIns();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./Root/HomeCommonUpgradeDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_homeCommonUpgradeDummy;

	[AutoBind("./PanelTitle/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_explainButton;

	[AutoBind("./PlayerCurrency", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_playerCurrency;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_backButton;

	[AutoBind("./Root/Detail/ShelfGroup/TabGroup/ItemButton", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleStateBtnUIController m_itemButton;

	[AutoBind("./Root/Detail/ShelfGroup/TabGroup/FoodButton", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleStateBtnUIController m_foodButton;

	[AutoBind("./Root/Detail/ShelfGroup/ItemListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public LoopVerticalScrollRect m_loopScrollView;

	[AutoBind("./Root/Detail/ShelfGroup/ItemListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_listItemPool;

	[AutoBind("./Root/Detail/ShelfGroup/ItemListScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_content;

	[AutoBind("./Root/Detail/ShelfGroup/ItemListScrollView/ShopItem", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_shopItem;

	[AutoBind("./Root/Detail/ShelfGroup/ResourceGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_resourceGroup;

	[AutoBind("./Root/Detail/ShelfGroup/ResourceGroup/Material1", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_material1;

	[AutoBind("./Root/Detail/ShelfGroup/ItemListScrollView/Viewport/BordContent", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_bordContent;

	[AutoBind("./Root/Detail/ShelfGroup/ItemListScrollView/BordItem", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_bordItem;

	public event Action<ItemType> EventToggleCb;

	public UIProcess CreateUIProcess(bool p1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView(ItemType p1, List<BagItem> p2, BagItem p3)
	{
		m_itemType = p1;
		m_curbagItem = p3;
		m_bagCache = p2;
		ShowMatList();
		UpdateBagList();
		UpdateSortState();
	}

	public void UpdateBagList()
	{
		if (m_bagCache.Count > 0 && m_curbagItem == null)
		{
			m_curbagItem = m_bagCache.get_Item(0);
		}
		m_loopScrollView.totalCount = m_bagCache.Count;
		if (m_curbagItem != null && m_curbagItem != m_bagCache.get_Item(0) && m_bagCache.Count != 0)
		{
			Vector2 normalizedPosition = m_loopScrollView.normalizedPosition;
			m_loopScrollView.RefillCells(m_loopScrollView.StartItemIndex + 4);
			m_loopScrollView.normalizedPosition = normalizedPosition;
		}
		else
		{
			m_loopScrollView.RefillCells();
		}
		if (m_curbagItem == null)
		{
			ResetScrollViewToTop();
		}
	}

	public void ResetScrollViewToTop()
	{
		m_loopScrollView.normalizedPosition = Vector2.one;
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_toggleGroup.actionOnSelectionChanged = ActionOnSelectionChanged;
		m_toggleGroup._0024cTb(m_itemButton);
		m_toggleGroup._0024cTb(m_foodButton);
		m_itemButton._0024DTb(p1: true);
		m_pattenLeftImgInsPool.Setup(m_bordItem, m_bordContent);
		InitLoopScrollViewRect();
		m_loopScrollView.onValueChanged.AddListener((Vector2 p1) =>
		{
			RectTransform component = m_bordContent.GetComponent<RectTransform>();
			RectTransform component2 = m_content.GetComponent<RectTransform>();
			component.anchoredPosition = component2.anchoredPosition;
		});
		UpdatePatternScrollViewRect();
		m_explainButton.onClick.AddListener(OnExplainCb);
	}

	private void InitLoopScrollViewRect()
	{
		m_listItemPool.GetPoolInfoByName("bagItem").prefab = m_shopItem.gameObject;
		m_listItemPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
		m_listItemPool.CreatePools();
		m_matPool.Setup(m_material1.gameObject, m_resourceGroup);
		m_material1.SetActiveSafely(p2: false);
		m_shopItem.SetActiveSafely(p2: false);
	}

	private void UpdatePatternScrollViewRect()
	{
		m_pattenLeftImgInsPool.Deactive();
		int num = 5;
		for (int i = 0; i < num; i++)
		{
			m_pattenLeftImgInsPool.Allocate(out var _);
		}
	}

	private void OnPoolObjectCreated(string p1, GameObject p2)
	{
		HomeBagUIItemController component = p2.gameObject.GetComponent<HomeBagUIItemController>();
		component.Init();
		component.RegisterItemClickEvent(OnBagItemClick);
		component.RegisterItemNeedFillEvent(OnBagItemNeedFill);
		m_itemCtrlList.Add(component);
	}

	private void OnBagItemClick(UIControllerBase p1)
	{
		HomeBagUIItemController homeBagUIItemController = p1 as HomeBagUIItemController;
		if (!(homeBagUIItemController == null) && homeBagUIItemController.BagItem != null)
		{
			CommonUITask.Instance.ShowItemDescView(homeBagUIItemController.BagItem.m_type, homeBagUIItemController.BagItem.m_itemId, homeBagUIItemController.gameObject);
			m_curbagItem = homeBagUIItemController.BagItem;
		}
	}

	private void OnBagItemNeedFill(UIControllerBase p1)
	{
		HomeBagUIItemController homeBagUIItemController = p1 as HomeBagUIItemController;
		if (homeBagUIItemController == null)
		{
			return;
		}
		int itemIndex = homeBagUIItemController.ScrollItemCtrl.ItemIndex;
		if (itemIndex < m_bagCache.Count)
		{
			BagItem itemInfo = m_bagCache.get_Item(itemIndex);
			homeBagUIItemController.SetItemInfo(itemInfo);
			if (!m_itemCtrlList.Contains(homeBagUIItemController))
			{
				m_itemCtrlList.Add(homeBagUIItemController);
			}
		}
	}

	private void UpdateSortState()
	{
		if (m_itemType == ItemType.ItemType_HomeSceneCustomizeObject)
		{
			m_toggleGroup._0024ATb(m_itemButton, p2: true, p3: false);
		}
		else if (m_itemType == ItemType.ItemType_HomeFood)
		{
			m_toggleGroup._0024ATb(m_foodButton, p2: true, p3: false);
		}
	}

	private void ActionOnSelectionChanged(ToggleStateBtnUIController p1)
	{
		ItemType obj = ItemType.ItemType_HomeIngredient;
		if (p1 == m_itemButton)
		{
			obj = ItemType.ItemType_HomeGift;
		}
		else if (p1 == m_foodButton)
		{
			obj = ItemType.ItemType_HomeIngredient;
		}
		if (EventToggleCb != null)
		{
			EventToggleCb(obj);
		}
	}

	private void ShowMatList()
	{
		m_matPool.Deactive();
		List<BagItem> list = GameStaticVar.gamePlayer._0024Tud<BagItem>(ItemType.ItemType_HomeMaterial).ToList();
		list.Sort(SortBagItems);
		foreach (BagItem item in list)
		{
			bool p = false;
			HomeBagMatItemUIController homeBagMatItemUIController = m_matPool.Allocate(out p);
			if (p)
			{
				homeBagMatItemUIController.OnClick = OnMatClick;
			}
			homeBagMatItemUIController.ShowItem(item);
		}
	}

	private int SortBagItems(BagItem p1, BagItem p2)
	{
		return p1.m_itemId - p2.m_itemId;
	}

	private void OnMatClick(HomeBagMatItemUIController p1)
	{
		CommonUITask.Instance.ShowItemDescView(p1.m_bagItem.m_type, p1.m_bagItem.m_itemId, p1.gameObject);
	}

	private void OnExplainCb()
	{
	}
}
