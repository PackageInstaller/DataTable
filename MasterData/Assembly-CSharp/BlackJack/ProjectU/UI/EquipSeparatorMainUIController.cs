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
		SetToggleValueChangedListener("m_levelToggle", (UIControllerBase p1, bool p2) =>
		{
			OnSelectSortType(p2, CharacterSortType.Lv);
		});
		SetToggleValueChangedListener("m_starToggle", (UIControllerBase p1, bool p2) =>
		{
			OnSelectSortType(p2, CharacterSortType.StarLv);
		});
		SetToggleValueChangedListener("m_rarityToggle", (UIControllerBase p1, bool p2) =>
		{
			OnSelectSortType(p2, CharacterSortType.Rarity);
		});
		SetToggleValueChangedListener("m_powerToggle", (UIControllerBase p1, bool p2) =>
		{
			OnSelectSortType(p2, CharacterSortType.Power);
		});
		SetToggleValueChangedListener("m_professionToggle", (UIControllerBase p1, bool p2) =>
		{
			OnSelectSortType(p2, CharacterSortType.Professsion);
		});
		SetToggleValueChangedListener("m_zodiacToggle", (UIControllerBase p1, bool p2) =>
		{
			OnSelectSortType(p2, CharacterSortType.Property);
		});
		m_sortGroupGButton.OnClick.AddListener(CloseSortTypesPanel);
	}

	public UIProcess ShowMainUI(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_mainUIState, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void SetFilterBtnUI(bool p1)
	{
		m_filterButtonUIState.SetToUIStateExtra(p1 ? "Orange" : "Blue", p2: true);
	}

	public void ShowSortGroupPanel(CharacterSortType p1)
	{
		m_characterSortType = p1;
		UpdateSortToggle(p1);
		m_sortGroupPanel.SetToUIStateExtra("Show");
	}

	public void SetSortOrderUI(bool p1)
	{
		m_ordertButtonUIState.SetToUIStateExtra(p1 ? "Down" : "Up");
	}

	public void UpdateSortToggle(CharacterSortType p1)
	{
		m_sortTypeText.text = CharacterUtil.GetCharSortTypeStr(p1);
		m_levelToggle.ResetOffColor();
		m_starToggle.ResetOffColor();
		m_rarityToggle.ResetOffColor();
		m_powerToggle.ResetOffColor();
		m_professionToggle.ResetOffColor();
		m_zodiacToggle.ResetOffColor();
		switch (p1)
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
		m_sortGroupPanel.SetToUIStateExtra("Close", p2: false, p3: true, (bool p1) =>
		{
		});
	}

	private void OnSelectSortType(bool p1, CharacterSortType p2)
	{
		if (p1 && m_characterSortType != p2)
		{
			m_characterSortType = p2;
			CloseSortTypesPanel();
			UpdateSortToggle(p2);
			if (EventOnChooseCharacterSortType != null)
			{
				EventOnChooseCharacterSortType(p2);
			}
		}
	}
}
