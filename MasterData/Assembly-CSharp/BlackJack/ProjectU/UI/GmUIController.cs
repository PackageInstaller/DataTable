using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GmUIController : UIControllerBase
{
	private readonly Dictionary<SecretsCopyType, string> m_secretsCopyTypeDic = new Dictionary<SecretsCopyType, string>(EqualityComparer.m_secretsCopyTypeComparer)
	{
		{
			SecretsCopyType.SecretsCopyType_CreateLife,
			"创命之间"
		},
		{
			SecretsCopyType.SecretsCopyType_SpiritLight,
			"灵脉光渊"
		},
		{
			SecretsCopyType.SecretsCopyType_ArrestWarrant,
			"海捕令"
		},
		{
			SecretsCopyType.SecretsCopyType_ExpInstance,
			"剑论九州"
		}
	};

	private Dictionary<ToggleEx, LoopVerticalScrollRect> m_toggle2ScrollViewDic;

	[AutoBind("./Margin/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_quitBtn;

	[AutoBind("./Margin/LeftRoot/Q&AButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_levelButton;

	[AutoBind("./Margin/LeftRoot/BestStrongerBtn", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_bestStrongerBtn;

	[AutoBind("./Margin/LeftRoot/CompleteAllRiftSectionBtn", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_completeAllRiftSectionBtn;

	[AutoBind("./Margin/LeftRoot/CompleteAllWayPointEventBtn", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_completeAllWayPointEventBtn;

	[AutoBind("./Margin/LeftRoot/CompleteAllSecretsBtn", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_completeAllSecretsBtn;

	[AutoBind("./Margin/RightRoot", AutoBindAttribute.InitState.NotInit, false)]
	private ToggleGroup m_toggleGroup;

	[AutoBind("./Margin/RightRoot/CurrencyToggle", AutoBindAttribute.InitState.NotInit, false)]
	private ToggleEx m_currencyToggle;

	[AutoBind("./Margin/RightRoot/RiftToggle", AutoBindAttribute.InitState.NotInit, false)]
	private ToggleEx m_riftToggle;

	[AutoBind("./Margin/RightRoot/ScenarioToggle", AutoBindAttribute.InitState.NotInit, false)]
	private ToggleEx m_scenarioToggle;

	[AutoBind("./Margin/RightRoot/SelectCardToggle", AutoBindAttribute.InitState.NotInit, false)]
	private ToggleEx m_selectCardToggle;

	[AutoBind("./Margin/RightRoot/SecretsToggle", AutoBindAttribute.InitState.NotInit, false)]
	private ToggleEx m_secretsToggle;

	[AutoBind("./Margin/RightRoot/DropTestToggle", AutoBindAttribute.InitState.NotInit, false)]
	private ToggleEx m_dropTestToggle;

	[AutoBind("./Margin/RightRoot/SelectRecipeToggle", AutoBindAttribute.InitState.NotInit, false)]
	private ToggleEx m_selectRecipeToggle;

	[AutoBind("./Margin/CenterRoot/CurrencyScrollView", AutoBindAttribute.InitState.NotInit, false)]
	private LoopVerticalScrollRect m_currencyLoopScrollView;

	[AutoBind("./Margin/CenterRoot/RiftScrollView", AutoBindAttribute.InitState.NotInit, false)]
	private LoopVerticalScrollRect m_riftLoopScrollView;

	[AutoBind("./Margin/CenterRoot/ScenarioScrollView", AutoBindAttribute.InitState.NotInit, false)]
	private LoopVerticalScrollRect m_scenarioLoopScrollView;

	[AutoBind("./Margin/CenterRoot/SelectCardScrollView", AutoBindAttribute.InitState.NotInit, false)]
	private LoopVerticalScrollRect m_selectCardScrollView;

	[AutoBind("./Margin/CenterRoot/SecretsScrollView", AutoBindAttribute.InitState.NotInit, false)]
	private LoopVerticalScrollRect m_secretsScrollView;

	[AutoBind("./Margin/CenterRoot/DropTestScrollView", AutoBindAttribute.InitState.NotInit, false)]
	private LoopVerticalScrollRect m_dropTestScrollView;

	[AutoBind("./Margin/CenterRoot/SelectRecipeScrollView", AutoBindAttribute.InitState.NotInit, false)]
	private LoopVerticalScrollRect m_selectRecipeScrollView;

	[AutoBind("./Margin/CenterRoot/ScenarioScrollView/Viewport/Content/ScenarioDesc/Scenario/ScenarioDropdown", AutoBindAttribute.InitState.NotInit, false)]
	private Dropdown m_scenarioDropdown;

	[AutoBind("./Margin/CenterRoot/ScenarioScrollView/Viewport/Content/ScenarioDesc/Times/TimesInputField", AutoBindAttribute.InitState.NotInit, false)]
	private InputField m_scenarioTimesInputField;

	[AutoBind("./Margin/CenterRoot/ScenarioScrollView/Viewport/Content/ScenarioDesc/CompleteScenarioBtn", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_complteScenarioBtn;

	[AutoBind("./Margin/CenterRoot/ScenarioScrollView/Viewport/Content/ShowStatText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_scenarioShowStatTxt;

	[AutoBind("./Margin/CenterRoot/RiftScrollView/Viewport/Content/RiftSectionDesc/RiftSection/RiftSectionDropdown", AutoBindAttribute.InitState.NotInit, false)]
	private Dropdown m_riftSectionDropdown;

	[AutoBind("./Margin/CenterRoot/RiftScrollView/Viewport/Content/RiftSectionDesc/Grade/GradeDropdown", AutoBindAttribute.InitState.NotInit, false)]
	private Dropdown m_gradeDropdown;

	[AutoBind("./Margin/CenterRoot/RiftScrollView/Viewport/Content/RiftSectionDesc/Achieves/AchievesInputField", AutoBindAttribute.InitState.NotInit, false)]
	private InputField m_achievesInputField;

	[AutoBind("./Margin/CenterRoot/RiftScrollView/Viewport/Content/RiftSectionDesc/Boxes/BoxesInputField", AutoBindAttribute.InitState.NotInit, false)]
	private InputField m_boxesInputField;

	[AutoBind("./Margin/CenterRoot/RiftScrollView/Viewport/Content/RiftSectionDesc/Times/TimesInputField", AutoBindAttribute.InitState.NotInit, false)]
	private InputField m_riftTimesInputField;

	[AutoBind("./Margin/CenterRoot/RiftScrollView/Viewport/Content/RiftSectionDesc/CompleteRiftBtn", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_completeRiftBtn;

	[AutoBind("./Margin/CenterRoot/RiftScrollView/Viewport/Content/ShowStatText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_riftShowStatTxt;

	[AutoBind("./Margin/CenterRoot/CurrencyScrollView/Viewport/Content/Currency/CurrencyDropdown", AutoBindAttribute.InitState.NotInit, false)]
	private Dropdown m_currencyDropdown;

	[AutoBind("./Margin/CenterRoot/CurrencyScrollView/Viewport/Content/CurrencyCount/CurrencyCountInputField", AutoBindAttribute.InitState.NotInit, false)]
	private InputField m_currencyCountInputField;

	[AutoBind("./Margin/CenterRoot/CurrencyScrollView/Viewport/Content/AddCurrencyBtn", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_addCurrencyBtn;

	[AutoBind("./Margin/CenterRoot/SelectCardScrollView/Viewport/Content/SelectCardDesc/CardPool/CardPoolDropdown", AutoBindAttribute.InitState.NotInit, false)]
	private Dropdown m_cardPoolDropdown;

	[AutoBind("./Margin/CenterRoot/SelectCardScrollView/Viewport/Content/SelectCardDesc/Model/ModelDropdown", AutoBindAttribute.InitState.NotInit, false)]
	private Dropdown m_modelDropdown;

	[AutoBind("./Margin/CenterRoot/SelectCardScrollView/Viewport/Content/SelectCardDesc/Times/TimesInputField", AutoBindAttribute.InitState.NotInit, false)]
	private InputField m_timesInputField;

	[AutoBind("./Margin/CenterRoot/SelectCardScrollView/Viewport/Content/SelectCardDesc/StartSelectCardBtn", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_startSelectCardBtn;

	[AutoBind("./Margin/CenterRoot/SelectCardScrollView/Viewport/Content/ShowStatTxt", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_selectCardShowStatTxt;

	[AutoBind("./Margin/CenterRoot/SecretsScrollView/Viewport/Content/SecretsDesc/SecretsCopy/CopyTypeDropdown", AutoBindAttribute.InitState.NotInit, false)]
	private Dropdown m_copyTypeDorpdown;

	[AutoBind("./Margin/CenterRoot/SecretsScrollView/Viewport/Content/SecretsDesc/Section/SectionDropdown", AutoBindAttribute.InitState.NotInit, false)]
	private Dropdown m_sectionDropdown;

	[AutoBind("./Margin/CenterRoot/SecretsScrollView/Viewport/Content/SecretsDesc/Times/TimesInputField", AutoBindAttribute.InitState.NotInit, false)]
	private InputField m_secretTimesInputField;

	[AutoBind("./Margin/CenterRoot/SecretsScrollView/Viewport/Content/SecretsDesc/CompleteBtn", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_secretCompleteBtn;

	[AutoBind("./Margin/CenterRoot/SecretsScrollView/Viewport/Content/ShowStatTxt", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_secretShowStat;

	[AutoBind("./Margin/CenterRoot/DropTestScrollView/Viewport/Content/DropTestDesc/DropTest/DropTestInputField", AutoBindAttribute.InitState.NotInit, false)]
	private InputField m_dropTestInpuField;

	[AutoBind("./Margin/CenterRoot/DropTestScrollView/Viewport/Content/DropTestDesc/Times/TimesInputField", AutoBindAttribute.InitState.NotInit, false)]
	private InputField m_dropTestTimesInputField;

	[AutoBind("./Margin/CenterRoot/DropTestScrollView/Viewport/Content/DropTestDesc/CompleteBtn", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_dropTestBtn;

	[AutoBind("./Margin/CenterRoot/DropTestScrollView/Viewport/Content/ShowStatTxt", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_dropTestShowStatTxt;

	[AutoBind("./Margin/CenterRoot/SelectRecipeScrollView/Viewport/Content/SelectRecipeDesc/RecipePool/RecipePoolDropdown", AutoBindAttribute.InitState.NotInit, false)]
	private Dropdown m_recipePoolDropdown;

	[AutoBind("./Margin/CenterRoot/SelectRecipeScrollView/Viewport/Content/SelectRecipeDesc/Times/TimesInputField", AutoBindAttribute.InitState.NotInit, false)]
	protected InputField m_selectRecipeTimesInputField;

	[AutoBind("./Margin/CenterRoot/SelectRecipeScrollView/Viewport/Content/SelectRecipeDesc/CompleteBtn", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_selectRecipeBtn;

	[AutoBind("./Margin/CenterRoot/SelectRecipeScrollView/Viewport/Content/ShowStatTxt", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_selectRecipeShowStatTxt;

	private List<int> WayPointEventIdList { get; set; }

	private List<CurrencyType> CurrencyTypeList { get; set; }

	private List<int> RiftSectionIdList { get; set; }

	private List<int> CardPoolList { get; set; }

	private Dictionary<SecretsCopyType, List<int>> SecretsCopyTypeSectionIdDic { get; set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		InitDataContainer();
		m_toggle2ScrollViewDic.Add(m_currencyToggle, m_currencyLoopScrollView);
		m_toggle2ScrollViewDic.Add(m_riftToggle, m_riftLoopScrollView);
		m_toggle2ScrollViewDic.Add(m_scenarioToggle, m_scenarioLoopScrollView);
		m_toggle2ScrollViewDic.Add(m_selectCardToggle, m_selectCardScrollView);
		m_toggle2ScrollViewDic.Add(m_secretsToggle, m_secretsScrollView);
		m_toggle2ScrollViewDic.Add(m_dropTestToggle, m_dropTestScrollView);
		m_toggle2ScrollViewDic.Add(m_selectRecipeToggle, m_selectRecipeScrollView);
		SetButtonClickListener("m_bestStrongerBtn", OnBestStrongerBtnClick);
		SetButtonClickListener("m_completeAllRiftSectionBtn", OnCompleteAllRiftSectionBtnClick);
		SetButtonClickListener("m_completeAllWayPointEventBtn", OnCompleteAllWayPointEventBtnClick);
		SetButtonClickListener("m_completeAllSecretsBtn", OnCompleteAllSecretsBtnClick);
		SetButtonClickListener("m_addCurrencyBtn", OnAddCurrencyBtnClick);
		SetButtonClickListener("m_completeRiftBtn", OnCompleteRiftBtnClick);
		SetButtonClickListener("m_complteScenarioBtn", OnCompleteScenarioBtnClick);
		SetButtonClickListener("m_startSelectCardBtn", OnStartSelectCardBtnClick);
		SetButtonClickListener("m_secretCompleteBtn", OnCompleteSecretBtnClick);
		SetButtonClickListener("m_dropTestBtn", OnDropTestBtnClick);
		SetButtonClickListener("m_selectRecipeBtn", OnSelectRecipeBtnClick);
		SetToggleValueChangedListener("m_heroToggle", OnToggleValueChanged);
		SetToggleValueChangedListener("m_currencyToggle", OnToggleValueChanged);
		SetToggleValueChangedListener("m_riftToggle", OnToggleValueChanged);
		SetToggleValueChangedListener("m_scenarioToggle", OnToggleValueChanged);
		SetToggleValueChangedListener("m_selectCardToggle", OnToggleValueChanged);
		SetToggleValueChangedListener("m_secretsToggle", OnToggleValueChanged);
		SetToggleValueChangedListener("m_dropTestToggle", OnToggleValueChanged);
		SetToggleValueChangedListener("m_selectRecipeToggle", OnToggleValueChanged);
		m_copyTypeDorpdown.onValueChanged.AddListener(OnCopyTypeDropdownValueChanged);
		ClearDropdowns();
		InitCurrencyScrollView();
		InitRiftScrollView();
		InitScenarioScrollView();
		InitSelectCardScrollView();
		InitSecretsScrollView();
		InitSelectRecipeScrollView();
		HideScrollViews(m_currencyLoopScrollView);
	}

	public void UpdateView()
	{
		foreach (KeyValuePair<ToggleEx, LoopVerticalScrollRect> item in m_toggle2ScrollViewDic)
		{
			if (!(item.Value == null))
			{
				ScrollViewReFill(item.Value);
			}
		}
	}

	private void OnBestStrongerBtnClick(UIControllerBase _1)
	{
		StartCoroutine(BestStronger());
	}

	private void OnCompleteAllRiftSectionBtnClick(UIControllerBase _1)
	{
		StartCoroutine(CompleteAllRiftSection());
	}

	private void OnCompleteAllWayPointEventBtnClick(UIControllerBase _1)
	{
		StartCoroutine(CompleteAllWayPointEvent());
	}

	private void OnCompleteAllSecretsBtnClick(UIControllerBase _1)
	{
		StartCoroutine(CompleteAllSecrets());
	}

	private void OnAddCurrencyBtnClick(UIControllerBase _1)
	{
		StartCoroutine(AddCurrency());
	}

	private void OnCompleteRiftBtnClick(UIControllerBase _1)
	{
		StartCoroutine(CompleteRift());
	}

	private void OnCompleteScenarioBtnClick(UIControllerBase _1)
	{
		StartCoroutine(CompleteScenario());
	}

	private void OnStartSelectCardBtnClick(UIControllerBase _1)
	{
		StartCoroutine(StartSelectCard());
	}

	private void OnCompleteSecretBtnClick(UIControllerBase _1)
	{
		StartCoroutine(CompleteSecret());
	}

	private void OnDropTestBtnClick(UIControllerBase _1)
	{
		StartCoroutine(DropTest());
	}

	private void OnSelectRecipeBtnClick(UIControllerBase _1)
	{
		StartCoroutine(SelectRecipe());
	}

	private void OnToggleValueChanged(UIControllerBase _1, bool _1)
	{
		if (!_1)
		{
			return;
		}
		foreach (KeyValuePair<ToggleEx, LoopVerticalScrollRect> item in m_toggle2ScrollViewDic)
		{
			if (item.Key.isOn)
			{
				HideScrollViews(item.Value);
			}
		}
	}

	private void OnCopyTypeDropdownValueChanged(int _1)
	{
		m_sectionDropdown.ClearOptions();
		switch (m_secretsCopyTypeDic.Keys.ToArray()[_1])
		{
		case SecretsCopyType.SecretsCopyType_CreateLife:
			foreach (KeyValuePair<int, ConfigDataCreateLifeLevelInfo> item5 in ConfigDataLoader.Instance.GetAllConfigDataCreateLifeLevelInfo())
			{
				Dropdown.OptionData item4 = new Dropdown.OptionData(item5.Value.Name);
				m_sectionDropdown.options.Add(item4);
			}
			break;
		case SecretsCopyType.SecretsCopyType_SpiritLight:
			foreach (KeyValuePair<int, ConfigDataSpiritLightLevelInfo> item6 in ConfigDataLoader.Instance.GetAllConfigDataSpiritLightLevelInfo())
			{
				Dropdown.OptionData item3 = new Dropdown.OptionData(item6.Value.Name);
				m_sectionDropdown.options.Add(item3);
			}
			break;
		case SecretsCopyType.SecretsCopyType_ArrestWarrant:
			foreach (KeyValuePair<int, ConfigDataArrestWarrantLevelInfo> item7 in ConfigDataLoader.Instance.GetAllConfigDataArrestWarrantLevelInfo())
			{
				Dropdown.OptionData item2 = new Dropdown.OptionData(item7.Value.Name);
				m_sectionDropdown.options.Add(item2);
			}
			break;
		case SecretsCopyType.SecretsCopyType_ExpInstance:
			foreach (KeyValuePair<int, ConfigDataExpInstanceLevelInfo> item8 in ConfigDataLoader.Instance.GetAllConfigDataExpInstanceLevelInfo())
			{
				Dropdown.OptionData item = new Dropdown.OptionData(item8.Value.Name);
				m_sectionDropdown.options.Add(item);
			}
			break;
		}
		SetDropdownCaption(m_sectionDropdown);
	}

	private void SetDropdownCaption(Dropdown _1)
	{
		_1.captionText.text = _1.options.get_Item(0).text;
		_1.value = -1;
	}

	private void ClearDropdowns()
	{
		m_scenarioDropdown.ClearOptions();
		m_riftSectionDropdown.ClearOptions();
		m_currencyDropdown.ClearOptions();
		m_cardPoolDropdown.ClearOptions();
		m_modelDropdown.ClearOptions();
		m_gradeDropdown.ClearOptions();
		m_copyTypeDorpdown.ClearOptions();
		m_sectionDropdown.ClearOptions();
		m_recipePoolDropdown.ClearOptions();
	}

	private void InitDataContainer()
	{
		WayPointEventIdList = new List<int>();
		CurrencyTypeList = new List<CurrencyType>();
		RiftSectionIdList = new List<int>();
		CardPoolList = new List<int>();
		SecretsCopyTypeSectionIdDic = new Dictionary<SecretsCopyType, List<int>>(EqualityComparer.m_secretsCopyTypeComparer);
		m_toggle2ScrollViewDic = new Dictionary<ToggleEx, LoopVerticalScrollRect>();
	}

	private IEnumerator BestStronger()
	{
		yield return new WaitForSeconds(0.1f);
		int playerLevelMax = ConfigDataPlayerLevelInfo.GetPlayerLevelMax();
		CommandLineModuleNet.GMCmd.BuildGMCmd($"SetPlayerLevel {playerLevelMax}", delegate
		{
		});
		int charLevelMax = ConfigDataCharacterLevelInfo.CharLevelMax;
		foreach (KeyValuePair<int, ConfigDataCharacterBaseInfo> item in ConfigDataLoader.Instance.GetAllConfigDataCharacterBaseInfo())
		{
			ConfigDataCharacterBaseInfo characterBaseConf = item.Value;
			if (characterBaseConf.WeaponId == 0 || characterBaseConf.EquipIds.Count == 0)
			{
				continue;
			}
			int key = item.Key;
			CommandLineModuleNet.GMCmd.BuildGMCmd($"AddCharacter {key}", delegate
			{
			});
			CommandLineModuleNet.GMCmd.BuildGMCmd($"CharacterLevelUp {key} {charLevelMax}", delegate
			{
			});
			int num = ConfigDataLoader.Instance.GetConfigDataCharacterStarGrowInfo(key).UpStarCounts.Count + 1;
			CommandLineModuleNet.GMCmd.BuildGMCmd($"CharacterStarUp {key} {num}", delegate
			{
			});
			int weaponEnhanceMaxLv = ConfigDataWeaponEnhanceInfo.WeaponEnhanceMaxLv;
			CommandLineModuleNet.GMCmd.BuildGMCmd($"WeaponEnhance {key} {weaponEnhanceMaxLv}", delegate
			{
			});
			ConfigDataInnerPowerInfo configDataInnerPowerInfo = ConfigDataLoader.Instance.GetConfigDataInnerPowerInfo(key);
			int num2 = 0;
			foreach (InnerPowerBranch value in Enum.GetValues(typeof(InnerPowerBranch)))
			{
				if (configDataInnerPowerInfo != null)
				{
					switch (value)
					{
					case InnerPowerBranch.InnerPowerBranch_Main:
						num2 = configDataInnerPowerInfo.MainUnits.Count;
						break;
					case InnerPowerBranch.InnerPowerBranch_Support1:
						num2 = configDataInnerPowerInfo.Support1Units.Count;
						break;
					case InnerPowerBranch.InnerPowerBranch_Support2:
						num2 = configDataInnerPowerInfo.Support2Units.Count;
						break;
					case InnerPowerBranch.InnerPowerBranch_Unknow:
						continue;
					}
					CommandLineModuleNet.GMCmd.BuildGMCmd($"LearnInnerPower {key} {(int)value} {num2}", delegate
					{
					});
				}
			}
			int gradeMax = characterBaseConf.Weapon.GradeMax;
			CommandLineModuleNet.GMCmd.BuildGMCmd($"WeaponGradeUp {key} {gradeMax}", delegate
			{
			});
			int num3 = Enumerable.Count(ConfigDataLoader.Instance.GetAllConfigDataCharacterEquipEnhanceInfo(), (KeyValuePair<int, ConfigDataCharacterEquipEnhanceInfo> keyValuePair) => keyValuePair.Value.EquipId == characterBaseConf.EquipIds.FirstOrDefault());
			foreach (int value2 in Enum.GetValues(typeof(CharacterEquipType)))
			{
				CommandLineModuleNet.GMCmd.BuildGMCmd($"EquipEnhance {key} {value2} {num3}", delegate
				{
				});
			}
			ConfigDataCharacterStargazingInfo configDataCharacterStargazingInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStargazingInfo(key);
			if (configDataCharacterStargazingInfo != null)
			{
				foreach (int item2 in configDataCharacterStargazingInfo.StepKey)
				{
					ConfigDataCharacterStargazingStepInfo configDataCharacterStargazingStepInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStargazingStepInfo(item2);
					if (configDataCharacterStargazingStepInfo != null)
					{
						CommandLineModuleNet.GMCmd.BuildGMCmd($"setcharacterstargazinglevel {key} {item2} {configDataCharacterStargazingStepInfo.LevelNum}", delegate
						{
						});
					}
				}
				foreach (int item3 in configDataCharacterStargazingInfo.StarStepKey)
				{
					ConfigDataCharacterStargazingStepInfo configDataCharacterStargazingStepInfo2 = ConfigDataLoader.Instance.GetConfigDataCharacterStargazingStepInfo(item3);
					if (configDataCharacterStargazingStepInfo2 != null)
					{
						CommandLineModuleNet.GMCmd.BuildGMCmd($"setcharacterbigstarlevel {key} {item3} {configDataCharacterStargazingStepInfo2.LevelNum}", delegate
						{
						});
					}
				}
			}
			CommandLineModuleNet.GMCmd.BuildGMCmd($"unlockdivineweapon {1} {key}", delegate
			{
			});
			CommandLineModuleNet.GMCmd.BuildGMCmd($"SetStarCrystalSlotRecommend {key} {1}", delegate
			{
			});
			CommandLineModuleNet.GMCmd.BuildGMCmd($"SetInnerForceMax {key} {1}", delegate
			{
			});
			CommandLineModuleNet.GMCmd.BuildGMCmd($"SetInnerForceSkill {key} {1} {0}", delegate
			{
			});
		}
		CommandLineModuleNet.GMCmd.BuildGMCmd("CompleteScenario", (int num5) =>
		{
			if (num5 == 0)
			{
				OperateSuccess();
			}
			else
			{
				OperateFail(num5);
			}
		});
		CommandLineModuleNet.GMCmd.BuildGMCmd("CompleteOperationInCamp", (int num5) =>
		{
			if (num5 == 0)
			{
				OperateSuccess();
			}
			else
			{
				OperateFail(num5);
			}
		});
		CommandLineModuleNet.GMCmd.BuildGMCmd("FaBaoAllTop", (int num5) =>
		{
			if (num5 == 0)
			{
				OperateSuccess();
			}
			else
			{
				OperateFail(num5);
			}
		});
		CommandLineModuleNet.GMCmd.SendBuiltGMCmd((int num5) =>
		{
			if (num5 == 0)
			{
				OperateSuccess();
			}
			else
			{
				OperateFail(num5);
			}
		});
	}

	private IEnumerator AddCurrency()
	{
		int num = (int)CurrencyTypeList.get_Item(m_currencyDropdown.value);
		if (!int.TryParse(m_currencyCountInputField.text, out var result))
		{
			yield break;
		}
		CommandLineModuleNet.GMCmd.SendGMCmdReq($"AddCurrency {num} {result}", (int num2) =>
		{
			if (num2 == 0)
			{
				OperateSuccess();
			}
			else
			{
				OperateFail(num2);
			}
		});
	}

	private IEnumerator CompleteRift()
	{
		yield return new WaitForSeconds(0.1f);
		int num = RiftSectionIdList.get_Item(m_riftSectionDropdown.value);
		int value = m_gradeDropdown.value;
		string text = m_achievesInputField.text;
		string text2 = m_boxesInputField.text;
		if (!int.TryParse(m_riftTimesInputField.text, out var result))
		{
			CommandLineModuleNet.GMCmd.SendGMCmdReq($"CompleteRiftSection {num} {value} {text} {text2}", (int num2) =>
			{
				if (num2 == 0)
				{
					OperateSuccess();
				}
				else
				{
					OperateFail(num2);
				}
			});
			yield break;
		}
		CommandLineModuleNet.GMCmd.SendGMCmdReq($"battleDropStat 1 {num} {result} {value} {text} {text2}", (int num2) =>
		{
			if (num2 == 0)
			{
				OperateSuccess();
			}
			else
			{
				OperateFail(num2);
			}
		});
	}

	private IEnumerator CompleteScenario()
	{
		yield return new WaitForSeconds(0.1f);
		int num = WayPointEventIdList.get_Item(m_scenarioDropdown.value);
		if (!int.TryParse(m_scenarioTimesInputField.text, out var result))
		{
			CommandLineModuleNet.GMCmd.SendGMCmdReq($"CompleteScenario {num}", (int num2) =>
			{
				if (num2 == 0)
				{
					OperateSuccess();
				}
				else
				{
					OperateFail(num2);
				}
			});
			yield break;
		}
		CommandLineModuleNet.GMCmd.SendGMCmdReq($"battleDropStat 0 {num} {result}", (int num2) =>
		{
			if (num2 == 0)
			{
				OperateSuccess();
			}
			else
			{
				OperateFail(num2);
			}
		});
	}

	private IEnumerator StartSelectCard()
	{
		int num = CardPoolList.get_Item(m_cardPoolDropdown.value);
		int num2 = m_modelDropdown.value + 1;
		if (!int.TryParse(m_timesInputField.text, out var result))
		{
			TipWindowUITask.ShowTipWindow("请填写抽卡次数.");
			yield break;
		}
		m_selectCardShowStatTxt.text = "";
		CommandLineModuleNet.GMCmd.SendGMCmdReq($"selectcard {num} {num2} {result}", delegate
		{
		});
		CommandLineModuleNet.GMCmd.SendGMCmdReq("pullselectcardstatistics", (int num3) =>
		{
			if (num3 == 0)
			{
				OperateSuccess();
			}
			else
			{
				OperateFail(num3);
			}
		});
	}

	private IEnumerator CompleteSecret()
	{
		SecretsCopyType secretsCopyType = m_secretsCopyTypeDic.Keys.ToArray()[m_copyTypeDorpdown.value];
		if (!SecretsCopyTypeSectionIdDic.TryGetValue(secretsCopyType, out var value))
		{
			yield break;
		}
		int num = value.get_Item(m_sectionDropdown.value);
		if (!int.TryParse(m_secretTimesInputField.text, out var result))
		{
			TipWindowUITask.ShowTipWindow("请补充完成次数");
			yield break;
		}
		CommandLineModuleNet.GMCmd.SendGMCmdReq($"battleDropStat 2 {(int)secretsCopyType} {num} {result}", (int num2) =>
		{
			if (num2 == 0)
			{
				OperateSuccess();
			}
			else
			{
				OperateFail(num2);
			}
		});
	}

	private IEnumerator DropTest()
	{
		if (!int.TryParse(m_dropTestInpuField.text, out var result))
		{
			TipWindowUITask.ShowTipWindow("掉落组ID参数格式错误");
			yield break;
		}
		if (ConfigDataLoader.Instance.GetConfigDataDropGroupInfo(result) == null)
		{
			TipWindowUITask.ShowTipWindow("掉落组ID不存在");
			yield break;
		}
		int.TryParse(m_dropTestTimesInputField.text, out var result2);
		CommandLineModuleNet.GMCmd.SendGMCmdReq($"GetRandomReward {result} {result2}", (int num) =>
		{
			if (num == 0)
			{
				OperateSuccess();
			}
			else
			{
				OperateFail(num);
			}
		});
	}

	private IEnumerator SelectRecipe()
	{
		yield return new WaitForSeconds(0.1f);
		int num = m_recipePoolDropdown.value + 1;
		if (!int.TryParse(m_selectRecipeTimesInputField.text, out var result))
		{
			result = 1;
		}
		CommandLineModuleNet.GMCmd.SendGMCmdReq($"SelectRecipe {num} {result}", (int num2) =>
		{
			if (num2 == 0)
			{
				OperateSuccess();
			}
			else
			{
				OperateFail(num2);
			}
		});
	}

	public void ShowSelectCardStatisticsInfo(Dictionary<int, SelectedPoolStatistics> _1, List<SelectedCardUnit> _1)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (KeyValuePair<int, SelectedPoolStatistics> item in _1)
		{
			stringBuilder.AppendLine(item.Value.ToString());
		}
		foreach (SelectedCardUnit item2 in _1)
		{
			stringBuilder.AppendLine(item2.ToString());
		}
		m_selectCardShowStatTxt.text = stringBuilder.ToString();
	}

	public void ShowOutputBagItem(List<BagItem> _1)
	{
		_1 = BagItemHelper._0024NKB(_1);
		string text;
		if (_1 == null || _1.Count == 0)
		{
			text = "未获得掉落物品";
		}
		else
		{
			StringBuilder sb = new StringBuilder();
			_1.ForEach((BagItem bagItem) =>
			{
				sb.AppendLine(ShowItem(bagItem));
			});
			text = sb.ToString();
		}
		if (m_riftToggle.isOn)
		{
			m_riftShowStatTxt.text = text;
		}
		else if (m_scenarioToggle.isOn)
		{
			m_scenarioShowStatTxt.text = text;
		}
		else if (m_secretsToggle.isOn)
		{
			m_secretShowStat.text = text;
		}
		else if (m_dropTestToggle.isOn)
		{
			m_dropTestShowStatTxt.text = text;
		}
		else if (m_selectRecipeToggle.isOn)
		{
			m_selectRecipeShowStatTxt.text = text;
		}
	}

	private string ShowItem(BagItem _1)
	{
		int count = _1.m_count;
		string arg = ((_1.m_type != ItemType.ItemType_Character) ? ConfigDataUtils._0024kGb(_1.ItemConfig.ItemNameStrKey) : ConfigDataUtils._0024kGb(ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1.m_itemId).NameStrKey));
		return $"{arg}:{count}:{_1.ItemConfig.Rarity}";
	}

	private IEnumerator CompleteAllRiftSection()
	{
		yield return new WaitForSeconds(0.1f);
		CommandLineModuleNet.GMCmd.SendGMCmdReq("CompleteRift2Section", delegate
		{
		});
	}

	private IEnumerator CompleteAllWayPointEvent()
	{
		yield return new WaitForSeconds(0.1f);
		CommandLineModuleNet.GMCmd.SendGMCmdReq("CompleteScenario", delegate
		{
		});
	}

	private IEnumerator CompleteAllSecrets()
	{
		yield return new WaitForSeconds(0.1f);
		CommandLineModuleNet.GMCmd.SendGMCmdReq("secretscompleteall", delegate
		{
		});
	}

	private void InitCurrencyScrollView()
	{
		foreach (KeyValuePair<int, ConfigDataCurrencyInfo> item2 in ConfigDataLoader.Instance.GetAllConfigDataCurrencyInfo())
		{
			CurrencyType currencyType = item2.Value.CurrencyType;
			CurrencyTypeList.Add(currencyType);
			Dropdown.OptionData item = new Dropdown.OptionData(ConfigDataUtils._0024kGb(ConfigDataLoader.Instance.GetConfigDataItemInfo(item2.Key).ItemNameStrKey));
			m_currencyDropdown.options.Add(item);
		}
		SetDropdownCaption(m_currencyDropdown);
	}

	private void InitRiftScrollView()
	{
		foreach (KeyValuePair<int, ConfigDataRiftSectionInfo> item3 in ConfigDataLoader.Instance.GetAllConfigDataRiftSectionInfo())
		{
			int key = item3.Key;
			RiftSectionIdList.Add(key);
			Dropdown.OptionData item = new Dropdown.OptionData(ConfigDataUtils._0024kGb(item3.Value.NameStrKey));
			m_riftSectionDropdown.options.Add(item);
		}
		SetDropdownCaption(m_riftSectionDropdown);
		string[] array = new string[4] { "未通关", "评分B", "评分A", "评分S" };
		for (int i = 0; i < array.Length; i++)
		{
			Dropdown.OptionData item2 = new Dropdown.OptionData(array[i]);
			m_gradeDropdown.options.Add(item2);
		}
		SetDropdownCaption(m_gradeDropdown);
		m_riftShowStatTxt.text = "";
	}

	private void InitScenarioScrollView()
	{
		foreach (KeyValuePair<int, ConfigDataWayPointEventInfo> item2 in ConfigDataLoader.Instance.GetAllConfigDataWayPointEventInfo())
		{
			int key = item2.Key;
			WayPointEventIdList.Add(key);
			Dropdown.OptionData item = new Dropdown.OptionData(ConfigDataUtils._0024kGb(item2.Value.NameStrKey));
			m_scenarioDropdown.options.Add(item);
		}
		SetDropdownCaption(m_scenarioDropdown);
		m_scenarioShowStatTxt.text = "";
	}

	private void InitSelectCardScrollView()
	{
		foreach (ConfigDataCardPoolInfo item3 in from keyValuePair in ConfigDataLoader.Instance.GetAllConfigDataCardPoolInfo()
			select keyValuePair.Value)
		{
			int iD = item3.ID;
			CardPoolList.Add(iD);
			Dropdown.OptionData item = new Dropdown.OptionData(item3.Name);
			m_cardPoolDropdown.options.Add(item);
		}
		SetDropdownCaption(m_cardPoolDropdown);
		string[] array = new string[2] { "单抽", "十连抽" };
		for (int num = 0; num < array.Length; num++)
		{
			Dropdown.OptionData item2 = new Dropdown.OptionData(array[num]);
			m_modelDropdown.options.Add(item2);
		}
		SetDropdownCaption(m_modelDropdown);
	}

	private void InitSecretsScrollView()
	{
		foreach (int value3 in Enum.GetValues(typeof(SecretsCopyType)))
		{
			if (m_secretsCopyTypeDic.TryGetValue((SecretsCopyType)value3, out var value))
			{
				SecretsCopyTypeSectionIdDic.Add((SecretsCopyType)value3, new List<int>());
				if (!SecretsCopyTypeSectionIdDic.TryGetValue((SecretsCopyType)value3, out var value2))
				{
					return;
				}
				switch (value3)
				{
				case 100:
					value2.AddRange(ConfigDataLoader.Instance.GetAllConfigDataCreateLifeLevelInfo().Keys);
					break;
				case 101:
					value2.AddRange(ConfigDataLoader.Instance.GetAllConfigDataSpiritLightLevelInfo().Keys);
					break;
				case 102:
					value2.AddRange(ConfigDataLoader.Instance.GetAllConfigDataArrestWarrantLevelInfo().Keys);
					break;
				case 103:
					value2.AddRange(ConfigDataLoader.Instance.GetAllConfigDataExpInstanceLevelInfo().Keys);
					break;
				}
				Dropdown.OptionData item = new Dropdown.OptionData(value);
				m_copyTypeDorpdown.options.Add(item);
			}
		}
		SetDropdownCaption(m_copyTypeDorpdown);
	}

	private void InitSelectRecipeScrollView()
	{
		foreach (KeyValuePair<int, ConfigDataTripodSelectPoolInfo> item2 in ConfigDataLoader.Instance.GetAllConfigDataTripodSelectPoolInfo())
		{
			Dropdown.OptionData item = new Dropdown.OptionData(item2.Value.Name);
			m_recipePoolDropdown.options.Add(item);
		}
		SetDropdownCaption(m_recipePoolDropdown);
	}

	private void HideScrollViews(LoopVerticalScrollRect _1)
	{
		foreach (KeyValuePair<ToggleEx, LoopVerticalScrollRect> item in m_toggle2ScrollViewDic)
		{
			item.Value.SetActiveSafely(item.Value == _1);
		}
	}

	private void ScrollViewReFill(LoopVerticalScrollRect _1)
	{
		_1.normalizedPosition = Vector2.one;
	}

	private void OperateSuccess()
	{
		TipWindowUITask.ShowTipWindow("操作成功");
	}

	private void OperateFail(int _1)
	{
		TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024lGb(_1));
	}
}
