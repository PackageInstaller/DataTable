using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class FaBaoBagUIController : UIControllerBase
{
	public int m_linbaoLevel = 1;

	public FaBaoLinbaoType m_linbaoType;

	private List<FaBaoLinbaoHandBookInfo> m_bookItems = new List<FaBaoLinbaoHandBookInfo>();

	private List<ConfigDataFaBaoLinbaoHBInfo> m_confList = new List<ConfigDataFaBaoLinbaoHBInfo>();

	private ConfigDataFaBaoLinbaoHBInfo m_curBagItem;

	private int m_showScore;

	private List<FaBaoSlotIconUIController> m_itemCtrlList = new List<FaBaoSlotIconUIController>();

	private FaBaoSlotIconUIController m_iconCtrl;

	private StateToggleGroup m_toggleGroup = new StateToggleGroup();

	private List<ToggleStateBtnUIController> m_toggleList = new List<ToggleStateBtnUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./Root/Detail/RightPart/ToggleGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_toggleG;

	[AutoBind("./Root/Detail/RightPart/ToggleGroup/AllToggle", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleStateBtnUIController m_allToggle;

	[AutoBind("./Root/Detail/RightPart/ToggleGroup/AttackToggle", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleStateBtnUIController m_attackToggle;

	[AutoBind("./Root/Detail/RightPart/ToggleGroup/DefenseToggle", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleStateBtnUIController m_defenseToggle;

	[AutoBind("./Root/Detail/RightPart/ToggleGroup/AnicilleryToggle", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleStateBtnUIController m_anicilleryToggle;

	[AutoBind("./Root/Detail/RightPart/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_listItemPool;

	[AutoBind("./Root/Detail/RightPart/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public LoopVerticalScrollRect m_loopScrollView;

	[AutoBind("./Root/Detail/RightPart/ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_content;

	[AutoBind("./Root/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_closeButton;

	[AutoBind("./Root/Detail/LeftPart", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_leftPart;

	[AutoBind("./Root/Detail/LeftPart/TitleGroup/QualityGroup/Font", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_quality;

	[AutoBind("./Root/Detail/LeftPart/TitleGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./Root/Detail/LeftPart/TitleGroup/ActivateGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_activateGroup;

	[AutoBind("./Root/Detail/LeftPart/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_scrollView;

	[AutoBind("./Root/Detail/LeftPart/ScrollView/Viewport/Content/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descText;

	[AutoBind("./Root/Detail/LeftPart/ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_dummy;

	[AutoBind("./Root/Detail/LeftPart/LeftArrowImage", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_leftArrowImage;

	[AutoBind("./Root/Detail/LeftPart/RightArrowImage", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_rightArrowImage;

	public ConfigDataItemInfo CurConfItem
	{
		get
		{
			if (CurLinBaoConf == null)
			{
				return null;
			}
			return ConfigDataLoader.Instance.GetConfigDataItemInfo(CurLinBaoConf.ID);
		}
	}

	public ConfigDataFaBaoLinbaoInfo CurLinBaoConf
	{
		get
		{
			if (m_curBagItem == null)
			{
				return null;
			}
			return m_curBagItem.GetLinbaoInfoByLevel(m_linbaoLevel);
		}
	}

	public FaBaoLinbaoHandBookInfo CurBookInfo
	{
		get
		{
			if (m_curBagItem == null)
			{
				return null;
			}
			return m_bookItems.Find((FaBaoLinbaoHandBookInfo faBaoLinbaoHandBookInfo) => faBaoLinbaoHandBookInfo.LinbaoHandBookId == m_curBagItem.ID);
		}
	}

	public event Action<BagItem> EventOnItemClick;

	public event Action<FaBaoLinbaoType> EventOnToggleCb;

	public UIProcess CreateUIProcess(bool _1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, _1 ? "Show" : "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView(List<FaBaoLinbaoHandBookInfo> _1, List<ConfigDataFaBaoLinbaoHBInfo> _1, FaBaoLinbaoType _1)
	{
		m_bookItems.Clear();
		m_bookItems.AddRange(_1);
		m_confList.Clear();
		m_confList.AddRange(_1);
		m_confList.Sort(SortItem);
		m_linbaoType = _1;
		ShowList(_1: false);
		UpdateLeftInfo();
		UpdateToggle();
	}

	public void CleanCache()
	{
		m_curBagItem = null;
	}

	private int SortItem(ConfigDataFaBaoLinbaoHBInfo _1, ConfigDataFaBaoLinbaoHBInfo _1)
	{
		FaBaoLinbaoHandBookInfo linBaoBookInfo = GetLinBaoBookInfo(_1.ID);
		FaBaoLinbaoHandBookInfo linBaoBookInfo2 = GetLinBaoBookInfo(_1.ID);
		int num = ((linBaoBookInfo != null) ? 1 : 0);
		int num2 = ((linBaoBookInfo2 != null) ? 1 : 0) - num;
		if (num2 != 0)
		{
			return num2;
		}
		return _1.ID - _1.ID;
	}

	private void ShowList(bool _1)
	{
		if (m_confList.Count > 0 && m_curBagItem == null)
		{
			m_curBagItem = m_confList.get_Item(0);
			int num = GetLinBaoBookInfo(m_curBagItem.ID)?.LinbaoId ?? 0;
			m_linbaoLevel = FaBaoUtility.GetLinbaoLevel(num, m_curBagItem.ID);
			m_linbaoLevel = ((m_linbaoLevel <= 0) ? 1 : m_linbaoLevel);
		}
		int count = m_confList.Count;
		int totalCount = ((count >= 16) ? count : 16);
		m_loopScrollView.totalCount = totalCount;
		if (m_curBagItem != null && m_curBagItem != m_confList.get_Item(0) && m_confList.Count != 0)
		{
			_ = m_loopScrollView.normalizedPosition;
			m_loopScrollView.RefillCells((!_1) ? m_loopScrollView.StartItemIndex : 0, _1);
		}
		else
		{
			m_loopScrollView.RefillCells();
		}
		if ((m_curBagItem == null) | _1)
		{
			ResetScrollViewToTop();
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		InitLoopScrollViewRect();
		m_toggleGroup.actionOnSelectionChanged = ActionOnModeChanged;
		AddLinBao(m_allToggle, FaBaoLinbaoType.FaBaoLinbaoType_None);
		AddLinBao(m_attackToggle, FaBaoLinbaoType.FaBaoLinbaoType_Attack);
		AddLinBao(m_defenseToggle, FaBaoLinbaoType.FaBaoLinbaoType_Defence);
		AddLinBao(m_anicilleryToggle, FaBaoLinbaoType.FaBaoLinbaoType_Auxiliary);
		foreach (ToggleStateBtnUIController toggle in m_toggleList)
		{
			m_toggleGroup._0024USb(toggle);
		}
		m_iconCtrl = FaBaoSlotIconUIController.CreateItemIcon(m_dummy.transform);
		m_leftArrowImage.onClick.AddListener(OnLeftCb);
		m_rightArrowImage.onClick.AddListener(OnRightCb);
	}

	private void AddLinBao(ToggleStateBtnUIController _1, FaBaoLinbaoType _1)
	{
		m_toggleList.Add(_1);
		_1._0024xSb(_1);
	}

	private void UpdateToggle()
	{
		m_allToggle._0024wSb(m_linbaoType == FaBaoLinbaoType.FaBaoLinbaoType_None);
		m_attackToggle._0024wSb(m_linbaoType == FaBaoLinbaoType.FaBaoLinbaoType_Attack);
		m_defenseToggle._0024wSb(m_linbaoType == FaBaoLinbaoType.FaBaoLinbaoType_Defence);
		m_anicilleryToggle._0024wSb(m_linbaoType == FaBaoLinbaoType.FaBaoLinbaoType_Auxiliary);
	}

	private void InitLoopScrollViewRect()
	{
		m_listItemPool.GetPoolInfoByName("bagItem");
		m_listItemPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
		m_listItemPool.CreatePools();
	}

	private void OnPoolObjectCreated(string _1, GameObject _1)
	{
		FaBaoSlotIconUIController faBaoSlotIconUIController = GameObjectUtility.AddControllerToGameObject<FaBaoSlotIconUIController>(_1);
		faBaoSlotIconUIController.Init();
		faBaoSlotIconUIController.RegisterItemClickEvent(OnBagItemClick);
		faBaoSlotIconUIController.RegisterItemNeedFillEvent(OnBagItemNeedFill);
		m_itemCtrlList.Add(faBaoSlotIconUIController);
	}

	private void OnBagItemNeedFill(UIControllerBase _1)
	{
		FaBaoSlotIconUIController faBaoSlotIconUIController = _1 as FaBaoSlotIconUIController;
		if (faBaoSlotIconUIController == null)
		{
			return;
		}
		int itemIndex = faBaoSlotIconUIController.ScrollItemCtrl.ItemIndex;
		if (itemIndex < m_confList.Count)
		{
			ConfigDataFaBaoLinbaoHBInfo configDataFaBaoLinbaoHBInfo = m_confList.get_Item(itemIndex);
			FaBaoLinbaoHandBookInfo linBaoBookInfo = GetLinBaoBookInfo(configDataFaBaoLinbaoHBInfo.ID);
			int linbaoLevel = FaBaoUtility.GetLinbaoLevel(linBaoBookInfo?.LinbaoId ?? 0, configDataFaBaoLinbaoHBInfo.ID);
			linbaoLevel = ((linbaoLevel <= 0) ? 1 : linbaoLevel);
			ConfigDataFaBaoLinbaoInfo linbaoInfoByLevel = configDataFaBaoLinbaoHBInfo.GetLinbaoInfoByLevel(linbaoLevel);
			faBaoSlotIconUIController.ShowItem(linBaoBookInfo, linbaoInfoByLevel);
			if (linBaoBookInfo == null)
			{
				faBaoSlotIconUIController.ShowLockState();
			}
			faBaoSlotIconUIController.SetActiveSafely(_1: true);
			faBaoSlotIconUIController.ShowFrame(m_curBagItem.Equals(m_confList.get_Item(itemIndex)));
			faBaoSlotIconUIController.ShowNewImage(FaBaoUtility.m_newLinBaoIds.Contains(linbaoInfoByLevel.ID));
		}
		else
		{
			faBaoSlotIconUIController.ShowNorState();
		}
	}

	public void ResetScrollViewToTop()
	{
		m_loopScrollView.normalizedPosition = Vector2.one;
	}

	private void OnBagItemClick(UIControllerBase _1)
	{
		FaBaoSlotIconUIController faBaoSlotIconUIController = _1 as FaBaoSlotIconUIController;
		if (faBaoSlotIconUIController == null)
		{
			return;
		}
		foreach (FaBaoSlotIconUIController itemCtrl in m_itemCtrlList)
		{
			itemCtrl.ShowFrame(_1: false);
		}
		faBaoSlotIconUIController.ShowFrame(_1: true);
		int itemIndex = faBaoSlotIconUIController.ScrollItemCtrl.ItemIndex;
		m_curBagItem = m_confList.get_Item(itemIndex);
		int num = GetLinBaoBookInfo(m_curBagItem.ID)?.LinbaoId ?? 0;
		m_linbaoLevel = FaBaoUtility.GetLinbaoLevel(num, m_curBagItem.ID);
		ConfigDataFaBaoLinbaoInfo linbaoInfoByLevel = m_curBagItem.GetLinbaoInfoByLevel(m_linbaoLevel);
		if (linbaoInfoByLevel != null)
		{
			FaBaoUtility.RemoveNewLinBaoIds(linbaoInfoByLevel.ID);
			faBaoSlotIconUIController.ShowNewImage(FaBaoUtility.m_newLinBaoIds.Contains(linbaoInfoByLevel.ID));
		}
		m_linbaoLevel = ((m_linbaoLevel <= 0) ? 1 : m_linbaoLevel);
		UpdateLeftInfo();
		UpdateToggle();
	}

	private void UpdateLeftInfo()
	{
		if (m_curBagItem != null)
		{
			m_iconCtrl.SetActiveSafely(_1: true);
			if (CurConfItem == null)
			{
				Debug.LogError("in UpdateLeftInfo, get info error !!!");
				return;
			}
			m_nameText.text = ConfigDataUtils._0024MGb(CurConfItem.ItemNameStrKey);
			m_descText.text = ConfigDataUtils._0024MGb(CurConfItem.ItemDescStrKey);
			UIUtility.SetRareImg(m_quality, CurConfItem.Rarity);
			m_iconCtrl.ShowItem(CurBookInfo, CurLinBaoConf);
			m_activateGroup.SetToUIStateExtra((CurBookInfo != null && CurBookInfo.LinbaoId == CurLinBaoConf.ID) ? "Activate" : "Inactivate");
			UpdateArrImage();
		}
	}

	private void ActionOnModeChanged(ToggleStateBtnUIController _1)
	{
		FaBaoLinbaoType faBaoLinbaoType = (FaBaoLinbaoType)_1._0024XSb();
		if (faBaoLinbaoType != m_linbaoType)
		{
			m_linbaoLevel = 0;
			m_curBagItem = null;
			m_linbaoType = faBaoLinbaoType;
			if (EventOnToggleCb != null)
			{
				EventOnToggleCb(faBaoLinbaoType);
			}
		}
	}

	private void UpdateArrImage()
	{
		m_leftArrowImage.SetActiveSafely(m_linbaoLevel > 1);
		m_rightArrowImage.SetActiveSafely(m_linbaoLevel < m_curBagItem.LinbaoList.Count);
	}

	private void OnLeftCb()
	{
		if (m_linbaoLevel > 1)
		{
			m_linbaoLevel--;
			ShowList(_1: false);
			UpdateLeftInfo();
		}
	}

	private void OnRightCb()
	{
		if (m_linbaoLevel < m_curBagItem.LinbaoList.Count)
		{
			m_linbaoLevel++;
			ShowList(_1: false);
			UpdateLeftInfo();
		}
	}

	private FaBaoLinbaoHandBookInfo GetLinBaoBookInfo(int _1)
	{
		if (_1 == 0)
		{
			return null;
		}
		return m_bookItems.Find((FaBaoLinbaoHandBookInfo faBaoLinbaoHandBookInfo) => faBaoLinbaoHandBookInfo.LinbaoHandBookId == _1);
	}
}
