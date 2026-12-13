using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class AbysslChallengeDataSection : AbysslChallengeDataSectionBase, IClientDataSection, IDataSection
{
	public AbysslChallengeLevel _0024NkB(ProAbysslChallengeLevelInfo _1)
	{
		AbysslChallengeLevel abysslChallengeLevel = new AbysslChallengeLevel();
		abysslChallengeLevel._0024YfD(_1);
		return abysslChallengeLevel;
	}

	public void InitFromPB(object _1)
	{
		ClearInitedData();
		AbysslChallengeDataSectionNtf abysslChallengeDataSectionNtf = _1 as AbysslChallengeDataSectionNtf;
		_0024Kcb((ushort)abysslChallengeDataSectionNtf.Version, (ushort)abysslChallengeDataSectionNtf.Version);
		foreach (ProAbysslChallengeLevelInfo levelInfo in abysslChallengeDataSectionNtf.LevelInfos)
		{
			AbysslChallengeLevel abysslChallengeLevel = _0024NkB(levelInfo);
			_0024ULE(abysslChallengeLevel);
		}
		m_sweepAvailableCount = abysslChallengeDataSectionNtf.SweepAvailableCount;
		CurRoundInfo = PBTransformer._0024cVb(abysslChallengeDataSectionNtf.CurRoundInfo);
		NewHardSweepStage = abysslChallengeDataSectionNtf.NewHardSweepStage;
		foreach (KeyValuePair<int, int> item in abysslChallengeDataSectionNtf.Boss2RankP1)
		{
			m_boss2RankP1.set_Item(item.Key, item.Value);
		}
		ConfigDataAbysslChallengeRankInfo configDataAbysslChallengeRankInfo = ConfigDataLoader.Instance.GetConfigDataAbysslChallengeRankInfo(abysslChallengeDataSectionNtf.RankIndex);
		if (configDataAbysslChallengeRankInfo != null)
		{
			ConfigDataAbysslChallengeInfo.Default.RankConfig = configDataAbysslChallengeRankInfo;
			ConfigDataAbysslChallengeInfo.Default.CurRankIndex = configDataAbysslChallengeRankInfo.ID;
		}
		if (ConfigDataAbysslChallengeInfo.Default.RankLS.Count > 0)
		{
			ConfigDataAbysslChallengeInfo.Default.RankLS.Clear();
			ConfigDataAbysslChallengeInfo.Default.RankLS.AddRange(abysslChallengeDataSectionNtf.RankLs);
		}
		ConfigDataAbysslChallengeInfo.Default.HardClosed = abysslChallengeDataSectionNtf.IsNewHard;
	}
}
