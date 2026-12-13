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
			return m_crystal._0024uFe();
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
			return m_crystal._0024vFe() + 1;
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
		m_abilityPrefab.SetActiveSafely(_1: false);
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

	public UIProcess GetUIProcess(bool _1, bool _1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_rootStateCtrl, _1 ? "Show" : "Close", _1: false, _1);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	public void RefreshView(HuanShouCrystalGrowUITab _1, SBSectHuanShouCrystalInstance _1)
	{
		m_currUITab = _1;
		m_crystal = _1;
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
			m_centerGroup.SetActiveSafely(_1: true);
			if (EventOnRefreshCrystal != null)
			{
				EventOnRefreshCrystal();
			}
			if (m_crystal != null)
			{
				ConfigDataSBSectHuanShouCrystalInfo configDataSBSectHuanShouCrystalInfo = m_crystal._0024TFe();
				if (configDataSBSectHuanShouCrystalInfo != null)
				{
					m_crystalNameTxt.text = configDataSBSectHuanShouCrystalInfo.Name;
					int num = m_crystal._0024UFe();
					int num2 = Mathf.Max(num, configDataSBSectHuanShouCrystalInfo.GetMaxLevel(m_crystal._0024vFe()));
					m_crystalLevelTxt.text = $"{num}/{num2}";
					int num3 = m_crystal._0024wFe();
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
		m_centerGroup.SetActiveSafely(_1: false);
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
			m_crystalStageStateCtrl_1.SetToUIStateExtra("Normal", true, false);
			m_crystalStageStateBgCtrl_1.SetToUIStateExtra("Normal", true, false);
			CommonUIStateController crystalStageStateCtrl_ = m_crystalStageStateCtrl_2;
			string text;
			if ((num == 1) & flag)
			{
				text = "Available";
			}
			else
			{
				text = ((num >= 2) ? "Normal" : "Normal");
			}
			crystalStageStateCtrl_.SetToUIStateExtra(text, true, false);
			CommonUIStateController crystalStageStateBgCtrl_ = m_crystalStageStateBgCtrl_2;
			string text2;
			if ((num == 1) & flag)
			{
				text2 = "Normal";
			}
			else
			{
				text2 = ((num >= 2) ? "Normal" : "Gray");
			}
			crystalStageStateBgCtrl_.SetToUIStateExtra(text2, true, false);
			CommonUIStateController crystalStageStateCtrl_2 = m_crystalStageStateCtrl_3;
			string text3;
			if ((num == 2) & flag)
			{
				text3 = "Available";
			}
			else
			{
				text3 = ((num >= 3) ? "Normal" : "Normal");
			}
			crystalStageStateCtrl_2.SetToUIStateExtra(text3, true, false);
			CommonUIStateController crystalStageStateBgCtrl_2 = m_crystalStageStateBgCtrl_3;
			string text4;
			if ((num == 2) & flag)
			{
				text4 = "Normal";
			}
			else
			{
				text4 = ((num >= 3) ? "Normal" : "Gray");
			}
			crystalStageStateBgCtrl_2.SetToUIStateExtra(text4, true, false);
			CommonUIStateController crystalStageStateCtrl_3 = m_crystalStageStateCtrl_4;
			string text5;
			if ((num == 3) & flag)
			{
				text5 = "Available";
			}
			else
			{
				text5 = ((num >= 4) ? "Normal" : "Normal");
			}
			crystalStageStateCtrl_3.SetToUIStateExtra(text5, true, false);
			CommonUIStateController crystalStageStateBgCtrl_3 = m_crystalStageStateBgCtrl_4;
			string text6;
			if ((num == 3) & flag)
			{
				text6 = "Normal";
			}
			else
			{
				text6 = ((num >= 4) ? "Normal" : "Gray");
			}
			crystalStageStateBgCtrl_3.SetToUIStateExtra(text6, true, false);
			m_crystalStageLineStateCtrl_1to2.SetToUIStateExtra((num >= 2) ? "Normal" : "Gray", true);
			m_crystalStageLineStateCtrl_2to3.SetToUIStateExtra((num >= 3) ? "Normal" : "Gray", true);
			m_crystalStageLineStateCtrl_3to4.SetToUIStateExtra((num >= 4) ? "Normal" : "Gray", true);
		}
	}

	private void RefreshMaterials()
	{
		if (m_uiType == UIType.Strengthen)
		{
			ConfigDataItemInfo strengthenMaterial = GetStrengthenMaterial();
			if (strengthenMaterial != null)
			{
				m_costItemGroup.SetActiveSafely(_1: true);
				m_strengthenCostItemCtrl.SetItemInfo(strengthenMaterial);
				long itemNum = BagUtilty.GetItemNum(strengthenMaterial.ID, strengthenMaterial.ItemType);
				m_strengthenCostItemCtrl.SetItemCountStr(itemNum.ToString());
			}
			else
			{
				m_costItemGroup.SetActiveSafely(_1: false);
			}
		}
		else if (m_uiType == UIType.Evolve)
		{
			ConfigDataSBSectHuanShouCrystalEvolutionInfo evolveInfoCfg = HuanShouUtils.GetEvolveInfoCfg(m_crystal);
			ItemInfo itemInfo = ((evolveInfoCfg != null && evolveInfoCfg.NeedItem.Count > 0) ? evolveInfoCfg.NeedItem.get_Item(0) : null);
			if (itemInfo != null)
			{
				m_evolveCostGroup.SetActiveSafely(_1: true);
				UIUtility.SetItemIcon(m_evolveCostImg, itemInfo.ItemId, itemInfo.ItemType);
				long itemNum2 = BagUtilty.GetItemNum(itemInfo.ItemId, itemInfo.ItemType);
				int count = itemInfo.Count;
				UIUtility.SetNumberTextColor(m_evolveCostTxt, (int)itemNum2, count);
			}
			else
			{
				m_evolveCostGroup.SetActiveSafely(_1: false);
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
			HuanShouAbilityItemUIController item = GameObjectUtility.AddControllerToGameObject<HuanShouAbilityItemUIController>(GameObjectInstanteUtil.Instantiate(m_abilityPrefab, m_abilityGroup.transform, _1: false));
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
			m_btnGroupStateCtrl.SetToUIStateExtra("QiangHua", true);
		}
		else if (m_uiType == UIType.Evolve)
		{
			m_btnGroupStateCtrl.SetToUIStateExtra("JinHua", true);
			if (IsReputationLevelCanEvolve())
			{
				m_evolveBtnTipTxt.text = "";
				return;
			}
			ConfigDataSBSectHuanShouCrystalEvolutionCommonInfo configDataSBSectHuanShouCrystalEvolutionCommonInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouCrystalEvolutionCommonInfo(crystalStage);
			if (configDataSBSectHuanShouCrystalEvolutionCommonInfo != null)
			{
				m_evolveBtnTipTxt.text = string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_SBSectMsg9), UIUtility.GetComplexChineseNumber(configDataSBSectHuanShouCrystalEvolutionCommonInfo.UnlockSectLevel));
			}
			else
			{
				m_evolveBtnTipTxt.text = "";
			}
		}
		else if (m_uiType == UIType.Decompose)
		{
			m_btnGroupStateCtrl.SetToUIStateExtra("Dissolve", true);
			bool flag = GetTotalDecomposeProductNum() > 0;
			m_decomposeBtnStateCtrl.SetToUIStateExtra(flag ? "Normal" : "Gray", true);
		}
	}

	private void OnOneLevelBtnClick(UIControllerBase _1)
	{
		if (m_crystal == null)
		{
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024KGb(StringTableId.StringTableId_SBSectMsg8));
		}
		else
		{
			if (m_crystal._0024TFe() == null)
			{
				return;
			}
			ConfigDataSBSectHuanShouCrystalInfo configDataSBSectHuanShouCrystalInfo = m_crystal._0024TFe();
			int num = m_crystal._0024UFe();
			int num2 = ((configDataSBSectHuanShouCrystalInfo.MaxLevel.Count <= 0) ? 1 : configDataSBSectHuanShouCrystalInfo.MaxLevel.get_Item(configDataSBSectHuanShouCrystalInfo.MaxLevel.Count - 1));
			if (num >= num2)
			{
				TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024KGb(StringTableId.StringTableId_SBSectMsg13));
			}
			else
			{
				if (!IsStrengthenMaterialEnough(1, _1: true))
				{
					return;
				}
				int num3 = m_crystal._0024wFe();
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

	private void OnOneKeyBtnClick(UIControllerBase _1)
	{
		if (m_crystal == null)
		{
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024KGb(StringTableId.StringTableId_SBSectMsg8));
		}
		else
		{
			if (m_crystal._0024TFe() == null)
			{
				return;
			}
			ConfigDataSBSectHuanShouCrystalInfo configDataSBSectHuanShouCrystalInfo = m_crystal._0024TFe();
			int num = m_crystal._0024UFe();
			int num2 = ((configDataSBSectHuanShouCrystalInfo.MaxLevel.Count <= 0) ? 1 : configDataSBSectHuanShouCrystalInfo.MaxLevel.get_Item(configDataSBSectHuanShouCrystalInfo.MaxLevel.Count - 1));
			if (num >= num2)
			{
				TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024KGb(StringTableId.StringTableId_SBSectMsg13));
			}
			else
			{
				if (!IsStrengthenMaterialEnough(1, _1: true))
				{
					return;
				}
				int num3 = m_crystal._0024wFe();
				int num4 = 0;
				int num5 = num2;
				int num6 = crystalStage;
				ConfigDataSBSectHuanShouCrystalEvolutionCommonInfo configDataSBSectHuanShouCrystalEvolutionCommonInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouCrystalEvolutionCommonInfo(num6);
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
				int num7 = num4 - num3;
				if (num7 <= 0)
				{
					Debug.LogErrorFormat("[HuanShouCrystalStrengthen]LevelUp useExp={0}", num7);
					return;
				}
				int num8 = 1;
				ConfigDataItemInfo strengthenMaterial = GetStrengthenMaterial();
				if (strengthenMaterial != null)
				{
					ConfigDataSBSectHuanShouCrystalStrengthenExpInfo strengthenExpCfg = GetStrengthenExpCfg();
					if (strengthenExpCfg.Exp > 0)
					{
						num8 = ((num7 % strengthenExpCfg.Exp == 0) ? (num7 / strengthenExpCfg.Exp) : (num7 / strengthenExpCfg.Exp + 1));
					}
					long itemNum = BagUtilty.GetItemNum(strengthenMaterial.ID, strengthenMaterial.ItemType);
					if (num8 > itemNum)
					{
						num8 = (int)itemNum;
					}
					SendStrengthenReq(num8, OnSendStrengthenSuccess);
				}
			}
		}
	}

	private void OnSendStrengthenSuccess(int _1, float _1)
	{
		StopAllCoroutines();
		if (m_crystal == null)
		{
			RefreshView(m_currUITab, m_crystal);
			return;
		}
		int num = Mathf.Clamp(m_crystal._0024UFe() - _1, 0, 5);
		int num2 = m_crystal._0024wFe();
		int num3 = 0;
		ConfigDataSBSectHuanShouCrystalStrengthenInfo value = null;
		ConfigDataSBSectHuanShouCrystalStrengthenInfo.s_Level2ConfDict.TryGetValue(m_crystal._0024UFe(), out value);
		if (value != null)
		{
			num3 = value.NeedExp;
		}
		float num4 = ((num3 > 0) ? ((float)num2 / (float)num3) : 1f);
		StartCoroutine(UIUtility.AddProgressBar(m_crystalProgressBar, _1, num4, num, 0.15f, () =>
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
		if (m_crystal != null && m_crystal._0024TFe() != null && !IsStrengthenLevelFull(_1: false) && IsStrengthenMaterialEnough(1))
		{
			m_isBlockSendStrengthenReq = false;
			SendStrengthenReq(1, (int num, float num2) =>
			{
				RefreshView(m_currUITab, m_crystal);
				if (m_crystal != null && m_crystal._0024UFe() > num)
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
		if (!m_hasLongPressTriggered || m_isBlockSendStrengthenReq || Singleton<GuideManager>.Instance.isGuiding || IsCrystalLevelCanEvolve() || IsStrengthenLevelFull(_1: true) || !IsStrengthenMaterialEnough(1, _1: true))
		{
			return;
		}
		SendStrengthenReq(1, (int num, float num2) =>
		{
			RefreshView(m_currUITab, m_crystal);
			if (m_crystal != null && m_crystal._0024UFe() > num)
			{
				PlayLevelUpEffect();
			}
			TryContinueStrengthen();
		});
	}

	private void SendStrengthenReq(int _1, Action<int, float> _1 = null, Action _1 = null)
	{
		Debug.Log($"[HuanShouCrystalStrengthen]SendStrengthenReq");
		if (m_isBlockSendStrengthenReq || m_crystal == null)
		{
			return;
		}
		Debug.Log($"[HuanShouCrystalStrengthen]SendStrengthenReq useNum={_1}");
		if (_1 > SelfBuildHelper4HuanShou.s_HuanShouCrystalStrengthenMaxUseItemCount)
		{
			_1 = SelfBuildHelper4HuanShou.s_HuanShouCrystalStrengthenMaxUseItemCount;
			Debug.Log($"[HuanShouCrystalStrengthen]SendStrengthenReq useNum too much,force={_1}");
		}
		List<ItemInfo> list = new List<ItemInfo>();
		ConfigDataItemInfo strengthenMaterial = GetStrengthenMaterial();
		if (strengthenMaterial != null)
		{
			list.Add(new ItemInfo
			{
				ItemId = strengthenMaterial.ID,
				ItemType = strengthenMaterial.ItemType,
				Count = _1
			});
		}
		int prevLevel = m_crystal._0024UFe();
		float prevProgress = m_crystalProgressBar.fillAmount;
		m_hasLongPressTriggered = false;
		m_isBlockSendStrengthenReq = true;
		new SBSectHuanShouCrystalStrengthenReqNetTask(m_crystal._0024uFe(), m_crystal._0024VFe(), list).Send((SBSectHuanShouCrystalStrengthenReqNetTask sBSectHuanShouCrystalStrengthenReqNetTask) =>
		{
			m_isBlockSendStrengthenReq = false;
			if (sBSectHuanShouCrystalStrengthenReqNetTask.Result == 0)
			{
				if (_1 != null)
				{
					_1(prevLevel, prevProgress);
				}
				if (EventOnStrengthenSuccess != null)
				{
					EventOnStrengthenSuccess(m_crystal);
				}
			}
			else if (_1 != null)
			{
				_1();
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

	private void OnEvolveBtnClick(UIControllerBase _1)
	{
		if (CanCrystalEvolve(_1: true))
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

	private void PlayEvolveEffect(Action _1 = null)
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
			commonUIStateController.SetToUIStateExtra("Update", _1: false, _1: true, delegate
			{
				if (_1 != null)
				{
					_1();
				}
			});
		}
		else if (_1 != null)
		{
			_1();
		}
	}

	private void OnEvolveMaterialClick(UIControllerBase _1)
	{
		ConfigDataSBSectHuanShouCrystalEvolutionInfo evolveInfoCfg = HuanShouUtils.GetEvolveInfoCfg(m_crystal);
		ItemInfo itemInfo = ((evolveInfoCfg != null && evolveInfoCfg.NeedItem.Count > 0) ? evolveInfoCfg.NeedItem.get_Item(0) : null);
		if (itemInfo != null)
		{
			ShowItemGetPath(itemInfo.ItemType, itemInfo.ItemId, 1);
		}
	}

	private void OnDecomposeBtnClick(UIControllerBase _1)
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
				list.Add(chooseDecomposeCrystals.get_Item(i)._0024uFe());
			}
		}
		new SBSectHuanShouCrystalDecomposeReqNetTask(list).Send((SBSectHuanShouCrystalDecomposeReqNetTask sBSectHuanShouCrystalDecomposeReqNetTask) =>
		{
			if (sBSectHuanShouCrystalDecomposeReqNetTask.Result == 0)
			{
				PlayDecomposeEffect(() =>
				{
					ShowRewardUITask.StartUITask(sBSectHuanShouCrystalDecomposeReqNetTask.productItems);
					if (EventOnDecomposeSuccess != null)
					{
						EventOnDecomposeSuccess(currCrystalInsId);
					}
				});
			}
		});
	}

	private void PlayDecomposeEffect(Action _1 = null)
	{
		if (m_decomposeItemCtrl != null)
		{
			m_decomposeItemCtrl.PlayDecomposeAnim(_1);
		}
		else
		{
			_1?.Invoke();
		}
	}

	private bool IsCrystalLevelCanEvolve(bool _1 = false)
	{
		if (m_crystal == null)
		{
			return false;
		}
		int num = crystalStage;
		ConfigDataSBSectHuanShouCrystalEvolutionCommonInfo configDataSBSectHuanShouCrystalEvolutionCommonInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouCrystalEvolutionCommonInfo(num);
		if (configDataSBSectHuanShouCrystalEvolutionCommonInfo == null)
		{
			return false;
		}
		bool flag = configDataSBSectHuanShouCrystalEvolutionCommonInfo.NeedLevel <= m_crystal._0024UFe();
		if (!flag & _1)
		{
			TipWindowUITask.ShowTipWindow(13576, TipWindowUITask.TipType.Normal);
		}
		return flag;
	}

	private bool IsReputationLevelCanEvolve(bool _1 = false)
	{
		if (m_crystal == null)
		{
			return false;
		}
		int num = crystalStage;
		ConfigDataSBSectHuanShouCrystalEvolutionCommonInfo configDataSBSectHuanShouCrystalEvolutionCommonInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouCrystalEvolutionCommonInfo(num);
		if (configDataSBSectHuanShouCrystalEvolutionCommonInfo == null)
		{
			return false;
		}
		bool flag = configDataSBSectHuanShouCrystalEvolutionCommonInfo.UnlockSectLevel <= GameStaticVar.gamePlayer._0024xyD();
		if (!flag & _1)
		{
			TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_SBSectMsg9), UIUtility.GetComplexChineseNumber(configDataSBSectHuanShouCrystalEvolutionCommonInfo.UnlockSectLevel)));
		}
		return flag;
	}

	private bool IsEvolveMaterialEnough(bool _1 = false)
	{
		if (m_crystal == null)
		{
			return false;
		}
		ConfigDataSBSectHuanShouCrystalEvolutionInfo evolveInfoCfg = HuanShouUtils.GetEvolveInfoCfg(m_crystal);
		if ((evolveInfoCfg == null) & _1)
		{
			TipWindowUITask.ShowTipWindow(13583, TipWindowUITask.TipType.Normal);
			return false;
		}
		for (int i = 0; i < evolveInfoCfg.NeedItem.Count; i++)
		{
			if (GameStaticVar.gamePlayer._0024UcD(evolveInfoCfg.NeedItem.get_Item(i)))
			{
				continue;
			}
			if (_1)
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

	private bool CanCrystalEvolve(bool _1 = false)
	{
		if (!IsCrystalLevelCanEvolve(_1))
		{
			return false;
		}
		if (!IsReputationLevelCanEvolve(_1))
		{
			return false;
		}
		if (!IsEvolveMaterialEnough(_1))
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

	private bool IsStrengthenLevelFull(bool _1)
	{
		if (m_crystal != null && m_crystal._0024TFe() != null)
		{
			ConfigDataSBSectHuanShouCrystalInfo configDataSBSectHuanShouCrystalInfo = m_crystal._0024TFe();
			int num = m_crystal._0024UFe();
			int num2 = ((configDataSBSectHuanShouCrystalInfo.MaxLevel.Count <= 0) ? 1 : configDataSBSectHuanShouCrystalInfo.MaxLevel.get_Item(configDataSBSectHuanShouCrystalInfo.MaxLevel.Count - 1));
			if (num >= num2)
			{
				if (_1)
				{
					TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024KGb(StringTableId.StringTableId_SBSectMsg13));
				}
				return true;
			}
		}
		return false;
	}

	private bool IsStrengthenMaterialEnough(int _1, bool _1 = false)
	{
		ConfigDataItemInfo strengthenMaterial = GetStrengthenMaterial();
		if (strengthenMaterial == null)
		{
			return false;
		}
		bool flag = BagUtilty.GetItemNum(strengthenMaterial.ID, strengthenMaterial.ItemType) >= _1;
		if (!flag & _1)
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

	private ItemInfo GetDecomposeItem(int _1)
	{
		foreach (KeyValuePair<int, ConfigDataSBSectHuanShouCrystalDecomposeInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSBSectHuanShouCrystalDecomposeInfo())
		{
			if (item.Value.LevelRangeMin <= _1 && _1 <= item.Value.LevelRangeMax)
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
				ItemInfo decomposeItem = GetDecomposeItem(chooseDecomposeCrystals.get_Item(i)._0024UFe());
				if (decomposeItem != null)
				{
					num += decomposeItem.Count;
				}
			}
		}
		return num;
	}

	private void ShowItemGetPath(ItemType _1, int _1, int _1)
	{
		if (EventOnShowItemGetPath != null)
		{
			EventOnShowItemGetPath(_1, _1, _1);
		}
	}
}
