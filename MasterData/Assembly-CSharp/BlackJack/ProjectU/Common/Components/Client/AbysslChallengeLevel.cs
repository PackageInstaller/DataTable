using System;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public class AbysslChallengeLevel : AbysslChallengeLevelBase, IAbysslChallengeLevel, IAbysslChallengeLevelBase, ILogicDS, ILogicBaseDS
{
	public int _0024aGD()
	{
		int num = _0024SnE();
		if (_0024rnE() > num)
		{
			num = _0024rnE();
		}
		return num;
	}

	public int _0024WKB()
	{
		int p = _0024SnE();
		return _0024ynE(p);
	}

	public void _0024AGD(object p1)
	{
		ProAbysslChallengeLevelInfo proAbysslChallengeLevelInfo = p1 as ProAbysslChallengeLevelInfo;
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
			m_topDamageCompletedInfo = PBTransformer._0024Hwb(proAbysslChallengeLevelInfo.TopDamageCompletedInfo);
		}
		m_isOpen = proAbysslChallengeLevelInfo.IsOpen;
		m_version = proAbysslChallengeLevelInfo.Version;
	}
}
