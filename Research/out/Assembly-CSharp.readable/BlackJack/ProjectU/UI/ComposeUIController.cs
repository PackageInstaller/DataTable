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
using Google.Protobuf.Collections;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class ComposeUIController : UIControllerBase
{
	public Action ActionOnRewardClose;

	public ComposeUIMode m_curMode;

	public ComposeDisplayType m_displayType;

	public ComposeSelectCardUIController m_selectCardCtrl;

	private ComposeSelectRewardUIController m_selectRewardCtrl;

	private ComposeSelectGetRewardUIController m_selectGetRewardCtrl;

	private bool m_decomposeDetailIsShow;

	private List<CommonItemIconUIController> m_itemCtrlList = new List<CommonItemIconUIController>();

	private Dictionary<BagItem, int> m_selectBagItems = new Dictionary<BagItem, int>();

	private List<CommonItemIconUIController> m_decomposeRewardItemCtrl = new List<CommonItemIconUIController>();

	private int m_canAlchemyListIndex;

	private BagItem m_curClickBagItem;

	private bool m_isNeedResetToTop;

	private List<BagItem> m_bagCache = new List<BagItem>();

	private ComposeItemPutUIController m_itemPutCtrl;

	private ComposeQualityChooseUIController m_qualityChooseCtrl;

	private int m_deComposeMaxCount = ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_DeComposeMaxNum);

	private GameObjectPool<CommonItemIconUIController> m_decomposeRewardItemPool = new GameObjectPool<CommonItemIconUIController>();

	private ComposeRongLianConfirmUIController m_rongLianConfirmCtrl;

	private BagItem m_curRecipeItem;

	private List<ComposeRecipeItemUIController> m_recipeItemLst = new List<ComposeRecipeItemUIController>();

	private int m_itemChooseCount = 1;

	private List<ComposeRecipeItemUIController> m_recipeLst = new List<ComposeRecipeItemUIController>();

	private CommonItemIconUIController m_rewardItemCtrl;

	private List<BagItem> m_bagRecipeInfoCache = new List<BagItem>();

	private List<BagItem> m_bagRecipeInfoNoGetCache = new List<BagItem>();

	private ComposeLianHuaMultiSuccessUIController m_lianhuaSuccessCtrl;

	private ComposeLianHuaWeaponSuccessUIController m_lianhuaWeaponSuccessCtrl;

	private ComposeLianHuaBatchCounter m_lianHuaBatchCounterCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelStateCtrl;

	[AutoBind("./ItemPutInPanel", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemPutInPanel;

	[AutoBind("./QualityChoosePanel", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_qualityChoosePanel;

	[AutoBind("./Margin/RightToggle/Toggle1", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleEx m_selectCardToggle;

	[AutoBind("./Margin/RightToggle/Toggle1", AutoBindAttribute.InitState.NotInit, false)]
	public RedPointComponent m_selectCardRedPointCmp;

	[AutoBind("./Margin/RightToggle/Toggle2", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleEx m_deComposeToggle;

	[AutoBind("./Margin/RightToggle/Toggle3", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleEx m_composeToggle;

	[AutoBind("./Margin/RightToggle/Toggle3", AutoBindAttribute.InitState.NotInit, false)]
	public RedPointComponent m_composeToggleRedpointCmp;

	[AutoBind("./Margin/BGEvent", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_uiModeChgStateCtrl;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_ExplainButton;

	[AutoBind("./DestoryButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_destoryStateCtrl;

	[AutoBind("./DestoryButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_decomposeButton;

	[AutoBind("./SmeltButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_smeltButtonUIStateCtrl;

	[AutoBind("./SmeltButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_smeltButton;

	[AutoBind("./Margin", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_marginObj;

	[AutoBind("./Margin/ItemListPanel/TitleGroup/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_titleObj1;

	[AutoBind("./Margin/ItemListPanel/TitleGroup/TitleText1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleObj2;

	[AutoBind("./HeroPieceExchageUIPanel", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_heroPieceExchageUIPanel;

	[AutoBind("./MainButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_mainButton;

	[AutoBind("./Margin/ItemListPanel/ListGroup/ItemListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_itemObjectPool;

	[AutoBind("./Margin/ItemListPanel/ListGroup/ItemListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public LoopVerticalScrollRect m_itemScrollRect;

	[AutoBind("./Margin/ItemListPanel/ListGroup/ItemListScrollView/Viewport/ItemList", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemContent;

	[AutoBind("./Margin/ItemListPanel/ListGroup/ItemListScrollView/Viewport/PointList", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemPointContent;

	[AutoBind("./Margin/ItemListPanel/ListGroup/ItemListScrollView/Viewport/PointList/PiontImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemPointItem;

	[AutoBind("./Margin/ItemListPanel/ListGroup/ItemListScrollView/Viewport/ItemList", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemLstContent;

	[AutoBind("./Margin/ItemListPanel/ListGroup/ItemListScrollView/EmptyDesc", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemLstEmptyDesc;

	[AutoBind("./Margin/RongLianDetail", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_deComposeStateCtrl;

	[AutoBind("./Margin/RongLianDetail/Detail/MaterialPanel/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_deComposeItemNumText;

	[AutoBind("./Margin/RongLianDetail/Detail/MoneyPanel/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_deComposeGoldText;

	[AutoBind("./Margin/RongLianDetail/Detail/CanGetPanel/ItemDummy1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_deComposeItemDummy1;

	[AutoBind("./Margin/RongLianDetail/Detail/CanGetPanel/ItemDummy2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_deComposeItemDummy2;

	[AutoBind("./Margin/RongLianDetail/Detail/CanGetPanel/ItemDummy3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_deComposeItemDummy3;

	[AutoBind("./Margin/RongLianDetail/Detail/CanGetPanel/ItemDummy4", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_deComposeItemDummy4;

	[AutoBind("./Margin/RongLianDetail/Detail/CanGetPanel/ItemDummy5", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_deComposeItemDummy5;

	[AutoBind("./RongLianCompletePanel", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_deComposeSuccessUICtrl;

	[AutoBind("./RongLianCompletePanel/Detail/ClickButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_deComposeSuccessBtn;

	[AutoBind("./RongLianCompletePanel/Detail/ItemListScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_deComposeRewardContent;

	[AutoBind("./RongLianCompletePanel/Detail/ItemListScrollView/Viewport/PointContent", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_deComposeRewardPointContent;

	[AutoBind("./RongLianCompletePanel/Detail/ItemListScrollView/Viewport/PointContent/Image", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_deComposeRewardPoint;

	[AutoBind("./RongLianCompletePanel/Detail/ShowEndButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_showEndButton;

	[AutoBind("./Margin/ItemListPanel/ListGroup/RecipeListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_materialPool;

	[AutoBind("./Margin/ItemListPanel/ListGroup/RecipeListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public LoopVerticalScrollRect m_materialScrollRect;

	[AutoBind("./Margin/ItemListPanel/ListGroup/RecipeListScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_materialContent;

	[AutoBind("./Margin/ItemListPanel/ListGroup/Prefab/MaterialItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_materialLstItem;

	[AutoBind("./Margin/ItemListPanel/ListGroup/Prefab", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_materialLstPrefab;

	[AutoBind("./Margin/ItemListPanel/TitleGroup/SortButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_composeSortButton;

	[AutoBind("./Margin/ItemListPanel/TitleGroup/ChooseButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_composeChooseButton;

	[AutoBind("./Margin/ItemListPanel/TitleGroup/ChooseButton/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_composeChooseButtonText;

	[AutoBind("./GongMingList", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_composeGongMingList;

	[AutoBind("./SortList", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_composeSortList;

	[AutoBind("./Margin/UnderGroup/BatchButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_batchButton;

	[AutoBind("./Margin/UnderGroup/ToggleGroup/ItemToggle", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleEx m_itemToggle;

	[AutoBind("./Margin/UnderGroup/ToggleGroup/MaterialToggle", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleEx m_matToggle;

	[AutoBind("./Margin/UnderGroup/ToggleGroup/SoulToggle", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleEx m_soulToggle;

	[AutoBind("./Margin/UnderGroup/ToggleGroup/SpecialToggle", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleEx m_specialToggle;

	[AutoBind("./Margin/UnderGroup/ToggleGroup/WeaponToggle", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleEx m_weaponToggle;

	[AutoBind("./Margin/UnderGroup/ToggleGroup/EnchantToggle", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleEx m_enchantToggle;

	[AutoBind("./Margin/UnderGroup/ToggleGroup/SoulToggle", AutoBindAttribute.InitState.NotInit, false)]
	public RedPointComponent m_soulToggleRedPointCmp;

	[AutoBind("./Margin/UnderGroup/ToggleGroup/EnchantToggle", AutoBindAttribute.InitState.NotInit, false)]
	public RedPointComponent m_enchantToggleRedPointCmp;

	[AutoBind("./Margin/UnderGroup/ToggleGroup/SpecialToggle", AutoBindAttribute.InitState.NotInit, false)]
	public RedPointComponent m_soecialToggleRedPointCmp;

	[AutoBind("./Margin/HuaXiangPanel", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_selectCardPanel;

	[AutoBind("./HuaXiangRewardPanel", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_selectCardRewardStateCtrl;

	[AutoBind("./HuaXiangGetPanel", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_selectCardGetStateCtrl;

	[AutoBind("./HuaXiangTips/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_selecTipCloseBtn;

	[AutoBind("./HuaXiangTips", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_selectTipBg;

	[AutoBind("./Margin/BGEvent/Compound", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_composeUIStateCtrl;

	[AutoBind("./Margin/BGEvent/CompoundAni", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_composeAniUIStateCtrl;

	[AutoBind("./Margin/BGEvent/EffectGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_composeAniSuccessStateCtrl;

	[AutoBind("./Margin/LianHuaCostGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_lianHuaCostGroup;

	[AutoBind("./Margin/LianHuaCostGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_lianHuaCostText;

	[AutoBind("./Margin/LianHuaCostGroup/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_lianHuaCosIamge;

	[AutoBind("./Margin/BGEvent/Center/ItemImageCenter", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_composeCenterImgStateCtrl;

	[AutoBind("./Margin/BGEvent/Center/ItemImageCenter/Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_composeCenterImg;

	[AutoBind("./Margin/BGEvent/Center/ItemImageCenter/ImageGrey", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_composeCenterImgGrey;

	[AutoBind("./Margin/BGEvent/Center/ItemImageCenter/CountText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_composeCenterImgValueText;

	[AutoBind("./Margin/BGEvent/Center/ItemImageCenter/PropertyImage", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_composeCenterImgValueImage;

	[AutoBind("./LianHuaSucceedPanel", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_composeSuccessStateCtrl;

	[AutoBind("./SoulIntensifyPanel", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_composeWeaponSuccessStateCtrl;

	[AutoBind("./Margin/LianHuaGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_batchCounterGo;

	private ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public BagItem CurRecipeItem => m_curRecipeItem;

	public event Action<ComposeUIMode> EventOnShowPanel;

	public event Action EventOnClose;

	public event Action<List<BagItem>> EventOnDecompose;

	public event Action<BagItem> EventOnLockItem;

	public event Action<ComposeDisplayType> EventOnItemDisPlay;

	public event Action<SelectCardClientCostType, int> EventOnSelectRecipe;

	public event Action EventOnSelectSkip;

	public event Action<ItemType, int, int> EventOnUseItem;

	public event Action<ConfigDataWeaponGradeInfo> EventOnWeaponGradeUp;

	public event Action<int, int> EventOnCompose;

	public event Action<BagItem> EventOnComposeSoul;

	public event Action EventOnShowEnchantSort;

	public UIProcess CreateUIProcess()
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelStateCtrl, "Show", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public UIProcess CreateDeComposeProcess()
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_deComposeSuccessUICtrl, "Show", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void PlayerSelectCardSuccess(bool p1, Action p2)
	{
		m_selectCardCtrl.ShowCardEffetUIState(p1, () =>
		{
			m_selectGetRewardCtrl.ShowAni(() =>
			{
				if (p2 != null)
				{
					p2();
				}
			});
		});
	}

	public UIProcess CreateComposeSuccessProcess(int p1, Rarity p2 = Rarity.Rarity_N)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_composeAniUIStateCtrl, p1.ToString(), p3: false, p4: true);
		CommonUIStateEffectProcess commonUIStateEffectProcess = UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
		string p3 = "N";
		switch (p2)
		{
		case Rarity.Rarity_R:
			p3 = "R";
			break;
		case Rarity.Rarity_SR:
			p3 = "SR";
			break;
		case Rarity.Rarity_SSR:
			p3 = "SSR";
			break;
		}
		UIPlayingEffectInfo uIPlayingEffectInfo2 = new UIPlayingEffectInfo(m_composeAniSuccessStateCtrl, p3, p3: false, p4: true);
		CommonUIStateEffectProcess p4 = UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo2);
		commonUIStateEffectProcess.AddChild(p4);
		return commonUIStateEffectProcess;
	}

	public UIProcess CreateUIModeChangeProcess(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_uiModeChgStateCtrl, p1 ? "ShowRongLian" : "ShowLianHua", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public UIProcess CreateLianHuaItemProcess()
	{
		if (m_curRecipeItem == null)
		{
			return null;
		}
		int num = RecipeInfoNeedItemCount();
		if (num != 0)
		{
			UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_composeUIStateCtrl, num.ToString(), p3: false, p4: true);
			return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
		}
		return null;
	}

	public void InitToggle()
	{
		if (m_curMode == ComposeUIMode.SelectCard)
		{
			m_selectCardToggle.isOn = true;
		}
		if (m_curMode == ComposeUIMode.DeCompose)
		{
			m_deComposeToggle.isOn = true;
		}
		if (m_curMode == ComposeUIMode.Compose)
		{
			m_composeToggle.isOn = true;
		}
	}

	public void EnableToggle(bool p1)
	{
		m_selectCardToggle.enabled = p1;
		m_deComposeToggle.enabled = p1;
		m_composeToggle.enabled = p1;
	}

	public void InitBagItemToggle()
	{
		if (m_displayType == ComposeDisplayType.Item)
		{
			m_itemToggle.isOn = true;
		}
		if (m_displayType == ComposeDisplayType.EnchantmentScroll)
		{
			m_matToggle.isOn = true;
		}
		if (m_displayType == ComposeDisplayType.Soul)
		{
			m_soulToggle.isOn = true;
		}
		if (m_displayType == ComposeDisplayType.Special)
		{
			m_specialToggle.isOn = true;
		}
		if (m_displayType == ComposeDisplayType.Weapon)
		{
			m_weaponToggle.isOn = true;
		}
		if (m_displayType == ComposeDisplayType.Enchant)
		{
			m_enchantToggle.isOn = true;
		}
	}

	public void CleacChache()
	{
		m_curMode = ComposeUIMode.SelectCard;
		m_displayType = ComposeDisplayType.Item;
		m_decomposeDetailIsShow = false;
		m_itemCtrlList.Clear();
		m_selectBagItems.Clear();
		m_canAlchemyListIndex = 0;
		m_curClickBagItem = null;
		m_bagCache.Clear();
		m_selectCardCtrl.CleanCache();
		m_curRecipeItem = null;
		m_itemChooseCount = 1;
		m_bagRecipeInfoCache.Clear();
		m_bagRecipeInfoNoGetCache.Clear();
	}

	public void CleanOnUIModeChg()
	{
		ResetScrollViewToTop();
		m_selectCardCtrl.CleanOnUIModeChg();
		m_decomposeDetailIsShow = false;
		m_canAlchemyListIndex = 0;
		m_composeUIStateCtrl.SetActiveSafely(p2: false);
		m_itemPutCtrl.Hide();
		m_curClickBagItem = null;
		m_isNeedResetToTop = false;
		m_bagCache.Clear();
		m_selectBagItems.Clear();
	}

	public void ShowDecomposeView(List<BagItem> p1, int p2 = 0, bool p3 = true)
	{
		m_bagCache = p1;
		m_canAlchemyListIndex = p2;
		if (p3)
		{
			m_selectBagItems.Clear();
		}
		UpdateComposeUIBySelectChg();
		RefreshItemList();
		InitTitle();
	}

	public void ShowDecomposeAftLockItem(List<BagItem> p1, int p2 = 0, bool p3 = true)
	{
		m_bagCache = p1;
		m_canAlchemyListIndex = p2;
		if (p3)
		{
			m_selectBagItems.Clear();
		}
		RefreshItemList(p1: true);
	}

	public void ShowDecomposeRewardView(List<BagItem> p1, int p2)
	{
		m_deComposeRewardPointContent.SetActiveSafely(p2: true);
		m_decomposeRewardItemPool.Deactive();
		if (p2 != 0)
		{
			CommonItemIconUIController commonItemIconUIController = m_decomposeRewardItemPool.Allocate(out var _);
			commonItemIconUIController.SetItemInfo(ItemType.ItemType_Currency, 1, p2.ToString());
			commonItemIconUIController.RegisterDefaultItemClick();
		}
		for (int i = 0; i < p1.Count; i++)
		{
			CommonItemIconUIController commonItemIconUIController2 = m_decomposeRewardItemPool.Allocate(out var _);
			commonItemIconUIController2.SetItemInfo(p1.get_Item(i));
			commonItemIconUIController2.RegisterDefaultItemClick();
		}
	}

	public void ShowSelectReceiptViewWithCheckout()
	{
		m_selectCardCtrl.ShowSelectReceiptViewWithCheckout();
	}

	public void ShowSelectRecipeView()
	{
		m_selectCardCtrl.ShowSelectRecipeView();
	}

	public void ShowSelectRecipeRewardView(List<BagItem> p1)
	{
		m_selectGetRewardCtrl.ShowSelectRecipeRewardView(p1);
	}

	public void ShowComposeView(List<BagItem> p1, List<BagItem> p2, BagItem p3 = null)
	{
		m_bagRecipeInfoCache = p1;
		m_bagRecipeInfoNoGetCache = p2;
		m_itemChooseCount = 1;
		if (p3 != null)
		{
			m_curRecipeItem = p3;
		}
		if (m_curRecipeItem != null && !m_bagRecipeInfoCache.Contains(m_curRecipeItem))
		{
			m_curRecipeItem = null;
		}
		if (m_curRecipeItem == null && m_bagRecipeInfoCache.Count > 0)
		{
			m_curRecipeItem = m_bagRecipeInfoCache.get_Item(0);
		}
		m_composeAniUIStateCtrl.SetActiveSafely(p2: false);
		m_composeAniSuccessStateCtrl.SetActiveSafely(p2: false);
		InitTitle();
		ShowComposeLst(p3);
		ShowComposeInfo();
		UpdateBatchBtn();
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_selectCardPanel.SetActiveSafely(p2: true);
		m_destoryStateCtrl.SetActiveSafely(p2: false);
		m_backButton.onClick.AddListener(OnCloseCb);
		m_smeltButton.onClick.AddListener(OnSmeltCb);
		m_decomposeButton.onClick.AddListener(OnDecomposeCb);
		m_selectCardToggle.onValueChanged.AddListener(OnSelectCardToggleCb);
		m_selectCardToggle.OnClickBefore = () => CheckDecomposeMatDisplayChg(() =>
		{
			OnSelectCardToggleCb(p1: true);
		}, p2: false);
		m_composeToggle.onValueChanged.AddListener(OnComposeToggleCb);
		m_composeToggle.OnClickBefore = () => OnComposeClickBefroe(GameFunctionType.GameFunctionType_ItemCompose, () =>
		{
			OnComposeToggleCb(p1: true);
		});
		m_deComposeToggle.onValueChanged.AddListener(OnDeComposeToggleCb);
		m_itemToggle.onValueChanged.AddListener((bool p1) =>
		{
			OnShowItemToggleCb(p1, ComposeDisplayType.Item);
		});
		m_matToggle.onValueChanged.AddListener((bool p1) =>
		{
			OnShowItemToggleCb(p1, ComposeDisplayType.EnchantmentScroll);
		});
		m_soulToggle.onValueChanged.AddListener((bool p1) =>
		{
			OnShowItemToggleCb(p1, ComposeDisplayType.Soul);
		});
		m_specialToggle.onValueChanged.AddListener((bool p1) =>
		{
			OnShowItemToggleCb(p1, ComposeDisplayType.Special);
		});
		m_weaponToggle.onValueChanged.AddListener((bool p1) =>
		{
			OnShowItemToggleCb(p1, ComposeDisplayType.Weapon);
		});
		m_enchantToggle.onValueChanged.AddListener((bool p1) =>
		{
			OnShowItemToggleCb(p1, ComposeDisplayType.Enchant);
		});
		m_itemToggle.OnClickBefore = () => OnDeComposeToggleClickBefore(GameFunctionType.GameFunctionType_None, ComposeDisplayType.Item);
		m_matToggle.OnClickBefore = () => OnDeComposeToggleClickBefore(GameFunctionType.GameFunctionType_ItemDecomposeEnchantment, ComposeDisplayType.EnchantmentScroll);
		m_soulToggle.OnClickBefore = () => OnDeComposeToggleClickBefore(GameFunctionType.GameFunctionType_ItemComposeSoul, ComposeDisplayType.Soul);
		m_enchantToggle.OnClickBefore = () => OnGameFuncClickBerfore(GameFunctionType.GameFunctionType_ItemComposeEnchantment);
		m_specialToggle.OnClickBefore = () => OnGameFuncClickBerfore(GameFunctionType.GameFunctionType_ItemComposeSpecial);
		m_weaponToggle.OnClickBefore = () => OnGameFuncClickBerfore(GameFunctionType.GameFunctionType_ItemComposeWeaponAtlas);
		m_deComposeSuccessBtn.onClick.AddListener(OnDecomposeSuccessCb);
		InitLoopScrollViewRect();
		m_batchButton.onClick.AddListener(OnBatchCb);
		InitMatScrollViewRect();
		m_itemPutCtrl = GameObjectUtility.AddControllerToGameObject<ComposeItemPutUIController>(m_itemPutInPanel);
		m_itemPutCtrl.EventOnUseItem += DecomposeOnAddItem;
		m_itemPutCtrl.EventOnClose += DecomposeCloseUseItem;
		m_itemPutCtrl.EventOnLockItem += DecomposeCloseLockItem;
		m_qualityChooseCtrl = GameObjectUtility.AddControllerToGameObject<ComposeQualityChooseUIController>(m_qualityChoosePanel);
		m_qualityChooseCtrl.EventOnSelect = DecomposeQualitySelect;
		InitSelectBind();
		m_selecTipCloseBtn.onClick.AddListener(() =>
		{
			OnSelectTipCb(p1: false);
		});
		m_showEndButton.SetActiveSafely(p2: false);
		m_rongLianConfirmCtrl = GameObjectUtility.AddControllerToGameObject<ComposeRongLianConfirmUIController>(m_heroPieceExchageUIPanel.gameObject);
		m_rongLianConfirmCtrl.EventOnConfirmAction = EventOnRongLianConfirmAction;
		m_lianHuaBatchCounterCtrl = GameObjectUtility.AddControllerToGameObject<ComposeLianHuaBatchCounter>(m_batchCounterGo);
		if (m_lianHuaBatchCounterCtrl != null)
		{
			m_lianHuaBatchCounterCtrl.ActionOnCountChange = OnCounterChange;
		}
	}

	private bool OnComposeClickBefroe(GameFunctionType p1, Action p2 = null)
	{
		if (!UIUtility.CheckFunctionOpen(p1))
		{
			return false;
		}
		return CheckDecomposeMatDisplayChg(p2, p2: false);
	}

	private bool OnDeComposeToggleClickBefore(GameFunctionType p1, ComposeDisplayType p2)
	{
		if (!UIUtility.CheckFunctionOpen(p1))
		{
			return false;
		}
		if (p2 == m_displayType)
		{
			return false;
		}
		return CheckDecomposeMatDisplayChg(() =>
		{
			OnShowItemToggleCb(p1: true, p2);
		});
	}

	private bool OnGameFuncClickBerfore(GameFunctionType p1 = GameFunctionType.GameFunctionType_None)
	{
		return UIUtility.CheckFunctionOpen(p1);
	}

	private void InitTitle()
	{
		m_titleObj1.SetActiveSafely(p2: false);
		m_titleObj2.SetActiveSafely(p2: false);
		m_composeChooseButton.SetActiveSafely(p2: false);
		m_composeSortButton.SetActiveSafely(p2: false);
		m_titleObj2.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_ComposeTip1);
		if (m_curMode == ComposeUIMode.DeCompose)
		{
			m_titleObj1.SetActiveSafely(p2: true);
		}
		else if (m_curMode == ComposeUIMode.Compose)
		{
			m_titleObj2.SetActiveSafely(p2: true);
			if (m_displayType == ComposeDisplayType.Enchant)
			{
				m_titleObj2.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_ComposeTip2);
			}
			else if (m_displayType == ComposeDisplayType.Soul)
			{
				m_titleObj2.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_ComposeTip4);
			}
			else if (m_displayType == ComposeDisplayType.Weapon)
			{
				m_titleObj2.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_ComposeTip5);
			}
			else if (m_displayType == ComposeDisplayType.Special)
			{
				m_titleObj2.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_ComposeTip6);
			}
		}
	}

	private void UpdateBatchBtn()
	{
		m_batchButton.SetActiveSafely(p2: false);
		CommonUIStateController component = m_batchButton.GetComponent<CommonUIStateController>();
		if (m_curMode == ComposeUIMode.DeCompose)
		{
			component.SetToUIStateExtra("Grey");
			m_batchButton.SetActiveSafely(m_displayType == ComposeDisplayType.EnchantmentScroll);
		}
	}

	private void OnDecomposeSuccessCb()
	{
		LockUITask.ShowLockUI(LockUIType.GameLock);
		m_deComposeSuccessUICtrl.SetToUIStateExtra("Close", p2: false, p3: true, (bool p1) =>
		{
			LockUITask.HideLockUI();
		});
	}

	private void InitLoopScrollViewRect()
	{
		GameObject asset = AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath);
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(asset);
		PrefabControllerCreater.CreateAllControllers(gameObject);
		gameObject.transform.SetParent(m_materialLstPrefab.transform, worldPositionStays: false);
		gameObject.SetActiveSafely(p2: false);
		m_materialLstPrefab.SetActiveSafely(p2: false);
		m_itemObjectPool.GetPoolInfoByName("bagItem").prefab = gameObject;
		m_itemObjectPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
		m_itemObjectPool.CreatePools();
		GameObject[] array = new GameObject[5] { m_deComposeItemDummy1, m_deComposeItemDummy2, m_deComposeItemDummy3, m_deComposeItemDummy4, m_deComposeItemDummy5 };
		for (int i = 0; i < array.Length; i++)
		{
			GameObject gameObject2 = GameObjectInstanteUtil.Instantiate(asset);
			PrefabControllerCreater.CreateAllControllers(gameObject2);
			gameObject2.transform.SetParent(array[i].transform, worldPositionStays: false);
			CommonItemIconUIController component = gameObject2.GetComponent<CommonItemIconUIController>();
			m_decomposeRewardItemCtrl.Add(component);
		}
		m_decomposeRewardItemPool.Setup(gameObject, m_deComposeRewardContent);
	}

	private void OnPoolObjectCreated(string p1, GameObject p2)
	{
		CommonItemIconUIController component = p2.gameObject.GetComponent<CommonItemIconUIController>();
		component.Init();
		component.RegisterItemClickEvent(OnBagItemClick);
		component.RegisterItemNeedFillEvent(OnBagItemNeedFill);
		m_itemCtrlList.Add(component);
	}

	private void OnBagItemNeedFill(UIControllerBase p1)
	{
		CommonItemIconUIController goCtrl = p1 as CommonItemIconUIController;
		if (goCtrl == null)
		{
			return;
		}
		int itemIndex = goCtrl.ScrollItemCtrl.ItemIndex;
		if (itemIndex >= m_bagCache.Count)
		{
			return;
		}
		BagItem bagItem = m_bagCache.get_Item(itemIndex);
		goCtrl.SetItemInfo(bagItem);
		if (bagItem.m_type == ItemType.ItemType_EnchantmentScroll)
		{
			goCtrl.SetItemCountStr("", p2: false);
		}
		if (!m_itemCtrlList.Contains(goCtrl))
		{
			m_itemCtrlList.Add(goCtrl);
		}
		if (itemIndex >= m_canAlchemyListIndex)
		{
			goCtrl.ShowGreyState();
		}
		goCtrl.ShowCheckFrame(m_selectBagItems.ContainsKey(goCtrl.BagItem));
		if (goCtrl.gameObject.GetComponent<LongPressComponent>() == null)
		{
			int itemId = bagItem.m_itemId;
			ItemType cType = bagItem.m_type;
			goCtrl.gameObject.AddComponent<LongPressComponent>().SetBasicParam(0.3f, 0f, () =>
			{
				ShowItemLongPress(cType, itemId, goCtrl);
			}, null, null, p6: false);
		}
	}

	private void ShowItemLongPress(ItemType p1, int p2, CommonItemIconUIController p3)
	{
		if (!(p3 == null) && p3.BagItem != null)
		{
			CommonUITask.Instance.ShowItemDescView(p3.ItemType, p3.ItemId, p3.gameObject);
		}
	}

	private void OnBagItemClick(UIControllerBase p1)
	{
		CommonItemIconUIController commonItemIconUIController = p1 as CommonItemIconUIController;
		if (commonItemIconUIController == null || commonItemIconUIController.BagItem == null || commonItemIconUIController.ScrollItemCtrl.ItemIndex >= m_canAlchemyListIndex)
		{
			return;
		}
		BagItem bagItem = commonItemIconUIController.BagItem;
		if (!m_selectBagItems.ContainsKey(bagItem))
		{
			if (GetLastDecomposeCount() <= 0)
			{
				return;
			}
			m_curClickBagItem = commonItemIconUIController.BagItem;
			m_selectBagItems.set_Item(commonItemIconUIController.BagItem, 1);
			if (bagItem.m_type != ItemType.ItemType_Soul)
			{
				ShowSubUeseItemPanel();
			}
		}
		else
		{
			m_selectBagItems.Remove(commonItemIconUIController.BagItem);
		}
		commonItemIconUIController.ShowCheckFrame(m_selectBagItems.ContainsKey(commonItemIconUIController.BagItem) && !commonItemIconUIController.BagItem.IsLocked);
		if (!m_itemPutCtrl.IsShow)
		{
			if (m_selectBagItems.Count == 0)
			{
				HideDecomposeDetail();
			}
			else
			{
				ShowDecomposeDetail();
			}
		}
		UpdateDestoryBtnState();
	}

	private void UpdateDestoryBtnState()
	{
		if (m_selectBagItems.Count == 0)
		{
			m_destoryStateCtrl.SetToUIStateExtra("Grey");
			m_destoryStateCtrl.GetComponent<Button>().enabled = false;
		}
		else
		{
			m_destoryStateCtrl.SetToUIStateExtra("Normal");
			m_destoryStateCtrl.GetComponent<Button>().enabled = true;
		}
	}

	private void UpdateComposeUIBySelectChg()
	{
		UpdateDestoryBtnState();
		if (m_selectBagItems.Count != 0)
		{
			ShowDecomposeDetail();
		}
		else
		{
			HideDecomposeDetail();
		}
	}

	private void RefreshItemList(bool p1 = false)
	{
		m_itemScrollRect.totalCount = m_bagCache.Count;
		if (!p1)
		{
			m_itemScrollRect.RefillCells();
		}
		else
		{
			Vector2 normalizedPosition = m_itemScrollRect.normalizedPosition;
			m_itemScrollRect.RefillCells(m_itemScrollRect.StartItemIndex, p2: false);
			m_itemScrollRect.normalizedPosition = normalizedPosition;
		}
		m_itemLstEmptyDesc.SetActiveSafely(p2: false);
		if (m_bagCache.Count == 0)
		{
			m_itemLstEmptyDesc.SetActiveSafely(p2: true);
		}
		UpdateBatchBtn();
	}

	private void ShowSubUeseItemPanel()
	{
		if (GetLastDecomposeCount() + 1 > 0)
		{
			ShowItemInPutCtrl();
		}
	}

	public void ShowItemInPutCtrl()
	{
		m_itemPutCtrl.ShowView(m_curClickBagItem, GetLastDecomposeCount() + 1, m_curMode);
	}

	private int GetLastDecomposeCount()
	{
		Dictionary<BagItem, int>.ValueCollection values = m_selectBagItems.Values;
		int num = 0;
		foreach (int item in values)
		{
			num += item;
		}
		return m_deComposeMaxCount - num;
	}

	private void ResetScrollViewToTop()
	{
		m_itemScrollRect.normalizedPosition = Vector2.one;
	}

	private void ShowDecomposeDetail()
	{
		if (!m_decomposeDetailIsShow)
		{
			m_deComposeStateCtrl.SetToUIStateExtra("Show");
		}
		m_decomposeDetailIsShow = true;
		int p = 0;
		int num = 0;
		List<BagItem> list = new List<BagItem>();
		ComposeUtils.GetComposeItems(m_selectBagItems, list, ref p, ref p);
		for (int i = 0; i < m_decomposeRewardItemCtrl.Count; i++)
		{
			CommonItemIconUIController commonItemIconUIController = m_decomposeRewardItemCtrl.get_Item(i);
			if (i < list.Count)
			{
				commonItemIconUIController.SetActiveSafely(p2: true);
				commonItemIconUIController.SetItemInfo(list.get_Item(i));
				commonItemIconUIController.RegisterDefaultItemClick();
			}
			else
			{
				commonItemIconUIController.SetActiveSafely(p2: false);
			}
		}
		string text = $"{p}<color=#E7D8AFFF>/{m_deComposeMaxCount}</color>";
		m_deComposeItemNumText.text = text;
		m_deComposeGoldText.text = num.ToString();
	}

	public void HideDecomposeDetail()
	{
		if (m_deComposeStateCtrl.GetCurrentUIState() != null && m_deComposeStateCtrl.GetCurrentUIState().StateName == "Show")
		{
			m_deComposeStateCtrl.SetToUIStateExtra("Close");
		}
		else
		{
			m_deComposeStateCtrl.SetActiveSafely(p2: false);
		}
		m_decomposeDetailIsShow = false;
	}

	private void DecomposeQualitySelect(bool p1, bool p2, bool p3)
	{
		m_selectBagItems.Clear();
		for (int i = 0; i < m_bagCache.Count; i++)
		{
			BagItem bagItem = m_bagCache.get_Item(i);
			if (bagItem == null)
			{
				continue;
			}
			int itemRarity = (int)UIUtility.GetItemRarity(bagItem.m_itemId, bagItem.m_type);
			bool flag = false;
			if ((itemRarity == 4) & p3)
			{
				flag = true;
			}
			else if ((itemRarity == 2) & p1)
			{
				flag = true;
			}
			else if ((itemRarity == 3) & p2)
			{
				flag = true;
			}
			if (flag && !bagItem.IsLocked)
			{
				int lastDecomposeCount = GetLastDecomposeCount();
				if (lastDecomposeCount > 0)
				{
					m_selectBagItems.set_Item(bagItem, (bagItem.m_count > lastDecomposeCount) ? lastDecomposeCount : bagItem.m_count);
				}
			}
		}
		RefreshItemList();
		UpdateComposeUIBySelectChg();
	}

	private void OnBatchCb()
	{
		if (m_curMode == ComposeUIMode.DeCompose)
		{
			m_qualityChooseCtrl.ShowView(GetLastDecomposeCount());
		}
		else if (m_curRecipeItem != null)
		{
			m_itemPutCtrl.ShowView(m_curRecipeItem, m_curRecipeItem.m_count, m_curMode);
		}
		else
		{
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024thb(StringTableId.StringTableId_ComposeTip9));
		}
	}

	private bool CheckDecomposeMatDisplayChg(Action p1 = null, bool p2 = true)
	{
		if (m_curMode != ComposeUIMode.DeCompose)
		{
			if ((p1 != null) & p2)
			{
				p1();
			}
			return true;
		}
		if (GetSelectItemCount() >= 2)
		{
			MessageBox.Show(ConfigDataUtils._0024thb(StringTableId.StringTableId_ComposeTip10), p1, null);
			return false;
		}
		if ((p1 != null) & p2)
		{
			p1();
		}
		return true;
	}

	private int GetSelectItemCount()
	{
		int num = 0;
		foreach (KeyValuePair<BagItem, int> selectBagItem in m_selectBagItems)
		{
			num += selectBagItem.Value;
		}
		return num;
	}

	private void InitSelectBind()
	{
		m_selectRewardCtrl = GameObjectUtility.AddControllerToGameObject<ComposeSelectRewardUIController>(m_selectCardRewardStateCtrl.gameObject);
		m_selectRewardCtrl.ActionOnRewardPanelClose = OnRewardPanelClose;
		m_selectGetRewardCtrl = GameObjectUtility.AddControllerToGameObject<ComposeSelectGetRewardUIController>(m_selectCardGetStateCtrl.gameObject);
		m_selectGetRewardCtrl.ActionOnRewardPanelClose = OnRewardPanelClose;
		m_selectCardCtrl = GameObjectUtility.AddControllerToGameObject<ComposeSelectCardUIController>(m_selectCardPanel);
		m_selectCardCtrl.EventOnSelectSkip += OnSelectSkipCb;
		m_selectCardCtrl.EventOnSelectRecipe += OnSelectCardCb;
		m_selectCardCtrl.EventOnSelectCardReward += OnSelectCardRewardbtnCb;
		m_selectCardCtrl.EventOnOnSelectTipCb += OnSelectTipCb;
	}

	private void OnSelectCardCb(int p1)
	{
		if (EventOnSelectRecipe != null)
		{
			EventOnSelectRecipe(m_selectCardCtrl.m_selectRecipeType, m_selectCardCtrl.m_selectRecipeTimes);
		}
	}

	private void OnSelectCardRewardbtnCb(SelectRecipeType p1)
	{
		AudioPlayUtility.PlaySoundIndependently("UI_WangDing_ButtonClick_3");
		m_selectRewardCtrl.ShowView(p1);
	}

	private void OnSelectSkipCb()
	{
		if (EventOnSelectSkip != null)
		{
			EventOnSelectSkip();
		}
	}

	private void OnSelectTipCb(bool p1)
	{
		CommonUIStateController componentInChildren = m_selectTipBg.GetComponentInChildren<CommonUIStateController>();
		if ((bool)componentInChildren)
		{
			componentInChildren.SetToUIStateExtra(p1 ? "Show" : "Close", p2: false, p3: true, (bool flag) =>
			{
				m_selectTipBg.SetActiveSafely(p1);
			});
		}
	}

	private void OnRewardPanelClose()
	{
		if (ActionOnRewardClose != null)
		{
			ActionOnRewardClose();
		}
	}

	private void InitMatScrollViewRect()
	{
		PrefabControllerCreater.CreateAllControllers(GameObjectUtility.AddControllerToGameObject<ComposeRecipeItemUIController>(m_materialLstItem).gameObject);
		m_composeChooseButton.onClick.AddListener(OnComposeChooseCb);
		m_composeSortButton.onClick.AddListener(OnComposeSortCb);
		m_materialPool.GetPoolInfoByName("ReceiptItem").prefab = m_materialLstItem;
		m_materialPool.EventOnPoolObjectCreated += OnReceiptObjectCreated;
		m_materialPool.CreatePools();
		m_lianhuaSuccessCtrl = GameObjectUtility.AddControllerToGameObject<ComposeLianHuaMultiSuccessUIController>(m_composeSuccessStateCtrl.gameObject);
		m_lianhuaWeaponSuccessCtrl = GameObjectUtility.AddControllerToGameObject<ComposeLianHuaWeaponSuccessUIController>(m_composeWeaponSuccessStateCtrl.gameObject);
	}

	private void OnReceiptObjectCreated(string p1, GameObject p2)
	{
		ComposeRecipeItemUIController component = p2.GetComponent<ComposeRecipeItemUIController>();
		component.Init();
		component.RegisterItemClickEvent(OnRecipeItemClick);
		component.RegisterItemNeedFillEvent(OnRecipeItemNeedFil);
		m_recipeItemLst.Add(component);
	}

	private void ShowComposeLst(BagItem p1)
	{
		int num = 0;
		int totalCount = m_bagRecipeInfoCache.Count + m_bagRecipeInfoNoGetCache.Count;
		m_materialScrollRect.totalCount = totalCount;
		if (p1 != null && m_bagRecipeInfoCache.Count > 0)
		{
			for (int i = 0; i < m_bagRecipeInfoCache.Count; i++)
			{
				if (p1.m_itemId == m_bagRecipeInfoCache.get_Item(i).m_itemId)
				{
					num = i;
				}
			}
			int b = ((m_bagRecipeInfoCache.Count - 4 >= 0) ? (m_bagRecipeInfoCache.Count - 4) : 0);
			num = Mathf.Min(num, b);
		}
		m_materialScrollRect.RefillCells(num);
		AddWeaponAndReceiptRedPoint(m_curRecipeItem);
	}

	private void OnRecipeItemNeedFil(UIControllerBase p1)
	{
		ComposeRecipeItemUIController composeRecipeItemUIController = p1 as ComposeRecipeItemUIController;
		if (composeRecipeItemUIController == null)
		{
			return;
		}
		int itemIndex = composeRecipeItemUIController.ScrollItemCtrl.ItemIndex;
		if (itemIndex < m_bagRecipeInfoCache.Count + m_bagRecipeInfoNoGetCache.Count)
		{
			BagItem bagItem;
			if (itemIndex < m_bagRecipeInfoCache.Count)
			{
				composeRecipeItemUIController.ShowView(m_bagRecipeInfoCache.get_Item(itemIndex), m_displayType);
				bagItem = m_bagRecipeInfoCache.get_Item(itemIndex);
			}
			else
			{
				composeRecipeItemUIController.ShowView(m_bagRecipeInfoNoGetCache.get_Item(itemIndex - m_bagRecipeInfoCache.Count), m_displayType, p3: false);
				bagItem = m_bagRecipeInfoNoGetCache.get_Item(itemIndex - m_bagRecipeInfoCache.Count);
			}
			composeRecipeItemUIController.SetSelect(m_curRecipeItem == bagItem);
		}
	}

	public void ResetMatScrollViewToTop()
	{
		m_materialScrollRect.normalizedPosition = Vector2.one;
	}

	private void OnRecipeItemClick(UIControllerBase p1)
	{
		ComposeRecipeItemUIController composeRecipeItemUIController = p1 as ComposeRecipeItemUIController;
		if (composeRecipeItemUIController == null || composeRecipeItemUIController.BagItem == null || m_curRecipeItem == composeRecipeItemUIController.BagItem)
		{
			return;
		}
		foreach (ComposeRecipeItemUIController item in m_recipeItemLst)
		{
			item.SetSelect(p1: false);
		}
		composeRecipeItemUIController.SetSelect(p1: true);
		m_curRecipeItem = composeRecipeItemUIController.BagItem;
		m_itemChooseCount = 1;
		bool isInBag = composeRecipeItemUIController.IsInBag;
		int num = RecipeInfoNeedItemCount();
		if (!isInBag)
		{
			num = 0;
			if (EventOnUseItem != null)
			{
				EventOnUseItem(m_curRecipeItem.m_type, m_curRecipeItem.m_itemId, 1);
			}
			m_curRecipeItem = null;
		}
		if (num != 0)
		{
			LockUITask.ShowLockUI(LockUIType.GameLock);
			m_composeUIStateCtrl.SetToUIStateExtra(num.ToString(), p2: false, p3: true, (bool flag) =>
			{
				LockUITask.HideLockUI();
			});
		}
		ShowComposeInfo();
		UpdateBatchBtn();
		AddWeaponAndReceiptRedPoint(m_curRecipeItem);
	}

	private void AddWeaponAndReceiptRedPoint(BagItem p1)
	{
		if (p1 != null && m_displayType == ComposeDisplayType.Weapon)
		{
			int p2 = 0;
			ConfigDataWeaponGradeInfo weaponGradeInfoByItemId = CharacterUtil.GetWeaponGradeInfoByItemId(p1.m_itemId);
			if (weaponGradeInfoByItemId != null && m_playerContext.GamePlayer._0024kOD(weaponGradeInfoByItemId.CharId, out p2))
			{
				LocalUserConfig.Instance.AddComposeWeaponGradeId(weaponGradeInfoByItemId.ID);
			}
		}
	}

	public int RecipeInfoNeedItemCount()
	{
		int result = 0;
		if (m_curRecipeItem.m_type == ItemType.ItemType_WeaponRecipe)
		{
			ConfigDataWeaponGradeInfo weaponGradeInfoByItemId = CharacterUtil.GetWeaponGradeInfoByItemId(m_curRecipeItem.m_itemId);
			if (weaponGradeInfoByItemId != null)
			{
				result = weaponGradeInfoByItemId.NeedItems.Count;
			}
		}
		else if (m_displayType == ComposeDisplayType.Soul)
		{
			result = 1;
		}
		else
		{
			ConfigDataRecipeInfo configDataRecipeInfo = ConfigDataLoader.Instance.GetConfigDataRecipeInfo(m_curRecipeItem.m_itemId);
			if (configDataRecipeInfo != null)
			{
				result = configDataRecipeInfo.NeedItems.Count;
			}
		}
		return result;
	}

	public void HideBatchCounter()
	{
		m_lianHuaBatchCounterCtrl.SetActiveSafely(p2: false);
	}

	private void ShowComposeInfo()
	{
		UpdateLianhuCost(0);
		if (m_curRecipeItem == null)
		{
			m_uiModeChgStateCtrl.SetToUIStateExtra("ShowLianHua", p2: true);
			m_composeUIStateCtrl.SetActiveSafely(p2: false);
			m_composeCenterImgStateCtrl.SetActiveSafely(p2: false);
			m_smeltButtonUIStateCtrl.SetToUIStateExtra("Grey");
			UpdateLianHuaBatchCounter(null);
		}
		else if (m_curRecipeItem.m_type == ItemType.ItemType_WeaponRecipe)
		{
			ShowWeaponComposeInfo();
			UpdateLianHuaBatchCounter(null);
		}
		else if (m_displayType == ComposeDisplayType.Soul)
		{
			UpdateSoulCompsoeInfo();
			UpdateLianHuaBatchCounter(null);
		}
		else
		{
			List<ItemInfo> p = UpdateCommonComposeInfo(m_itemChooseCount, out var p2);
			m_itemChooseCount = UpdateLianHuaBatchCounter(p, m_itemChooseCount, p2);
		}
	}

	private List<ItemInfo> UpdateCommonComposeInfo(int p1, out bool p2)
	{
		ConfigDataRecipeInfo configDataRecipeInfo = ConfigDataLoader.Instance.GetConfigDataRecipeInfo(m_curRecipeItem.m_itemId);
		if (configDataRecipeInfo == null)
		{
			Debug.LogError("in ShowComposeInfo , error !");
			p2 = false;
			return null;
		}
		RepeatedField<ItemInfo> needItems = configDataRecipeInfo.NeedItems;
		UpdateComposeSlotItem(needItems, p1);
		int p3 = 0;
		bool flag = m_playerContext.GamePlayer.CanComposeItem(m_curRecipeItem.m_itemId, p1, out p3);
		BagItem recipeItemByItemId = ComposeUtils.GetRecipeItemByItemId(m_curRecipeItem.m_itemId);
		UpdateCenterItem(recipeItemByItemId, p1, flag, configDataRecipeInfo.NeedCurrencyCount, configDataRecipeInfo.NeedCurrencyType);
		m_smeltButtonUIStateCtrl.SetToUIStateExtra(flag ? "Normal" : "Grey");
		p2 = !configDataRecipeInfo.IsComsumed;
		return needItems;
	}

	private void OnCounterChange(int p1)
	{
		m_itemChooseCount = p1;
		UpdateCommonComposeInfo(p1, out var _);
	}

	private int UpdateLianHuaBatchCounter(List<ItemInfo> p1, int p2 = 1, bool p3 = true)
	{
		if (m_lianHuaBatchCounterCtrl == null)
		{
			return p2;
		}
		if (p1 == null || !p3 || m_curMode != ComposeUIMode.Compose)
		{
			m_lianHuaBatchCounterCtrl.SetActiveSafely(p2: false);
			return p2;
		}
		m_lianHuaBatchCounterCtrl.SetActiveSafely(p2: true);
		return m_lianHuaBatchCounterCtrl.UpdateCounter(p1, p2);
	}

	private void ShowWeaponComposeInfo()
	{
		ConfigDataWeaponGradeInfo weaponGradeInfoByItemId = CharacterUtil.GetWeaponGradeInfoByItemId(m_curRecipeItem.m_itemId);
		if (weaponGradeInfoByItemId == null)
		{
			m_smeltButtonUIStateCtrl.SetToUIStateExtra("Grey");
			return;
		}
		RepeatedField<ItemInfo> needItems = weaponGradeInfoByItemId.NeedItems;
		UpdateComposeSlotItem(needItems, m_itemChooseCount);
		int p = 0;
		bool flag = m_playerContext.GamePlayer._0024kOD(weaponGradeInfoByItemId.CharId, out p);
		ConfigDataCharacterBaseInfo configDataCharacterBaseInfo = ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(weaponGradeInfoByItemId.CharId);
		ConfigDataCharacterWeaponInfo configDataCharacterWeaponInfo = ConfigDataLoader.Instance.GetConfigDataCharacterWeaponInfo(configDataCharacterBaseInfo.WeaponId);
		int index = ((weaponGradeInfoByItemId.Grade + 1 <= configDataCharacterWeaponInfo.GradeMax) ? (weaponGradeInfoByItemId.Grade + 1) : configDataCharacterWeaponInfo.GradeMax);
		ConfigDataWeaponGradeInfo configDataWeaponGradeInfo = configDataCharacterWeaponInfo.GradeInfos.get_Item(index);
		UpdateWeaponCenterItem(m_curRecipeItem.m_itemId, configDataWeaponGradeInfo.Icon, flag);
		m_smeltButtonUIStateCtrl.SetToUIStateExtra(flag ? "Normal" : "Grey");
	}

	private void UpdateSoulCompsoeInfo()
	{
	}

	public void UpdateComposeSlotItem(List<ItemInfo> p1, int p2)
	{
		int childCount = m_composeUIStateCtrl.transform.childCount;
		for (int i = 0; i < childCount; i++)
		{
			GameObject p3 = m_composeUIStateCtrl.transform.GetChild(i).gameObject;
			if (i < p1.Count)
			{
				ItemInfo itemInfo = p1.get_Item(i);
				UpdateSingleSlotItem(p3, itemInfo.ItemId, itemInfo.ItemType, p2 * itemInfo.Count);
			}
			else
			{
				UpdateSingleSlotItem(p3, 0, ItemType.ItemType_Unknow, 0);
			}
		}
	}

	private void UpdateSingleSlotItem(GameObject p1, int p2, ItemType p3, int p4)
	{
		if (p1 == null)
		{
			Debug.LogError("in UpdateSingleSlotItem, UpdateSingleItem error! ");
			return;
		}
		Image component = p1.transform.Find("ItemImage").GetComponent<Image>();
		Text component2 = p1.transform.Find("ItemImage/CountText").GetComponent<Text>();
		Transform transform = p1.transform.Find("QualityImage");
		Button component3 = component.GetComponent<ButtonEx>();
		if ((bool)component3)
		{
			component3.onClick.RemoveAllListeners();
		}
		if (p2 != 0)
		{
			component3.onClick.AddListener(() =>
			{
				if (EventOnUseItem != null)
				{
					AudioPlayUtility.PlaySoundIndependently("UI_General_ButtonClick_3");
					EventOnUseItem(p3, p2, p4);
				}
			});
			UIUtility.SetItemIcon(component, p2, p3);
			component.SetActiveSafely(p2: true);
			if (transform != null)
			{
				UIUtility.SetItemRarityIcon(transform.GetComponent<Image>(), p2, p3);
			}
			int num = m_playerContext.GamePlayer._0024tud(p3, p2);
			string text = $"<color>{num}</color>/{p4}";
			if (p4 > num)
			{
				text = $"<color=#EC673EFF>{num}</color>/{p4}";
			}
			component2.text = text;
		}
		else
		{
			component.SetActiveSafely(p2: false);
		}
	}

	private void UpdateWeaponCenterItem(int p1, string p2, bool p3)
	{
		m_composeCenterImg.sprite = AssetUtility.GetSprite(p2);
		m_composeCenterImgGrey.sprite = AssetUtility.GetSprite(p2);
		m_composeCenterImgValueText.text = "";
		Button component = m_composeCenterImgStateCtrl.GetComponent<Button>();
		if ((bool)component)
		{
			component.onClick.RemoveAllListeners();
		}
		m_composeCenterImgValueImage.SetActiveSafely(p2: false);
		if (p3)
		{
			m_composeCenterImgStateCtrl.SetToUIStateExtra("Normal");
		}
		else
		{
			m_composeCenterImgStateCtrl.SetToUIStateExtra("Grey");
		}
		UpdateLianhuCost(0);
	}

	private void UpdateCenterItem(BagItem p1, int p2, bool p3, int p4, CurrencyType p5)
	{
		UIUtility.SetItemIcon(m_composeCenterImg, p1.m_itemId, p1.m_type);
		m_composeCenterImgGrey.sprite = m_composeCenterImg.sprite;
		m_composeCenterImgValueText.text = p2.ToString();
		m_composeCenterImgValueImage.SetActiveSafely(p2: false);
		Button btn = m_composeCenterImgStateCtrl.GetComponent<Button>();
		if ((bool)btn)
		{
			int itemShowId = p1.m_itemId;
			ItemType itemType = p1.m_type;
			btn.onClick.RemoveAllListeners();
			btn.onClick.AddListener(() =>
			{
				CommonItemIconUIController.ShowDefaultItemClickDesc(itemType, itemShowId, btn.gameObject);
			});
		}
		if (p3)
		{
			m_composeCenterImgStateCtrl.SetToUIStateExtra("Normal");
		}
		else
		{
			m_composeCenterImgStateCtrl.SetToUIStateExtra("Grey");
		}
		int p6 = p2 * p4;
		UpdateLianhuCost(p6, p5);
	}

	private void UpdateLianhuCost(int p1, CurrencyType p2 = CurrencyType.CurrencyType_Gold)
	{
		m_lianHuaCostGroup.SetActiveSafely(p1 > 0);
		string text = UIUtility.AddColorTag(p1.ToString(), Color.white);
		if (!GameStaticVar.gamePlayer._0024RkD(p2, p1))
		{
			text = UIUtility.AddColorTag(p1.ToString(), UIUtility.ColorYellow);
		}
		m_lianHuaCostText.text = text;
		UIUtility.SetCurrencyImg(m_lianHuaCosIamge, p2);
	}

	public void ShowComposeSuccess(List<BagItem> p1)
	{
		m_lianhuaSuccessCtrl.ShowComposeSuccess(p1);
	}

	public void ShowWeaponSuccess(int p1)
	{
		StaticActor staticActor = m_playerContext.GamePlayer._0024snD(p1) as StaticActor;
		if (staticActor != null)
		{
			m_lianhuaSuccessCtrl.ShowWeaponSuccess(staticActor, () =>
			{
				m_lianhuaWeaponSuccessCtrl.ShowWeaponSuccess(staticActor);
			});
		}
	}

	private void OnComposeChooseCb()
	{
	}

	private void OnComposeSortCb()
	{
		if (EventOnShowEnchantSort != null)
		{
			EventOnShowEnchantSort();
		}
	}

	public void UpdateRedPoint()
	{
		ComposeUtils.UpdateRedPoint();
		m_selectCardRedPointCmp._0024nPb();
		m_composeToggleRedpointCmp._0024nPb();
		m_soulToggleRedPointCmp._0024nPb();
		m_enchantToggleRedPointCmp._0024nPb();
		m_soecialToggleRedPointCmp._0024nPb();
	}

	private void OnShowItemToggleCb(bool p1, ComposeDisplayType p2)
	{
		if (p1 && m_displayType != p2)
		{
			ResetScrollViewToTop();
			if (EventOnItemDisPlay != null)
			{
				EventOnItemDisPlay(p2);
			}
		}
	}

	private void SetToggleMode(ComposeUIMode p1)
	{
		if (EventOnShowPanel != null)
		{
			EventOnShowPanel(p1);
		}
	}

	private void OnSelectCardToggleCb(bool p1)
	{
		if (p1 && m_curMode != ComposeUIMode.SelectCard)
		{
			SetToggleMode(ComposeUIMode.SelectCard);
		}
	}

	private void OnComposeToggleCb(bool p1)
	{
		if (p1 && m_curMode != ComposeUIMode.Compose)
		{
			SetToggleMode(ComposeUIMode.Compose);
		}
	}

	private void OnDeComposeToggleCb(bool p1)
	{
		if (p1 && m_curMode != ComposeUIMode.DeCompose)
		{
			SetToggleMode(ComposeUIMode.DeCompose);
		}
	}

	private void OnCloseCb()
	{
		CheckDecomposeMatDisplayChg(EventOnClose);
	}

	private void OnSmeltCb()
	{
		if (m_curRecipeItem == null)
		{
			return;
		}
		if (m_curRecipeItem.m_type == ItemType.ItemType_WeaponRecipe)
		{
			ConfigDataWeaponGradeInfo weaponGradeInfoByItemId = CharacterUtil.GetWeaponGradeInfoByItemId(m_curRecipeItem.m_itemId);
			if (EventOnWeaponGradeUp != null && weaponGradeInfoByItemId != null)
			{
				EventOnWeaponGradeUp(weaponGradeInfoByItemId);
			}
		}
		else if (m_displayType == ComposeDisplayType.Soul)
		{
			if (EventOnComposeSoul != null)
			{
				EventOnComposeSoul(m_curRecipeItem);
			}
		}
		else if (m_displayType == ComposeDisplayType.Enchant)
		{
			OnSmeltEnchant();
		}
		else if (EventOnCompose != null)
		{
			EventOnCompose(m_curRecipeItem.m_itemId, m_itemChooseCount);
		}
	}

	private void OnSmeltEnchant()
	{
		int p = 0;
		m_playerContext.GamePlayer.CanComposeItem(m_curRecipeItem.m_itemId, m_itemChooseCount, out p);
		switch (p)
		{
		case 2007:
		case 2008:
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_HeavenDustNotEnough);
			break;
		case 3018:
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ScrollInFull);
			break;
		default:
			CommonUtility.ShowErrorCodeStringInfo(p);
			break;
		case 0:
		{
			if (UIUtility.GetItemRarity(m_curRecipeItem.m_itemId, m_curRecipeItem.m_type) < Rarity.Rarity_SSR)
			{
				if (EventOnCompose != null)
				{
					EventOnCompose(m_curRecipeItem.m_itemId, m_itemChooseCount);
				}
				break;
			}
			string text = "";
			ConfigDataRecipeInfo configDataRecipeInfo = ConfigDataLoader.Instance.GetConfigDataRecipeInfo(m_curRecipeItem.m_itemId);
			if (configDataRecipeInfo == null)
			{
				Debug.LogError("in ShowComposeInfo , error !");
				break;
			}
			RepeatedField<ItemInfo> needItems = configDataRecipeInfo.NeedItems;
			for (int i = 0; i < needItems.Count; i++)
			{
				string itemName = UIUtility.GetItemName(needItems.get_Item(i).ItemId, needItems.get_Item(i).ItemType);
				string text2 = $"\\n{itemName}*[{needItems.get_Item(i).Count * m_itemChooseCount}]";
				text += text2;
			}
			string arg = $"{UIUtility.GetItemName(m_curRecipeItem.m_itemId, m_curRecipeItem.m_type)}*[{m_itemChooseCount}]";
			MessageBox.Show(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_ComposeEnchantTip1), text, arg), () =>
			{
				if (EventOnCompose != null)
				{
					EventOnCompose(m_curRecipeItem.m_itemId, m_itemChooseCount);
				}
			}, null, ConfigDataUtils._0024thb(StringTableId.StringTableId_ComposeEnchantTip2), "");
			break;
		}
		}
	}

	private void EventOnRongLianConfirmAction()
	{
		DecomposeOnConfirm();
	}

	private void OnDecomposeCb()
	{
		if (m_selectBagItems.Count <= 0)
		{
			return;
		}
		bool flag = false;
		if (m_displayType == ComposeDisplayType.EnchantmentScroll)
		{
			foreach (KeyValuePair<BagItem, int> selectBagItem in m_selectBagItems)
			{
				if (selectBagItem.Key.ItemConfig.Rarity == Rarity.Rarity_SSR)
				{
					flag = true;
				}
			}
		}
		if (flag)
		{
			m_rongLianConfirmCtrl.ShowView(m_selectBagItems);
		}
		else
		{
			DecomposeOnConfirm();
		}
	}

	private void DecomposeOnConfirm()
	{
		List<BagItem> list = new List<BagItem>();
		CalDeComposeItems(list);
		if (EventOnDecompose != null)
		{
			EventOnDecompose(list);
		}
	}

	private void CalDeComposeItems(List<BagItem> p1)
	{
		List<BagItem> list = new List<BagItem>(m_selectBagItems.Keys);
		for (int i = 0; i < list.Count; i++)
		{
			int count = m_selectBagItems.get_Item(list.get_Item(i));
			BagItem bagItem = list.get_Item(i)._0024fid();
			bagItem.m_count = count;
			p1.Add(bagItem);
		}
	}

	private bool IsShowLiaHuaConfirm()
	{
		if (m_selectBagItems.Count <= 0)
		{
			return false;
		}
		if (m_displayType != ComposeDisplayType.EnchantmentScroll)
		{
			return false;
		}
		foreach (KeyValuePair<BagItem, int> selectBagItem in m_selectBagItems)
		{
			if (selectBagItem.Key.ItemConfig.Rarity == Rarity.Rarity_SSR)
			{
				return true;
			}
		}
		return false;
	}

	private void DecomposeOnAddItem(BagItem p1, int p2)
	{
		if (p1 == null || p2 <= 0)
		{
			return;
		}
		if (m_curMode == ComposeUIMode.DeCompose)
		{
			if (!p1.IsLocked)
			{
				m_selectBagItems.set_Item(p1, p2);
				UpdateComposeUIBySelectChg();
			}
		}
		else if (m_curMode == ComposeUIMode.Compose)
		{
			m_itemChooseCount = p2;
			ShowComposeInfo();
			UpdateBatchBtn();
		}
	}

	private void DecomposeCloseUseItem(BagItem p1)
	{
		if (p1 != null && m_curMode == ComposeUIMode.DeCompose)
		{
			m_selectBagItems.Remove(p1);
			CommonItemIconUIController commonItemIconUIController = m_itemCtrlList.Find((CommonItemIconUIController commonItemIconUIController2) => commonItemIconUIController2.BagItem == p1);
			if (commonItemIconUIController != null)
			{
				commonItemIconUIController.ShowCheckFrame(p1: false);
			}
			UpdateComposeUIBySelectChg();
		}
	}

	private void DecomposeCloseLockItem(BagItem p1)
	{
		if (EventOnLockItem != null)
		{
			EventOnLockItem(p1);
		}
	}
}
