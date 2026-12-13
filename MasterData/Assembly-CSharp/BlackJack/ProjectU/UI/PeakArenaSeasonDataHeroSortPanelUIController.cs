using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public class PeakArenaSeasonDataHeroSortPanelUIController : UIControllerBase
{
	public enum SeasonDataHeroSortType
	{
		Lv,
		Professsion,
		Property,
		battleTimes,
		win
	}

	public Action<SeasonDataHeroSortType, int> ActionOnChooseCharacterSortType;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainState;

	[AutoBind("./BlackImage", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeBtn;

	[AutoBind("./OrdertButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_orderBtn;

	[AutoBind("./OrdertButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_orderBtnUIState;

	[AutoBind("./Detail/ToggleGroup/LevelToggle", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleEx m_levelToggle;

	[AutoBind("./Detail/ToggleGroup/ProfessionToggle", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleEx m_professionToggle;

	[AutoBind("./Detail/ToggleGroup/ZodiacToggle", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleEx m_zodiacToggle;

	[AutoBind("./Detail/ToggleGroup/BattleTimesToggle", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleEx m_battleTimesToggle;

	[AutoBind("./Detail/ToggleGroup/WinToggle", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleEx m_winToggle;

	public SeasonDataHeroSortType SortType { get; private set; }

	public int IsAscend { get; private set; } = 1;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_closeBtn.AddClickListener(CloseUI);
		m_orderBtn.AddClickListener(OnOrderBtnClick);
		SetToggleValueChangedListener("m_levelToggle", (UIControllerBase uIControllerBase, bool flag) =>
		{
			OnSelectSortType(flag, SeasonDataHeroSortType.Lv);
		});
		SetToggleValueChangedListener("m_professionToggle", (UIControllerBase uIControllerBase, bool flag) =>
		{
			OnSelectSortType(flag, SeasonDataHeroSortType.Professsion);
		});
		SetToggleValueChangedListener("m_zodiacToggle", (UIControllerBase uIControllerBase, bool flag) =>
		{
			OnSelectSortType(flag, SeasonDataHeroSortType.Property);
		});
		SetToggleValueChangedListener("m_battleTimesToggle", (UIControllerBase uIControllerBase, bool flag) =>
		{
			OnSelectSortType(flag, SeasonDataHeroSortType.battleTimes);
		});
		SetToggleValueChangedListener("m_winToggle", (UIControllerBase uIControllerBase, bool flag) =>
		{
			OnSelectSortType(flag, SeasonDataHeroSortType.win);
		});
	}

	public void ShowUI()
	{
		m_mainState.SetToUIStateExtra("Show");
		UpdateSortToggle(SortType);
		m_orderBtnUIState.SetToUIStateExtra((IsAscend > 0) ? "Down" : "Up");
	}

	public void CloseUI()
	{
		m_mainState.SetToUIStateExtra("Close");
	}

	private void OnOrderBtnClick()
	{
		IsAscend = -IsAscend;
		m_orderBtnUIState.SetToUIStateExtra((IsAscend > 0) ? "Down" : "Up", _1: false, _1: true, (bool flag) =>
		{
			if (flag)
			{
				ActionOnChooseCharacterSortType?.Invoke(SortType, IsAscend);
				CloseUI();
			}
		});
	}

	private void OnSelectSortType(bool _1, SeasonDataHeroSortType _1)
	{
		if (_1 && SortType != _1)
		{
			SortType = _1;
			UpdateSortToggle(_1);
			ActionOnChooseCharacterSortType?.Invoke(_1, IsAscend);
			CloseUI();
		}
	}

	public void UpdateSortToggle(SeasonDataHeroSortType _1)
	{
		m_levelToggle.ResetOffColor();
		m_professionToggle.ResetOffColor();
		m_zodiacToggle.ResetOffColor();
		m_battleTimesToggle.ResetOffColor();
		m_winToggle.ResetOffColor();
		switch (_1)
		{
		case SeasonDataHeroSortType.Lv:
			m_levelToggle.isOn = true;
			m_levelToggle.ResetOnColor();
			break;
		case SeasonDataHeroSortType.Professsion:
			m_professionToggle.isOn = true;
			m_professionToggle.ResetOnColor();
			break;
		case SeasonDataHeroSortType.Property:
			m_zodiacToggle.isOn = true;
			m_zodiacToggle.ResetOnColor();
			break;
		case SeasonDataHeroSortType.battleTimes:
			m_battleTimesToggle.isOn = true;
			m_battleTimesToggle.ResetOnColor();
			break;
		case SeasonDataHeroSortType.win:
			m_winToggle.isOn = true;
			m_winToggle.ResetOnColor();
			break;
		}
	}
}
