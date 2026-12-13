using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class BagUIController : UIControllerBase
{
	public int m_isAscend = 1;

	public BagSoulDetailUIController m_soulDetailCtrl;

	private BagType m_displayType = BagType.BagType_Item;

	private List<BagItem> m_bagCache = new List<BagItem>();

	private List<CommonItemIconUIController> m_itemCtrlList = new List<CommonItemIconUIController>();

	private BagItem m_curbagItem;

	private GameObjectPoolIns m_pointInsPool = new GameObjectPoolIns();

	private GameObjectPoolIns m_pattenLeftImgInsPool = new GameObjectPoolIns();

	private GameObjectPoolIns m_pattenRightImgInsPool = new GameObjectPoolIns();

	[AutoBind("./Margin/ItemListPanel/ItemListScrollView/Viewport/LeftPatternList", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_leftPatternList;

	[AutoBind("./Margin/ItemListPanel/ItemListScrollView/Viewport/RightPatternList", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rightPatternList;

	[AutoBind("./Margin/ItemListPanel/ItemListScrollView/PatternRoot/PatternImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_patternImage;

	[AutoBind("./Margin/ItemListPanel/ItemListScrollView/ItemRoot/PiontImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_listScrollViewPointTemplateObj;

	[AutoBind("./Margin/ItemListPanel/ItemListScrollView/Viewport/PointList", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_scrollViewPointContent;

	[AutoBind("./Margin/ItemListPanel/ItemListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_listItemPool;

	[AutoBind("./Margin/ItemListPanel/ItemListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public LoopVerticalScrollRect m_loopScrollView;

	[AutoBind("./Margin/ItemListPanel/ItemListScrollView/ItemRoot", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_listScrollViewItemTemplateRoot;

	[AutoBind("./Margin/ItemListPanel/ItemListScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_scrollViewBagItemContent;

	[AutoBind("./Margin/ItemListPanel/OrderButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_orderButton;

	[AutoBind("./Margin/ItemListPanel/OneClickButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_autoDecomposedBtn;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_quitButton;

	[AutoBind("./Margin", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_marginObj;

	[AutoBind("./Margin/ItemListPanel/ArrangeButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_arrangeButton;

	[AutoBind("./Margin/ItemListPanel/UpperLimit", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_upLimit;

	[AutoBind("./Margin/ItemListPanel/UpperLimit/Text (1)", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_bagCount;

	[AutoBind("./Margin/ItemInfoPanel/Detail/SetTextGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public TextExpand m_suitInfoNameText;

	[AutoBind("./Margin/ItemInfoPanel/Detail/SetTextGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_suitTextGroup;

	[AutoBind("./Margin/ItemInfoPanel/Detail/ZhuanShu", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_zhuanShu;

	[AutoBind("./Margin/ItemInfoPanel/Detail/LimitTime", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_timeLimit;

	[AutoBind("./Margin/ItemInfoPanel/Detail/LimitTimeGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_timeLimitGroup;

	[AutoBind("./Margin/ItemInfoPanel/Detail/LimitTimeGroup/LimitTimeText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_timeLimitText;

	[AutoBind("./Margin/ItemListPanel/ToggleGroup", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleGroup m_toggleGroup;

	[AutoBind("./Margin/ItemListPanel/ToggleGroup/ConsumeToggle", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleEx m_itemToggle;

	[AutoBind("./Margin/ItemListPanel/ToggleGroup/PieceToggle", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleEx m_fragmentToggle;

	[AutoBind("./Margin/ItemListPanel/ToggleGroup/MaterialToggle", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleEx m_materialToggle;

	[AutoBind("./Margin/ItemListPanel/ToggleGroup/SoulToggle", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleEx m_equipToggle;

	[AutoBind("./Margin/ItemListPanel/ToggleGroup/SpecialToggle", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleEx m_specialToggle;

	[AutoBind("./Margin/ItemInfoPanel/Detail", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_detailUIStateCtl;

	[AutoBind("./Margin/ItemInfoPanel/Detail", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemInfoObj;

	[AutoBind("./Margin/ItemInfoPanel/Detail/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_itemInfoName;

	[AutoBind("./Margin/ItemInfoPanel/Detail/ItemImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_itemInfoIcon;

	[AutoBind("./Margin/ItemInfoPanel/Detail/DescScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_deScrollRect;

	[AutoBind("./Margin/ItemInfoPanel/Detail/DescScrollView/Viewport/Content/Text", AutoBindAttribute.InitState.NotInit, false)]
	public UnderscoreLinkText m_itemInfoDesc;

	[AutoBind("./Margin/ItemInfoPanel/Detail/CountTitleText", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemInfoTitleText;

	[AutoBind("./Margin/ItemInfoPanel/Detail/BGImages/CountImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_itemInfoItemCountBg;

	[AutoBind("./Margin/ItemInfoPanel/Detail/CountValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_itemInfoNumText;

	[AutoBind("./Margin/ItemInfoPanel/Detail/ButtonGroup/GetButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_itemInfoGetPathButton;

	[AutoBind("./Margin/ItemInfoPanel/Detail/ButtonGroup/UseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_itemUseButton;

	[AutoBind("./Margin/ItemInfoPanel/Detail/ButtonGroup/ForgeButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_soulButton;

	[AutoBind("./Margin/ItemInfoPanel/Detail/ButtonGroup/RecommendButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_recommendButton;

	[AutoBind("./Margin/ItemInfoPanel/Detail/LockState", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_lockState;

	[AutoBind("./Margin/ItemInfoPanel/Detail/ItemImage/PropertyImage", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_propState;

	[AutoBind("./Margin/ItemInfoPanel/SoulDetail", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_soulDetailObj;

	[AutoBind("./Margin/ItemInfoPanel/SoulDetail/ButtonGroup/RefineButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_soulRefineButton;

	[AutoBind("./Margin/ItemInfoPanel/SoulDetail/ButtonGroup/SoulMergeButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_soulSuHunButton;

	[AutoBind("./Margin/ItemInfoPanel/SoulDetail/ButtonGroup/SoulButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_soulForgeButton;

	[AutoBind("./Margin/ItemInfoPanel/SoulDetail/ButtonGroup/GetButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_soulGetButton;

	[AutoBind("./Margin/ItemInfoPanel/Detail/ButtonGroup/UseButton/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_useRedMark;

	[AutoBind("./Margin/ItemListPanel/TitleGroup/NoneGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_noneGroup;

	[AutoBind("./Margin/ItemListPanel/DissolveSoulButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_dissovleSoulButton;

	[AutoBind("./Margin/ItemListPanel/EnchantmentFilterButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_jewelryFilterButton;

	[AutoBind("./Margin/ItemListPanel/EnchantmentFilterButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_jewelryFilterButtonCtrl;

	[AutoBind("./UsePanel", AutoBindAttribute.InitState.Inactive, false)]
	public CommonUIStateController m_userUIStateCtrl;

	[AutoBind("./UsePanel/BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_backButton;

	[AutoBind("./UsePanel/Detail/InputField", AutoBindAttribute.InitState.NotInit, false)]
	public InputField m_inputField;

	[AutoBind("./UsePanel/Detail/MinusButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_minusButtonStateCtrl;

	[AutoBind("./UsePanel/Detail/MinusButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_minusButton;

	[AutoBind("./UsePanel/Detail/AddButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_addButtonStateCtrl;

	[AutoBind("./UsePanel/Detail/AddButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_addButton;

	[AutoBind("./UsePanel/Detail/MaxButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_maxButtonStateCtrl;

	[AutoBind("./UsePanel/Detail/MaxButton/StateCtrl", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_maxButtonTextStateCtrl;

	[AutoBind("./UsePanel/Detail/MaxButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_maxButton;

	[AutoBind("./UsePanel/Detail/UseButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_useButton;

	[AutoBind("./MainButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_mainButton;

	public BagItem CurBagItem => m_curbagItem;

	public BagType CurDisPlay => m_displayType;

	private ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public event Action<BagItem, int, BagType> EventOnUseItem;

	public event Action<BagItem, int, BagType> EventOnUseTreaaureBox;

	public event Action<BagItem, int, BagType> EventOnComposeSoul;

	public event Action<BagItem> EventOnForge;

	public event Action<BagItem> EventOnRefine;

	public event Action<BagItem> EventOnSuHun;

	public event Action EventOnDissolveBtnClicked;

	public event Action<BagItem> EventOnRecommend;

	public event Action<BagItem> EventOnLock;

	public event Action EventOnJewelryFilterButtonClick;

	public UIProcess CreateShowUIProcess(bool _1 = false)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, _1 ? "Show1" : "Show", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView(BagType _1, List<BagItem> _1, BagItem _1, int _1 = 1, bool _1 = false)
	{
		m_displayType = _1;
		m_bagCache = _1;
		m_curbagItem = _1;
		m_isAscend = _1;
		UpdateBagList(_1);
		TroggleUpdate();
		SetItemInfopanel(m_curbagItem);
		UpdateOtherButton();
	}

	public void UpdateBagList(bool _1)
	{
		if (m_bagCache.Count > 0 && m_curbagItem == null)
		{
			m_curbagItem = m_bagCache.get_Item(0);
		}
		int num = 28;
		int num2 = ((m_bagCache.Count >= num) ? m_bagCache.Count : num);
		num2 += 4 - num2 % 4;
		m_loopScrollView.totalCount = num2;
		if (m_curbagItem != null)
		{
			_ = m_loopScrollView.normalizedPosition;
			m_loopScrollView.RefillCells((!_1) ? m_loopScrollView.StartItemIndex : 0, _1);
		}
		else
		{
			m_loopScrollView.RefillCells();
		}
		UpdatePointScrollViewRect();
		UpdatePatternScrollViewRect();
		if ((m_curbagItem == null) | _1)
		{
			ResetScrollViewToTop();
		}
		m_upLimit.SetActiveSafely(_1: false);
		if (m_displayType == BagType.BagType_Soul || m_displayType == BagType.BagType_EnchantmentScroll)
		{
			m_upLimit.SetActiveSafely(m_bagCache.Count > 250);
			int num3 = BagUtilty.MaxBagCapacityByBagType(m_displayType);
			m_bagCount.text = m_bagCache.Count + "/" + num3;
		}
		m_noneGroup.SetActiveSafely(m_bagCache.Count == 0);
	}

	public void ClearBagCahce()
	{
		m_curbagItem = null;
		m_displayType = BagType.BagType_Item;
		m_bagCache = null;
		m_isAscend = 1;
	}

	public void UpdateJeweryFilterButton(bool _1)
	{
		if (m_displayType == BagType.BagType_EnchantmentScroll && !(null == m_jewelryFilterButtonCtrl))
		{
			m_jewelryFilterButtonCtrl.SetToUIStateExtra(_1 ? "Select" : "UnSelect");
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		InitLoopScrollViewRect();
		m_soulDetailCtrl = GameObjectUtility.AddControllerToGameObject<BagSoulDetailUIController>(m_soulDetailObj);
		m_itemUseButton.onClick.AddListener(OnUserItemCb);
		m_backButton.onClick.AddListener(OnUseItemBackBtnCb);
		m_minusButton.onClick.AddListener(OnUseItemMinusBtnCb);
		m_addButton.onClick.AddListener(OnUseItemAddBtnCb);
		m_maxButton.onClick.AddListener(OnUseItemMaxBtnCb);
		m_useButton.onClick.AddListener(OnUseItemUseBtnCb);
		m_soulButton.onClick.AddListener(OnForgeBtnCb);
		m_soulForgeButton.onClick.AddListener(OnForgeBtnCb);
		m_soulRefineButton.onClick.AddListener(OnRefineBtnCb);
		m_soulSuHunButton.onClick.AddListener(OnSuHunBtnCb);
		m_recommendButton.onClick.AddListener(OnRecommendBtnCb);
		m_dissovleSoulButton.onClick.AddListener(OnDissolveSoulBtnCb);
		m_itemInfoDesc.OnLinkClick.AddListener(OnContentLinkTextClick);
		m_suitInfoNameText.onLinkClick.AddListener(OnSuitLinkCb);
		if (m_jewelryFilterButton != null)
		{
			m_jewelryFilterButton.OnClick.AddListener(OnJewelryFilterBtnCb);
		}
		m_inputField.onEndEdit.AddListener(OnUserFieldTextChange);
		m_lockState.onClick.AddListener(OnLockItemCb);
		m_loopScrollView.onValueChanged.AddListener(delegate
		{
			RectTransform component = m_scrollViewPointContent.GetComponent<RectTransform>();
			RectTransform component2 = m_scrollViewBagItemContent.GetComponent<RectTransform>();
			component.anchoredPosition = component2.anchoredPosition;
		});
		m_pointInsPool.Setup(m_listScrollViewPointTemplateObj, m_scrollViewPointContent);
		m_patternImage.SetActiveSafely(_1: false);
		m_pattenLeftImgInsPool.Setup(m_patternImage, m_leftPatternList);
		m_pattenRightImgInsPool.Setup(m_patternImage, m_rightPatternList);
	}

	private void UpdatePointScrollViewRect()
	{
		m_pointInsPool.Deactive();
		int num = 27;
		for (int i = 0; i < num; i++)
		{
			m_pointInsPool.Allocate(out var _);
		}
	}

	private void UpdatePatternScrollViewRect()
	{
		m_pattenLeftImgInsPool.Deactive();
		m_pattenRightImgInsPool.Deactive();
		int num = 8;
		for (int i = 0; i < num; i++)
		{
			m_pattenLeftImgInsPool.Allocate(out var );
			m_pattenRightImgInsPool.Allocate(out );
		}
	}

	private void InitLoopScrollViewRect()
	{
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath));
		PrefabControllerCreater.CreateAllControllers(gameObject);
		gameObject.transform.SetParent(m_listScrollViewItemTemplateRoot.transform, worldPositionStays: false);
		m_listItemPool.GetPoolInfoByName("bagItem").prefab = gameObject;
		m_listItemPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
		m_listItemPool.CreatePools();
	}

	private void OnPoolObjectCreated(string _1, GameObject _1)
	{
		CommonItemIconUIController component = _1.gameObject.GetComponent<CommonItemIconUIController>();
		component.Init();
		component.RegisterItemClickEvent(OnBagItemClick);
		component.RegisterItemNeedFillEvent(OnBagItemNeedFill);
		m_itemCtrlList.Add(component);
	}

	private void OnBagItemClick(UIControllerBase _1)
	{
		CommonItemIconUIController commonItemIconUIController = _1 as CommonItemIconUIController;
		if (commonItemIconUIController == null || commonItemIconUIController.BagItem == null || m_curbagItem == commonItemIconUIController.BagItem)
		{
			return;
		}
		foreach (CommonItemIconUIController itemCtrl in m_itemCtrlList)
		{
			itemCtrl.ShowFrame(_1: false);
		}
		commonItemIconUIController.ShowFrame(_1: true);
		m_curbagItem = commonItemIconUIController.BagItem;
		SetItemInfopanel(m_curbagItem);
	}

	private void OnBagItemNeedFill(UIControllerBase _1)
	{
		CommonItemIconUIController commonItemIconUIController = _1 as CommonItemIconUIController;
		if (commonItemIconUIController == null)
		{
			return;
		}
		int itemIndex = commonItemIconUIController.ScrollItemCtrl.ItemIndex;
		int num = itemIndex % 5;
		if (num == 0 || num == 2 || num == 4)
		{
			commonItemIconUIController.ShowListUpState(_1: true);
		}
		else
		{
			commonItemIconUIController.ShowListUpState(_1: false);
		}
		if (itemIndex < m_bagCache.Count)
		{
			BagItem bagItem = m_bagCache.get_Item(itemIndex);
			if (bagItem.m_type == ItemType.ItemType_Soul || bagItem.m_type == ItemType.ItemType_EnchantmentScroll)
			{
				commonItemIconUIController.SetItemInfo(bagItem, _1: false, CharacterDetailDataType.Normal);
			}
			else
			{
				commonItemIconUIController.SetItemInfo(bagItem);
			}
			commonItemIconUIController.ShowFrame(m_curbagItem == m_bagCache.get_Item(itemIndex));
			if (!m_itemCtrlList.Contains(commonItemIconUIController))
			{
				m_itemCtrlList.Add(commonItemIconUIController);
			}
			if (bagItem.ItemConfig.FunType == ItemFunType.ItemFunType_SoulParticle)
			{
				ConfigDataSoulRarityInfo soulRarityInfoByParticleId = BagUtilty.GetSoulRarityInfoByParticleId(bagItem.m_itemId);
				commonItemIconUIController.ShowRedPoint(soulRarityInfoByParticleId != null && bagItem.m_count >= soulRarityInfoByParticleId.SoulParticleCount);
			}
			else if (bagItem.ItemConfig.FunType == ItemFunType.ItemFunType_ComposeRecipe && bagItem.ItemConfig.FunParams.Count == 3)
			{
				int num2 = bagItem.ItemConfig.FunParams.get_Item(2);
				commonItemIconUIController.ShowRedPoint(bagItem.m_count >= num2);
			}
		}
		else
		{
			commonItemIconUIController.SetNoItemInfo();
			commonItemIconUIController.SetNoItemState(_1: true);
		}
	}

	private void OnDissolveSoulBtnCb()
	{
		if (EventOnDissolveBtnClicked != null)
		{
			EventOnDissolveBtnClicked();
		}
	}

	private void OnJewelryFilterBtnCb()
	{
		if (EventOnJewelryFilterButtonClick != null)
		{
			EventOnJewelryFilterButtonClick();
		}
	}

	public void ResetScrollViewToTop()
	{
		m_loopScrollView.normalizedPosition = Vector2.one;
	}

	private void TroggleUpdate()
	{
		m_fragmentToggle.group = m_toggleGroup;
		m_itemToggle.group = m_toggleGroup;
		m_materialToggle.group = m_toggleGroup;
		m_equipToggle.group = m_toggleGroup;
		switch (m_displayType)
		{
		case BagType.BagType_CharacterFragment:
			m_fragmentToggle.isOn = true;
			break;
		case BagType.BagType_Item:
			m_itemToggle.isOn = true;
			break;
		case BagType.BagType_EnchantmentScroll:
			m_materialToggle.isOn = true;
			break;
		case BagType.BagType_Soul:
			m_equipToggle.isOn = true;
			break;
		case BagType.BagType_Special:
			m_specialToggle.isOn = true;
			break;
		}
	}

	private void SetItemInfopanel(BagItem _1)
	{
		if (_1 == null)
		{
			m_detailUIStateCtl.SetToUIStateExtra("Empty", true);
			m_itemInfoItemCountBg.SetActiveSafely(_1: false);
			m_soulDetailCtrl.SetActiveSafely(_1: false);
			m_lockState.SetActiveSafely(_1: false);
			m_suitTextGroup.SetActiveSafely(_1: false);
			m_arrangeButton.SetActiveSafely(_1: false);
			m_zhuanShu.SetActiveSafely(_1: false);
			m_timeLimit.SetActiveSafely(_1: false);
			m_timeLimitGroup.SetActiveSafely(_1: false);
			m_autoDecomposedBtn.SetActiveSafely(_1: false);
			return;
		}
		m_zhuanShu.SetActiveSafely(SpecificMaterialUtility.IsExclusiveMaterial(_1.m_itemId, out var _));
		m_timeLimit.SetActiveSafely(SpecificMaterialUtility.IsTimeLimitItem(_1.m_itemId, out var _3, out var _4));
		if (!string.IsNullOrEmpty(_4))
		{
			m_timeLimit.SetToUIStateExtra(_4);
			TimeSpan timeSpan = _3 - GameStaticVar.playerContext.GetCurrServerTime();
			m_timeLimitText.SetTextSafely(UIUtility.TimeSpanToString((timeSpan > TimeSpan.Zero) ? timeSpan : TimeSpan.Zero));
			m_timeLimitGroup.SetActiveSafely(_1: true);
		}
		else
		{
			m_timeLimitGroup.SetActiveSafely(_1: false);
		}
		m_deScrollRect.normalizedPosition = Vector2.one;
		m_soulDetailCtrl.SetActiveSafely(_1: false);
		if (_1.m_type == ItemType.ItemType_Soul)
		{
			m_detailUIStateCtl.SetActiveSafely(_1: false);
			m_soulDetailCtrl.SetActiveSafely(_1: true);
			m_soulDetailCtrl.ShowSoulView(_1 as SoulItemInfo);
		}
		else
		{
			m_detailUIStateCtl.SetToUIStateExtra("Normal");
			m_itemInfoName.text = UIUtility.GetItemName(_1.m_itemId, _1.m_type);
			string itemDesc = UIUtility.GetItemDesc(_1.m_itemId, _1.m_type);
			if ((object)m_itemInfoDesc != null)
			{
				m_itemInfoDesc.SetContentText(itemDesc);
			}
			else
			{
				m_itemInfoDesc.text = UnderscoreLinkText.ReplaceLink(itemDesc);
			}
			m_propState.SetActiveSafely(_1: false);
			UIUtility.SetItemIcon(m_itemInfoIcon, _1.m_itemId, _1.m_type);
		}
		UpdateBtnGroup();
		m_orderButton.GetComponent<CommonUIStateController>().SetToUIStateExtra((m_isAscend == 1) ? "Down" : "UP");
		m_lockState.GetComponent<CommonUIStateController>().SetToUIStateExtra(_1.IsLocked ? "Lock" : "Unlock", true);
		m_lockState.SetActiveSafely(_1: false);
		if (_1.m_type == ItemType.ItemType_EnchantmentScroll)
		{
			m_lockState.SetActiveSafely(UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_ItemDecompose, _1: false));
		}
		m_itemInfoTitleText.SetActiveSafely(_1: true);
		m_itemInfoNumText.text = ((_1.m_count > 999) ? "+999" : _1.m_count.ToString());
		m_itemInfoItemCountBg.SetActiveSafely(_1: true);
		m_itemInfoNumText.SetActiveSafely(_1: true);
		if (m_displayType == BagType.BagType_Soul || m_displayType == BagType.BagType_EnchantmentScroll)
		{
			m_itemInfoTitleText.SetActiveSafely(_1: false);
			m_itemInfoItemCountBg.SetActiveSafely(_1: false);
			m_itemInfoNumText.SetActiveSafely(_1: false);
		}
		UpdateSuitInfo(_1);
	}

	private void UpdateSuitInfo(BagItem _1)
	{
		m_suitTextGroup.SetActiveSafely(_1: false);
		if (m_displayType == BagType.BagType_EnchantmentScroll && ConfigDataLoader.Instance.JewelrySuitInfoGet(_1.m_itemId) != null)
		{
			m_suitTextGroup.SetActiveSafely(_1: true);
			ConfigDataJewelrySuitInfo configDataJewelrySuitInfo = ConfigDataLoader.Instance.JewelrySuitInfoGet(_1.m_itemId);
			string format = "『<link type=item>{0}</link>』";
			m_suitInfoNameText.text = string.Format(format, ConfigDataUtils._0024MGb(configDataJewelrySuitInfo.NameStrKey));
		}
	}

	private void UpdateOtherButton()
	{
		bool flag = UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_SoulFilter, _1: false);
		bool flag2 = m_displayType == BagType.BagType_Soul;
		m_dissovleSoulButton.SetActiveSafely(flag & flag2);
		m_jewelryFilterButton.SetActiveSafely(m_displayType == BagType.BagType_EnchantmentScroll);
	}

	private void UpdateBtnGroup()
	{
		if (m_curbagItem == null)
		{
			m_arrangeButton.SetActiveSafely(_1: false);
			return;
		}
		m_itemUseButton.gameObject.SetActiveSafely(_1: false);
		m_useRedMark.SetActiveSafely(_1: false);
		ItemFunType itemFunType = UIUtility.GetItemFunType(m_curbagItem.m_itemId, m_curbagItem.m_type);
		if (itemFunType == ItemFunType.ItemFunType_TreasureBox || itemFunType == ItemFunType.ItemFunType_AddEnergy || itemFunType == ItemFunType.ItemFunType_SelfSkinBox || itemFunType == ItemFunType.ItemFunType_TriggerDialog || itemFunType == ItemFunType.ItemFunType_AddPlayerExp || itemFunType == ItemFunType.ItemFunType_SelfTreasureBox || itemFunType == ItemFunType.ItemFunType_AddJiuruTowerLeftTimes || itemFunType == ItemFunType.ItemFunType_AddSecretsDailyRewardTimes || m_curbagItem.m_type == ItemType.ItemType_Shenlinjindan || itemFunType == ItemFunType.ItemFunType_UnlockDelegateMission || itemFunType == ItemFunType.ItemFunType_AddCliqueChallengeSweep)
		{
			m_itemUseButton.SetActiveSafely(_1: true);
		}
		else
		{
			switch (itemFunType)
			{
			case ItemFunType.ItemFunType_SoulParticle:
			{
				ConfigDataSoulRarityInfo soulRarityInfoByParticleId = BagUtilty.GetSoulRarityInfoByParticleId(m_curbagItem.m_itemId);
				bool flag2 = soulRarityInfoByParticleId != null && m_curbagItem.m_count >= soulRarityInfoByParticleId.SoulParticleCount;
				m_itemUseButton.SetActiveSafely(flag2);
				m_useRedMark.SetActiveSafely(flag2);
				break;
			}
			case ItemFunType.ItemFunType_ComposeRecipe:
				if (m_curbagItem.ItemConfig.FunParams.Count == 3)
				{
					int num = m_curbagItem.ItemConfig.FunParams.get_Item(2);
					bool flag = m_curbagItem.m_count >= num;
					m_itemUseButton.SetActiveSafely(flag);
					m_useRedMark.SetActiveSafely(flag);
				}
				break;
			}
		}
		m_arrangeButton.SetActiveSafely(UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_SoulArrage, _1: false) && m_displayType == BagType.BagType_Soul);
		m_soulButton.SetActiveSafely(m_displayType == BagType.BagType_Soul);
		bool flag3 = m_bagCache != null && m_bagCache.Count > 0;
		bool flag4 = UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_SoulPropRefine, _1: false);
		m_soulRefineButton.SetActiveSafely((m_displayType == BagType.BagType_Soul) & flag3 & flag4);
		bool flag5 = UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_Suhun, _1: false);
		m_soulSuHunButton.SetActiveSafely((m_displayType == BagType.BagType_Soul) & flag3 & flag5);
		m_recommendButton.SetActiveSafely(m_displayType == BagType.BagType_EnchantmentScroll);
		m_autoDecomposedBtn.SetActiveSafely(m_displayType == BagType.BagType_Item && GameStaticVar.gamePlayer._0024BUD(GameFunctionType.GameFunctionType_TreasureBoxAutoDecompose) && TreasureBoxAutoDecomposeUITask.HaveDecomposeTreasureBox());
	}

	private int GetSelectableMaxCount()
	{
		int num = 0;
		num = m_playerContext.GamePlayer._0024Qtd(m_curbagItem.m_itemId, m_curbagItem.m_type);
		if (ConfigDataUtils._0024OGb(ConfigableConstId.ConfigableConstId_EngeryFishItemId) == m_curbagItem.m_itemId)
		{
			num = Mathf.Min(num, ConfigDataUtils._0024OGb(ConfigableConstId.ConfigableConstId_MaxFishPerClick));
		}
		else if (m_curbagItem.ItemConfig.FunType == ItemFunType.ItemFunType_SoulParticle)
		{
			ConfigDataSoulRarityInfo soulRarityInfoByParticleId = BagUtilty.GetSoulRarityInfoByParticleId(m_curbagItem.m_itemId);
			num /= soulRarityInfoByParticleId.SoulParticleCount;
		}
		else if (m_curbagItem.ItemConfig.FunType == ItemFunType.ItemFunType_UnlockDelegateMission)
		{
			if (num <= 0)
			{
				return 0;
			}
			return 1;
		}
		return num;
	}

	private void OnUserItemCb()
	{
		BagItem curbagItem = m_curbagItem;
		BagType displayType = m_displayType;
		if (curbagItem == null)
		{
			Debug.LogError("CurBagItem is null ");
			return;
		}
		int selectableMaxCount = GetSelectableMaxCount();
		ItemFunType itemFunType = UIUtility.GetItemFunType(curbagItem.m_itemId, curbagItem.m_type);
		switch (itemFunType)
		{
		case ItemFunType.ItemFunType_SelfSkinBox:
			if (EventOnUseTreaaureBox != null)
			{
				EventOnUseTreaaureBox(curbagItem, selectableMaxCount, displayType);
			}
			return;
		case ItemFunType.ItemFunType_ComposeRecipe:
		{
			int arg = m_curbagItem.ItemConfig.FunParams.get_Item(2);
			if (EventOnUseItem != null)
			{
				EventOnUseItem(curbagItem, arg, displayType);
			}
			return;
		}
		}
		if (BagUtilty.GetSoulRarityInfoByParticleId(m_curbagItem.m_itemId) != null)
		{
			ConfigDataSoulRarityInfo soulRarityInfoByParticleId = BagUtilty.GetSoulRarityInfoByParticleId(m_curbagItem.m_itemId);
			if (curbagItem.m_count >= soulRarityInfoByParticleId.SoulParticleCount * 2)
			{
				m_userUIStateCtrl.SetToUIStateExtra("Show");
				UpdateUsePanel(1);
			}
			else if (EventOnComposeSoul != null)
			{
				EventOnComposeSoul(curbagItem, 1, displayType);
			}
		}
		else if (itemFunType == ItemFunType.ItemFunType_AddArenaTicket)
		{
			if (EventOnUseItem != null)
			{
				EventOnUseItem(curbagItem, 1, displayType);
			}
		}
		else if (curbagItem.m_type == ItemType.ItemType_Shenlinjindan)
		{
			if (EventOnUseItem != null)
			{
				EventOnUseItem(curbagItem, 1, displayType);
			}
		}
		else if (selectableMaxCount > 1)
		{
			m_userUIStateCtrl.SetToUIStateExtra("Show");
			UpdateUsePanel(1);
		}
		else if (itemFunType == ItemFunType.ItemFunType_SelfTreasureBox)
		{
			if (EventOnUseTreaaureBox != null)
			{
				EventOnUseTreaaureBox(curbagItem, selectableMaxCount, displayType);
			}
		}
		else if (EventOnUseItem != null)
		{
			EventOnUseItem(curbagItem, selectableMaxCount, displayType);
		}
	}

	private void OnUseItemBackBtnCb()
	{
		m_userUIStateCtrl.SetToUIStateExtra("Close", _1: false, _1: true, delegate
		{
			Debug.Log("OnUseItemBackBtnCb  end!!!");
		});
	}

	private void OnUseItemMinusBtnCb()
	{
		int num = int.Parse(m_inputField.text);
		UpdateUsePanel(num - 1);
	}

	private void OnUseItemAddBtnCb()
	{
		int num = int.Parse(m_inputField.text);
		UpdateUsePanel(num + 1);
	}

	private void OnUseItemMaxBtnCb()
	{
		int selectableMaxCount = GetSelectableMaxCount();
		UpdateUsePanel(selectableMaxCount);
	}

	private void UpdateUsePanel(int _1)
	{
		int selectableMaxCount = GetSelectableMaxCount();
		_1 = Mathf.Clamp(_1, 1, selectableMaxCount);
		m_inputField.text = _1.ToString();
		m_minusButtonStateCtrl.SetToUIStateExtra((_1 == 1) ? "Grey" : "Normal");
		m_addButtonStateCtrl.SetToUIStateExtra((_1 == selectableMaxCount) ? "Grey" : "Normal");
		m_maxButtonStateCtrl.SetToUIStateExtra((_1 == selectableMaxCount) ? "Grey" : "Normal");
		m_maxButtonTextStateCtrl.SetToUIStateExtra(GetUsePanelMaxButtonStateName());
	}

	private void OnUseItemUseBtnCb()
	{
		int count = int.Parse(m_inputField.text);
		if (m_inputField.text == "" || count < 1)
		{
			return;
		}
		m_inputField.text = "";
		m_userUIStateCtrl.SetToUIStateExtra("Close", _1: false, _1: true, delegate
		{
			switch (UIUtility.GetItemFunType(m_curbagItem.m_itemId, m_curbagItem.m_type))
			{
			case ItemFunType.ItemFunType_SelfTreasureBox:
				if (EventOnUseTreaaureBox != null)
				{
					EventOnUseTreaaureBox(m_curbagItem, count, m_displayType);
				}
				break;
			case ItemFunType.ItemFunType_SoulParticle:
				if (EventOnComposeSoul != null)
				{
					EventOnComposeSoul(m_curbagItem, count, m_displayType);
				}
				break;
			default:
				if (EventOnUseItem != null)
				{
					EventOnUseItem(m_curbagItem, count, m_displayType);
				}
				break;
			}
		});
	}

	private void OnUserFieldTextChange(string _1)
	{
		if (_1 == null)
		{
			_1 = m_inputField.text;
		}
		if (_1 != "")
		{
			int result = 0;
			int.TryParse(_1, out result);
			int selectableMaxCount = GetSelectableMaxCount();
			if (selectableMaxCount < result)
			{
				m_inputField.text = selectableMaxCount.ToString();
			}
		}
	}

	private void OnForgeBtnCb()
	{
		if (EventOnForge != null)
		{
			EventOnForge(m_curbagItem);
		}
	}

	private void OnRefineBtnCb()
	{
		if (EventOnRefine != null)
		{
			EventOnRefine(m_curbagItem);
		}
	}

	private void OnSuHunBtnCb()
	{
		if (EventOnSuHun != null)
		{
			EventOnSuHun(m_curbagItem);
		}
	}

	private void OnRecommendBtnCb()
	{
		if (EventOnRecommend != null)
		{
			EventOnRecommend(m_curbagItem);
		}
	}

	private void OnLockItemCb()
	{
		if (EventOnLock != null)
		{
			EventOnLock(m_curbagItem);
		}
	}

	private void OnContentLinkTextClick(string _1, string _1)
	{
		if (_1.Equals("item") && int.TryParse(_1, out var result) && ConfigDataLoader.Instance.GetConfigDataItemInfo(result) != null)
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(result);
			CommonItemIconUIController.ShowDefaultItemClickDesc(configDataItemInfo.ItemType, configDataItemInfo.ID, m_itemInfoDesc.gameObject);
		}
		else if (_1.Equals("JewelrySuitInfo"))
		{
			ShowEnchantmentTipUI();
		}
		else
		{
			UIUtility.OnContentLinkTextClick(_1, _1, m_itemInfoDesc.gameObject);
		}
	}

	private void OnSuitLinkCb(string _1)
	{
		ShowEnchantmentTipUI();
	}

	private void ShowEnchantmentTipUI()
	{
		int num = GameStaticVar.gamePlayer._0024whD(m_curbagItem.InstanceId);
		StaticActor staticActor = ((num > 0) ? (GameStaticVar.gamePlayer._0024qmD(num) as StaticActor) : null);
		EnchantmentTipUITask.StartUITask(m_curbagItem, staticActor);
	}

	private string GetUsePanelMaxButtonStateName()
	{
		if (ConfigDataUtils._0024OGb(ConfigableConstId.ConfigableConstId_EngeryFishItemId) == m_curbagItem.m_itemId)
		{
			return "Food";
		}
		return "Normal";
	}
}
