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

	public override DataSectionId _0024GkD()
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

	public void _0024nqc(CliqueChallenge _1)
	{
		m_info = _1;
		m_info.RegEventOnUpdate(() =>
		{
			_0024scd();
		});
		m_info.RegEventOnLeaderboardUpdate(delegate
		{
		});
	}

	private void _0024Nqc()
	{
		_0024scd();
	}

	protected virtual void _0024BfE(CliqueChallengeCliqueType _1)
	{
	}
}
