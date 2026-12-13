using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class EquipSeparatorMainUIController : UIControllerBase
{
	public CharacterSortType m_characterSortType;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainUIState;

	[AutoBind("./Margin/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./Margin/MainButton", AutoBindAttribute.InitState.Inactive, false)]
	public ButtonEx m_menuButton;

	[AutoBind("./Margin/SoulInjectionButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_soulInjectionButton;

	[AutoBind("./Margin/AccessoriesButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_accessoriesButton;

	[AutoBind("./Margin/AllSyncButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_allSyncButton;

	[AutoBind("./Margin/HeroicSpiritSyncButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_heroicSpiritSyncButton;

	[AutoBind("./Margin/PopupDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_skillDesDummy;

	[AutoBind("./Margin/HeroListPanel/SortGroupPanel", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_sortGroupPanel;

	[AutoBind("./Margin/HeroListPanel/FilterButton/Filter", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_filterButton;

	[AutoBind("./Margin/HeroListPanel/FilterButton/FilterOrange", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_filterOrangeBtn;

	[AutoBind("./Margin/HeroListPanel/FilterButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_filterButtonUIState;

	[AutoBind("./Margin/HeroListPanel/OrdertButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_ordertButton;

	[AutoBind("./Margin/HeroListPanel/OrdertButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_ordertButtonUIState;

	[AutoBind("./Margin/HeroListPanel/SortGroupPanel/Detail/ToggleGroup/LevelToggle", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleEx m_levelToggle;

	[AutoBind("./Margin/HeroListPanel/SortGroupPanel/Detail/ToggleGroup/StarToggle", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleEx m_starToggle;

	[AutoBind("./Margin/HeroListPanel/SortGroupPanel/Detail/ToggleGroup/RarityToggle", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleEx m_rarityToggle;

	[AutoBind("./Margin/HeroListPanel/SortGroupPanel/Detail/ToggleGroup/PowerToggle", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleEx m_powerToggle;

	[AutoBind("./Margin/HeroListPanel/SortGroupPanel/Detail/ToggleGroup/ProfessionToggle", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleEx m_professionToggle;

	[AutoBind("./Margin/HeroListPanel/SortGroupPanel/Detail/ToggleGroup/ZodiacToggle", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleEx m_zodiacToggle;

	[AutoBind("./Margin/HeroListPanel/SortButton/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_sortTypeText;

	[AutoBind("./Margin/HeroListPanel/SortButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_sortButton;

	[AutoBind("./Margin/CuanGongButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_chuanGongBtn;

	[AutoBind("./Margin/HeroListPanel/SortGroupPanel/BGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_sortGroupGButton;

	public const string m_resPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/HeroPrefab_ABS/PeiZhuangSeparationUIPrefab.prefab";

	public event Action<CharacterSortType> EventOnChooseCharacterSortType;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetToggleValueChangedListener("m_levelToggle", (UIControllerBase uIControllerBase, bool flag) =>
		{
			OnSelectSortType(flag, CharacterSortType.Lv);
		});
		SetToggleValueChangedListener("m_starToggle", (UIControllerBase uIControllerBase, bool flag) =>
		{
			OnSelectSortType(flag, CharacterSortType.StarLv);
		});
		SetToggleValueChangedListener("m_rarityToggle", (UIControllerBase uIControllerBase, bool flag) =>
		{
			OnSelectSortType(flag, CharacterSortType.Rarity);
		});
		SetToggleValueChangedListener("m_powerToggle", (UIControllerBase uIControllerBase, bool flag) =>
		{
			OnSelectSortType(flag, CharacterSortType.Power);
		});
		SetToggleValueChangedListener("m_professionToggle", (UIControllerBase uIControllerBase, bool flag) =>
		{
			OnSelectSortType(flag, CharacterSortType.Professsion);
		});
		SetToggleValueChangedListener("m_zodiacToggle", (UIControllerBase uIControllerBase, bool flag) =>
		{
			OnSelectSortType(flag, CharacterSortType.Property);
		});
		m_sortGroupGButton.OnClick.AddListener(CloseSortTypesPanel);
	}

	public UIProcess ShowMainUI(bool _1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_mainUIState, _1 ? "Show" : "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void SetFilterBtnUI(bool _1)
	{
		m_filterButtonUIState.SetToUIStateExtra(_1 ? "Orange" : "Blue", true);
	}

	public void ShowSortGroupPanel(CharacterSortType _1)
	{
		m_characterSortType = _1;
		UpdateSortToggle(_1);
		m_sortGroupPanel.SetToUIStateExtra("Show");
	}

	public void SetSortOrderUI(bool _1)
	{
		m_ordertButtonUIState.SetToUIStateExtra(_1 ? "Down" : "Up");
	}

	public void UpdateSortToggle(CharacterSortType _1)
	{
		m_sortTypeText.text = CharacterUtil.GetCharSortTypeStr(_1);
		m_levelToggle.ResetOffColor();
		m_starToggle.ResetOffColor();
		m_rarityToggle.ResetOffColor();
		m_powerToggle.ResetOffColor();
		m_professionToggle.ResetOffColor();
		m_zodiacToggle.ResetOffColor();
		switch (_1)
		{
		case CharacterSortType.Lv:
			m_levelToggle.isOn = true;
			m_levelToggle.ResetOnColor();
			break;
		case CharacterSortType.StarLv:
			m_starToggle.isOn = true;
			m_starToggle.ResetOnColor();
			break;
		case CharacterSortType.Rarity:
			m_rarityToggle.isOn = true;
			m_rarityToggle.ResetOnColor();
			break;
		case CharacterSortType.Power:
			m_powerToggle.isOn = true;
			m_powerToggle.ResetOnColor();
			break;
		case CharacterSortType.Professsion:
			m_professionToggle.isOn = true;
			m_professionToggle.ResetOnColor();
			break;
		case CharacterSortType.Property:
			m_zodiacToggle.isOn = true;
			m_zodiacToggle.ResetOnColor();
			break;
		}
	}

	private void CloseSortTypesPanel()
	{
		m_sortGroupPanel.SetToUIStateExtra("Close", _1: false, _1: true, delegate
		{
		});
	}

	private void OnSelectSortType(bool _1, CharacterSortType _1)
	{
		if (_1 && m_characterSortType != _1)
		{
			m_characterSortType = _1;
			CloseSortTypesPanel();
			UpdateSortToggle(_1);
			if (EventOnChooseCharacterSortType != null)
			{
				EventOnChooseCharacterSortType(_1);
			}
		}
	}
}
