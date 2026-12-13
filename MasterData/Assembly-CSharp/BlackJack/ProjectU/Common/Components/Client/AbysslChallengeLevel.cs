using System;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public class AbysslChallengeLevel : AbysslChallengeLevelBase, IAbysslChallengeLevel, IAbysslChallengeLevelBase, ILogicDS, ILogicBaseDS
{
	public int _0024yfD()
	{
		int num = _0024bmE();
		if (_0024ZLE() > num)
		{
			num = _0024ZLE();
		}
		return num;
	}

	public int _0024okB()
	{
		int num = _0024bmE();
		return _0024GmE(num);
	}

	public void _0024YfD(object _1)
	{
		ProAbysslChallengeLevelInfo proAbysslChallengeLevelInfo = _1 as ProAbysslChallengeLevelInfo;
		m_levelId = proAbysslChallengeLevelInfo.LevelId;
		m_topDamage = proAbysslChallengeLevelInfo.TopDamage;
		m_rankTopDamage = proAbysslChallengeLevelInfo.RankTopDamage;
		m_rankIndex = proAbysslChallengeLevelInfo.RankIndex;
		m_oldTopDamage = proAbysslChallengeLevelInfo.OldTopDamage;
		m_rewardTopStageIndex = proAbysslChallengeLevelInfo.RewardTopStageIndex;
		m_startTime = new DateTime(proAbysslChallengeLevelInfo.StartTime);
		m_endTime = new DateTime(proAbysslChallengeLevelInfo.EndTime);
		m_affixIds.AddRange(proAbysslChallengeLevelInfo.AffixIds);
		if (proAbysslChallengeLevelInfo.TopDamageCompletedInfo != null)
		{
			m_topDamageCompletedInfo = PBTransformer._0024aVb(proAbysslChallengeLevelInfo.TopDamageCompletedInfo);
		}
		m_isOpen = proAbysslChallengeLevelInfo.IsOpen;
		m_version = proAbysslChallengeLevelInfo.Version;
	}
}
