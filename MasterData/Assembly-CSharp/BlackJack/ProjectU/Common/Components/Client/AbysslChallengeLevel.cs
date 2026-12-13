using System;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public class AbysslChallengeLevel : AbysslChallengeLevelBase, IAbysslChallengeLevel, IAbysslChallengeLevelBase, ILogicDS, ILogicBaseDS
{
	public int _0024ZaD()
	{
		int num = _0024KEE();
		if (_0024jEE() > num)
		{
			num = _0024jEE();
		}
		return num;
	}

	public int _0024pjB()
	{
		int num = _0024KEE();
		return _0024qEE(num);
	}

	public void _0024aAD(object _1)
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
			m_topDamageCompletedInfo = PBTransformer._0024Vvb(proAbysslChallengeLevelInfo.TopDamageCompletedInfo);
		}
		m_isOpen = proAbysslChallengeLevelInfo.IsOpen;
		m_version = proAbysslChallengeLevelInfo.Version;
	}
}
