using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class CliqueChallengeDataSection : CliqueChallengeDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object p1)
	{
		ClearInitedData();
		if (!(p1 is CliqueChallengeDataSectionNtf cliqueChallengeDataSectionNtf))
		{
			DebugUtility._0024WDb("CliqueChallengeDataSection", "InitFromPB", "objData is not CliqueChallengeDataSectionNtf");
			return;
		}
		_0024PCb((ushort)cliqueChallengeDataSectionNtf.Version, (ushort)cliqueChallengeDataSectionNtf.Version);
		Dictionary<CliqueChallengeCliqueType, int> dictionary = new Dictionary<CliqueChallengeCliqueType, int>();
		foreach (KeyValuePair<int, int> alreadyPassNormalLevelInfo in cliqueChallengeDataSectionNtf.AlreadyPassNormalLevelInfos)
		{
			dictionary.Add((CliqueChallengeCliqueType)alreadyPassNormalLevelInfo.Key, alreadyPassNormalLevelInfo.Value);
		}
		Dictionary<CliqueChallengeCliqueType, int> dictionary2 = new Dictionary<CliqueChallengeCliqueType, int>();
		foreach (KeyValuePair<int, int> alreadyPassChallengeLevelInfo in cliqueChallengeDataSectionNtf.AlreadyPassChallengeLevelInfos)
		{
			dictionary2.Add((CliqueChallengeCliqueType)alreadyPassChallengeLevelInfo.Key, alreadyPassChallengeLevelInfo.Value);
		}
		Dictionary<CliqueChallengeCliqueType, int> dictionary3 = new Dictionary<CliqueChallengeCliqueType, int>();
		foreach (KeyValuePair<int, int> item in cliqueChallengeDataSectionNtf.CliqueChallengeHighestScore)
		{
			dictionary3.Add((CliqueChallengeCliqueType)item.Key, item.Value);
		}
		Dictionary<int, CliqueChallengeEventInfo> dictionary4 = new Dictionary<int, CliqueChallengeEventInfo>();
		foreach (KeyValuePair<int, ProCliqueChallengeEventInfo> levelId2Event in cliqueChallengeDataSectionNtf.LevelId2Events)
		{
			dictionary4.Add(levelId2Event.Key, PBTransformer._0024lzb(levelId2Event.Value));
		}
		Dictionary<CliqueChallengeCliqueType, CliqueChallengeEntryInfo> dictionary5 = new Dictionary<CliqueChallengeCliqueType, CliqueChallengeEntryInfo>();
		foreach (KeyValuePair<int, ProCliqueChallengeEntryInfo> entryInfo in cliqueChallengeDataSectionNtf.EntryInfos)
		{
			dictionary5.Add((CliqueChallengeCliqueType)entryInfo.Key, PBTransformer._0024Pzb(entryInfo.Value));
		}
		CliqueChallenge info = new CliqueChallenge.CliqueChallengeBuilder().BuildChallengeHighestScore(dictionary3).BuildLevelId2Events(dictionary4).BuildPassedChallengeLevelInfos(dictionary2)
			.BuildPassedNormalLevelInfos(dictionary)
			.BuildTodayUsedSweepTimes(cliqueChallengeDataSectionNtf.TodayUsedSweepTimes)
			.BuildTodayUsedCollectTimes(cliqueChallengeDataSectionNtf.TodayUsedCollectTimes)
			.BuildLeftSweepTimes(cliqueChallengeDataSectionNtf.LeftSweepTimes)
			.BuildLeftCollectTimes(cliqueChallengeDataSectionNtf.LeftCollectTimes)
			.BuildCurWeekEventEditTimes(cliqueChallengeDataSectionNtf.CurWeekEventEditTimes)
			.BuildEntryInfo(dictionary5)
			.BuildCurWeekEventEditTimes(cliqueChallengeDataSectionNtf.CurWeekEventEditTimes)
			.BuildAccumulateSweepTimes(cliqueChallengeDataSectionNtf.AccumulateSweepTimes)
			.BuildAccumulateCollectTimes(cliqueChallengeDataSectionNtf.AccumulateCollectTimes)
			.FinalBuild();
		m_info = info;
		foreach (KeyValuePair<int, ProCliqueChallengeSparringMatchInfo> sparringMatchInfo in cliqueChallengeDataSectionNtf.SparringMatchInfos)
		{
			CliqueChallengeSparringMatchInfo cliqueChallengeSparringMatchInfo = PBTransformer._0024qzb(sparringMatchInfo.Value);
			if (cliqueChallengeSparringMatchInfo != null)
			{
				m_sparringMatchInfos.set_Item(sparringMatchInfo.Key, cliqueChallengeSparringMatchInfo);
			}
		}
		foreach (KeyValuePair<int, ProCliqueChallengeSMatchChallengeInfo> sMatchChallengeInfo in cliqueChallengeDataSectionNtf.SMatchChallengeInfos)
		{
			CliqueChallengeSMatchChallengeInfo cliqueChallengeSMatchChallengeInfo = PBTransformer._0024rzb(sMatchChallengeInfo.Value);
			if (cliqueChallengeSMatchChallengeInfo != null)
			{
				m_challengeSMatchInfos.set_Item(sMatchChallengeInfo.Key, cliqueChallengeSMatchChallengeInfo);
			}
		}
		foreach (KeyValuePair<int, ProCliqueChallengeCollectLimitOpenInfo> collectLimitOpen in cliqueChallengeDataSectionNtf.CollectLimitOpens)
		{
			CliqueChallengeCollectLimitOpenInfo cliqueChallengeCollectLimitOpenInfo = PBTransformer._0024Szb(collectLimitOpen.Value);
			if (cliqueChallengeCollectLimitOpenInfo != null)
			{
				CollectLimitOpenInfos.set_Item(cliqueChallengeCollectLimitOpenInfo.CliqueType, cliqueChallengeCollectLimitOpenInfo);
			}
		}
	}

	public override void ClearInitedData()
	{
		base.ClearInitedData();
	}
}
