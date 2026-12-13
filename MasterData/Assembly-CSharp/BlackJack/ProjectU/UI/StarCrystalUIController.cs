using System;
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
using BlackJack.UtilityTools;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class StarCrystalUIController : UIControllerBase
{
	public UIItemList<CrystalPropertyItemCtrl> m_PropItems = new UIItemList<CrystalPropertyItemCtrl>();

	public StarCrystalUITask BelongTask;

	public Action<int> EventTreasureBoxItemClick;

	public Action<ItemType, int> EventItemApproachClick;

	private List<int> m_boxItemIds;

	public BagItem m_curbagItem;

	private List<CommonItemIconUIController> m_itemCtrlList = new List<CommonItemIconUIController>();

	private List<BagItem> m_bagCache = new List<BagItem>();

	public ConfigDataDivineWeaponEnhanceUnitInfo mCfg;

	private float m_fSparkValue;

	private int m_charId;

	private bool m_chooseBatch;

	private ConfigDataStarCrystalCondense m_rMaterialCondenseCfg;

	private ConfigDataItemInfo m_rMaterialItemCfg;

	private int m_rMaterialHasNum;

	private int m_rMaterialUseNum;

	private ConfigDataStarCrystalCondense m_srMaterialCondenseCfg;

	private ConfigDataItemInfo m_srMaterialItemCfg;

	private int m_srMaterialHasNum;

	private int m_srMaterialUseNum;

	private CommonItemIconUIController m_rMaterialItemCtrl;

	private CommonItemIconUIController m_srMaterialItemCtrl;

	private CommonItemIconUIController m_ssrMaterialItemCtrl;

	[AutoBind("./Margin/MainItemListPanel/ItemList/ItemListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemListScrollView;

	[AutoBind("./Margin/MainItemListPanel/ItemList/ItemListScrollView/ItemRoot", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_pointContent;

	[AutoBind("./Margin/MainItemListPanel/ItemList/ItemListScrollView/ItemRoot/PiontImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_pointImage;

	[AutoBind("./Margin/MainItemListPanel/ItemList/ItemListScrollView/PatternRoot", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_patternRoot;

	[AutoBind("./Margin/MainItemListPanel/ItemList/ItemListScrollView/PatternRoot/PatternImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_patternImage;

	[AutoBind("./Margin/MainItemListPanel/ItemList/ItemListScrollView/EmptyDesc", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_emptyDesc;

	[AutoBind("./Margin/MainItemListPanel/ItemList/ItemListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public LoopVerticalScrollRect m_loopScrollView;

	[AutoBind("./Margin/MainItemListPanel/ItemList/ItemListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_listItemPool;

	[AutoBind("./Margin/MainItemListPanel/ItemList/ItemListScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemContent;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_backButton;

	[AutoBind("./ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_explainButton;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./Margin/MainItemListPanel/MainInfo/ConsumePanel/SoulIntensifyButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_soulIntensifyButton;

	[AutoBind("./Margin/MainItemListPanel/MainInfo/ConsumePanel/SoulIntensifyButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateBtn;

	[AutoBind("./Margin/MainItemListPanel/MainInfo/ConsumePanel/CostGroup/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_moneyImage;

	[AutoBind("./Margin/MainItemListPanel/MainInfo/ConsumePanel/CostGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_moneyText;

	[AutoBind("./Margin/MainItemListPanel/MainInfo/CondensationAgainGroup/DownGroup/SingleGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_matState;

	[AutoBind("./Margin/MainItemListPanel/MainInfo/CondensationAgainGroup/DownGroup/SingleGroup/IconGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_iconGroup;

	[AutoBind("./Margin/MainItemListPanel/MainInfo/CondensationAgainGroup/DownGroup/SingleGroup/IconGroup/CircleImage", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_circleImage;

	[AutoBind("./Margin/MainItemListPanel/MainInfo/CondensationAgainGroup/DownGroup/SingleGroup/IconGroup/ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy;

	[AutoBind("./Margin/MainItemListPanel/MainInfo/CondensationAgainGroup/DownGroup/SingleGroup/TitleGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtMatName;

	[AutoBind("./Margin/MainItemListPanel/MainInfo/CondensationAgainGroup/DownGroup/SingleGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtMatDes;

	[AutoBind("./Margin/MainItemListPanel/MainInfo/CondensationAgainGroup/DownGroup/SingleGroup/RemindText", AutoBindAttribute.InitState.Inactive, false)]
	public Text m_timeLimitText;

	[AutoBind("./Margin/MainItemListPanel/MainInfo/CondensationAgainGroup/DownGroup/ContinuousGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_batchGroup;

	[AutoBind("./Margin/MainItemListPanel/MainInfo/CondensationAgainGroup/DownGroup/ContinuousGroup/Item1/ItemDummy2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_batchMaterial1ItemDummy;

	[AutoBind("./Margin/MainItemListPanel/MainInfo/CondensationAgainGroup/DownGroup/ContinuousGroup/Item1/InputField/Placeholder", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_batchMaterial1NumTxt;

	[AutoBind("./Margin/MainItemListPanel/MainInfo/CondensationAgainGroup/DownGroup/ContinuousGroup/Item1/MinusButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_batchMaterial1MinusBtn;

	[AutoBind("./Margin/MainItemListPanel/MainInfo/CondensationAgainGroup/DownGroup/ContinuousGroup/Item1/AddButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_batchMaterial1AddBtn;

	[AutoBind("./Margin/MainItemListPanel/MainInfo/CondensationAgainGroup/DownGroup/ContinuousGroup/Item2/ItemDummy2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_batchMaterial2ItemDummy;

	[AutoBind("./Margin/MainItemListPanel/MainInfo/CondensationAgainGroup/DownGroup/ContinuousGroup/Item2/InputField/Placeholder", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_batchMaterial2NumTxt;

	[AutoBind("./Margin/MainItemListPanel/MainInfo/CondensationAgainGroup/DownGroup/ContinuousGroup/Item2/MinusButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_batchMaterial2MinusBtn;

	[AutoBind("./Margin/MainItemListPanel/MainInfo/CondensationAgainGroup/DownGroup/ContinuousGroup/Item2/AddButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_batchMaterial2AddBtn;

	[AutoBind("./Margin/MainItemListPanel/MainInfo/CondensationAgainGroup/DownGroup/ContinuousGroup/Item3/IconGroup/ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_batchMaterial3ItemDummy;

	[AutoBind("./Margin/MainItemListPanel/MainInfo/CondensationAgainGroup/DownGroup/ContinuousGroup/Item3/InputField/Placeholder", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_batchMaterial3NumTxt;

	[AutoBind("./Margin/MainItemListPanel/MainInfo/CondensationAgainGroup/DownGroup/ToggleGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_singleToggleStateCtrl;

	[AutoBind("./Margin/MainItemListPanel/MainInfo/CondensationAgainGroup/DownGroup/ToggleGroup1", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_batchToggleStateCtrl;

	[AutoBind("./Margin/MainItemListPanel/MainInfo/CondensationAgainGroup/DownGroup/ToggleGroup", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_singleToggle;

	[AutoBind("./Margin/MainItemListPanel/MainInfo/CondensationAgainGroup/DownGroup/ToggleGroup1", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_batchToggle;

	[AutoBind("./Margin/MainItemListPanel/MainInfo/CondensationAgainGroup/Progress/ProgressBroup/ProgressBar", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_progressBar;

	[AutoBind("./Margin/MainItemListPanel/MainInfo/CondensationAgainGroup/Progress/ProgressBroup/ProgressBarBase", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_progressBarNext;

	[AutoBind("./Margin/MainItemListPanel/MainInfo/CondensationAgainGroup/Progress/TextProgress", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_textProgress;

	[AutoBind("./Margin/MainItemListPanel/MainInfo/CondensationAgainGroup/Progress/TextNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_textProgressNext;

	[AutoBind("./Margin/MainItemListPanel/MainInfo/CondensationAgainGroup/Progress/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnExplainProgress;

	[AutoBind("./Margin/MainItemListPanel/MainInfo/CondensationAgainGroup/", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_prgState;

	[AutoBind("./Margin/MainItemListPanel/MainInfo/CondensationAgainGroup/TopGroup/ItemInfoGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_itemInfoGroup;

	[AutoBind("./Margin/MainItemListPanel/MainInfo/CondensationAgainGroup/TopGroup/ItemInfoGroup/InfoGroup/IconImageDi/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_iconImage;

	[AutoBind("./Margin/MainItemListPanel/MainInfo/CondensationAgainGroup/TopGroup/ItemInfoGroup/InfoGroup/IconImageDi", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_iconImageBk;

	[AutoBind("./Margin/MainItemListPanel/MainInfo/CondensationAgainGroup/TopGroup/ItemInfoGroup/InfoGroup/QualityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_qualityImage;

	[AutoBind("./Margin/MainItemListPanel/MainInfo/CondensationAgainGroup/TopGroup/ItemInfoGroup/InfoGroup/PropertyGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_propertyGroup;

	[AutoBind("./Margin/MainItemListPanel/MainInfo/CondensationAgainGroup/TopGroup/ItemInfoGroup/InfoGroup/PropertyGroup/Hp", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_propertyItem;

	[AutoBind("./Margin/MainItemListPanel/MainInfo/CondensationAgainGroup/TopGroup/ItemInfoGroup/InfoGroup/LevelValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelValueText;

	[AutoBind("./Margin/MainItemListPanel/MainInfo/CondensationAgainGroup/TopGroup/ItemInfoGroup/InfoGroup/TitleGroup1/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtName;

	[AutoBind("./Margin/MainItemListPanel/MainInfo/CondensationAgainGroup/TopGroup/ItemInfoGroup/EmptyGroup/SlotImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgSlot;

	private ProjectUPlayerContext PlayerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public bool chooseBatch => m_chooseBatch;

	public UIProcess CreateUIProcess(bool _1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, _1 ? "Show" : "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView(int _1, int _1)
	{
		m_charId = _1;
		m_PropItems.ClearItem();
		ConfigDataDivineWeaponEnhanceUnitInfo configDataDivineWeaponEnhanceUnitInfo = (mCfg = ConfigDataLoader.Instance.GetConfigDataDivineWeaponEnhanceUnitInfo(_1));
		if (configDataDivineWeaponEnhanceUnitInfo == null)
		{
			return;
		}
		ConfigDataDivineWeaponEnhanceUnitLevelInfo unitLevelConf = ArtifactUtils.GetUnitLevelConf(_1, _1);
		if (unitLevelConf != null)
		{
			m_imgSlot.SetSpriteSafely(AssetUtility.GetSprite(unitLevelConf.OutIcon));
		}
		IStaticActor staticActor = PlayerContext.GamePlayer._0024qmD(_1);
		if (staticActor == null)
		{
			return;
		}
		int num = staticActor._0024eOC(_1);
		m_fSparkValue = staticActor._0024Xmd((int)configDataDivineWeaponEnhanceUnitInfo.SlotType);
		m_progressBar.fillAmount = m_fSparkValue / 100f;
		m_textProgress.text = $"{m_fSparkValue}%";
		m_progressBarNext.SetActiveSafely(_1: false);
		m_textProgressNext.SetActiveSafely(_1: false);
		if (num == 0)
		{
			m_itemInfoGroup.SetToUIStateExtra("Empty");
		}
		else
		{
			m_itemInfoGroup.SetToUIStateExtra("Normal");
			ConfigDataStarCrystalInfo configDataStarCrystalInfo = ConfigDataLoader.Instance.GetConfigDataStarCrystalInfo(num);
			if (configDataStarCrystalInfo == null)
			{
				return;
			}
			m_iconImage.SetSpriteSafely(AssetUtility.GetSprite(configDataStarCrystalInfo.Icon));
			m_iconImageBk.SetSpriteSafely(AssetUtility.GetSprite(configDataStarCrystalInfo.RarityBg));
			m_levelValueText.SetTextSafely(configDataStarCrystalInfo.Level.ToString());
			m_txtName.SetTextSafely(ConfigDataUtils._0024MGb(configDataStarCrystalInfo.NameStrKey));
			UIUtility.SetRareImg(m_qualityImage, configDataStarCrystalInfo.Rarity);
			for (int i = 0; i < configDataStarCrystalInfo.PropertiesList.Count; i++)
			{
				m_PropItems.CreateItem().ShowProp(configDataStarCrystalInfo.PropertiesList.get_Item(i));
			}
		}
		UpdateBagList(configDataDivineWeaponEnhanceUnitInfo.SlotType);
	}

	public void CleanCache()
	{
		m_curbagItem = null;
		mCfg = null;
		m_rMaterialCondenseCfg = null;
		m_rMaterialItemCfg = null;
		m_srMaterialCondenseCfg = null;
		m_srMaterialItemCfg = null;
		m_rMaterialHasNum = (m_rMaterialUseNum = 0);
		m_srMaterialHasNum = (m_srMaterialUseNum = 0);
	}

	public void ResetScrollViewToTop()
	{
		m_loopScrollView.normalizedPosition = Vector2.one;
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		InitLoopScrollViewRect();
		m_loopScrollView.onValueChanged.AddListener(delegate
		{
		});
		m_PropItems.Create(m_propertyGroup, m_propertyGroup.transform, m_propertyItem, 3);
		m_btnExplainProgress.AddClickListener(OnProgressExplain);
		m_circleImage.AddClickListener(OnClickEmpty);
		m_singleToggle.AddClickListener(OnSingleToggleClick);
		m_batchToggle.AddClickListener(OnBatchToggleClick);
		m_batchMaterial1MinusBtn.AddClickListener(OnBatchMaterial1MinusBtnClick);
		m_batchMaterial1AddBtn.AddClickListener(OnBatchMaterial1AddBtnClick);
		m_batchMaterial2MinusBtn.AddClickListener(OnBatchMaterial2MinusBtnClick);
		m_batchMaterial2AddBtn.AddClickListener(OnBatchMaterial2AddBtnClick);
	}

	public void OnProgressExplain()
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_StarCrystalUpShine);
	}

	public void OnClickEmpty()
	{
		StarCrystalGetUITask.StartUITask(BelongTask.CurrentIntent, mCfg.SlotType);
	}

	public void UpdateBagList(StarCrystalSlotType _1)
	{
		List<int> _2 = BoxItemIds();
		StarCrystalUtils.GetAllStarCrystalItems(ref m_bagCache, ref _2, _1);
		InsertExclusiveMaterials(m_bagCache);
		if (m_curbagItem != null)
		{
			m_curbagItem = m_bagCache.Find((BagItem bagItem2) => bagItem2.m_itemId == m_curbagItem.m_itemId);
		}
		if (m_bagCache.Count > 0 && m_curbagItem == null && ConfigDataLoader.Instance.GetStarCrystalSlotType2ConsumeItemId().TryGetValue(_1, out var value))
		{
			for (int num = 0; num < m_bagCache.Count; num++)
			{
				BagItem bagItem = m_bagCache.get_Item(num);
				if (value.Contains(bagItem.m_itemId) || IsExclusiveStarCrystal(bagItem.m_itemId, _1, out var _))
				{
					m_curbagItem = bagItem;
					break;
				}
			}
		}
		int num2 = 28;
		int num3 = ((m_bagCache.Count >= num2) ? m_bagCache.Count : num2);
		num3 += 4 - num3 % 4;
		m_loopScrollView.totalCount = num3;
		if (m_bagCache.Count != 0 && m_curbagItem != null && m_curbagItem != m_bagCache.get_Item(0))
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
		UpdateCurMat();
	}

	private void InsertExclusiveMaterials(List<BagItem> _1)
	{
		if (_1 == null || _1.Count == 0)
		{
			return;
		}
		ConfigDataCharacterExclusiveMaterialInfo configDataCharacterExclusiveMaterialInfo = ConfigDataLoader.Instance.GetConfigDataCharacterExclusiveMaterialInfo(m_charId);
		if (configDataCharacterExclusiveMaterialInfo == null)
		{
			return;
		}
		ConfigDataExclusiveMaterialReplaceInfo value = ConfigDataLoader.Instance.GetAllConfigDataExclusiveMaterialReplaceInfo().LastOrDefault().Value;
		if (value == null)
		{
			return;
		}
		Dictionary<int, List<int>> dictionary = new Dictionary<int, List<int>>
		{
			{ value.StarCrystalAttackSSR, configDataCharacterExclusiveMaterialInfo.StarCrystalAttackSSR },
			{ value.StarCrystalDefendSSR, configDataCharacterExclusiveMaterialInfo.StarCrystalDefendSSR },
			{ value.StarCrystalHpSSR, configDataCharacterExclusiveMaterialInfo.StarCrystalHpSSR }
		};
		foreach (int originStarCrystalId in dictionary.Keys)
		{
			int num = _1.FindIndex((BagItem bagItem) => bagItem.m_itemId == originStarCrystalId);
			if (num == -1)
			{
				continue;
			}
			foreach (int item in dictionary.get_Item(originStarCrystalId))
			{
				int num2 = GameStaticVar.gamePlayer._0024Qtd(item, ItemType.ItemType_Material);
				if (num2 > 0)
				{
					_1.Insert(num, new BagItem(ItemType.ItemType_Material, item, num2));
				}
			}
		}
	}

	private bool IsExclusiveStarCrystal(int _1, StarCrystalSlotType _1, out int _1)
	{
		_1 = 0;
		ConfigDataCharacterExclusiveMaterialInfo configDataCharacterExclusiveMaterialInfo = ConfigDataLoader.Instance.GetConfigDataCharacterExclusiveMaterialInfo(m_charId);
		if (configDataCharacterExclusiveMaterialInfo == null)
		{
			return false;
		}
		ConfigDataExclusiveMaterialReplaceInfo value = ConfigDataLoader.Instance.GetAllConfigDataExclusiveMaterialReplaceInfo().LastOrDefault().Value;
		if (value == null)
		{
			return false;
		}
		switch (_1)
		{
		case StarCrystalSlotType.StarCrystalSlotType_AttackPhysic:
		case StarCrystalSlotType.StarCrystalSlotType_AttackMagic:
			_1 = value.StarCrystalAttackSSR;
			return configDataCharacterExclusiveMaterialInfo.StarCrystalAttackSSR.Contains(_1);
		case StarCrystalSlotType.StarCrystalSlotType_DefendPhysic:
		case StarCrystalSlotType.StarCrystalSlotType_DefendMagic:
			_1 = value.StarCrystalDefendSSR;
			return configDataCharacterExclusiveMaterialInfo.StarCrystalDefendSSR.Contains(_1);
		case StarCrystalSlotType.StarCrystalSlotType_HpPhysic:
		case StarCrystalSlotType.StarCrystalSlotType_HpMagic:
			_1 = value.StarCrystalHpSSR;
			return configDataCharacterExclusiveMaterialInfo.StarCrystalHpSSR.Contains(_1);
		default:
			return false;
		}
	}

	private void InitLoopScrollViewRect()
	{
		GameObject asset = AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath);
		m_listItemPool.GetPoolInfoByName("bagItem").prefab = asset;
		m_listItemPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
		m_listItemPool.CreatePools();
	}

	private void OnPoolObjectCreated(string _1, GameObject _1)
	{
		CommonItemIconUIController commonItemIconUIController = GameObjectUtility.AddControllerToGameObject<CommonItemIconUIController>(_1);
		commonItemIconUIController.Init();
		commonItemIconUIController.RegisterItemClickEvent(OnBagItemClick);
		commonItemIconUIController.RegisterItemNeedFillEvent(OnBagItemNeedFill);
		m_itemCtrlList.Add(commonItemIconUIController);
	}

	private void OnBagItemClick(UIControllerBase _1)
	{
		CommonItemIconUIController commonItemIconUIController = _1 as CommonItemIconUIController;
		if (commonItemIconUIController == null || commonItemIconUIController.BagItem == null)
		{
			return;
		}
		if (BoxItemIds().Contains(commonItemIconUIController.BagItem.m_itemId))
		{
			if (EventTreasureBoxItemClick != null)
			{
				EventTreasureBoxItemClick(commonItemIconUIController.BagItem.m_itemId);
			}
			return;
		}
		bool flag = false;
		if (!ConfigDataLoader.Instance.GetStarCrystalSlotType2ConsumeItemId().TryGetValue(mCfg.SlotType, out var value) || (!value.Contains(commonItemIconUIController.BagItem.m_itemId) && !IsExclusiveStarCrystal(commonItemIconUIController.BagItem.m_itemId, mCfg.SlotType, out var _)))
		{
			if (EventItemApproachClick != null)
			{
				EventItemApproachClick(commonItemIconUIController.BagItem.m_type, commonItemIconUIController.BagItem.m_itemId);
			}
			return;
		}
		if (m_curbagItem != commonItemIconUIController.BagItem)
		{
			foreach (CommonItemIconUIController itemCtrl in m_itemCtrlList)
			{
				itemCtrl.ShowFrame(_1: false);
			}
			commonItemIconUIController.ShowFrame(_1: true);
			m_curbagItem = commonItemIconUIController.BagItem;
			m_rMaterialUseNum = (m_srMaterialUseNum = 0);
			UpdateCurMat();
		}
		if (commonItemIconUIController.BagItem.m_count < 1 && EventItemApproachClick != null)
		{
			EventItemApproachClick(commonItemIconUIController.BagItem.m_type, commonItemIconUIController.BagItem.m_itemId);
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
			commonItemIconUIController.SetItemInfo(bagItem);
			commonItemIconUIController.ShowFrame(m_curbagItem != null && (BagItemHelper._0024OLB(bagItem.m_type) ? (m_curbagItem.InstanceId == bagItem.InstanceId) : (m_curbagItem.m_itemId == bagItem.m_itemId)));
			string stringValue = ConfigDataLoader.Instance.GetConfigDataConfigableConst(616).StringValue;
			ConfigDataLoader.Instance.GetStarCrystalSlotType2ConsumeItemId().TryGetValue(mCfg.SlotType, out var value);
			bool flag = stringValue.Contains(bagItem.m_itemId.ToString()) || (value != null && value.Contains(bagItem.m_itemId)) || IsExclusiveStarCrystal(bagItem.m_itemId, mCfg.SlotType, out var _);
			commonItemIconUIController.SetDark(!flag);
			if (!m_itemCtrlList.Contains(commonItemIconUIController))
			{
				m_itemCtrlList.Add(commonItemIconUIController);
			}
		}
		else
		{
			commonItemIconUIController.SetNoItemInfo();
			commonItemIconUIController.SetNoItemState(_1: true);
		}
	}

	private void OnSingleToggleClick()
	{
		if (m_chooseBatch)
		{
			if (CanMaterialBatch(m_curbagItem) && LocalUserConfig.Instance.Data.StarCrystalCondenseAutoChooseBatch)
			{
				LocalUserConfig.Instance.Data.StarCrystalCondenseAutoChooseBatch = false;
				LocalUserConfig.Instance.Save();
			}
			UpdateCurMat();
		}
	}

	private void OnBatchToggleClick()
	{
		if (!m_chooseBatch)
		{
			if (CanMaterialBatch(m_curbagItem) && !LocalUserConfig.Instance.Data.StarCrystalCondenseAutoChooseBatch)
			{
				LocalUserConfig.Instance.Data.StarCrystalCondenseAutoChooseBatch = true;
				LocalUserConfig.Instance.Save();
			}
			UpdateCurMat();
		}
	}

	private void OnBatchMaterial1MinusBtnClick()
	{
		if (m_rMaterialUseNum > 0)
		{
			m_rMaterialUseNum--;
			UpdateBatchMat();
		}
	}

	private void OnBatchMaterial1AddBtnClick()
	{
		if (m_rMaterialUseNum < m_rMaterialHasNum && CanAddBatchMaterial(m_rMaterialCondenseCfg))
		{
			m_rMaterialUseNum++;
			UpdateBatchMat();
		}
	}

	private void OnBatchMaterial2MinusBtnClick()
	{
		if (m_srMaterialUseNum > 0)
		{
			m_srMaterialUseNum--;
			UpdateBatchMat();
		}
	}

	private void OnBatchMaterial2AddBtnClick()
	{
		if (m_srMaterialUseNum < m_srMaterialHasNum && CanAddBatchMaterial(m_srMaterialCondenseCfg))
		{
			m_srMaterialUseNum++;
			UpdateBatchMat();
		}
	}

	private void UpdateCurMat()
	{
		if (CanMaterialBatch(m_curbagItem))
		{
			m_chooseBatch = LocalUserConfig.Instance.Data.StarCrystalCondenseAutoChooseBatch;
			m_singleToggleStateCtrl.SetActiveSafely(_1: true);
			m_singleToggleStateCtrl.SetToUIStateExtra(m_chooseBatch ? "Unselected" : "Selected", true, false);
			m_batchToggleStateCtrl.SetActiveSafely(_1: true);
			m_batchToggleStateCtrl.SetToUIStateExtra(m_chooseBatch ? "Selected" : "Unselected", true, false);
		}
		else
		{
			m_chooseBatch = false;
			m_singleToggleStateCtrl.SetActiveSafely(_1: true);
			m_singleToggleStateCtrl.SetToUIStateExtra("Selected", true, false);
			m_batchToggleStateCtrl.SetActiveSafely(_1: false);
		}
		m_matState.SetActiveSafely(!m_chooseBatch);
		m_batchGroup.SetActiveSafely(m_chooseBatch);
		if (m_chooseBatch)
		{
			UpdateBatchMat();
		}
		else
		{
			UpdateSingleMat();
		}
	}

	private void UpdateSingleMat()
	{
		m_prgState.SetToUIStateExtra("normal");
		if (m_curbagItem == null || m_curbagItem.m_count == 0)
		{
			m_matState.SetToUIStateExtra("Empty");
			m_moneyText.text = "";
			m_stateBtn.SetToUIStateExtra("Grey");
			m_progressBarNext.SetActiveSafely(_1: false);
			m_textProgressNext.SetActiveSafely(_1: false);
			m_timeLimitText.SetActiveSafely(_1: false);
			return;
		}
		m_matState.SetToUIStateExtra("Normal");
		m_stateBtn.SetToUIStateExtra("Normal");
		m_progressBarNext.SetActiveSafely(_1: true);
		m_textProgressNext.SetActiveSafely(_1: true);
		m_timeLimitText.SetActiveSafely(_1: true);
		m_txtMatName.text = ConfigDataUtils._0024MGb(m_curbagItem.ItemConfig.ItemNameStrKey);
		m_txtMatDes.text = ConfigDataUtils._0024MGb(m_curbagItem.ItemConfig.ItemDescStrKey);
		bool flag = SpecificMaterialUtility.IsTimeLimitItem(m_curbagItem.m_itemId, out var );
		m_timeLimitText.SetTextSafely();
		m_timeLimitText.SetActiveSafely(flag);
		Transform transform = ((m_itemDummy.transform.childCount > 0) ? m_itemDummy.transform.GetChild(0) : null);
		CommonItemIconUIController commonItemIconUIController = null;
		if (transform != null)
		{
			commonItemIconUIController = transform.GetComponent<CommonItemIconUIController>();
		}
		else
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath));
			PrefabControllerCreater.CreateAllControllers(gameObject);
			gameObject.transform.SetParent(m_itemDummy.transform, worldPositionStays: false);
			commonItemIconUIController = GameObjectUtility.AddControllerToGameObject<CommonItemIconUIController>(gameObject);
			commonItemIconUIController.RegisterDefaultItemClick();
		}
		if (commonItemIconUIController != null)
		{
			commonItemIconUIController.SetItemInfo(m_curbagItem);
			commonItemIconUIController.SetItemCountStr("1");
		}
		m_moneyText.text = "";
		ConfigDataStarCrystalCondense configDataStarCrystalCondense = GameStaticVar.gamePlayer._0024wnD(m_charId, mCfg.SlotType, m_curbagItem.m_itemId);
		if (configDataStarCrystalCondense == null)
		{
			return;
		}
		for (int i = 0; i < configDataStarCrystalCondense.NeedItems.Count; i++)
		{
			if (configDataStarCrystalCondense.NeedItems.get_Item(i).ItemType == ItemType.ItemType_Currency)
			{
				if (PlayerContext.GamePlayer._0024ajD((CurrencyType)configDataStarCrystalCondense.NeedItems.get_Item(i).ItemId) >= configDataStarCrystalCondense.NeedItems.get_Item(i).Count)
				{
					m_moneyText.text = configDataStarCrystalCondense.NeedItems.get_Item(i).Count.ToString();
					break;
				}
				m_moneyText.text = UIUtility.AddColorTag(configDataStarCrystalCondense.NeedItems.get_Item(i).Count.ToString(), Color.red);
				m_stateBtn.SetToUIStateExtra("Grey");
				break;
			}
		}
		m_progressBarNext.fillAmount = (m_fSparkValue + (float)configDataStarCrystalCondense.SparkleAdd) / 100f;
		m_textProgressNext.text = $"+{configDataStarCrystalCondense.SparkleAdd}%";
		if (m_fSparkValue + (float)configDataStarCrystalCondense.SparkleAdd >= 100f)
		{
			m_prgState.SetToUIStateExtra("Full");
		}
	}

	private void UpdateBatchMat()
	{
		if (mCfg == null)
		{
			return;
		}
		if (m_curbagItem == null)
		{
			OnSingleToggleClick();
			return;
		}
		GetLowLevelMaterialCfg();
		if (m_rMaterialUseNum > m_rMaterialHasNum)
		{
			m_rMaterialUseNum = m_rMaterialHasNum;
		}
		if (m_srMaterialUseNum > m_srMaterialHasNum)
		{
			m_srMaterialUseNum = m_srMaterialHasNum;
		}
		int num = Mathf.Max(0, 99 - (int)m_fSparkValue);
		if (m_srMaterialCondenseCfg != null && m_srMaterialCondenseCfg.SparkleAdd > 0)
		{
			m_srMaterialUseNum = Mathf.Min(m_srMaterialUseNum, num / m_srMaterialCondenseCfg.SparkleAdd);
			num -= m_srMaterialUseNum * m_srMaterialCondenseCfg.SparkleAdd;
		}
		if (m_rMaterialCondenseCfg != null && m_rMaterialCondenseCfg.SparkleAdd > 0)
		{
			m_rMaterialUseNum = Mathf.Min(m_rMaterialUseNum, num / m_rMaterialCondenseCfg.SparkleAdd);
		}
		if (m_ssrMaterialItemCtrl == null)
		{
			m_ssrMaterialItemCtrl = CommonItemIconUIController.CreateItemIcon(m_batchMaterial3ItemDummy.transform, m_curbagItem, true, true);
		}
		else
		{
			m_ssrMaterialItemCtrl.SetItemInfo(m_curbagItem);
		}
		m_batchMaterial3NumTxt.text = ((m_curbagItem.m_count > 0) ? "1" : UIUtility.AddColorTag("1", Color.red));
		if (m_srMaterialItemCtrl == null)
		{
			m_srMaterialItemCtrl = CommonItemIconUIController.CreateItemIcon(m_batchMaterial2ItemDummy.transform, null, true, true);
		}
		if (m_srMaterialHasNum > 0)
		{
			BagItem bagItem = PlayerContext.GamePlayer._0024jhD<BagItem>(ItemType.ItemType_Material, m_srMaterialItemCfg.ID);
			m_srMaterialItemCtrl.SetItemInfo(bagItem);
			m_srMaterialItemCtrl.SetDark(_1: false);
		}
		else
		{
			m_srMaterialItemCtrl.SetItemInfo(m_srMaterialItemCfg);
			m_srMaterialItemCtrl.SetDark(_1: true);
		}
		m_batchMaterial2NumTxt.text = m_srMaterialUseNum.ToString();
		if (m_rMaterialItemCtrl == null)
		{
			m_rMaterialItemCtrl = CommonItemIconUIController.CreateItemIcon(m_batchMaterial1ItemDummy.transform, null, true, true);
		}
		if (m_rMaterialHasNum > 0)
		{
			BagItem bagItem2 = PlayerContext.GamePlayer._0024jhD<BagItem>(ItemType.ItemType_Material, m_rMaterialItemCfg.ID);
			m_rMaterialItemCtrl.SetItemInfo(bagItem2);
			m_rMaterialItemCtrl.SetDark(_1: false);
		}
		else
		{
			m_rMaterialItemCtrl.SetItemInfo(m_rMaterialItemCfg);
			m_rMaterialItemCtrl.SetDark(_1: true);
		}
		m_batchMaterial1NumTxt.text = m_rMaterialUseNum.ToString();
		m_batchMaterial1AddBtn.interactable = m_rMaterialUseNum < m_rMaterialHasNum && CanAddBatchMaterial(m_rMaterialCondenseCfg);
		m_batchMaterial2AddBtn.interactable = m_srMaterialUseNum < m_srMaterialHasNum && CanAddBatchMaterial(m_srMaterialCondenseCfg);
		m_batchMaterial1MinusBtn.interactable = m_rMaterialUseNum > 0;
		m_batchMaterial2MinusBtn.interactable = m_srMaterialUseNum > 0;
		float num2 = GetBatchTotalSparkleAdd();
		float num3 = m_fSparkValue + num2;
		m_progressBarNext.fillAmount = Mathf.Clamp01(num3 / 100f);
		m_textProgressNext.text = $"+{num2}%";
		m_progressBarNext.SetActiveSafely(_1: true);
		m_textProgressNext.SetActiveSafely(_1: true);
		m_prgState.SetToUIStateExtra((num3 >= 100f) ? "Full" : "normal", false, false);
		int batchTotalGoldCost = GetBatchTotalGoldCost();
		if (PlayerContext.GamePlayer._0024ajD(CurrencyType.CurrencyType_Gold) >= batchTotalGoldCost)
		{
			m_moneyText.text = batchTotalGoldCost.ToString();
			m_stateBtn.SetToUIStateExtra((m_curbagItem.m_count > 0 && num3 >= 100f) ? "Normal" : "Grey", true, false);
		}
		else
		{
			m_moneyText.text = UIUtility.AddColorTag(batchTotalGoldCost.ToString(), Color.red);
			m_stateBtn.SetToUIStateExtra("Grey", true, false);
		}
	}

	private void GetLowLevelMaterialCfg()
	{
		m_rMaterialCondenseCfg = (m_srMaterialCondenseCfg = null);
		m_rMaterialItemCfg = (m_srMaterialItemCfg = null);
		m_rMaterialHasNum = (m_srMaterialHasNum = 0);
		if (mCfg == null)
		{
			return;
		}
		foreach (KeyValuePair<int, ConfigDataStarCrystalCondense> item in ConfigDataLoader.Instance.GetAllConfigDataStarCrystalCondense())
		{
			if (mCfg.SlotType != item.Value.SlotType)
			{
				continue;
			}
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(item.Value.ConsumeItemID);
			if (configDataItemInfo != null)
			{
				if (configDataItemInfo.Rarity == Rarity.Rarity_R)
				{
					BagItem bagItem = PlayerContext.GamePlayer._0024jhD<BagItem>(ItemType.ItemType_Material, item.Value.ConsumeItemID);
					m_rMaterialCondenseCfg = item.Value;
					m_rMaterialItemCfg = configDataItemInfo;
					m_rMaterialHasNum = bagItem?.m_count ?? 0;
				}
				else if (configDataItemInfo.Rarity == Rarity.Rarity_SR)
				{
					BagItem bagItem2 = PlayerContext.GamePlayer._0024jhD<BagItem>(ItemType.ItemType_Material, item.Value.ConsumeItemID);
					m_srMaterialCondenseCfg = item.Value;
					m_srMaterialItemCfg = configDataItemInfo;
					m_srMaterialHasNum = bagItem2?.m_count ?? 0;
				}
				if (m_rMaterialItemCfg != null && m_srMaterialItemCfg != null)
				{
					break;
				}
			}
		}
		if (m_curbagItem != null)
		{
			if (m_rMaterialItemCfg != null && m_rMaterialItemCfg.ID == m_curbagItem.m_itemId)
			{
				m_rMaterialHasNum = Mathf.Max(0, m_rMaterialHasNum - 1);
			}
			if (m_srMaterialItemCfg != null && m_srMaterialItemCfg.ID == m_curbagItem.m_itemId)
			{
				m_srMaterialHasNum = Mathf.Max(0, m_srMaterialHasNum - 1);
			}
		}
	}

	private Rarity GetMaterialRarity(int _1)
	{
		return ConfigDataLoader.Instance.GetConfigDataItemInfo(_1)?.Rarity ?? Rarity.Rarity_None;
	}

	private bool CanMaterialBatch(BagItem _1)
	{
		if (_1 == null)
		{
			return false;
		}
		Rarity materialRarity = GetMaterialRarity(_1.m_itemId);
		if (materialRarity != Rarity.Rarity_R && materialRarity != Rarity.Rarity_SR)
		{
			return materialRarity == Rarity.Rarity_SSR;
		}
		return true;
	}

	private bool CanAddBatchMaterial(ConfigDataStarCrystalCondense _1)
	{
		if (_1 == null || m_fSparkValue + (float)GetBatchTotalSparkleAdd() >= 100f)
		{
			return false;
		}
		int num = ((m_rMaterialCondenseCfg != null) ? (m_rMaterialCondenseCfg.SparkleAdd * m_rMaterialUseNum) : 0) + ((m_srMaterialCondenseCfg != null) ? (m_srMaterialCondenseCfg.SparkleAdd * m_srMaterialUseNum) : 0);
		return m_fSparkValue + (float)num + (float)_1.SparkleAdd < 100f;
	}

	private int GetMaterialCondenseCurrencyCost(ConfigDataStarCrystalCondense _1, CurrencyType _1)
	{
		if (_1 == null)
		{
			return 0;
		}
		for (int i = 0; i < _1.NeedItems.Count; i++)
		{
			if (_1.NeedItems.get_Item(i).ItemType == ItemType.ItemType_Currency && _1.NeedItems.get_Item(i).ItemId == (int)_1)
			{
				return _1.NeedItems.get_Item(i).Count;
			}
		}
		return 0;
	}

	public int GetBatchTotalSparkleAdd()
	{
		ConfigDataStarCrystalCondense configDataStarCrystalCondense = ((mCfg != null && m_curbagItem != null) ? GameStaticVar.gamePlayer._0024wnD(m_charId, mCfg.SlotType, m_curbagItem.m_itemId) : null);
		int num = ((m_rMaterialCondenseCfg != null) ? m_rMaterialCondenseCfg.SparkleAdd : 0);
		int num2 = ((m_srMaterialCondenseCfg != null) ? m_srMaterialCondenseCfg.SparkleAdd : 0);
		int num3 = configDataStarCrystalCondense?.SparkleAdd ?? 0;
		return num * m_rMaterialUseNum + num2 * m_srMaterialUseNum + num3;
	}

	public int GetBatchTotalGoldCost()
	{
		if (mCfg == null || m_curbagItem == null)
		{
			return 0;
		}
		ConfigDataStarCrystalCondense configDataStarCrystalCondense = GameStaticVar.gamePlayer._0024wnD(m_charId, mCfg.SlotType, m_curbagItem.m_itemId);
		return GetMaterialCondenseCurrencyCost(configDataStarCrystalCondense, CurrencyType.CurrencyType_Gold) + ((m_rMaterialUseNum > 0) ? (m_rMaterialUseNum * GetMaterialCondenseCurrencyCost(m_rMaterialCondenseCfg, CurrencyType.CurrencyType_Gold)) : 0) + ((m_srMaterialUseNum > 0) ? (m_srMaterialUseNum * GetMaterialCondenseCurrencyCost(m_srMaterialCondenseCfg, CurrencyType.CurrencyType_Gold)) : 0);
	}

	public void GetLowLevelMaterialUseNum(List<BagItem> _1)
	{
		if (_1 != null)
		{
			_1.Clear();
			if (m_srMaterialUseNum > 0 && m_srMaterialItemCfg != null)
			{
				_1.Add(new BagItem(m_srMaterialItemCfg.ItemType, m_srMaterialItemCfg.ID, m_srMaterialUseNum));
			}
			if (m_rMaterialUseNum > 0 && m_rMaterialItemCfg != null)
			{
				_1.Add(new BagItem(m_rMaterialItemCfg.ItemType, m_rMaterialItemCfg.ID, m_rMaterialUseNum));
			}
		}
	}

	private void GetUseNum(int _1, int _1, int _1, out int _1, out int _1)
	{
		_1 = (_1 = 0);
		if (_1 <= 0)
		{
			return;
		}
		int num = 10;
		int num2 = 30;
		_1 = Mathf.Min(_1, _1 / num2);
		_1 -= _1;
		_1 -= _1 * num2;
		_1 = Mathf.Min(_1, _1 / num);
		_1 -= _1;
		_1 -= _1 * num;
		if (_1 == 0)
		{
			return;
		}
		if (_1 > 0)
		{
			if (_1 > 0)
			{
				if (num - _1 > num2 - (_1 + _1 * num))
				{
					_1++;
					_1 = 0;
				}
				else
				{
					_1++;
				}
			}
			else
			{
				_1++;
				_1 = 0;
			}
		}
		else if (_1 > 0)
		{
			_1++;
		}
	}

	private List<int> BoxItemIds()
	{
		if (m_boxItemIds == null)
		{
			string stringValue = ConfigDataLoader.Instance.GetConfigDataConfigableConst(616).StringValue;
			m_boxItemIds = StringSplitUtility.SplitInt(stringValue, '/');
		}
		return m_boxItemIds;
	}
}
