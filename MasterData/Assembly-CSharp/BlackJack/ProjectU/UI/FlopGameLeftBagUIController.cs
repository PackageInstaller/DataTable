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

public class FlopGameLeftBagUIController : UIControllerBase
{
	private FlopGameContext m_context;

	public Action<FlopGameLeftFaBaoItemUIController> EventOnFaBaoItemClick;

	public Action<ConfigDataTearlessGateFaBaoFacultyInfo> EventOnFaBaoLongClick;

	public Action<ConfigDataTearlessGateFaBaoFacultyInfo> EventOnFaBaoLongEndClick;

	public Action<FlopGameLeftBagItemUIController> EventOnItemClick;

	public Action<BagItem> EventOnLongClick;

	public Action<BagItem> EventOnLongEndClick;

	private List<FlopGameLeftBagItemUIController> m_itemCtrlList = new List<FlopGameLeftBagItemUIController>();

	private List<BagItem> m_bagCache = new List<BagItem>();

	private BagItem m_curBagItem;

	private GameObjectPoolIns m_patternPool = new GameObjectPoolIns();

	private GameObjectPoolIns m_patternPool1 = new GameObjectPoolIns();

	private FlopGameLeftFaBaoItemUIController m_faBao1Ctrl;

	private FlopGameLeftFaBaoItemUIController m_faBao2Ctrl;

	[AutoBind("./ScrollRect2.0", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_listItemPool;

	[AutoBind("./ScrollRect2.0", AutoBindAttribute.InitState.NotInit, false)]
	public LoopVerticalScrollRect m_loopScrollView;

	[AutoBind("./ScrollRect2.0/ViewPort/PatternGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_patternGroup;

	[AutoBind("./ScrollRect2.0/ViewPort/PatternGroup/Image2.0", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_image;

	[AutoBind("./ScrollRect2.0/ViewPort/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_content;

	[AutoBind("./BGImage2.0", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_bGImage;

	[AutoBind("./ScrollRect1.0", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_listItemPool1;

	[AutoBind("./ScrollRect1.0", AutoBindAttribute.InitState.NotInit, false)]
	public LoopVerticalScrollRect m_loopScrollView1;

	[AutoBind("./ScrollRect1.0/ViewPort/PatternGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_patternGroup1;

	[AutoBind("./ScrollRect1.0/ViewPort/PatternGroup/Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_image1;

	[AutoBind("./ScrollRect1.0/ViewPort/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_content1;

	[AutoBind("./BGImage1.0", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_bGImage1;

	[AutoBind("./Prefab", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_prefab;

	[AutoBind("./Prefab/Item", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_item;

	[AutoBind("./FaBaoGroup/Energy/FireState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_fireState;

	[AutoBind("./FaBaoGroup/Energy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_energy;

	[AutoBind("./FaBaoGroup/Energy/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_energyText;

	[AutoBind("./FaBaoGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_faBaoGroup;

	[AutoBind("./FaBaoGroup/MagicItem/ItemDummy1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy1;

	[AutoBind("./FaBaoGroup/MagicItem/ItemDummy2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy2;

	public BagItem CurBagItem
	{
		get
		{
			return m_curBagItem;
		}
		set
		{
			m_curBagItem = value;
		}
	}

	public FlopGameLeftFaBaoItemUIController CurFaBaoItemCtrl { get; set; }

	public EasyObjectPool CurObjectPool
	{
		get
		{
			if (m_context.m_gateGameInfo.GameConfId == 1)
			{
				return m_listItemPool1;
			}
			return m_listItemPool;
		}
	}

	public LoopVerticalScrollRect CurScrollRect
	{
		get
		{
			if (m_context.m_gateGameInfo.GameConfId == 1)
			{
				return m_loopScrollView1;
			}
			return m_loopScrollView;
		}
	}

	public void ShowView(FlopGameContext p1, bool p2 = false)
	{
		m_context = p1;
		m_bagCache = GameStaticVar.gamePlayer._0024miD<BagItem>(ItemType.ItemType_TearlessGateSecret).ToList().FindAll((BagItem bagItem) =>
		{
			ConfigDataTearlessGateItemInfo configDataTearlessGateItemInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateItemInfo(bagItem.m_itemId);
			return configDataTearlessGateItemInfo != null && (configDataTearlessGateItemInfo.ItemType == TearlessGateItemType.TearlessGateItemType_Active || configDataTearlessGateItemInfo.ItemType == TearlessGateItemType.TearlessGateItemType_MissionActive);
		})
			.ToList();
		m_bagCache.Sort(BagUtilty.BagItemRareCompare);
		UpdateBagList(p1: false);
		UpdateFaBaoInfo();
	}

	public void UpdateFaBaoAni()
	{
		m_fireState.SetToUIStateExtra("Show");
		UpdateFaBaoInfo();
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		InitLoopScrollViewRect();
		m_prefab.SetActiveSafely(p2: false);
		m_patternPool.Setup(m_image.gameObject, m_patternGroup);
		m_patternPool1.Setup(m_image1.gameObject, m_patternGroup1);
		m_loopScrollView.onValueChanged.AddListener((Vector2 p1) =>
		{
			RectTransform component = m_content.GetComponent<RectTransform>();
			m_patternGroup.GetComponent<RectTransform>().anchoredPosition = component.anchoredPosition;
		});
		m_loopScrollView1.onValueChanged.AddListener((Vector2 p1) =>
		{
			RectTransform component = m_content1.GetComponent<RectTransform>();
			m_patternGroup1.GetComponent<RectTransform>().anchoredPosition = component.anchoredPosition;
		});
		m_faBao1Ctrl = FlopGameLeftFaBaoItemUIController.CreateItemIcon(m_itemDummy1.transform, m_item.gameObject);
		m_faBao1Ctrl.RegisterItemClickEvent(FaBaoCtrlEventOnClick);
		m_faBao1Ctrl.RegisterItemLongStartEvent(OnFaBaoLongPressClick);
		m_faBao1Ctrl.RegisterItemLongEndEvent(OnFaBaoPointDown);
		m_faBao2Ctrl = FlopGameLeftFaBaoItemUIController.CreateItemIcon(m_itemDummy2.transform, m_item.gameObject);
		m_faBao2Ctrl.RegisterItemClickEvent(FaBaoCtrlEventOnClick);
		m_faBao2Ctrl.RegisterItemLongStartEvent(OnFaBaoLongPressClick);
		m_faBao2Ctrl.RegisterItemLongEndEvent(OnFaBaoPointDown);
	}

	private void OnFaBaoLongPressClick(UIControllerBase p1)
	{
		FlopGameLeftFaBaoItemUIController flopGameLeftFaBaoItemUIController = p1 as FlopGameLeftFaBaoItemUIController;
		if (!(flopGameLeftFaBaoItemUIController == null) && EventOnFaBaoLongClick != null)
		{
			EventOnFaBaoLongClick(flopGameLeftFaBaoItemUIController.m_faBaoConf);
		}
	}

	private void OnFaBaoPointDown(UIControllerBase p1)
	{
		FlopGameLeftFaBaoItemUIController flopGameLeftFaBaoItemUIController = p1 as FlopGameLeftFaBaoItemUIController;
		if (!(flopGameLeftFaBaoItemUIController == null) && EventOnFaBaoLongEndClick != null)
		{
			EventOnFaBaoLongEndClick(flopGameLeftFaBaoItemUIController.m_faBaoConf);
		}
	}

	private void FaBaoCtrlEventOnClick(UIControllerBase p1)
	{
		FlopGameLeftFaBaoItemUIController flopGameLeftFaBaoItemUIController = p1 as FlopGameLeftFaBaoItemUIController;
		if (flopGameLeftFaBaoItemUIController == null || flopGameLeftFaBaoItemUIController.IsBan || flopGameLeftFaBaoItemUIController.m_faBaoConf == null)
		{
			return;
		}
		if (flopGameLeftFaBaoItemUIController.m_costVal > m_context.m_gateGameInfo.FabaoEnergy)
		{
			CommonUtility.ShowErrorCodeStringInfo(12782);
			return;
		}
		if (flopGameLeftFaBaoItemUIController.Equals(CurFaBaoItemCtrl))
		{
			CurFaBaoItemCtrl = null;
		}
		else
		{
			CurFaBaoItemCtrl = flopGameLeftFaBaoItemUIController;
		}
		m_faBao1Ctrl.ShowFrame(m_faBao1Ctrl.Equals(CurFaBaoItemCtrl));
		m_faBao2Ctrl.ShowFrame(m_faBao2Ctrl.Equals(CurFaBaoItemCtrl));
		if (EventOnFaBaoItemClick != null)
		{
			EventOnFaBaoItemClick(flopGameLeftFaBaoItemUIController);
		}
	}

	public void UpdateBagList(bool p1)
	{
		int num = m_bagCache.Count;
		if (num < 12)
		{
			num = 12;
		}
		CurScrollRect.totalCount = num;
		_ = CurScrollRect.normalizedPosition;
		CurScrollRect.RefillCells((!p1) ? CurScrollRect.StartItemIndex : 0, p1);
		if (p1)
		{
			ResetScrollViewToTop();
		}
		UpdatePointScrollViewRect();
		m_listItemPool.SetActiveSafely(p2: false);
		m_listItemPool1.SetActiveSafely(p2: false);
		m_bGImage.SetActiveSafely(p2: false);
		m_bGImage1.SetActiveSafely(p2: false);
		if (m_context.m_gateGameInfo.GameConfId == 1)
		{
			m_listItemPool1.SetActiveSafely(p2: true);
			m_bGImage1.SetActiveSafely(p2: true);
		}
		else
		{
			m_listItemPool.SetActiveSafely(p2: true);
			m_bGImage.SetActiveSafely(p2: true);
		}
	}

	private void UpdatePointScrollViewRect()
	{
		m_patternPool.Deactive();
		m_patternPool1.Deactive();
		int num = 5;
		for (int i = 0; i < num; i++)
		{
			m_patternPool.Allocate(out var _);
		}
		for (int j = 0; j < num; j++)
		{
			m_patternPool1.Allocate(out var _);
		}
	}

	public void ResetScrollViewToTop()
	{
		m_loopScrollView.normalizedPosition = Vector2.one;
		m_loopScrollView1.normalizedPosition = Vector2.one;
	}

	private void InitLoopScrollViewRect()
	{
		m_listItemPool.GetPoolInfoByName("bagItem");
		m_listItemPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
		m_listItemPool.CreatePools();
		m_listItemPool1.GetPoolInfoByName("bagItem");
		m_listItemPool1.EventOnPoolObjectCreated += OnPoolObjectCreated;
		m_listItemPool1.CreatePools();
	}

	private void OnPoolObjectCreated(string p1, GameObject p2)
	{
		FlopGameLeftBagItemUIController flopGameLeftBagItemUIController = GameObjectUtility.AddControllerToGameObject<FlopGameLeftBagItemUIController>(p2);
		flopGameLeftBagItemUIController.Init();
		flopGameLeftBagItemUIController.RegisterItemClickEvent(OnBagItemClick);
		flopGameLeftBagItemUIController.RegisterItemNeedFillEvent(OnBagItemNeedFill);
		flopGameLeftBagItemUIController.RegisterItemLongStartEvent(OnLongPressClick);
		flopGameLeftBagItemUIController.RegisterItemLongEndEvent(OnPointDown);
		m_itemCtrlList.Add(flopGameLeftBagItemUIController);
	}

	private void OnBagItemClick(UIControllerBase p1)
	{
		FlopGameLeftBagItemUIController flopGameLeftBagItemUIController = p1 as FlopGameLeftBagItemUIController;
		if (flopGameLeftBagItemUIController == null || flopGameLeftBagItemUIController.BagItem == null || flopGameLeftBagItemUIController.IsBan)
		{
			return;
		}
		foreach (FlopGameLeftBagItemUIController itemCtrl in m_itemCtrlList)
		{
			if (itemCtrl.BagItem != null)
			{
				itemCtrl.ShowFrame(p1: false);
			}
		}
		if (m_curBagItem == flopGameLeftBagItemUIController.BagItem)
		{
			m_curBagItem = null;
			flopGameLeftBagItemUIController.ShowFrame(p1: false);
			if (EventOnItemClick != null)
			{
				EventOnItemClick(flopGameLeftBagItemUIController);
			}
			return;
		}
		ConfigDataTearlessGateEffectInfo flopItemEffectInfo = FlopGameUtils.GetFlopItemEffectInfo(flopGameLeftBagItemUIController.BagItem.m_itemId);
		if (flopItemEffectInfo != null && flopItemEffectInfo.EffectType == TearlessGateItemEffectType.TearlessGateItemEffectType_Event)
		{
			flopGameLeftBagItemUIController.ShowSelect(p1: true);
		}
		else
		{
			flopGameLeftBagItemUIController.ShowFrame(p1: true);
		}
		m_curBagItem = flopGameLeftBagItemUIController.BagItem;
		if (EventOnItemClick != null)
		{
			EventOnItemClick(flopGameLeftBagItemUIController);
		}
	}

	private void OnBagItemNeedFill(UIControllerBase p1)
	{
		FlopGameLeftBagItemUIController flopGameLeftBagItemUIController = p1 as FlopGameLeftBagItemUIController;
		if (flopGameLeftBagItemUIController == null)
		{
			return;
		}
		FlopGameLeftBagItemUIController.E_ItemMode e_ItemMode = ((m_context.m_gateGameInfo.GameConfId != 1) ? FlopGameLeftBagItemUIController.E_ItemMode.FaBao : FlopGameLeftBagItemUIController.E_ItemMode.Normal);
		int itemIndex = flopGameLeftBagItemUIController.ScrollItemCtrl.ItemIndex;
		if (itemIndex < m_bagCache.Count)
		{
			BagItem bagItem = m_bagCache.get_Item(itemIndex);
			flopGameLeftBagItemUIController.SetItemInfo(bagItem, e_ItemMode);
			flopGameLeftBagItemUIController.SetActiveSafely(p2: true);
			if (m_curBagItem == bagItem)
			{
				ConfigDataTearlessGateEffectInfo flopItemEffectInfo = FlopGameUtils.GetFlopItemEffectInfo(flopGameLeftBagItemUIController.BagItem.m_itemId);
				if (flopItemEffectInfo != null && flopItemEffectInfo.EffectType == TearlessGateItemEffectType.TearlessGateItemEffectType_Event)
				{
					flopGameLeftBagItemUIController.ShowSelect(p1: true);
				}
				else
				{
					flopGameLeftBagItemUIController.ShowFrame(p1: true);
				}
			}
		}
		else
		{
			flopGameLeftBagItemUIController.SetNoInfo(e_ItemMode);
		}
	}

	private void OnLongPressClick(UIControllerBase p1)
	{
		FlopGameLeftBagItemUIController flopGameLeftBagItemUIController = p1 as FlopGameLeftBagItemUIController;
		if (!(flopGameLeftBagItemUIController == null) && EventOnLongClick != null)
		{
			EventOnLongClick(flopGameLeftBagItemUIController.BagItem);
		}
	}

	private void OnPointDown(UIControllerBase p1)
	{
		FlopGameLeftBagItemUIController flopGameLeftBagItemUIController = p1 as FlopGameLeftBagItemUIController;
		if (!(flopGameLeftBagItemUIController == null) && EventOnLongEndClick != null)
		{
			EventOnLongEndClick(flopGameLeftBagItemUIController.BagItem);
		}
	}

	private void UpdateFaBaoInfo()
	{
		if (m_context.m_gateGameInfo.GameConfId == 1)
		{
			m_faBaoGroup.SetActiveSafely(p2: false);
			return;
		}
		m_faBaoGroup.SetActiveSafely(p2: true);
		List<int> usedFaBaoList = m_context.m_gateGameInfo.UsedFaBaoList;
		int p = ((usedFaBaoList.Count > 0) ? usedFaBaoList.get_Item(0) : 0);
		int p2 = ((usedFaBaoList.Count > 1) ? usedFaBaoList.get_Item(1) : 0);
		m_faBao1Ctrl.Show(p);
		m_faBao2Ctrl.Show(p2);
		m_energyText.text = m_context.m_gateGameInfo.FabaoEnergy + "/" + GameStaticVar.gamePlayer._0024GeD();
		m_faBao1Ctrl.ShowFrame(m_faBao1Ctrl.Equals(CurFaBaoItemCtrl));
		m_faBao2Ctrl.ShowFrame(m_faBao2Ctrl.Equals(CurFaBaoItemCtrl));
	}
}
