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

public class PeakArenaSeasonDataOverviewUIController : UIControllerBase
{
	private readonly List<SeasonTopHeroItemUIController> m_topHeroCtrls = new List<SeasonTopHeroItemUIController>();

	private readonly PeakArenaStaticsQueryType[] m_topStaticType = new PeakArenaStaticsQueryType[4]
	{
		PeakArenaStaticsQueryType.Statistic_BattleTotal,
		PeakArenaStaticsQueryType.Statistic_AttackDamageMax,
		PeakArenaStaticsQueryType.Statistic_DefendDamageMax,
		PeakArenaStaticsQueryType.Statistic_HpMax
	};

	public Action ActionOnCloseBtnClick;

	private int m_currentSeasonId;

	[AutoBind("./YingLingGroup1/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_heroesRoot;

	[AutoBind("./ShuJu/CanZhan", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_battleTimesState;

	[AutoBind("./ShuJu/CanZhan/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_battleTimes;

	[AutoBind("./ShuJu/ShengLv", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_winRateState;

	[AutoBind("./ShuJu/ShengLv/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_winRate;

	[AutoBind("./ShuJu/ShengChang", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_winTimesState;

	[AutoBind("./ShuJu/ShengChang/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_winTimes;

	[AutoBind("./ShuJu/ZuiGao", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_winStreakMaxState;

	[AutoBind("./ShuJu/ZuiGao/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_winStreakMax;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, true)]
	public ButtonEx m_closeBtn;

	[AutoBind("./TitleText", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_seasonTitle;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_closeBtn.AddClickListener(() =>
		{
			ActionOnCloseBtnClick?.Invoke();
		});
		for (int num = 0; num < m_heroesRoot.transform.childCount; num++)
		{
			SeasonTopHeroItemUIController item = m_heroesRoot.transform.GetChild(num).gameObject.AddPrefabController<SeasonTopHeroItemUIController>();
			m_topHeroCtrls.Add(item);
		}
	}

	public void ShowUI(int p1)
	{
		m_currentSeasonId = p1;
		PeakArenaPlayerSeasonInfo peakArenaPlayerSeasonInfo = GameStaticVar.gamePlayer._0024jYD(p1);
		ConfigDataPeakArenaSeasonInfo configDataPeakArenaSeasonInfo = ConfigDataLoader.Instance.GetConfigDataPeakArenaSeasonInfo(m_currentSeasonId);
		string p2 = string.Format(StringTableId.StringTableId_PeakArenaSeasonNumber.GetString(), UIUtility.GetChineseNumbers(configDataPeakArenaSeasonInfo.PlayOffSeasonNum));
		m_seasonTitle.SetTextSafely(p2);
		if (peakArenaPlayerSeasonInfo == null || peakArenaPlayerSeasonInfo.CharInfos.Count == 0)
		{
			m_topHeroCtrls.ForEach((SeasonTopHeroItemUIController seasonTopHeroItemUIController) =>
			{
				seasonTopHeroItemUIController.UpdateInfo(null, PeakArenaStaticsQueryType.Statistic_BattleTotal);
			});
			m_battleTimesState.SetToUIStateExtra("None");
			m_winRateState.SetToUIStateExtra("None");
			m_winTimesState.SetToUIStateExtra("None");
			m_winStreakMaxState.SetToUIStateExtra("None");
			return;
		}
		List<PeakArenaCharacterSeasonInfo> source = (from peakArenaCharacterSeasonInfo in peakArenaPlayerSeasonInfo.CharInfos.Values
			orderby peakArenaCharacterSeasonInfo._0024FKb(PeakArenaStaticsQueryType.Statistic_BattleTotal), peakArenaCharacterSeasonInfo._0024FKb(PeakArenaStaticsQueryType.Statistic_WinTotal), peakArenaCharacterSeasonInfo.CharId descending
			select peakArenaCharacterSeasonInfo).ToList();
		PeakArenaCharacterSeasonInfo seed = new PeakArenaCharacterSeasonInfo();
		for (int num = 0; num < m_topStaticType.Length; num++)
		{
			if (m_topHeroCtrls.Count <= num)
			{
				break;
			}
			PeakArenaStaticsQueryType staticType = m_topStaticType[num];
			PeakArenaCharacterSeasonInfo p3 = source.Aggregate(seed, (PeakArenaCharacterSeasonInfo peakArenaCharacterSeasonInfo, PeakArenaCharacterSeasonInfo peakArenaCharacterSeasonInfo2) => (peakArenaCharacterSeasonInfo._0024FKb(staticType) <= peakArenaCharacterSeasonInfo2._0024FKb(staticType)) ? peakArenaCharacterSeasonInfo2 : peakArenaCharacterSeasonInfo);
			m_topHeroCtrls.get_Item(num).UpdateInfo(p3, staticType);
		}
		m_battleTimes.SetTextSafely(peakArenaPlayerSeasonInfo.TotalBattles);
		float num2 = ((peakArenaPlayerSeasonInfo.TotalBattles > 0) ? (1f * (float)peakArenaPlayerSeasonInfo.Wins / (float)peakArenaPlayerSeasonInfo.TotalBattles) : 0f);
		m_winRate.SetTextSafely(num2.ToString("P1"));
		m_winTimes.SetTextSafely(peakArenaPlayerSeasonInfo.Wins);
		m_winStreakMax.SetTextSafely(peakArenaPlayerSeasonInfo.WinStreakMax);
		m_battleTimesState.SetToUIStateExtra("Common");
		m_winRateState.SetToUIStateExtra("Common");
		m_winTimesState.SetToUIStateExtra("Common");
		m_winStreakMaxState.SetToUIStateExtra("Common");
	}

	private void OnHeroItemClick(int p1)
	{
		SeasonHeroDataDetailUITask.StartUITask(m_currentSeasonId, p1);
	}
}
