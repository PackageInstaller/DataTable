using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class PeakArenaSeasonDataMainUIController : UIControllerBase
{
	private List<ToggleEx> m_toggles;

	private int m_currentShowingSeasonId;

	private PeakArenaSeasonDataOverviewUIController m_overviewCtrl;

	private PeakArenaSeasonDataHeroUIController m_heroesCtrl;

	private PeakArenaSeasonDataMapUIController m_mapsCtrl;

	private PeakArenaSeasonDataHistoryUIController m_historyCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainState;

	[AutoBind("./BlackImage", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeBtn;

	[AutoBind("./Detail/ShareButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_shareBtn;

	[AutoBind("./Detail/SheZhiButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_achieveBtn;

	[AutoBind("./Detail/UPBGGroup/SaiJi", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_seasonName;

	[AutoBind("./Detail/LeftGroup/HeadImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_playerHeader;

	[AutoBind("./Detail/LeftGroup/HeadImage/HeadFrameDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_headerFrameDummy;

	[AutoBind("./Detail/LeftGroup/Level/TextNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_playerLevel;

	[AutoBind("./Detail/LeftGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_playerName;

	[AutoBind("./Detail/LeftGroup/MingPaiDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_mingPaiDummy;

	[AutoBind("./Detail/LeftGroup/DuanweiGroup/IconDumy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_gradeIconDummy;

	[AutoBind("./Detail/LeftGroup/DuanweiGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_grade;

	[AutoBind("./Detail/LeftGroup/JiFenGroup/BiaoTi1/ShuText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_score;

	[AutoBind("./Detail/LeftGroup/NumState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rankState;

	[AutoBind("./Detail/LeftGroup/NumState/Num", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_rankNumber;

	[AutoBind("./Detail/RightPresetPanel/BGImages/SideButtonGroup", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleGroup m_toggleGroup;

	[AutoBind("./Detail/RightPresetPanel/BGImages/SideButtonGroup/SideButton1", AutoBindAttribute.InitState.NotInit, false)]
	public RedPointComponent m_heroToggleRedComp;

	[AutoBind("./Detail/ZongLan", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_overviewGo;

	[AutoBind("./Detail/YingLingGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_heroGo;

	[AutoBind("./Detail/MapGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_mapGo;

	[AutoBind("./Detail/SaiJiLiShiGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_historyGo;

	public Action ActionOnCloseBtnClick { get; set; }

	public Action ActionOnShareBtnClick { get; set; }

	public Action ActionOnAchieveBtnClick { get; set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_closeBtn.AddClickListener(() =>
		{
			ActionOnCloseBtnClick?.Invoke();
		});
		m_shareBtn.AddClickListener(() =>
		{
			ActionOnShareBtnClick?.Invoke();
		});
		m_achieveBtn.AddClickListener(() =>
		{
			ActionOnAchieveBtnClick?.Invoke();
		});
		m_toggles = m_toggleGroup.transform.GetComponentsInChildren<ToggleEx>().ToList();
		for (int num = 0; num < m_toggles.Count; num++)
		{
			ToggleEx toggleEx = m_toggles.get_Item(num);
			m_toggleGroup.RegisterToggle(toggleEx);
			int toggleIdx = num;
			toggleEx.onValueChanged.AddListener((bool p1) =>
			{
				OnToggleValueChanged(toggleIdx, p1);
			});
		}
		m_toggleGroup.allowSwitchOff = false;
		m_overviewCtrl = m_overviewGo.AddPrefabController<PeakArenaSeasonDataOverviewUIController>();
		m_heroesCtrl = m_heroGo.AddPrefabController<PeakArenaSeasonDataHeroUIController>();
		m_mapsCtrl = m_mapGo.AddPrefabController<PeakArenaSeasonDataMapUIController>();
		m_historyCtrl = m_historyGo.AddPrefabController<PeakArenaSeasonDataHistoryUIController>();
	}

	public void ShowUI(int p1, int p2 = 0)
	{
		m_mainState.SetToUIStateExtra("Show");
		m_shareBtn.SetActiveSafely(!m_toggles.get_Item(1).isOn);
		m_achieveBtn.SetActiveSafely(m_toggles.get_Item(1).isOn);
		m_currentShowingSeasonId = GameStaticVar.gamePlayer._0024QAe();
		PeakArenaPlayerSeasonInfo peakArenaPlayerSeasonInfo = GameStaticVar.gamePlayer._0024jYD(m_currentShowingSeasonId);
		UserSummary userSummary = GameStaticVar.gamePlayer._0024izD();
		UIUtility.SetPlayerHead(userSummary, m_playerHeader, null, m_headerFrameDummy.transform, p5: false);
		m_playerLevel.SetTextSafely(userSummary.Level);
		UIUtility.SetPlayerNameplate(m_mingPaiDummy.transform, userSummary.EquipTitleId);
		m_playerName.SetTextSafely(userSummary.Name);
		PeakArenaUtils.AttachGradeIcon(GameStaticVar.gamePlayer._0024CGD().Grade, m_gradeIconDummy.transform, p3: true);
		ConfigDataPeakArenaDanInfo configDataPeakArenaDanInfo = ConfigDataLoader.Instance.GetConfigDataPeakArenaDanInfo(peakArenaPlayerSeasonInfo?.Grade ?? 0);
		m_grade.SetTextSafely(configDataPeakArenaDanInfo?.Name ?? "— —");
		m_score.SetTextSafely(peakArenaPlayerSeasonInfo?.Score.ToString() ?? StringTableId.StringTableId_None.GetString());
		ConfigDataPeakArenaSeasonInfo configDataPeakArenaSeasonInfo = ConfigDataLoader.Instance.GetConfigDataPeakArenaSeasonInfo(m_currentShowingSeasonId);
		string p3 = string.Format(StringTableId.StringTableId_PeakArenaSeasonNumber.GetString(), UIUtility.GetChineseNumbers(configDataPeakArenaSeasonInfo.PlayOffSeasonNum));
		m_seasonName.SetTextSafely(p3);
		UpdateRank(p1);
		m_toggleGroup.SetAllTogglesOff();
		if (p2 >= 0 && p2 < m_toggles.Count)
		{
			m_toggles.get_Item(p2).isOn = true;
		}
		bool p4 = GameStaticVar.gamePlayer._0024IYD().Any((PeakArenaPlayerSeasonInfo peakArenaPlayerSeasonInfo2) => peakArenaPlayerSeasonInfo2.SeasonId != m_currentShowingSeasonId);
		m_toggles.get_Item(m_toggles.Count - 1).SetActiveSafely(p4);
		m_heroToggleRedComp._0024nPb();
	}

	public void UpdateRank(int p1)
	{
		m_rankState.SetToUIStateExtra(p1 switch
		{
			2 => "three", 
			1 => "two", 
			0 => "one", 
			-1 => "selfnothing", 
			_ => "Num", 
		});
		m_rankNumber.SetTextSafely(p1 + 1);
	}

	public void CloseUI(Action p1)
	{
		m_mainState.SetToUIStateExtra("Close", p2: false, p3: true, (bool flag) =>
		{
			if (flag)
			{
				p1?.Invoke();
			}
		});
	}

	public void OnShareCaptureStart()
	{
		m_shareBtn.SetActiveSafely(p2: false);
		m_toggleGroup.SetActiveSafely(p2: false);
	}

	public void OnShareCaptureEnd()
	{
		m_shareBtn.SetActiveSafely(p2: true);
		m_toggleGroup.SetActiveSafely(p2: true);
	}

	private void OnToggleValueChanged(int p1, bool p2)
	{
		if (!p2)
		{
			if (!m_toggleGroup.AnyTogglesOn())
			{
				m_toggles.get_Item(p1).isOn = true;
			}
			return;
		}
		for (int i = 0; i < m_toggles.Count; i++)
		{
			if (i != p1 && m_toggles.get_Item(i).isOn)
			{
				m_toggles.get_Item(i).isOn = false;
			}
		}
		switch (p1)
		{
		case 0:
			m_overviewCtrl.ShowUI(m_currentShowingSeasonId);
			break;
		case 1:
			m_heroesCtrl.ShowUI(m_currentShowingSeasonId);
			break;
		case 2:
			m_mapsCtrl.ShowUI(m_currentShowingSeasonId);
			break;
		case 3:
			m_historyCtrl.ShowUI();
			break;
		}
		m_shareBtn.SetActiveSafely(!m_toggles.get_Item(1).isOn);
		m_achieveBtn.SetActiveSafely(m_toggles.get_Item(1).isOn);
	}
}
