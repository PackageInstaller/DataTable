using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.CommonDefine.CommonDefine;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class CliqueChallengeDataSectionBase : DataSection
{
	public CliqueChallenge m_info;

	public Dictionary<CliqueChallengeCliqueType, CliqueChallengeCollectLimitOpenInfo> CollectLimitOpenInfos = new Dictionary<CliqueChallengeCliqueType, CliqueChallengeCollectLimitOpenInfo>();

	public Dictionary<int, CliqueChallengeSparringMatchInfo> m_sparringMatchInfos = new Dictionary<int, CliqueChallengeSparringMatchInfo>();

	public Dictionary<int, CliqueChallengeSMatchChallengeInfo> m_challengeSMatchInfos = new Dictionary<int, CliqueChallengeSMatchChallengeInfo>();

	public override DataSectionId _0024YqD()
	{
		return DataSectionId.DataSectionId_CliqueChallenge;
	}

	public override void ClearInitedData()
	{
		base.ClearInitedData();
		CliqueChallenge.CliqueChallengeBuilder cliqueChallengeBuilder = new CliqueChallenge.CliqueChallengeBuilder();
		m_info = cliqueChallengeBuilder.BuildDefault();
		m_sparringMatchInfos.Clear();
		m_challengeSMatchInfos.Clear();
		CollectLimitOpenInfos.Clear();
	}

	public void _0024dVc(CliqueChallenge p1)
	{
		m_info = p1;
		m_info.RegEventOnUpdate(() =>
		{
			_0024wHd();
		});
		m_info.RegEventOnLeaderboardUpdate((CliqueChallengeCliqueType cliqueChallengeCliqueType) =>
		{
		});
	}

	private void _0024DVc()
	{
		_0024wHd();
	}

	protected virtual void _0024JNE(CliqueChallengeCliqueType p1)
	{
	}
}
