using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Guide;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class HuanShouCrystalStrengthenUIController : UIControllerBase
{
	public enum UIType
	{
		Strengthen,
		Evolve,
		Decompose
	}

	private bool m_isBlockSendStrengthenReq;

	private bool m_hasLongPressTriggered;

	private HuanShouCrystalGrowUITab m_currUITab;

	private UIType m_uiType;

	private SBSectHuanShouCrystalInstance m_crystal;

	private ConfigDataSBSectHuanShouCrystalStrengthenExpInfo m_strengthenMaterialCfg;

	public HuanShouCrystalGrowCrystalUIController m_crystalCtrl;

	public HuanShouCrystalGrowDecomposeItemUIController m_decomposeItemCtrl;

	private HuanShouSignGroupUIController m_signGroupCtrl;

	private HuanShouPropertyGroupUIController m_propertyGroupCtrl;

	private CommonItemIconUIController m_strengthenCostItemCtrl;

	public List<SBSectHuanShouCrystalInstance> chooseDecomposeCrystals;

	private List<HuanShouAbilityItemUIController> m_abilityCtrls = new List<HuanShouAbilityItemUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rootStateCtrl;

	[AutoBind("./CenterGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_centerGroup;

	[AutoBind("./CenterGroup/BottomGroup/ProgressGroup/NameGroup/ItemNameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_crystalNameTxt;

	[AutoBind("./CenterGroup/BottomGroup/ProgressGroup/LevelGoup/LevelNumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_crystalLevelTxt;

	[AutoBind("./CenterGroup/BottomGroup/ProgressGroup/OneToFourGroup/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_crystalProgressBarTxt;

	[AutoBind("./CenterGroup/BottomGroup/ProgressGroup/ProgressBar/ActivateBG", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_crystalProgressBar;

	[AutoBind("./CenterGroup/BottomGroup/ProgressGroup/ProgressBar", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_crystalProgressBarStateCtrl;

	[AutoBind("./CenterGroup/BottomGroup/ProgressGroup/OneToFourGroup/OrderGroup/Order1", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_crystalStageStateCtrl_1;

	[AutoBind("./CenterGroup/BottomGroup/ProgressGroup/OneToFourGroup/OrderGroup/Order1/BG1", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_crystalStageStateBgCtrl_1;

	[AutoBind("./CenterGroup/BottomGroup/ProgressGroup/OneToFourGroup/OrderGroup/Order2", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_crystalStageStateCtrl_2;

	[AutoBind("./CenterGroup/BottomGroup/ProgressGroup/OneToFourGroup/OrderGroup/Order2/BG2", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_crystalStageStateBgCtrl_2;

	[AutoBind("./CenterGroup/BottomGroup/ProgressGroup/OneToFourGroup/OrderGroup/Order3", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_crystalStageStateCtrl_3;

	[AutoBind("./CenterGroup/BottomGroup/ProgressGroup/OneToFourGroup/OrderGroup/Order3/BG3", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_crystalStageStateBgCtrl_3;

	[AutoBind("./CenterGroup/BottomGroup/ProgressGroup/OneToFourGroup/OrderGroup/Order4", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_crystalStageStateCtrl_4;

	[AutoBind("./CenterGroup/BottomGroup/ProgressGroup/OneToFourGroup/OrderGroup/Order4/BG4", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_crystalStageStateBgCtrl_4;

	[AutoBind("./CenterGroup/BottomGroup/ProgressGroup/OneToFourGroup/OrderGroup/Line1", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_crystalStageLineStateCtrl_1to2;

	[AutoBind("./CenterGroup/BottomGroup/ProgressGroup/OneToFourGroup/OrderGroup/Line2", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_crystalStageLineStateCtrl_2to3;

	[AutoBind("./CenterGroup/BottomGroup/ProgressGroup/OneToFourGroup/OrderGroup/Line3", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_crystalStageLineStateCtrl_3to4;

	[AutoBind("./RightGroup/TopPropertyGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_topPropertyGroup;

	[AutoBind("./RightGroup/ScrollView/Viewport/Content/BasicGroup2/AttributeGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_attributeGroup;

	[AutoBind("./RightGroup/ScrollView/Viewport/Content/CrystalVocabularyGroup2/TopTitleGroup/SearchButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_libraryBtn;

	[AutoBind("./RightGroup/ScrollView/Viewport/Content/CrystalVocabularyGroup2/VertGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_abilityGroup;

	[AutoBind("./RightGroup/ScrollView/Viewport/Content/CrystalVocabularyGroup2/VertGroup/Verb1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_abilityPrefab;

	[AutoBind("./RightGroup/ButtonGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_btnGroupStateCtrl;

	[AutoBind("./RightGroup/ButtonGroup/OneLevelUpButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_oneLevelBtn;

	[AutoBind("./RightGroup/ButtonGroup/OneStepLevelUpButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_oneKeyBtn;

	[AutoBind("./RightGroup/ButtonGroup/LevelConsumptionGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_costItemGroup;

	[AutoBind("./RightGroup/ButtonGroup/LevelConsumptionGroup/TopTitleGroup/ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_costItemDummy;

	[AutoBind("./RightGroup/ButtonGroup/CostGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_evolveBtnTipTxt;

	[AutoBind("./RightGroup/ButtonGroup/EnvolveButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_evolveBtn;

	[AutoBind("./RightGroup/ButtonGroup/EvolveConsumptionGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_evolveCostGroup;

	[AutoBind("./RightGroup/ButtonGroup/EvolveConsumptionGroup/TopTitleGroup/CostGroup", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_evolveCostItemBtn;

	[AutoBind("./RightGroup/ButtonGroup/EvolveConsumptionGroup/TopTitleGroup/CostGroup/CoinImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_evolveCostImg;

	[AutoBind("./RightGroup/ButtonGroup/EvolveConsumptionGroup/TopTitleGroup/CostGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_evolveCostTxt;

	[AutoBind("./RightGroup/ButtonGroup/DissolveButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_decomposeBtn;

	[AutoBind("./RightGroup/ButtonGroup/DissolveButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_decomposeBtnStateCtrl;

	public UIType uiType
	{
		get
		{
			return m_uiType;
		}
		set
		{
			m_uiType = value;
		}
	}

	public long crystalInstanceId
	{
		get
		{
			if (m_crystal == null)
			{
				return 0L;
			}
			return m_crystal._0024vne();
		}
	}

	public int crystalStage
	{
		get
		{
			if (m_crystal == null)
			{
				return 1;
			}
			return m_crystal._0024wne() + 1;
		}
	}

	public event Action<ItemType, int, int> EventOnShowItemGetPath;

	public event Action EventOnRefreshCrystal;

	public event Action<long> EventOnDecomposeSuccess;

	public event Action<SBSectHuanShouCrystalInstance> EventOnEvolveSuccess;

	public event Action<SBSectHuanShouCrystalInstance> EventOnStrengthenSuccess;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_oneLevelBtn", OnOneLevelBtnClick);
		SetButtonClickListener("m_oneKeyBtn", OnOneKeyBtnClick);
		SetButtonClickListener("m_evolveBtn", OnEvolveBtnClick);
		SetButtonClickListener("m_evolveCostItemBtn", OnEvolveMaterialClick);
		SetButtonClickListener("m_decomposeBtn", OnDecomposeBtnClick);
		m_strengthenCostItemCtrl = CommonItemIconUIController.CreateItemIcon(m_costItemDummy.transform, null);
		LongPressButton longPressButton = m_strengthenCostItemCtrl.GetComponent<LongPressButton>() ?? m_strengthenCostItemCtrl.gameObject.AddComponent<LongPressButton>();
		longPressButton.m_longPressThreshhold = 0.5f;
		longPressButton.m_longPressingTriggerTimeGap = 0.15f;
		longPressButton.onLongPressStart.AddListener(OnStrengthenLongPressStart);
		longPressButton.onLongPressing.AddListener(OnStrengthenLongPressing);
		longPressButton.onLongPressEnd.AddListener(OnStrengthenLongPressEnd);
		longPressButton.onClick.AddListener(OnStrengthenMaterialItemClick);
		m_signGroupCtrl = HuanShouSignGroupUIController.Create(m_topPropertyGroup);
		m_propertyGroupCtrl = HuanShouPropertyGroupUIController.Create(m_attributeGroup);
		m_abilityPrefab.SetActiveSafely(p2: false);
	}

	private void OnDisable()
	{
		StopAllCoroutines();
	}

	public override void Clear()
	{
		base.Clear();
		EventOnShowItemGetPath = null;
		EventOnRefreshCrystal = null;
		EventOnDecomposeSuccess = null;
		EventOnEvolveSuccess = null;
		EventOnStrengthenSuccess = null;
		m_crystal = null;
		for (int i = 0; i < m_abilityCtrls.Count; i++)
		{
			m_abilityCtrls.get_Item(i).Clear();
		}
	}

	public UIProcess GetUIProcess(bool p1, bool p2 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_rootStateCtrl, p1 ? "Show" : "Close", p3: false, p2);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	public void RefreshView(HuanShouCrystalGrowUITab p1, SBSectHuanShouCrystalInstance p2)
	{
		m_currUITab = p1;
		m_crystal = p2;
		m_uiType = ((m_currUITab == HuanShouCrystalGrowUITab.Decompose) ? UIType.Decompose : (IsCrystalLevelCanEvolve() ? UIType.Evolve : UIType.Strengthen));
		RefreshBasicInfo();
		RefreshEvolveStage();
		RefreshMaterials();
		RefreshProperty();
		RefreshSign();
		RefreshAbility();
		RefreshBtnGroup();
	}

	private void RefreshBasicInfo()
	{
		if (m_currUITab != HuanShouCrystalGrowUITab.Decompose)
		{
			m_centerGroup.SetActiveSafely(p2: true);
			if (EventOnRefreshCrystal != null)
			{
				EventOnRefreshCrystal();
			}
			if (m_crystal != null)
			{
				ConfigDataSBSectHuanShouCrystalInfo configDataSBSectHuanShouCrystalInfo = m_crystal._0024Une();
				if (configDataSBSectHuanShouCrystalInfo != null)
				{
					m_crystalNameTxt.text = configDataSBSectHuanShouCrystalInfo.Name;
					int num = m_crystal._0024Vne();
					int num2 = Mathf.Max(num, configDataSBSectHuanShouCrystalInfo.GetMaxLevel(m_crystal._0024wne()));
					m_crystalLevelTxt.text = $"{num}/{num2}";
					int num3 = m_crystal._0024xne();
					int num4 = 0;
					ConfigDataSBSectHuanShouCrystalStrengthenInfo value = null;
					ConfigDataSBSectHuanShouCrystalStrengthenInfo.s_Level2ConfDict.TryGetValue(num, out value);
					if (value != null)
					{
						num4 = value.NeedExp;
					}
					m_crystalProgressBarTxt.text = $"{Mathf.Min(num3, num4)}/{num4}";
					m_crystalProgressBar.fillAmount = ((num4 > 0) ? ((float)num3 / (float)num4) : 1f);
					return;
				}
			}
			m_crystalNameTxt.text = "";
			m_crystalLevelTxt.text = "0/0";
			m_crystalProgressBarTxt.text = "0/0";
			m_crystalProgressBar.fillAmount = 0f;
			return;
		}
		m_centerGroup.SetActiveSafely(p2: false);
		if (m_decomposeItemCtrl != null)
		{
			ItemInfo decomposeItem = GetDecomposeItem(1);
			if (decomposeItem != null)
			{
				ItemInfo itemInfo = new ItemInfo(decomposeItem);
				itemInfo.Count = GetTotalDecomposeProductNum();
				m_decomposeItemCtrl.Refresh(itemInfo);
			}
			else
			{
				m_decomposeItemCtrl.Refresh(null);
			}
		}
	}

	private void RefreshEvolveStage()
	{
		if (m_currUITab != HuanShouCrystalGrowUITab.Decompose)
		{
			int num = crystalStage;
			bool flag = IsCrystalLevelCanEvolve();
			m_crystalStageStateCtrl_1.SetToUIStateExtra("Normal", p2: true, p3: false);
			m_crystalStageStateBgCtrl_1.SetToUIStateExtra("Normal", p2: true, p3: false);
			CommonUIStateController crystalStageStateCtrl_ = m_crystalStageStateCtrl_2;
			string p;
			if ((num == 1) & flag)
			{
				p = "Available";
			}
			else
			{
				p = ((num >= 2) ? "Normal" : "Normal");
			}
			crystalStageStateCtrl_.SetToUIStateExtra(p, p2: true, p3: false);
			CommonUIStateController crystalStageStateBgCtrl_ = m_crystalStageStateBgCtrl_2;
			string p2;
			if ((num == 1) & flag)
			{
				p2 = "Normal";
			}
			else
			{
				p2 = ((num >= 2) ? "Normal" : "Gray");
			}
			crystalStageStateBgCtrl_.SetToUIStateExtra(p2, p2: true, p3: false);
			CommonUIStateController crystalStageStateCtrl_2 = m_crystalStageStateCtrl_3;
			string p3;
			if ((num == 2) & flag)
			{
				p3 = "Available";
			}
			else
			{
				p3 = ((num >= 3) ? "Normal" : "Normal");
			}
			crystalStageStateCtrl_2.SetToUIStateExtra(p3, p2: true, p3: false);
			CommonUIStateController crystalStageStateBgCtrl_2 = m_crystalStageStateBgCtrl_3;
			string p4;
			if ((num == 2) & flag)
			{
				p4 = "Normal";
			}
			else
			{
				p4 = ((num >= 3) ? "Normal" : "Gray");
			}
			crystalStageStateBgCtrl_2.SetToUIStateExtra(p4, p2: true, p3: false);
			CommonUIStateController crystalStageStateCtrl_3 = m_crystalStageStateCtrl_4;
			string p5;
			if ((num == 3) & flag)
			{
				p5 = "Available";
			}
			else
			{
				p5 = ((num >= 4) ? "Normal" : "Normal");
			}
			crystalStageStateCtrl_3.SetToUIStateExtra(p5, p2: true, p3: false);
			CommonUIStateController crystalStageStateBgCtrl_3 = m_crystalStageStateBgCtrl_4;
			string p6;
			if ((num == 3) & flag)
			{
				p6 = "Normal";
			}
			else
			{
				p6 = ((num >= 4) ? "Normal" : "Gray");
			}
			crystalStageStateBgCtrl_3.SetToUIStateExtra(p6, p2: true, p3: false);
			m_crystalStageLineStateCtrl_1to2.SetToUIStateExtra((num >= 2) ? "Normal" : "Gray", p2: true);
			m_crystalStageLineStateCtrl_2to3.SetToUIStateExtra((num >= 3) ? "Normal" : "Gray", p2: true);
			m_crystalStageLineStateCtrl_3to4.SetToUIStateExtra((num >= 4) ? "Normal" : "Gray", p2: true);
		}
	}

	private void RefreshMaterials()
	{
		if (m_uiType == UIType.Strengthen)
		{
			ConfigDataItemInfo strengthenMaterial = GetStrengthenMaterial();
			if (strengthenMaterial != null)
			{
				m_costItemGroup.SetActiveSafely(p2: true);
				m_strengthenCostItemCtrl.SetItemInfo(strengthenMaterial);
				long itemNum = BagUtilty.GetItemNum(strengthenMaterial.ID, strengthenMaterial.ItemType);
				m_strengthenCostItemCtrl.SetItemCountStr(itemNum.ToString());
			}
			else
			{
				m_costItemGroup.SetActiveSafely(p2: false);
			}
		}
		else if (m_uiType == UIType.Evolve)
		{
			ConfigDataSBSectHuanShouCrystalEvolutionInfo evolveInfoCfg = HuanShouUtils.GetEvolveInfoCfg(m_crystal);
			ItemInfo itemInfo = ((evolveInfoCfg != null && evolveInfoCfg.NeedItem.Count > 0) ? evolveInfoCfg.NeedItem.get_Item(0) : null);
			if (itemInfo != null)
			{
				m_evolveCostGroup.SetActiveSafely(p2: true);
				UIUtility.SetItemIcon(m_evolveCostImg, itemInfo.ItemId, itemInfo.ItemType);
				long itemNum2 = BagUtilty.GetItemNum(itemInfo.ItemId, itemInfo.ItemType);
				int count = itemInfo.Count;
				UIUtility.SetNumberTextColor(m_evolveCostTxt, (int)itemNum2, count);
			}
			else
			{
				m_evolveCostGroup.SetActiveSafely(p2: false);
				m_evolveCostImg.sprite = null;
				m_evolveCostTxt.text = "";
			}
		}
	}

	private void RefreshProperty()
	{
		m_propertyGroupCtrl.Refresh(m_crystal);
	}

	private void RefreshSign()
	{
		m_signGroupCtrl.Refresh(m_crystal);
	}

	private void RefreshAbility()
	{
		int num = 4;
		int num2 = num - m_abilityCtrls.Count;
		for (int i = 0; i < num2; i++)
		{
			HuanShouAbilityItemUIController item = GameObjectUtility.AddControllerToGameObject<HuanShouAbilityItemUIController>(GameObjectInstanteUtil.Instantiate(m_abilityPrefab, m_abilityGroup.transform, p3: false));
			m_abilityCtrls.Add(item);
		}
		for (int j = 0; j < m_abilityCtrls.Count; j++)
		{
			m_abilityCtrls.get_Item(j).SetActiveSafely(j < num);
			if (j < num)
			{
				m_abilityCtrls.get_Item(j).Refresh(j, m_crystal);
			}
		}
	}

	private void RefreshBtnGroup()
	{
		m_libraryBtn.SetActiveSafely(m_crystal != null);
		if (m_uiType == UIType.Strengthen)
		{
			m_btnGroupStateCtrl.SetToUIStateExtra("QiangHua", p2: true);
		}
		else if (m_uiType == UIType.Evolve)
		{
			m_btnGroupStateCtrl.SetToUIStateExtra("JinHua", p2: true);
			if (IsReputationLevelCanEvolve())
			{
				m_evolveBtnTipTxt.text = "";
				return;
			}
			ConfigDataSBSectHuanShouCrystalEvolutionCommonInfo configDataSBSectHuanShouCrystalEvolutionCommonInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouCrystalEvolutionCommonInfo(crystalStage);
			if (configDataSBSectHuanShouCrystalEvolutionCommonInfo != null)
			{
				m_evolveBtnTipTxt.text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_SBSectMsg9), UIUtility.GetComplexChineseNumber(configDataSBSectHuanShouCrystalEvolutionCommonInfo.UnlockSectLevel));
			}
			else
			{
				m_evolveBtnTipTxt.text = "";
			}
		}
		else if (m_uiType == UIType.Decompose)
		{
			m_btnGroupStateCtrl.SetToUIStateExtra("Dissolve", p2: true);
			bool flag = GetTotalDecomposeProductNum() > 0;
			m_decomposeBtnStateCtrl.SetToUIStateExtra(flag ? "Normal" : "Gray", p2: true);
		}
	}

	private void OnOneLevelBtnClick(UIControllerBase p1)
	{
		if (m_crystal == null)
		{
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024thb(StringTableId.StringTableId_SBSectMsg8));
		}
		else
		{
			if (m_crystal._0024Une() == null)
			{
				return;
			}
			ConfigDataSBSectHuanShouCrystalInfo configDataSBSectHuanShouCrystalInfo = m_crystal._0024Une();
			int num = m_crystal._0024Vne();
			int num2 = ((configDataSBSectHuanShouCrystalInfo.MaxLevel.Count <= 0) ? 1 : configDataSBSectHuanShouCrystalInfo.MaxLevel.get_Item(configDataSBSectHuanShouCrystalInfo.MaxLevel.Count - 1));
			if (num >= num2)
			{
				TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024thb(StringTableId.StringTableId_SBSectMsg13));
			}
			else
			{
				if (!IsStrengthenMaterialEnough(1, p2: true))
				{
					return;
				}
				int num3 = m_crystal._0024xne();
				int num4 = 0;
				ConfigDataSBSectHuanShouCrystalStrengthenInfo value = null;
				ConfigDataSBSectHuanShouCrystalStrengthenInfo.s_Level2ConfDict.TryGetValue(num, out value);
				if (value != null)
				{
					num4 = value.NeedExp;
				}
				int num5 = num4 - num3;
				if (num5 <= 0)
				{
					Debug.LogErrorFormat("[HuanShouCrystalStrengthen]LevelUp useExp={0}", num5);
					return;
				}
				int num6 = 1;
				ConfigDataItemInfo strengthenMaterial = GetStrengthenMaterial();
				if (strengthenMaterial != null)
				{
					ConfigDataSBSectHuanShouCrystalStrengthenExpInfo strengthenExpCfg = GetStrengthenExpCfg();
					if (strengthenExpCfg.Exp > 0)
					{
						num6 = ((num5 % strengthenExpCfg.Exp == 0) ? (num5 / strengthenExpCfg.Exp) : (num5 / strengthenExpCfg.Exp + 1));
					}
					long itemNum = BagUtilty.GetItemNum(strengthenMaterial.ID, strengthenMaterial.ItemType);
					if (num6 > itemNum)
					{
						num6 = (int)itemNum;
					}
					SendStrengthenReq(num6, OnSendStrengthenSuccess);
				}
			}
		}
	}

	private void OnOneKeyBtnClick(UIControllerBase p1)
	{
		if (m_crystal == null)
		{
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024thb(StringTableId.StringTableId_SBSectMsg8));
		}
		else
		{
			if (m_crystal._0024Une() == null)
			{
				return;
			}
			ConfigDataSBSectHuanShouCrystalInfo configDataSBSectHuanShouCrystalInfo = m_crystal._0024Une();
			int num = m_crystal._0024Vne();
			int num2 = ((configDataSBSectHuanShouCrystalInfo.MaxLevel.Count <= 0) ? 1 : configDataSBSectHuanShouCrystalInfo.MaxLevel.get_Item(configDataSBSectHuanShouCrystalInfo.MaxLevel.Count - 1));
			if (num >= num2)
			{
				TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024thb(StringTableId.StringTableId_SBSectMsg13));
			}
			else
			{
				if (!IsStrengthenMaterialEnough(1, p2: true))
				{
					return;
				}
				int num3 = m_crystal._0024xne();
				int num4 = 0;
				int num5 = num2;
				int p2 = crystalStage;
				ConfigDataSBSectHuanShouCrystalEvolutionCommonInfo configDataSBSectHuanShouCrystalEvolutionCommonInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouCrystalEvolutionCommonInfo(p2);
				if (configDataSBSectHuanShouCrystalEvolutionCommonInfo != null)
				{
					num5 = configDataSBSectHuanShouCrystalEvolutionCommonInfo.NeedLevel;
				}
				for (int i = num; i < num5; i++)
				{
					ConfigDataSBSectHuanShouCrystalStrengthenInfo value = null;
					ConfigDataSBSectHuanShouCrystalStrengthenInfo.s_Level2ConfDict.TryGetValue(i, out value);
					if (value != null)
					{
						num4 += value.NeedExp;
					}
				}
				int num6 = num4 - num3;
				if (num6 <= 0)
				{
					Debug.LogErrorFormat("[HuanShouCrystalStrengthen]LevelUp useExp={0}", num6);
					return;
				}
				int num7 = 1;
				ConfigDataItemInfo strengthenMaterial = GetStrengthenMaterial();
				if (strengthenMaterial != null)
				{
					ConfigDataSBSectHuanShouCrystalStrengthenExpInfo strengthenExpCfg = GetStrengthenExpCfg();
					if (strengthenExpCfg.Exp > 0)
					{
						num7 = ((num6 % strengthenExpCfg.Exp == 0) ? (num6 / strengthenExpCfg.Exp) : (num6 / strengthenExpCfg.Exp + 1));
					}
					long itemNum = BagUtilty.GetItemNum(strengthenMaterial.ID, strengthenMaterial.ItemType);
					if (num7 > itemNum)
					{
						num7 = (int)itemNum;
					}
					SendStrengthenReq(num7, OnSendStrengthenSuccess);
				}
			}
		}
	}

	private void OnSendStrengthenSuccess(int p1, float p2)
	{
		StopAllCoroutines();
		if (m_crystal == null)
		{
			RefreshView(m_currUITab, m_crystal);
			return;
		}
		int p3 = Mathf.Clamp(m_crystal._0024Vne() - p1, 0, 5);
		int num = m_crystal._0024xne();
		int num2 = 0;
		ConfigDataSBSectHuanShouCrystalStrengthenInfo value = null;
		ConfigDataSBSectHuanShouCrystalStrengthenInfo.s_Level2ConfDict.TryGetValue(m_crystal._0024Vne(), out value);
		if (value != null)
		{
			num2 = value.NeedExp;
		}
		float p4 = ((num2 > 0) ? ((float)num / (float)num2) : 1f);
		StartCoroutine(UIUtility.AddProgressBar(m_crystalProgressBar, p2, p4, p3, 0.15f, () =>
		{
			RefreshBasicInfo();
			PlayLevelUpEffect();
		}, 0.1f, () =>
		{
			RefreshView(m_currUITab, m_crystal);
		}));
	}

	private void OnStrengthenMaterialItemClick()
	{
		if (m_crystal != null && m_crystal._0024Une() != null && !IsStrengthenLevelFull(p1: false) && IsStrengthenMaterialEnough(1))
		{
			m_isBlockSendStrengthenReq = false;
			SendStrengthenReq(1, (int p1, float p2) =>
			{
				RefreshView(m_currUITab, m_crystal);
				if (m_crystal != null && m_crystal._0024Vne() > p1)
				{
					PlayLevelUpEffect();
				}
			});
		}
		else
		{
			ConfigDataItemInfo strengthenMaterial = GetStrengthenMaterial();
			if (strengthenMaterial != null)
			{
				ShowItemGetPath(strengthenMaterial.ItemType, strengthenMaterial.ID, 1);
			}
		}
	}

	private void OnStrengthenLongPressStart()
	{
		m_hasLongPressTriggered = true;
		m_isBlockSendStrengthenReq = false;
		TryContinueStrengthen();
	}

	private void OnStrengthenLongPressing()
	{
		m_hasLongPressTriggered = true;
		TryContinueStrengthen();
	}

	private void OnStrengthenLongPressEnd()
	{
		m_hasLongPressTriggered = false;
	}

	private void TryContinueStrengthen()
	{
		if (!m_hasLongPressTriggered || m_isBlockSendStrengthenReq || Singleton<GuideManager>.Instance.isGuiding || IsCrystalLevelCanEvolve() || IsStrengthenLevelFull(p1: true) || !IsStrengthenMaterialEnough(1, p2: true))
		{
			return;
		}
		SendStrengthenReq(1, (int p1, float p2) =>
		{
			RefreshView(m_currUITab, m_crystal);
			if (m_crystal != null && m_crystal._0024Vne() > p1)
			{
				PlayLevelUpEffect();
			}
			TryContinueStrengthen();
		});
	}

	private void SendStrengthenReq(int p1, Action<int, float> p2 = null, Action p3 = null)
	{
		Debug.Log($"[HuanShouCrystalStrengthen]SendStrengthenReq");
		if (m_isBlockSendStrengthenReq || m_crystal == null)
		{
			return;
		}
		Debug.Log($"[HuanShouCrystalStrengthen]SendStrengthenReq useNum={p1}");
		if (p1 > SelfBuildHelper4HuanShou.s_HuanShouCrystalStrengthenMaxUseItemCount)
		{
			p1 = SelfBuildHelper4HuanShou.s_HuanShouCrystalStrengthenMaxUseItemCount;
			Debug.Log($"[HuanShouCrystalStrengthen]SendStrengthenReq useNum too much,force={p1}");
		}
		List<ItemInfo> list = new List<ItemInfo>();
		ConfigDataItemInfo strengthenMaterial = GetStrengthenMaterial();
		if (strengthenMaterial != null)
		{
			list.Add(new ItemInfo
			{
				ItemId = strengthenMaterial.ID,
				ItemType = strengthenMaterial.ItemType,
				Count = p1
			});
		}
		int prevLevel = m_crystal._0024Vne();
		float prevProgress = m_crystalProgressBar.fillAmount;
		m_hasLongPressTriggered = false;
		m_isBlockSendStrengthenReq = true;
		new SBSectHuanShouCrystalStrengthenReqNetTask(m_crystal._0024vne(), m_crystal._0024Wne(), list).Send((SBSectHuanShouCrystalStrengthenReqNetTask sBSectHuanShouCrystalStrengthenReqNetTask) =>
		{
			m_isBlockSendStrengthenReq = false;
			if (sBSectHuanShouCrystalStrengthenReqNetTask.Result == 0)
			{
				if (p2 != null)
				{
					p2(prevLevel, prevProgress);
				}
				if (EventOnStrengthenSuccess != null)
				{
					EventOnStrengthenSuccess(m_crystal);
				}
			}
			else if (p3 != null)
			{
				p3();
			}
		});
	}

	private void PlayLevelUpEffect()
	{
		m_crystalProgressBarStateCtrl.SetToUIStateExtra("LevelUp");
		if (m_crystalCtrl != null)
		{
			m_crystalCtrl.PlayLevelUpAnim();
		}
	}

	private void OnEvolveBtnClick(UIControllerBase p1)
	{
		if (CanCrystalEvolve(p1: true))
		{
			HuanShouCrystalCiTiaoLibraryUITask.StartTask(HuanShouCiTiaoLibraryUIType.Optional, crystalInstanceId, OnEvolveSuccessCallback);
		}
	}

	private void OnEvolveSuccessCallback()
	{
		if (m_crystalCtrl != null)
		{
			m_crystalCtrl.PlayEvolveAnim(() =>
			{
				RefreshView(m_currUITab, m_crystal);
				PlayEvolveEffect();
				if (EventOnEvolveSuccess != null)
				{
					EventOnEvolveSuccess(m_crystal);
				}
			});
		}
		else
		{
			RefreshView(m_currUITab, m_crystal);
			PlayEvolveEffect();
			if (EventOnEvolveSuccess != null)
			{
				EventOnEvolveSuccess(m_crystal);
			}
		}
	}

	private void PlayEvolveEffect(Action p1 = null)
	{
		CommonUIStateController commonUIStateController = null;
		switch (crystalStage)
		{
		case 1:
			commonUIStateController = m_crystalStageStateCtrl_1;
			break;
		case 2:
			commonUIStateController = m_crystalStageStateCtrl_2;
			break;
		case 3:
			commonUIStateController = m_crystalStageStateCtrl_3;
			break;
		case 4:
			commonUIStateController = m_crystalStageStateCtrl_4;
			break;
		}
		if (commonUIStateController != null)
		{
			commonUIStateController.SetToUIStateExtra("Update", p2: false, p3: true, (bool flag) =>
			{
				if (p1 != null)
				{
					p1();
				}
			});
		}
		else if (p1 != null)
		{
			p1();
		}
	}

	private void OnEvolveMaterialClick(UIControllerBase p1)
	{
		ConfigDataSBSectHuanShouCrystalEvolutionInfo evolveInfoCfg = HuanShouUtils.GetEvolveInfoCfg(m_crystal);
		ItemInfo itemInfo = ((evolveInfoCfg != null && evolveInfoCfg.NeedItem.Count > 0) ? evolveInfoCfg.NeedItem.get_Item(0) : null);
		if (itemInfo != null)
		{
			ShowItemGetPath(itemInfo.ItemType, itemInfo.ItemId, 1);
		}
	}

	private void OnDecomposeBtnClick(UIControllerBase p1)
	{
		if (GetTotalDecomposeProductNum() > 0)
		{
			MessageBox.Show(StringTableId.StringTableId_SBSectHuanShouCrystalDecomposeConfirmDialog, ConfirmDecompose, null);
		}
	}

	private void ConfirmDecompose()
	{
		long currCrystalInsId = crystalInstanceId;
		List<long> list = new List<long>(chooseDecomposeCrystals.Count);
		for (int i = 0; i < chooseDecomposeCrystals.Count; i++)
		{
			if (chooseDecomposeCrystals.get_Item(i) != null)
			{
				list.Add(chooseDecomposeCrystals.get_Item(i)._0024vne());
			}
		}
		new SBSectHuanShouCrystalDecomposeReqNetTask(list).Send((SBSectHuanShouCrystalDecomposeReqNetTask p1) =>
		{
			if (p1.Result == 0)
			{
				PlayDecomposeEffect(() =>
				{
					ShowRewardUITask.StartUITask(p1.productItems);
					if (EventOnDecomposeSuccess != null)
					{
						EventOnDecomposeSuccess(currCrystalInsId);
					}
				});
			}
		});
	}

	private void PlayDecomposeEffect(Action p1 = null)
	{
		if (m_decomposeItemCtrl != null)
		{
			m_decomposeItemCtrl.PlayDecomposeAnim(p1);
		}
		else
		{
			p1?.Invoke();
		}
	}

	private bool IsCrystalLevelCanEvolve(bool p1 = false)
	{
		if (m_crystal == null)
		{
			return false;
		}
		int p2 = crystalStage;
		ConfigDataSBSectHuanShouCrystalEvolutionCommonInfo configDataSBSectHuanShouCrystalEvolutionCommonInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouCrystalEvolutionCommonInfo(p2);
		if (configDataSBSectHuanShouCrystalEvolutionCommonInfo == null)
		{
			return false;
		}
		bool flag = configDataSBSectHuanShouCrystalEvolutionCommonInfo.NeedLevel <= m_crystal._0024Vne();
		if (!flag & p1)
		{
			TipWindowUITask.ShowTipWindow(13576, TipWindowUITask.TipType.Normal);
		}
		return flag;
	}

	private bool IsReputationLevelCanEvolve(bool p1 = false)
	{
		if (m_crystal == null)
		{
			return false;
		}
		int p2 = crystalStage;
		ConfigDataSBSectHuanShouCrystalEvolutionCommonInfo configDataSBSectHuanShouCrystalEvolutionCommonInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouCrystalEvolutionCommonInfo(p2);
		if (configDataSBSectHuanShouCrystalEvolutionCommonInfo == null)
		{
			return false;
		}
		bool flag = configDataSBSectHuanShouCrystalEvolutionCommonInfo.UnlockSectLevel <= GameStaticVar.gamePlayer._0024Dfe();
		if (!flag & p1)
		{
			TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_SBSectMsg9), UIUtility.GetComplexChineseNumber(configDataSBSectHuanShouCrystalEvolutionCommonInfo.UnlockSectLevel)));
		}
		return flag;
	}

	private bool IsEvolveMaterialEnough(bool p1 = false)
	{
		if (m_crystal == null)
		{
			return false;
		}
		ConfigDataSBSectHuanShouCrystalEvolutionInfo evolveInfoCfg = HuanShouUtils.GetEvolveInfoCfg(m_crystal);
		if ((evolveInfoCfg == null) & p1)
		{
			TipWindowUITask.ShowTipWindow(13583, TipWindowUITask.TipType.Normal);
			return false;
		}
		for (int i = 0; i < evolveInfoCfg.NeedItem.Count; i++)
		{
			if (GameStaticVar.gamePlayer._0024viD(evolveInfoCfg.NeedItem.get_Item(i)))
			{
				continue;
			}
			if (p1)
			{
				if (evolveInfoCfg.NeedItem.get_Item(i).ItemType == ItemType.ItemType_Currency)
				{
					TipWindowUITask.ShowTipWindow(2008, TipWindowUITask.TipType.Normal);
				}
				else
				{
					TipWindowUITask.ShowTipWindow(3002, TipWindowUITask.TipType.Normal);
				}
			}
			return false;
		}
		return true;
	}

	private bool CanCrystalEvolve(bool p1 = false)
	{
		if (!IsCrystalLevelCanEvolve(p1))
		{
			return false;
		}
		if (!IsReputationLevelCanEvolve(p1))
		{
			return false;
		}
		if (!IsEvolveMaterialEnough(p1))
		{
			return false;
		}
		return true;
	}

	private ConfigDataSBSectHuanShouCrystalStrengthenExpInfo GetStrengthenExpCfg()
	{
		if (m_strengthenMaterialCfg != null)
		{
			return m_strengthenMaterialCfg;
		}
		using (Dictionary<int, ConfigDataSBSectHuanShouCrystalStrengthenExpInfo>.Enumerator enumerator = ConfigDataLoader.Instance.GetAllConfigDataSBSectHuanShouCrystalStrengthenExpInfo().GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				KeyValuePair<int, ConfigDataSBSectHuanShouCrystalStrengthenExpInfo> current = enumerator.Current;
				m_strengthenMaterialCfg = current.Value;
				return current.Value;
			}
		}
		return null;
	}

	private ConfigDataItemInfo GetStrengthenMaterial()
	{
		ConfigDataItemInfo configDataItemInfo = null;
		ConfigDataSBSectHuanShouCrystalStrengthenExpInfo strengthenExpCfg = GetStrengthenExpCfg();
		if (strengthenExpCfg != null)
		{
			configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(strengthenExpCfg.ID);
		}
		if (configDataItemInfo == null)
		{
			Debug.LogError("[HuanShouCrystalStrengthen]GetStrengthenMaterial()==null");
		}
		return configDataItemInfo;
	}

	private bool IsStrengthenLevelFull(bool p1)
	{
		if (m_crystal != null && m_crystal._0024Une() != null)
		{
			ConfigDataSBSectHuanShouCrystalInfo configDataSBSectHuanShouCrystalInfo = m_crystal._0024Une();
			int num = m_crystal._0024Vne();
			int num2 = ((configDataSBSectHuanShouCrystalInfo.MaxLevel.Count <= 0) ? 1 : configDataSBSectHuanShouCrystalInfo.MaxLevel.get_Item(configDataSBSectHuanShouCrystalInfo.MaxLevel.Count - 1));
			if (num >= num2)
			{
				if (p1)
				{
					TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024thb(StringTableId.StringTableId_SBSectMsg13));
				}
				return true;
			}
		}
		return false;
	}

	private bool IsStrengthenMaterialEnough(int p1, bool p2 = false)
	{
		ConfigDataItemInfo strengthenMaterial = GetStrengthenMaterial();
		if (strengthenMaterial == null)
		{
			return false;
		}
		bool flag = BagUtilty.GetItemNum(strengthenMaterial.ID, strengthenMaterial.ItemType) >= p1;
		if (!flag & p2)
		{
			if (strengthenMaterial.ItemType == ItemType.ItemType_Currency)
			{
				TipWindowUITask.ShowTipWindow(2008, TipWindowUITask.TipType.Normal);
				return flag;
			}
			TipWindowUITask.ShowTipWindow(3002, TipWindowUITask.TipType.Normal);
		}
		return flag;
	}

	private ItemInfo GetDecomposeItem(int p1)
	{
		foreach (KeyValuePair<int, ConfigDataSBSectHuanShouCrystalDecomposeInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSBSectHuanShouCrystalDecomposeInfo())
		{
			if (item.Value.LevelRangeMin <= p1 && p1 <= item.Value.LevelRangeMax)
			{
				if (item.Value.ProduceItems.Count > 0)
				{
					return item.Value.ProduceItems.get_Item(0);
				}
				return null;
			}
		}
		return null;
	}

	private int GetTotalDecomposeProductNum()
	{
		if (chooseDecomposeCrystals == null || chooseDecomposeCrystals.Count < 1)
		{
			return 0;
		}
		int num = 0;
		for (int i = 0; i < chooseDecomposeCrystals.Count; i++)
		{
			if (chooseDecomposeCrystals.get_Item(i) != null)
			{
				ItemInfo decomposeItem = GetDecomposeItem(chooseDecomposeCrystals.get_Item(i)._0024Vne());
				if (decomposeItem != null)
				{
					num += decomposeItem.Count;
				}
			}
		}
		return num;
	}

	private void ShowItemGetPath(ItemType p1, int p2, int p3)
	{
		if (EventOnShowItemGetPath != null)
		{
			EventOnShowItemGetPath(p1, p2, p3);
		}
	}
}
