using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.TaskNs;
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

public sealed class CharacterEquipForgeUIController : UIControllerBase
{
	private CharacterEquipEnhantSortUIController m_enhantSortUICtrl;

	public Action<bool> EventOnSwitchChar;

	public Action<int> EventRecommendBtClick;

	public Action<int> EventSuitBtClick;

	public CharacterEquipInfo m_equipInfo;

	public IStaticActor m_staticActor;

	private CharacterEquipForgeUITask.ForgePanelMode m_curMode;

	public List<CharacterEquipmentForgeItemUIController> m_equipList = new List<CharacterEquipmentForgeItemUIController>();

	public CharacterEquipmentItemUIController m_equiptIemCtrlCur;

	public CharacterEquipmentItemUIController m_equiptIemCtrlNext;

	public GameObjectPool<EquipmentAddPropItemUIController> m_propAddItemPool;

	public List<CommonItemIconUIController> m_itemlst = new List<CommonItemIconUIController>();

	public GameObjectPool<CharacterEquipmentSuitItemUiController> m_suitIetmPool = new GameObjectPool<CharacterEquipmentSuitItemUiController>();

	public BagItem m_curBagItem;

	public CommonItemIconUIController m_curResonanceCtrl;

	public GameObjectPoolIns m_pointImagePool = new GameObjectPoolIns();

	public List<BagItem> m_enchantItems = new List<BagItem>();

	public List<BagItem> m_enchantItemsafterfilter = new List<BagItem>();

	public List<EnchantScrollTipController> m_itemTipCtrlList = new List<EnchantScrollTipController>();

	public EnchantingDescUIController m_enchantingDescUICtrl;

	public CharacterEquipmentForgeItemUIController m_curSelectItemCtrl;

	public EnchantUICtrl m_EnchantUICtrl;

	public string m_TipItemPool = "TipItem";

	private CharacterDetailDataType m_charDataType;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButtonEx;

	[AutoBind("./ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_ExplainButton;

	[AutoBind("./RefineSucceedPanel", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_upgradeStateController;

	[AutoBind("./RefineSucceedPanel/ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemRefineRes;

	[AutoBind("./RefineSucceedPanel/ItemDummy/NameGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_itemRefineResTxt;

	[AutoBind("./RefineSucceedPanel/ClickButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_upgradeSuccessBackBtn;

	[AutoBind("./EnchantmentSucceedPanel", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_enchantUIStateController;

	[AutoBind("./EnchantmentSucceedPanel/ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemEnchantmenteRes;

	[AutoBind("./EnchantmentSucceedPanel/ClickButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_enchantSuccessBackBtn;

	[AutoBind("./Margin/DetailPanel/ToggleGroup/EnchantmentToggle", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleEx m_enchanteUToggle;

	[AutoBind("./Margin/DetailPanel/ToggleGroup/RefineToggle", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleEx m_refineToggle;

	[AutoBind("./Margin/DetailPanel/ToggleGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_toggleGroup;

	[AutoBind("./Margin/DetailPanel/ToggleBGGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_toggleBGGroup;

	[AutoBind("./Margin/DetailPanel/RefinePanel/ConsumePanel/ConditionText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_conditionValueText;

	[AutoBind("./Margin/DetailPanel/RefinePanel/ConsumePanel/CostGroup", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnCostValue;

	[AutoBind("./Margin/DetailPanel/RefinePanel/ConsumePanel/CostGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_costValueText;

	[AutoBind("./Margin/DetailPanel/RefinePanel/ConsumePanel/CostGroup/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_costImage;

	[AutoBind("./Margin/DetailPanel/RefinePanel/ConsumePanel/RefineButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_upgradeButton;

	[AutoBind("./Margin/DetailPanel/RefinePanel/ConsumePanel/RefineButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_upgradeUIState;

	[AutoBind("./Margin/DetailPanel/RefinePanel/ConsumePanel/ItemValueText4", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_itemValueText4;

	[AutoBind("./Margin/DetailPanel/RefinePanel/ConsumePanel/ItemValueText3", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_itemValueText3;

	[AutoBind("./Margin/DetailPanel/RefinePanel/ConsumePanel/ItemValueText2", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_itemValueText2;

	[AutoBind("./Margin/DetailPanel/RefinePanel/ConsumePanel/ItemValueText1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_itemValueText1;

	[AutoBind("./Margin/DetailPanel/RefinePanel/ConsumePanel/ItemDummy4", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy4;

	[AutoBind("./Margin/DetailPanel/RefinePanel/ConsumePanel/ItemDummy3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy3;

	[AutoBind("./Margin/DetailPanel/RefinePanel/ConsumePanel/ItemDummy2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy2;

	[AutoBind("./Margin/DetailPanel/RefinePanel/ConsumePanel/ItemDummy1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy1;

	[AutoBind("./Margin/DetailPanel/RefinePanel/RefinResultPanel/PropertyGroup/Hp", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_propItemObj;

	[AutoBind("./Margin/DetailPanel/RefinePanel/RefinResultPanel/PropertyGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_propGroup;

	[AutoBind("./Margin/DetailPanel/RefinePanel/EquipPanel", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_equiptObj;

	[AutoBind("./Margin/DetailPanel/RefinePanel/EquipPanel/ArrowImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_arrowImage;

	[AutoBind("./Margin/DetailPanel/RefinePanel/EquipPanel/ItemDummy2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy2Obj;

	[AutoBind("./Margin/DetailPanel/RefinePanel/EquipPanel/ItemDummy1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy1Obj;

	[AutoBind("./Margin/DetailPanel/RefinePanel/EquipPanel/ItemDummy1/QualityGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_itemQuality1;

	[AutoBind("./Margin/DetailPanel/RefinePanel/EquipPanel/ItemDummy2/QualityGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_itemQuality2;

	[AutoBind("./Margin/DetailPanel/RefinePanel/RefinResultPanel/NameGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nextEquiptNameText;

	[AutoBind("./Margin/DetailPanel/RefinePanel/RefinResultPanel/NameGroup/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgNextTypeIcon;

	[AutoBind("./Margin/DetailPanel/RefinePanel", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_refineStateCtrl;

	[AutoBind("./Margin/ListPanel/EquipPanel/SuitEffectGroup/InfoScrollView/Viewport/EffectInfoGroup/EffectInfo/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_suitDescText;

	[AutoBind("./Margin/ListPanel/EquipPanel/SuitEffectGroup/InfoScrollView/Viewport/EffectInfoGroup/EffectInfo", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_suitDescItem;

	[AutoBind("./Margin/ListPanel/EquipPanel/SuitEffectGroup/InfoScrollView/Viewport/EffectInfoGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_suitGroup;

	[AutoBind("./Margin/ListPanel/EquipPanel/SuitEffectGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_suitTipText;

	[AutoBind("./Margin/ListPanel/EquipPanel/SuitEffectGroup/QualityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_qualityImg;

	[AutoBind("./Margin/ListPanel/EquipPanel/EquipGroup/Jewelry", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_jewelryObj;

	[AutoBind("./Margin/ListPanel/EquipPanel/EquipGroup/Belt", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_beltGameObject;

	[AutoBind("./Margin/ListPanel/EquipPanel/EquipGroup/Armour", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_armourObj;

	[AutoBind("./Margin/ListPanel/EquipPanel/EquipGroup/Helmet", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_helmetObj;

	[AutoBind("./Margin/ListPanel/EquipPanel/EquipGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_equiptGroup;

	[AutoBind("./Margin", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_marginObj;

	[AutoBind("./Margin/DetailPanel/OneClickUpGradeButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_oneClickUpGradeButton;

	[AutoBind("./Margin/DetailPanel/EnchantmentInfo", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_enchantPanelDummy;

	[AutoBind("./Margin/DetailPanel/CharGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtChrName;

	[AutoBind("./Margin/DetailPanel/CharGroup/NameText/QualityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_qualityImgChr;

	[AutoBind("./Margin/DetailPanel/CharGroup/CharImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgChr;

	[AutoBind("./Margin/DetailPanel/CharGroup/LeftButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnLeft;

	[AutoBind("./Margin/DetailPanel/CharGroup/RightButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnRight;

	[AutoBind("./Margin/ListPanel/ItemList/ItemListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public LoopVerticalScrollRect m_enchantLstRect;

	[AutoBind("./Margin/ListPanel/ItemList/ItemListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_enchantItemPool;

	[AutoBind("./Margin/ListPanel/ItemList/ItemListScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_enchantLstContent;

	[AutoBind("./Margin/ListPanel/ItemList/ItemListScrollView/Viewport/Content/ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goTipObj;

	[AutoBind("./Margin/ListPanel/ItemList/ItemListScrollView/Viewport/PointList", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_enchantPointContent;

	[AutoBind("./Margin/ListPanel/ItemList/ItemListScrollView/ItemRoot/PiontImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_enchantPointImage;

	[AutoBind("./Margin/ListPanel/ItemList/ItemListScrollView/EmptyDesc", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_enchantLstEmptyText;

	[AutoBind("./Margin/ListPanel/ItemList/SortButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_enchantSortButton;

	[AutoBind("./SortList", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_enchantSortListPanel;

	[AutoBind("./SortList", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_enchantSortListState;

	[AutoBind("./Margin/ListPanel/EquipPanel/EnchantingDescDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_enchantingDescDummy;

	[AutoBind("./Margin/DetailPanel/RecommandButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_enchantmentSetButton;

	private ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public event Action EventOnClose;

	public event Action<int, CharacterEquipType> EventOnUpgrade;

	public event Action<int, CharacterEquipType, long, bool> EventOnEnchante;

	public event Action<CharacterEquipForgeUITask.ForgePanelMode> EventOnPanelModeChg;

	public event Action<CharacterEquipInfo> EventOnEquiptChg;

	public event Action<ItemType, int, int> EventOnGetPath;

	public UIProcess CreateShowPanelState()
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, "Show", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void InitUI(bool _1, CharacterDetailDataType _1)
	{
		m_enchantSortListPanel.SetActiveSafely(_1: false);
		m_btnLeft.SetActiveSafely(_1);
		m_btnRight.SetActiveSafely(_1);
		m_charDataType = _1;
		m_toggleGroup.SetActiveSafely(_1 == CharacterDetailDataType.Normal);
		m_toggleBGGroup.SetActiveSafely(_1 == CharacterDetailDataType.Normal);
		m_enchantmentSetButton.SetActiveSafely(_1 == CharacterDetailDataType.Normal);
	}

	public void ShowView(IStaticActor _1, CharacterEquipInfo _1, CharacterEquipForgeUITask.ForgePanelMode _1, bool _1 = false)
	{
		m_staticActor = _1;
		m_equipInfo = _1;
		_ = m_curMode;
		m_curMode = _1;
		m_enhantSortUICtrl.ResetToggleState();
		m_curResonanceCtrl = null;
		if (!_1)
		{
			m_curBagItem = null;
		}
		if (m_enchantingDescUICtrl != null)
		{
			m_enchantingDescUICtrl.Close();
		}
		m_refineStateCtrl.SetActiveSafely(_1: false);
		m_enchantPanelDummy.SetActiveSafely(_1: false);
		UpdateCharacterShow();
		UpdateOneClick();
		if (m_curMode == CharacterEquipForgeUITask.ForgePanelMode.Upgrade)
		{
			m_refineToggle.isOn = true;
			UpdateEquiptList();
			UpdateCurEquiptUpgradeInfo();
		}
		else
		{
			m_enchanteUToggle.isOn = true;
			m_EnchantUICtrl.Show(m_staticActor, _1);
			UpdateEnchantScrollList(!_1);
			m_EnchantUICtrl.ShowNext(m_curBagItem);
		}
	}

	public void ShowViewAftEnchant(IStaticActor _1, CharacterEquipForgeUITask.ForgePanelMode _1)
	{
		m_staticActor = _1;
		m_curBagItem = null;
		m_EnchantUICtrl.Show(m_staticActor);
		m_EnchantUICtrl.ShowNext(m_curBagItem);
		UpdateEnchantScrollList();
		UpdateOneClick();
	}

	public void ShowUpgradeSuccess()
	{
		CharacterEquipmentItemUIController characterEquipmentItemUIController = m_itemRefineRes.GetComponentInChildren<CharacterEquipmentItemUIController>();
		if (characterEquipmentItemUIController == null)
		{
			GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_equiptItemResPath));
			PrefabControllerCreater.CreateAllControllers(gameObject);
			gameObject.transform.SetParent(m_itemRefineRes.transform, worldPositionStays: false);
			characterEquipmentItemUIController = gameObject.GetComponent<CharacterEquipmentItemUIController>();
			if (characterEquipmentItemUIController == null)
			{
				characterEquipmentItemUIController = GameObjectUtility.AddControllerToGameObject<CharacterEquipmentItemUIController>(gameObject);
			}
		}
		ConfigDataCharacterEquipRarityInfo confEquipRarityInfo = CharacterUtil.GetConfEquipRarityInfo(m_equipInfo);
		if (confEquipRarityInfo != null)
		{
			m_equipInfo._0024ogb(out var );
			int curSectionByRaraty = CharacterUtil.GetCurSectionByRaraty(m_equipInfo);
			characterEquipmentItemUIController.ShowInfo(confEquipRarityInfo, , curSectionByRaraty);
			m_itemRefineResTxt.text = ConfigDataUtils._0024kGb(confEquipRarityInfo.NameStrKey);
		}
		m_upgradeStateController.SetToUIStateExtra("Show");
	}

	public void ShowEnhanteSuccess()
	{
		m_enchantUIStateController.SetToUIStateExtra("Show");
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_backButtonEx.onClick.AddListener(OnBackButtonCb);
		m_upgradeButton.onClick.AddListener(OnUpgradeCb);
		m_refineToggle.onValueChanged.AddListener(OnUpgradeToggleValueChanged);
		m_enchanteUToggle.onValueChanged.AddListener(OnEnchanteToggleValueChanged);
		m_enchanteUToggle.OnClickBefore = OnEnchantBefore;
		m_upgradeSuccessBackBtn.onClick.AddListener(OnUpgradeSuccessBackBtn);
		m_enchantSuccessBackBtn.onClick.AddListener(OnEnchantSuccessBackBtn);
		m_EnchantUICtrl = GameObjectUtility.AddControllerToGameObject<EnchantUICtrl>(m_enchantPanelDummy);
		m_EnchantUICtrl.OnEnchantAction = OnEnchantBtnCb;
		m_EnchantUICtrl.OnUnLoadAction = OnUnLoadCb;
		m_EnchantUICtrl.OnChangeEquip = OnChangeEquip;
		m_EnchantUICtrl.OnRecommendBtClick = OnRecommendBtClick;
		m_EnchantUICtrl.OnSuitBtClick = OnSuitBtClick;
		GameObject asset = AssetUtility.GetAsset<GameObject>(ConstDefine.m_equiptItemResPath);
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(asset);
		PrefabControllerCreater.CreateAllControllers(gameObject);
		gameObject.transform.SetParent(m_itemDummy1Obj.transform, worldPositionStays: false);
		gameObject.transform.SetAsFirstSibling();
		m_equiptIemCtrlCur = gameObject.GetComponent<CharacterEquipmentItemUIController>();
		if (m_equiptIemCtrlCur == null)
		{
			m_equiptIemCtrlCur = GameObjectUtility.AddControllerToGameObject<CharacterEquipmentItemUIController>(gameObject);
		}
		GameObject gameObject2 = GameObjectInstanteUtil.Instantiate(asset);
		PrefabControllerCreater.CreateAllControllers(gameObject2);
		gameObject2.transform.SetParent(m_itemDummy2Obj.transform, worldPositionStays: false);
		gameObject2.transform.SetAsFirstSibling();
		m_equiptIemCtrlNext = gameObject2.GetComponent<CharacterEquipmentItemUIController>();
		if (m_equiptIemCtrlNext == null)
		{
			m_equiptIemCtrlNext = GameObjectUtility.AddControllerToGameObject<CharacterEquipmentItemUIController>(gameObject2);
		}
		m_propAddItemPool = new GameObjectPool<EquipmentAddPropItemUIController>();
		m_propAddItemPool.Setup(m_propItemObj, m_propGroup);
		InitCostItems();
		OnEnchanteBindComplete();
		m_suitIetmPool.Setup(m_suitDescItem, m_suitGroup);
		m_btnCostValue.AddClickListener(OnGetGold);
		m_btnLeft.onClick.AddListener(OnCharLeft);
		m_btnRight.onClick.AddListener(OnCharRight);
	}

	private void InitCostItems()
	{
		GameObject[] array = new GameObject[4] { m_itemDummy1, m_itemDummy2, m_itemDummy3, m_itemDummy4 };
		GameObject asset = AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath);
		for (int i = 0; i < array.Length; i++)
		{
			GameObject gameObject = GameObjectInstanteUtil.Instantiate(asset);
			PrefabControllerCreater.CreateAllControllers(gameObject);
			gameObject.transform.SetParent(array[i].transform, worldPositionStays: false);
			CommonItemIconUIController component = gameObject.GetComponent<CommonItemIconUIController>();
			component.Init();
			component.RegisterItemClickEvent(OnMaterialItemClick);
			m_itemlst.Add(component);
		}
	}

	public void UpdateCharacterShow()
	{
		IStaticActor staticActor = CustomizedCharacterUIUtility.GetStaticActor(m_charDataType, m_staticActor._0024QeC());
		m_txtChrName.text = ConfigDataUtils._0024kGb(staticActor._0024mGd().NameStrKey);
		UIUtility.SetRareImg(m_qualityImgChr, staticActor._0024IbC(), staticActor._0024QeC());
		m_imgChr.sprite = AssetUtility.GetAsset<Sprite>(staticActor._0024mGd().GetCharacterHeadIconPath(staticActor._0024ReC()));
	}

	public void UpdateEquiptList()
	{
		_ = m_equiptGroup.transform.childCount;
		int num = 0;
		GameObject[] array = new GameObject[4] { m_helmetObj, m_armourObj, m_beltGameObject, m_jewelryObj };
		foreach (CharacterEquipInfo item in m_staticActor._0024Bhd())
		{
			GameObject gameObject = array[num];
			CharacterEquipmentForgeItemUIController characterEquipmentForgeItemUIController = null;
			CharacterEquipInfo characterEquipInfo = item;
			if (num < m_equipList.Count)
			{
				characterEquipmentForgeItemUIController = m_equipList.get_Item(num);
			}
			else
			{
				characterEquipmentForgeItemUIController = GameObjectUtility.AddControllerToGameObject<CharacterEquipmentForgeItemUIController>(gameObject.gameObject);
				m_equipList.Add(characterEquipmentForgeItemUIController);
				characterEquipmentForgeItemUIController.EventEquiptItemClick += EquiptListItemCb;
				characterEquipmentForgeItemUIController.EventeEchantingCb += EquiptEchantingCb;
			}
			num++;
			characterEquipmentForgeItemUIController.Initialize(characterEquipInfo, m_staticActor._0024QeC());
			characterEquipmentForgeItemUIController.ShowFrame(characterEquipmentForgeItemUIController.EquipInfo == m_equipInfo);
			if (characterEquipmentForgeItemUIController.EquipInfo == m_equipInfo)
			{
				m_curSelectItemCtrl = characterEquipmentForgeItemUIController;
			}
		}
		UpdateSuitInfo();
	}

	private void UpdateSuitInfo()
	{
		m_suitTipText.text = "";
		m_suitTipText.SetActiveSafely(_1: false);
		m_qualityImg.SetActiveSafely(_1: false);
		int charId = m_equipInfo.CharId;
		StaticActor staticActor = CustomizedCharacterUIUtility.GetStaticActor(m_charDataType, charId) as StaticActor;
		ConfigDataCharacterEquipSuitInfo characterSuitInfo = CharacterUtil.GetCharacterSuitInfo(staticActor);
		if (characterSuitInfo != null)
		{
			if (characterSuitInfo.Section >= 9)
			{
				UIUtility.SetRareImg(m_qualityImg, Rarity.Rarity_SSR, staticActor?._0024QeC() ?? 0);
			}
			else if (characterSuitInfo.Section >= 6)
			{
				UIUtility.SetRareImg(m_qualityImg, Rarity.Rarity_SR);
			}
			else
			{
				UIUtility.SetRareImg(m_qualityImg, Rarity.Rarity_R);
			}
		}
		m_suitIetmPool.Deactive();
		ConfigDataCharacterBaseInfo configDataCharacterBaseInfo = ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(charId);
		if (configDataCharacterBaseInfo != null)
		{
			foreach (int equipSuitId in configDataCharacterBaseInfo.EquipSuitIds)
			{
				m_suitIetmPool.Allocate(out var _).Initialize(CustomizedCharacterUIUtility.GetStaticActor(m_charDataType, charId) as StaticActor, equipSuitId);
			}
		}
		m_suitDescItem.SetActiveSafely(_1: false);
	}

	public void UpdateCurEquiptUpgradeInfo()
	{
		ConfigDataCharacterEquipRarityInfo confEquipRarityInfo = CharacterUtil.GetConfEquipRarityInfo(m_equipInfo);
		if (confEquipRarityInfo != null)
		{
			m_equipInfo._0024ogb(out var );
			int curSectionByRaraty = CharacterUtil.GetCurSectionByRaraty(m_equipInfo);
			m_equiptIemCtrlCur.ShowInfo(confEquipRarityInfo, , curSectionByRaraty);
			m_itemQuality1.SetActiveSafely(_1: false);
		}
		else
		{
			m_itemQuality1.SetActiveSafely(_1: false);
		}
		ConfigDataCharacterEquipEnhanceInfo confEquipEnhanceInfo = CharacterUtil.GetConfEquipEnhanceInfo(m_equipInfo);
		m_propAddItemPool.Deactive();
		ConfigDataCharacterEquipEnhanceInfo confEquipEnhanceInfoByIdAndType = CharacterUtil.GetConfEquipEnhanceInfoByIdAndType(m_equipInfo.CharId, m_equipInfo.EquipType, m_equipInfo.Section + 1);
		ConfigDataCharacterEquipRarityInfo confEquipRarityInfoByIdAndType = CharacterUtil.GetConfEquipRarityInfoByIdAndType(m_equipInfo.CharId, m_equipInfo.EquipType, m_equipInfo.Section + 1);
		if (confEquipEnhanceInfoByIdAndType != null && confEquipRarityInfoByIdAndType != null)
		{
			RepeatedField<CommonPropertyInfo> properties = confEquipEnhanceInfoByIdAndType.Properties;
			RepeatedField<CommonPropertyInfo> properties2 = confEquipEnhanceInfo.Properties;
			for (int i = 0; i < properties.Count; i++)
			{
				CommonPropertyInfo commonPropertyInfo = properties.get_Item(i);
				int num = 0;
				if (i <= properties2.Count)
				{
					num = properties2.get_Item(i).Value;
				}
				EquipmentAddPropItemUIController equipmentAddPropItemUIController = m_propAddItemPool.Allocate(out var _);
				if (equipmentAddPropItemUIController != null)
				{
					equipmentAddPropItemUIController.ShowProp(commonPropertyInfo.Id, num, commonPropertyInfo.Value);
				}
			}
		}
		else
		{
			RepeatedField<CommonPropertyInfo> properties3 = confEquipEnhanceInfo.Properties;
			for (int j = 0; j < properties3.Count; j++)
			{
				CommonPropertyInfo commonPropertyInfo2 = properties3.get_Item(j);
				EquipmentAddPropItemUIController equipmentAddPropItemUIController2 = m_propAddItemPool.Allocate(out var _);
				if (equipmentAddPropItemUIController2 != null)
				{
					equipmentAddPropItemUIController2.ShowProp(commonPropertyInfo2.Id, commonPropertyInfo2.Value, 0);
				}
			}
		}
		m_propItemObj.SetActiveSafely(_1: false);
		if (confEquipRarityInfoByIdAndType != null)
		{
			m_itemDummy2Obj.SetActiveSafely(_1: true);
			int curMaxSection = CharacterUtil.GetCurMaxSection(m_equipInfo.CharId, m_equipInfo.EquipType, m_equipInfo.Section + 1);
			int curSection = CharacterUtil.GetCurSection(m_equipInfo.CharId, m_equipInfo.EquipType, m_equipInfo.Section + 1);
			m_equiptIemCtrlNext.ShowInfo(confEquipRarityInfoByIdAndType, curSection, curMaxSection);
			m_nextEquiptNameText.text = ConfigDataUtils._0024kGb(confEquipRarityInfoByIdAndType.NameStrKey);
			if (m_curSelectItemCtrl != null)
			{
				m_imgNextTypeIcon.sprite = m_curSelectItemCtrl.m_imgType.sprite;
			}
			m_refineStateCtrl.SetToUIStateExtra("Normal");
			m_itemQuality2.SetActiveSafely(_1: false);
		}
		else
		{
			m_itemQuality2.SetActiveSafely(_1: false);
			m_refineStateCtrl.SetToUIStateExtra("Full");
			m_nextEquiptNameText.text = "";
			m_itemDummy2Obj.SetActiveSafely(_1: false);
			m_nextEquiptNameText.text = ConfigDataUtils._0024kGb(confEquipRarityInfo.NameStrKey);
			if (m_curSelectItemCtrl != null)
			{
				m_imgNextTypeIcon.sprite = m_curSelectItemCtrl.m_imgType.sprite;
			}
		}
		UpdateUpgradeItemsCost(confEquipRarityInfoByIdAndType == null);
	}

	private void UpdateUpgradeItemsCost(bool _1)
	{
		ConfigDataCharacterEquipEnhanceInfo confEquipEnhanceInfo = CharacterUtil.GetConfEquipEnhanceInfo(m_equipInfo);
		if (confEquipEnhanceInfo == null)
		{
			Debug.LogError("in ShowCostItem, Get Conf error! ");
			return;
		}
		int _2 = 0;
		m_upgradeUIState.SetToUIStateExtra("Normal", true);
		if (_1)
		{
			m_upgradeUIState.SetToUIStateExtra("Grey");
		}
		else if (!m_playerContext.GamePlayer._0024GHD(m_equipInfo.CharId, m_equipInfo.EquipType, out _2))
		{
			m_upgradeUIState.SetToUIStateExtra("Grey");
		}
		if (!_1)
		{
			RepeatedField<ItemInfo> needItems = confEquipEnhanceInfo.NeedItems;
			Text[] array = new Text[4] { m_itemValueText1, m_itemValueText2, m_itemValueText3, m_itemValueText4 };
			for (int i = 0; i < 4; i++)
			{
				if (i < needItems.Count)
				{
					ItemInfo itemInfo = needItems.get_Item(i);
					array[i].SetActiveSafely(_1: true);
					m_itemlst.get_Item(i).SetActiveSafely(_1: true);
					int count = itemInfo.Count;
					int num = m_playerContext.GamePlayer._0024MOd(itemInfo.ItemId, itemInfo.ItemType);
					string itemCountStringWithColor = StringFormatUtil.GetItemCountStringWithColor(count, num);
					m_itemlst.get_Item(i).SetItemInfo(itemInfo.ItemType, itemInfo.ItemId, count.ToString(), _1: false);
					array[i].text = itemCountStringWithColor;
				}
				else
				{
					array[i].SetActiveSafely(_1: false);
					m_itemlst.get_Item(i).SetActiveSafely(_1: false);
				}
			}
			string text = UIUtility.AddColorTag(confEquipEnhanceInfo.MoneyCost.ToString(), Color.white);
			if (!GameStaticVar.gamePlayer._0024reD(CurrencyType.CurrencyType_Gold, confEquipEnhanceInfo.MoneyCost))
			{
				text = UIUtility.AddColorTag(confEquipEnhanceInfo.MoneyCost.ToString(), UIUtility.ColorYellow);
			}
			m_costValueText.text = text;
			BlackJack.ProjectU.Common.CharacterInfo characterInfo = m_playerContext.GamePlayer._0024yGD(m_equipInfo.CharId);
			if (characterInfo != null && characterInfo.Level >= confEquipEnhanceInfo.CharacterLevelLimit)
			{
				m_conditionValueText.SetActiveSafely(_1: false);
			}
			else
			{
				m_conditionValueText.SetActiveSafely(_1: true);
				m_conditionValueText.text = string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_CharacterLevelNotEnough), confEquipEnhanceInfo.CharacterLevelLimit.ToString());
			}
			m_costValueText.SetActiveSafely(_1: true);
		}
		else
		{
			m_costValueText.SetActiveSafely(_1: false);
			m_conditionValueText.SetActiveSafely(_1: false);
		}
	}

	private void OnMaterialItemClick(UIControllerBase _1)
	{
		CommonItemIconUIController commonItemIconUIController = _1 as CommonItemIconUIController;
		if (!(commonItemIconUIController == null) && EventOnGetPath != null && EventOnGetPath != null)
		{
			EventOnGetPath(commonItemIconUIController.ItemType, commonItemIconUIController.ItemId, commonItemIconUIController.ItemCount);
		}
	}

	private void UpdateOneClick()
	{
		int  = 0;
		m_playerContext.GamePlayer._0024GHD(m_equipInfo.CharId, m_equipInfo.EquipType, out );
		bool flag =  != 3500 &&  != 3212;
		m_oneClickUpGradeButton.SetActiveSafely(flag && m_curMode == CharacterEquipForgeUITask.ForgePanelMode.Upgrade && UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_CharacterEquipEnhanceOneClick, _1: false));
	}

	private void OnEnchanteBindComplete()
	{
		PoolInfo poolInfoByName = m_enchantItemPool.GetPoolInfoByName("bagItem");
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath));
		PrefabControllerCreater.CreateAllControllers(gameObject);
		poolInfoByName.prefab = gameObject;
		gameObject.SetActiveSafely(_1: false);
		m_enchantItemPool.GetPoolInfoByName(m_TipItemPool).prefab = m_goTipObj;
		m_goTipObj.transform.SetParent(m_enchantItemPool.transform, worldPositionStays: false);
		m_goTipObj.SetActive(value: false);
		m_enchantItemPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
		m_enchantItemPool.CreatePools();
		m_pointImagePool.Setup(m_enchantPointImage, m_enchantPointContent);
		m_enchantPointImage.SetActiveSafely(_1: false);
		m_enchantPointContent.SetActiveSafely(_1: true);
		m_enhantSortUICtrl = GameObjectUtility.AddControllerToGameObject<CharacterEquipEnhantSortUIController>(m_enchantSortListPanel);
		m_enhantSortUICtrl.EventOnConfirm += EnchantSortConfirmCb;
		m_enhantSortUICtrl.EventOnCancel += EnchantSortCancelCb;
		m_enchantSortButton.onClick.AddListener(EnchantSortButtonCb);
		m_enchantLstRect.onValueChanged.AddListener(delegate
		{
			RectTransform component = m_enchantPointContent.GetComponent<RectTransform>();
			RectTransform component2 = m_enchantLstContent.GetComponent<RectTransform>();
			component.anchoredPosition = component2.anchoredPosition;
		});
	}

	private void EnchantSortButtonCb()
	{
		m_enchantSortListState.SetToUIStateExtra("Show", _1: false, _1: true, delegate
		{
			m_enhantSortUICtrl.UpdateView(m_enchantItems);
		});
	}

	private void EnchantSortConfirmCb()
	{
		m_enchantSortListState.SetToUIStateExtra("Close");
		m_curResonanceCtrl = null;
		m_curBagItem = null;
		m_EnchantUICtrl.ShowNext(null);
		UpdateEnchantScrollList();
	}

	private void EnchantSortCancelCb()
	{
		m_enchantSortListState.SetToUIStateExtra("Close");
	}

	private void OnPoolObjectCreated(string _1, GameObject _1)
	{
		if (_1 == "bagItem")
		{
			CommonItemIconUIController component = _1.gameObject.GetComponent<CommonItemIconUIController>();
			component.Init();
			component.RegisterItemClickEvent(OnBagItemClick);
			component.RegisterItemNeedFillEvent(OnBagItemNeedFill);
		}
		else if (_1 == m_TipItemPool && _1.gameObject.GetComponent<EnchantScrollTipController>() == null)
		{
			GameObjectUtility.AddControllerToGameObject<EnchantScrollTipController>(_1);
		}
	}

	public EnchantScrollTipController BindTipToObj(CommonItemIconUIController _1)
	{
		Transform transform = _1.transform.Find("ItemDummy");
		if (transform == null)
		{
			EnchantScrollTipController component = m_enchantItemPool.GetObjectFromPool(m_TipItemPool).GetComponent<EnchantScrollTipController>();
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
		return transform.GetComponent<EnchantScrollTipController>();
	}

	public EnchantScrollTipController GetTipFromObj(CommonItemIconUIController _1)
	{
		Transform transform = _1.transform.Find("ItemDummy");
		if (transform != null)
		{
			return transform.GetComponent<EnchantScrollTipController>();
		}
		return null;
	}

	private void UpdateEnchantScrollList(bool _1 = false)
	{
		InitEnchantItems();
		if (m_curBagItem != null && !m_enchantItemsafterfilter.Contains(m_curBagItem))
		{
			m_curBagItem = null;
		}
		if (_1 && m_curBagItem == null && m_enchantItemsafterfilter.Count > 0)
		{
			m_curBagItem = m_enchantItemsafterfilter.get_Item(0);
			for (int i = 0; i < m_enchantItemsafterfilter.Count; i++)
			{
				if (CustomizedCharacterUIUtility.GetScrollInlaidCharId(m_charDataType, m_enchantItemsafterfilter.get_Item(i).InstanceId) < 0)
				{
					m_curBagItem = m_enchantItemsafterfilter.get_Item(i);
					break;
				}
			}
		}
		int num = 20;
		int totalCount = ((m_enchantItemsafterfilter.Count > num) ? m_enchantItemsafterfilter.Count : num);
		m_enchantLstRect.totalCount = totalCount;
		m_enchantLstRect.RefillCells();
		m_pointImagePool.Deactive();
		for (int j = 0; j < m_enchantItemsafterfilter.Count; j++)
		{
			m_pointImagePool.Allocate(out var _);
		}
		m_enchantLstEmptyText.SetActiveSafely(_1: false);
		if (m_enchantItemsafterfilter.Count == 0)
		{
			m_enchantLstEmptyText.SetActiveSafely(_1: true);
		}
	}

	private void OnBagItemNeedFill(UIControllerBase _1)
	{
		CommonItemIconUIController commonItemIconUIController = _1 as CommonItemIconUIController;
		if (commonItemIconUIController == null)
		{
			return;
		}
		int itemIndex = commonItemIconUIController.ScrollItemCtrl.ItemIndex;
		if (itemIndex < m_enchantItemsafterfilter.Count)
		{
			commonItemIconUIController.SetItemInfo(m_enchantItemsafterfilter.get_Item(itemIndex), _1: false, m_charDataType);
			bool flag = m_curBagItem != null && m_curBagItem == m_enchantItemsafterfilter.get_Item(itemIndex);
			if (flag)
			{
				m_curResonanceCtrl = commonItemIconUIController;
			}
			commonItemIconUIController.ShowFrame(flag);
			commonItemIconUIController.ShowCheckFrame(flag);
			ConfigDataEnchantmentScrollInfo configDataEnchantmentScrollInfo = ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollInfo(m_enchantItemsafterfilter.get_Item(itemIndex).m_itemId);
			if (configDataEnchantmentScrollInfo != null && !configDataEnchantmentScrollInfo.Careers.ContainsForCareerType(m_staticActor._0024ibC()))
			{
				commonItemIconUIController.SetDark(_1: true);
			}
			else
			{
				commonItemIconUIController.SetDark(_1: false);
			}
			if (EnchantUICtrl.IsEnchantNew(m_enchantItemsafterfilter.get_Item(itemIndex).InstanceId))
			{
				EnchantScrollTipController enchantScrollTipController = BindTipToObj(commonItemIconUIController);
				if (enchantScrollTipController != null)
				{
					if (!m_itemTipCtrlList.Contains(enchantScrollTipController))
					{
						m_itemTipCtrlList.Add(enchantScrollTipController);
					}
					enchantScrollTipController.Show(_1: true);
				}
			}
			else
			{
				EnchantScrollTipController tipFromObj = GetTipFromObj(commonItemIconUIController);
				if (tipFromObj != null)
				{
					tipFromObj.Show(_1: false);
				}
			}
		}
		else
		{
			commonItemIconUIController.SetNoItemInfo();
			commonItemIconUIController.SetNoItemState(_1: true);
			EnchantScrollTipController tipFromObj2 = GetTipFromObj(commonItemIconUIController);
			if (tipFromObj2 != null)
			{
				tipFromObj2.Show(_1: false);
			}
		}
	}

	public void ClearTip()
	{
		for (int i = 0; i < m_itemTipCtrlList.Count; i++)
		{
			m_enchantItemPool.ReturnObjectToPool(m_itemTipCtrlList.get_Item(i).gameObject);
		}
		m_itemTipCtrlList.Clear();
	}

	private void InitEnchantItems()
	{
		m_enchantItems.Clear();
		m_enchantItemsafterfilter.Clear();
		ClearTip();
		CharacterUtil.GetEnchantmentScrollInfosByEquipType(m_equipInfo.EquipType, m_equipInfo.CharId, m_enhantSortUICtrl.mQualityFlag, m_enhantSortUICtrl.mTagFlag, m_charDataType, ref m_enchantItems, ref m_enchantItemsafterfilter);
		m_enchantItemsafterfilter.Sort((BagItem bagItem, BagItem bagItem2) => BagUtilty.CompareJewelryByRarityAndIdDesc(bagItem, bagItem2));
	}

	private void OnBagItemClick(UIControllerBase _1)
	{
		CommonItemIconUIController commonItemIconUIController = _1 as CommonItemIconUIController;
		if (!(commonItemIconUIController == null) && commonItemIconUIController.BagItem != null)
		{
			if (m_curResonanceCtrl != null)
			{
				m_curResonanceCtrl.ShowFrame(_1: false);
				m_curResonanceCtrl.ShowCheckFrame(_1: false);
			}
			if (m_curBagItem == commonItemIconUIController.BagItem)
			{
				m_curBagItem = null;
				m_curResonanceCtrl = null;
			}
			else
			{
				m_curResonanceCtrl = commonItemIconUIController;
				m_curResonanceCtrl.ShowFrame(_1: true);
				m_curResonanceCtrl.ShowCheckFrame(_1: true);
				m_curBagItem = m_curResonanceCtrl.BagItem;
			}
			m_EnchantUICtrl.ShowNext(m_curBagItem);
		}
	}

	private void EquiptListItemCb(CharacterEquipmentForgeItemUIController _1)
	{
		if (_1.EquipInfo != m_equipInfo)
		{
			m_equipInfo = _1.EquipInfo;
			for (int i = 0; i < m_equipList.Count; i++)
			{
				m_equipList.get_Item(i).ShowFrame(m_equipList.get_Item(i) == _1);
			}
			m_curSelectItemCtrl = _1;
			UpdateCurEquiptUpgradeInfo();
			UpdateOneClick();
			if (EventOnEquiptChg != null)
			{
				EventOnEquiptChg(m_equipInfo);
			}
		}
	}

	private void EquiptEchantingCb(CharacterEquipmentForgeItemUIController _1)
	{
		if (m_enchantingDescUICtrl == null)
		{
			GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_characterEnchantingDescUResPath));
			gameObject.transform.SetParent(m_enchantingDescDummy.transform, worldPositionStays: false);
			m_enchantingDescUICtrl = GameObjectUtility.AddControllerToGameObject<EnchantingDescUIController>(gameObject);
		}
		if (!m_enchantingDescDummy.activeSelf)
		{
			m_enchantingDescDummy.SetActiveSafely(_1: true);
		}
		long scrollInstanceId = _1.EquipInfo.ScrollInstanceId;
		InstanceBagItem instanceBagItem = m_playerContext.GamePlayer._0024lcD<InstanceBagItem>(scrollInstanceId);
		if (instanceBagItem != null)
		{
			ConfigDataEnchantmentScrollInfo configDataEnchantmentScrollInfo = ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollInfo(instanceBagItem.m_itemId);
			if (configDataEnchantmentScrollInfo != null)
			{
				m_enchantingDescUICtrl.ShowView(m_equipInfo.CharId, configDataEnchantmentScrollInfo);
				UpdateScrollDesPos(_1.m_enchantingBtn.gameObject);
			}
		}
	}

	private void UpdateScrollDesPos(GameObject _1)
	{
		m_enchantingDescUICtrl.transform.localPosition = Vector3.zero;
		if (!(_1 == null))
		{
			Camera componentInParent = gameObject.GetComponentInParent<Camera>();
			Vector3 vector = componentInParent.WorldToScreenPoint(_1.transform.position);
			RectTransform rectTransform = m_enchantingDescUICtrl.transform as RectTransform;
			float num = _1.GetComponent<RectTransform>().rect.width * 0.5f;
			float num2 = rectTransform.rect.width / 2f + num + 10f;
			if (RectTransformUtility.ScreenPointToLocalPointInRectangle(m_enchantingDescDummy.transform as RectTransform, vector, componentInParent, out var localPoint))
			{
				rectTransform.anchoredPosition = new Vector2(localPoint.x - num2, localPoint.y);
				LayoutRebuilder.ForceRebuildLayoutImmediate(rectTransform);
			}
		}
	}

	private void OnBackButtonCb()
	{
		if (EventOnClose != null)
		{
			EventOnClose();
		}
	}

	private void OnUpgradeCb()
	{
		if (EventOnUpgrade != null)
		{
			EventOnUpgrade(m_equipInfo.CharId, m_equipInfo.EquipType);
		}
	}

	private void OnUpgradeToggleValueChanged(bool _1)
	{
		if (_1 && m_curMode != CharacterEquipForgeUITask.ForgePanelMode.Upgrade)
		{
			m_curMode = CharacterEquipForgeUITask.ForgePanelMode.Upgrade;
			ShowView(m_staticActor, m_equipInfo, m_curMode);
			if (EventOnPanelModeChg != null)
			{
				EventOnPanelModeChg(m_curMode);
			}
		}
	}

	public void OnCharLeft()
	{
		if (EventOnSwitchChar != null)
		{
			EventOnSwitchChar(obj: true);
		}
	}

	public void OnCharRight()
	{
		if (EventOnSwitchChar != null)
		{
			EventOnSwitchChar(obj: false);
		}
	}

	private bool OnEnchantBefore()
	{
		int  = 0;
		if (!m_playerContext.GamePlayer._0024lpD(GameFunctionType.GameFunctionType_EquipEnhantment, out ))
		{
			CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_EquipEnhantment);
			return false;
		}
		return true;
	}

	private void OnEnchanteToggleValueChanged(bool _1)
	{
		if (_1 && m_curMode != CharacterEquipForgeUITask.ForgePanelMode.Enchante)
		{
			m_curMode = CharacterEquipForgeUITask.ForgePanelMode.Enchante;
			ShowView(m_staticActor, m_equipInfo, m_curMode);
			if (EventOnPanelModeChg != null)
			{
				EventOnPanelModeChg(m_curMode);
			}
		}
	}

	private void OnChangeEquip(CharacterEquipInfo _1)
	{
		m_equipInfo = _1;
		m_curResonanceCtrl = null;
		m_curBagItem = null;
		m_EnchantUICtrl.ShowNext(null);
		UpdateEnchantScrollList();
	}

	private void OnRecommendBtClick(int _1)
	{
		if (EventRecommendBtClick != null)
		{
			EventRecommendBtClick(_1);
		}
	}

	private void OnSuitBtClick(int _1)
	{
		if (EventSuitBtClick != null)
		{
			EventSuitBtClick(_1);
		}
	}

	private void OnUnLoadCb()
	{
		if (m_equipInfo.ScrollInstanceId <= 0)
		{
			return;
		}
		InstanceBagItem instanceBagItem = m_playerContext.GamePlayer._0024lcD<InstanceBagItem>(m_equipInfo.ScrollInstanceId);
		if (instanceBagItem == null)
		{
			Debug.LogError("Missing scroll instanceId:" + m_equipInfo.ScrollInstanceId);
			return;
		}
		ConfigDataEnchantmentScrollInfo configDataEnchantmentScrollInfo = ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollInfo(instanceBagItem.m_itemId);
		if (configDataEnchantmentScrollInfo == null)
		{
			Debug.LogError("Missing scroll cfg " + instanceBagItem.m_itemId);
			return;
		}
		MessageBox.Show(string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_ScrollUnLoad), ConfigDataUtils._0024kGb(configDataEnchantmentScrollInfo.NameStrKey)), () =>
		{
			if (m_charDataType == CharacterDetailDataType.Pvp)
			{
				new CustomizedCharUnEquipScrollReqNetTask(m_equipInfo.CharId, m_equipInfo.EquipType).Send((CustomizedCharUnEquipScrollReqNetTask customizedCharUnEquipScrollReqNetTask) =>
				{
					if (customizedCharUnEquipScrollReqNetTask.Result == 0)
					{
						ShowViewAftEnchant(m_staticActor, CharacterEquipForgeUITask.ForgePanelMode.Enchante);
					}
				});
			}
			else if (m_charDataType == CharacterDetailDataType.SBSect)
			{
				new SBSectCharUnEquipScrollReqNetTask(m_equipInfo.CharId, m_equipInfo.EquipType).Send((SBSectCharUnEquipScrollReqNetTask sBSectCharUnEquipScrollReqNetTask) =>
				{
					if (sBSectCharUnEquipScrollReqNetTask.Result == 0)
					{
						ShowViewAftEnchant(m_staticActor, CharacterEquipForgeUITask.ForgePanelMode.Enchante);
					}
				});
			}
			else if (m_charDataType == CharacterDetailDataType.EquipSeparator)
			{
				EquipSeparatorWrapper.SendUnEquipEnchanteMsg(m_equipInfo.CharId, m_equipInfo.EquipType, (bool flag) =>
				{
					if (flag)
					{
						m_staticActor = CustomizedCharacterUIUtility.GetStaticActor(m_charDataType, m_equipInfo.CharId);
						ShowViewAftEnchant(m_staticActor, CharacterEquipForgeUITask.ForgePanelMode.Enchante);
					}
				});
			}
			else
			{
				CharacterEquipEnchantUnLoadNetTask characterEquipEnchantUnLoadNetTask = new CharacterEquipEnchantUnLoadNetTask(m_equipInfo.CharId, m_equipInfo.EquipType);
				characterEquipEnchantUnLoadNetTask.EventOnStop += (Task task) =>
				{
					CharacterEquipEnchantUnLoadNetTask characterEquipEnchantUnLoadNetTask2 = task as CharacterEquipEnchantUnLoadNetTask;
					if (characterEquipEnchantUnLoadNetTask2.Result != 0)
					{
						TipWindowUITask.ShowTipWindow(characterEquipEnchantUnLoadNetTask2.Result, TipWindowUITask.TipType.Normal);
					}
					else
					{
						ShowViewAftEnchant(m_staticActor, CharacterEquipForgeUITask.ForgePanelMode.Enchante);
					}
				};
				characterEquipEnchantUnLoadNetTask.Start();
			}
		}, () =>
		{
		});
	}

	private void OnEnchantBtnCb()
	{
		if (m_curBagItem == null)
		{
			TipWindowUITask.ShowTipWindow(3005, TipWindowUITask.TipType.Normal);
		}
		else if (EventOnEnchante != null)
		{
			EventOnEnchante(m_equipInfo.CharId, m_equipInfo.EquipType, m_curBagItem.InstanceId, arg4: true);
		}
	}

	private void OnUpgradeSuccessBackBtn()
	{
		m_upgradeStateController.SetActiveSafely(_1: false);
	}

	private void OnEnchantSuccessBackBtn()
	{
		m_enchantUIStateController.SetActiveSafely(_1: false);
	}

	public void OnGetGold()
	{
		if (EventOnGetPath != null)
		{
			EventOnGetPath(ItemType.ItemType_Currency, 1, 0);
		}
	}
}
