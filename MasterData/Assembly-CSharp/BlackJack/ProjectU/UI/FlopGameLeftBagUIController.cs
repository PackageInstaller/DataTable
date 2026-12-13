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

	public void ShowView(FlopGameContext _1, bool _1 = false)
	{
		m_context = _1;
		m_bagCache = GameStaticVar.gamePlayer._0024khD<BagItem>(ItemType.ItemType_TearlessGateSecret).ToList().FindAll((BagItem bagItem) =>
		{
			ConfigDataTearlessGateItemInfo configDataTearlessGateItemInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateItemInfo(bagItem.m_itemId);
			return configDataTearlessGateItemInfo != null && (configDataTearlessGateItemInfo.ItemType == TearlessGateItemType.TearlessGateItemType_Active || configDataTearlessGateItemInfo.ItemType == TearlessGateItemType.TearlessGateItemType_MissionActive);
		})
			.ToList();
		m_bagCache.Sort(BagUtilty.BagItemRareCompare);
		UpdateBagList(_1: false);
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
		m_prefab.SetActiveSafely(_1: false);
		m_patternPool.Setup(m_image.gameObject, m_patternGroup);
		m_patternPool1.Setup(m_image1.gameObject, m_patternGroup1);
		m_loopScrollView.onValueChanged.AddListener(delegate
		{
			RectTransform component = m_content.GetComponent<RectTransform>();
			m_patternGroup.GetComponent<RectTransform>().anchoredPosition = component.anchoredPosition;
		});
		m_loopScrollView1.onValueChanged.AddListener(delegate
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

	private void OnFaBaoLongPressClick(UIControllerBase _1)
	{
		FlopGameLeftFaBaoItemUIController flopGameLeftFaBaoItemUIController = _1 as FlopGameLeftFaBaoItemUIController;
		if (!(flopGameLeftFaBaoItemUIController == null) && EventOnFaBaoLongClick != null)
		{
			EventOnFaBaoLongClick(flopGameLeftFaBaoItemUIController.m_faBaoConf);
		}
	}

	private void OnFaBaoPointDown(UIControllerBase _1)
	{
		FlopGameLeftFaBaoItemUIController flopGameLeftFaBaoItemUIController = _1 as FlopGameLeftFaBaoItemUIController;
		if (!(flopGameLeftFaBaoItemUIController == null) && EventOnFaBaoLongEndClick != null)
		{
			EventOnFaBaoLongEndClick(flopGameLeftFaBaoItemUIController.m_faBaoConf);
		}
	}

	private void FaBaoCtrlEventOnClick(UIControllerBase _1)
	{
		FlopGameLeftFaBaoItemUIController flopGameLeftFaBaoItemUIController = _1 as FlopGameLeftFaBaoItemUIController;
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

	public void UpdateBagList(bool _1)
	{
		int num = m_bagCache.Count;
		if (num < 12)
		{
			num = 12;
		}
		CurScrollRect.totalCount = num;
		_ = CurScrollRect.normalizedPosition;
		CurScrollRect.RefillCells((!_1) ? CurScrollRect.StartItemIndex : 0, _1);
		if (_1)
		{
			ResetScrollViewToTop();
		}
		UpdatePointScrollViewRect();
		m_listItemPool.SetActiveSafely(_1: false);
		m_listItemPool1.SetActiveSafely(_1: false);
		m_bGImage.SetActiveSafely(_1: false);
		m_bGImage1.SetActiveSafely(_1: false);
		if (m_context.m_gateGameInfo.GameConfId == 1)
		{
			m_listItemPool1.SetActiveSafely(_1: true);
			m_bGImage1.SetActiveSafely(_1: true);
		}
		else
		{
			m_listItemPool.SetActiveSafely(_1: true);
			m_bGImage.SetActiveSafely(_1: true);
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

	private void OnPoolObjectCreated(string _1, GameObject _1)
	{
		FlopGameLeftBagItemUIController flopGameLeftBagItemUIController = GameObjectUtility.AddControllerToGameObject<FlopGameLeftBagItemUIController>(_1);
		flopGameLeftBagItemUIController.Init();
		flopGameLeftBagItemUIController.RegisterItemClickEvent(OnBagItemClick);
		flopGameLeftBagItemUIController.RegisterItemNeedFillEvent(OnBagItemNeedFill);
		flopGameLeftBagItemUIController.RegisterItemLongStartEvent(OnLongPressClick);
		flopGameLeftBagItemUIController.RegisterItemLongEndEvent(OnPointDown);
		m_itemCtrlList.Add(flopGameLeftBagItemUIController);
	}

	private void OnBagItemClick(UIControllerBase _1)
	{
		FlopGameLeftBagItemUIController flopGameLeftBagItemUIController = _1 as FlopGameLeftBagItemUIController;
		if (flopGameLeftBagItemUIController == null || flopGameLeftBagItemUIController.BagItem == null || flopGameLeftBagItemUIController.IsBan)
		{
			return;
		}
		foreach (FlopGameLeftBagItemUIController itemCtrl in m_itemCtrlList)
		{
			if (itemCtrl.BagItem != null)
			{
				itemCtrl.ShowFrame(_1: false);
			}
		}
		if (m_curBagItem == flopGameLeftBagItemUIController.BagItem)
		{
			m_curBagItem = null;
			flopGameLeftBagItemUIController.ShowFrame(_1: false);
			if (EventOnItemClick != null)
			{
				EventOnItemClick(flopGameLeftBagItemUIController);
			}
			return;
		}
		ConfigDataTearlessGateEffectInfo flopItemEffectInfo = FlopGameUtils.GetFlopItemEffectInfo(flopGameLeftBagItemUIController.BagItem.m_itemId);
		if (flopItemEffectInfo != null && flopItemEffectInfo.EffectType == TearlessGateItemEffectType.TearlessGateItemEffectType_Event)
		{
			flopGameLeftBagItemUIController.ShowSelect(_1: true);
		}
		else
		{
			flopGameLeftBagItemUIController.ShowFrame(_1: true);
		}
		m_curBagItem = flopGameLeftBagItemUIController.BagItem;
		if (EventOnItemClick != null)
		{
			EventOnItemClick(flopGameLeftBagItemUIController);
		}
	}

	private void OnBagItemNeedFill(UIControllerBase _1)
	{
		FlopGameLeftBagItemUIController flopGameLeftBagItemUIController = _1 as FlopGameLeftBagItemUIController;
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
			flopGameLeftBagItemUIController.SetActiveSafely(_1: true);
			if (m_curBagItem == bagItem)
			{
				ConfigDataTearlessGateEffectInfo flopItemEffectInfo = FlopGameUtils.GetFlopItemEffectInfo(flopGameLeftBagItemUIController.BagItem.m_itemId);
				if (flopItemEffectInfo != null && flopItemEffectInfo.EffectType == TearlessGateItemEffectType.TearlessGateItemEffectType_Event)
				{
					flopGameLeftBagItemUIController.ShowSelect(_1: true);
				}
				else
				{
					flopGameLeftBagItemUIController.ShowFrame(_1: true);
				}
			}
		}
		else
		{
			flopGameLeftBagItemUIController.SetNoInfo(e_ItemMode);
		}
	}

	private void OnLongPressClick(UIControllerBase _1)
	{
		FlopGameLeftBagItemUIController flopGameLeftBagItemUIController = _1 as FlopGameLeftBagItemUIController;
		if (!(flopGameLeftBagItemUIController == null) && EventOnLongClick != null)
		{
			EventOnLongClick(flopGameLeftBagItemUIController.BagItem);
		}
	}

	private void OnPointDown(UIControllerBase _1)
	{
		FlopGameLeftBagItemUIController flopGameLeftBagItemUIController = _1 as FlopGameLeftBagItemUIController;
		if (!(flopGameLeftBagItemUIController == null) && EventOnLongEndClick != null)
		{
			EventOnLongEndClick(flopGameLeftBagItemUIController.BagItem);
		}
	}

	private void UpdateFaBaoInfo()
	{
		if (m_context.m_gateGameInfo.GameConfId == 1)
		{
			m_faBaoGroup.SetActiveSafely(_1: false);
			return;
		}
		m_faBaoGroup.SetActiveSafely(_1: true);
		List<int> usedFaBaoList = m_context.m_gateGameInfo.UsedFaBaoList;
		int num = ((usedFaBaoList.Count > 0) ? usedFaBaoList.get_Item(0) : 0);
		int num2 = ((usedFaBaoList.Count > 1) ? usedFaBaoList.get_Item(1) : 0);
		m_faBao1Ctrl.Show(num);
		m_faBao2Ctrl.Show(num2);
		m_energyText.text = m_context.m_gateGameInfo.FabaoEnergy + "/" + GameStaticVar.gamePlayer._0024EdD();
		m_faBao1Ctrl.ShowFrame(m_faBao1Ctrl.Equals(CurFaBaoItemCtrl));
		m_faBao2Ctrl.ShowFrame(m_faBao2Ctrl.Equals(CurFaBaoItemCtrl));
	}
}
