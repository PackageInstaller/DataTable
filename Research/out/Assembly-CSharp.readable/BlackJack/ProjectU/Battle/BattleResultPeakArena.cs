using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Battle;

public class BattleResultPeakArena : BattleResultMultiPlayer
{
	protected bool m_isReceivePeakArena;

	protected override bool canStartHandleResult
	{
		get
		{
			if (m_isReceivePeakArena)
			{
				return base.canStartHandleResult;
			}
			return false;
		}
	}

	public void ReceivePeakArena(int p1, int p2, int p3, int p4, BattleResultDataCollection p5)
	{
		m_isReceivePeakArena = true;
		m_collection = p5;
		PeakArenaPlayerInfo peakArenaPlayerInfo = GameStaticVar.gamePlayer._0024CGD();
		if (peakArenaPlayerInfo != null)
		{
			m_collection.peakArenaResultFeatureData.curPeakArenaGrade = peakArenaPlayerInfo.Grade;
			m_collection.peakArenaResultFeatureData.curPeakArenaStar = peakArenaPlayerInfo.Star;
			m_collection.peakArenaResultFeatureData.curPeakArenaScore = peakArenaPlayerInfo.Score;
			m_collection.peakArenaResultFeatureData.curPeakArenaHotExp = peakArenaPlayerInfo.Hot;
			int totalExp = LevelExpUtility.GetTotalExp(LevelExpUtility.EExpType.PeakArenaStar, m_collection.peakArenaResultFeatureData.prePeakArenaGrade, m_collection.peakArenaResultFeatureData.prePeakArenaStar);
			totalExp += p1;
			LevelExpUtility.GetLevelExp(LevelExpUtility.EExpType.PeakArenaStar, totalExp, out m_collection.peakArenaResultFeatureData.peakArenaWinGrade, out m_collection.peakArenaResultFeatureData.peakArenaWinStar);
			m_collection.peakArenaResultFeatureData.deltaPeakArenaHotExp = p3;
			m_collection.peakArenaResultFeatureData.peakArenaHotExpLevelUp = p2 > 0;
			Debug.Log($"CurGrade:{m_collection.peakArenaResultFeatureData.curPeakArenaGrade},CurStar:{m_collection.peakArenaResultFeatureData.curPeakArenaStar},CurScore:{m_collection.peakArenaResultFeatureData.curPeakArenaScore},CurHot:{m_collection.peakArenaResultFeatureData.curPeakArenaHotExp},WinGrade:{m_collection.peakArenaResultFeatureData.peakArenaWinGrade},WinStar:{m_collection.peakArenaResultFeatureData.peakArenaWinStar},DeltaHot:{m_collection.peakArenaResultFeatureData.deltaPeakArenaHotExp},LevelUp:{m_collection.peakArenaResultFeatureData.peakArenaHotExpLevelUp},StarWinLose:{p1},StarHot:{p2},");
		}
		PeakArenaSeasonInfo peakArenaSeasonInfo = GameStaticVar.gamePlayer._0024dGD();
		if (peakArenaSeasonInfo != null)
		{
			if (peakArenaSeasonInfo.RankingMatch != null)
			{
				m_collection.continueWinCount = peakArenaSeasonInfo.RankingMatch.ConsecutiveWins;
			}
			else
			{
				Debug.LogError("[Result]seasonInfo.RankingMatch is Null");
			}
		}
		else
		{
			Debug.LogError("[Result]PeakArenaSeasonInfo is Null");
		}
		m_collection.SetIntParam("extraScore", p4);
		TryStartHandleResult();
	}

	protected override void OnStartHandleResult()
	{
		if (m_record.m_isGiveUp && TeamUtility.IsFriendTeamType(m_record.m_winTeam.GetValueOrDefault()))
		{
			MessageBox.Show(ConfigDataUtils._0024thb(StringTableId.StringTableId_ArenaReportTip_AttackerEscape), base.OnStartHandleResult);
		}
		else
		{
			base.OnStartHandleResult();
		}
	}

	protected override void LogOutWaiting()
	{
		base.LogOutWaiting();
		Debug.LogError("[Result]m_isReceivePeakArena:" + m_isReceivePeakArena);
	}
}
