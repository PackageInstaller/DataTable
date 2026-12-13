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

public class SeasonDataHistoryItemUIController : UIControllerBase
{
	private List<SeasonDataHistoryBestHeroUIController> m_bestHeroesCtrls = new List<SeasonDataHistoryBestHeroUIController>();

	private readonly PeakArenaStaticsQueryType[] m_topStaticType = new PeakArenaStaticsQueryType[4]
	{
		PeakArenaStaticsQueryType.Statistic_BattleTotal,
		PeakArenaStaticsQueryType.Statistic_AttackDamageMax,
		PeakArenaStaticsQueryType.Statistic_DefendDamageMax,
		PeakArenaStaticsQueryType.Statistic_HpMax
	};

	private int m_seasonId;

	[AutoBind("./ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_viewBtn;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_seasonTitle;

	[AutoBind("./FenGroup/JiFenShu", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_maxScore;

	[AutoBind("./FenGroup/ShengLvShu", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_winRate;

	[AutoBind("./FenGroup/ZongShu", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_totalBattleTimes;

	[AutoBind("./MiddleGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_grade;

	[AutoBind("./MiddleGroup/IconDumy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_gradeImgDummy;

	[AutoBind("./RightGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_bestHeroesRoot;

	public Action<int> ActionOnViewBtnClick { get; set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		for (int i = 0; i < m_bestHeroesRoot.childCount; i++)
		{
			SeasonDataHistoryBestHeroUIController item = m_bestHeroesRoot.GetChild(i).gameObject.AddPrefabController<SeasonDataHistoryBestHeroUIController>();
			m_bestHeroesCtrls.Add(item);
		}
		m_viewBtn.AddClickListener(OnViewBtnClick);
	}

	public void FillInfo(int _1)
	{
		Debug.Log("SeasonDataHistoryItemUIController fillInfo " + _1);
		m_seasonId = _1;
		PeakArenaPlayerSeasonInfo peakArenaPlayerSeasonInfo = GameStaticVar.gamePlayer._0024PsD(_1);
		List<PeakArenaCharacterSeasonInfo> source = (from peakArenaCharacterSeasonInfo2 in peakArenaPlayerSeasonInfo.CharInfos.Values
			orderby peakArenaCharacterSeasonInfo2._0024wJb(PeakArenaStaticsQueryType.Statistic_BattleTotal), peakArenaCharacterSeasonInfo2._0024wJb(PeakArenaStaticsQueryType.Statistic_WinTotal), peakArenaCharacterSeasonInfo2.CharId descending
			select peakArenaCharacterSeasonInfo2).ToList();
		PeakArenaCharacterSeasonInfo seed = new PeakArenaCharacterSeasonInfo();
		for (int num = 0; num < m_topStaticType.Length; num++)
		{
			if (m_bestHeroesCtrls.Count <= num)
			{
				break;
			}
			PeakArenaStaticsQueryType staticType = m_topStaticType[num];
			PeakArenaCharacterSeasonInfo peakArenaCharacterSeasonInfo = source.Aggregate(seed, (PeakArenaCharacterSeasonInfo peakArenaCharacterSeasonInfo2, PeakArenaCharacterSeasonInfo peakArenaCharacterSeasonInfo3) => (peakArenaCharacterSeasonInfo2._0024wJb(staticType) <= peakArenaCharacterSeasonInfo3._0024wJb(staticType)) ? peakArenaCharacterSeasonInfo3 : peakArenaCharacterSeasonInfo2);
			SeasonDataHistoryBestHeroUIController seasonDataHistoryBestHeroUIController = m_bestHeroesCtrls.get_Item(num);
			int num2 = ((peakArenaCharacterSeasonInfo._0024wJb(staticType) > 0) ? peakArenaCharacterSeasonInfo.CharId : 0);
			seasonDataHistoryBestHeroUIController.FillInfo(num2);
		}
		ConfigDataPeakArenaSeasonInfo configDataPeakArenaSeasonInfo = ConfigDataLoader.Instance.GetConfigDataPeakArenaSeasonInfo(_1);
		string text = string.Format(StringTableId.StringTableId_PeakArenaSeasonNumber.GetString(), UIUtility.GetChineseNumbers(configDataPeakArenaSeasonInfo.PlayOffSeasonNum));
		m_seasonTitle.SetTextSafely(text);
		m_maxScore.SetTextSafely(peakArenaPlayerSeasonInfo?.Score ?? 0);
		float num3 = ((peakArenaPlayerSeasonInfo != null && peakArenaPlayerSeasonInfo.TotalBattles > 0) ? (1f * (float)peakArenaPlayerSeasonInfo.Wins / (float)peakArenaPlayerSeasonInfo.TotalBattles) : 0f);
		m_winRate.SetTextSafely(num3.ToString("P1"));
		m_totalBattleTimes.SetTextSafely(peakArenaPlayerSeasonInfo?.TotalBattles ?? 0);
		ConfigDataPeakArenaDanInfo configDataPeakArenaDanInfo = ConfigDataLoader.Instance.GetConfigDataPeakArenaDanInfo(peakArenaPlayerSeasonInfo?.Grade ?? 0);
		m_grade.SetTextSafely(configDataPeakArenaDanInfo?.Name ?? "— —");
		PeakArenaUtils.AttachGradeIcon(peakArenaPlayerSeasonInfo?.Grade ?? 0, m_gradeImgDummy.transform, _1: true);
	}

	private void OnViewBtnClick()
	{
		ActionOnViewBtnClick?.Invoke(m_seasonId);
	}
}
