using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleCompAchievement4Relic : BattleCompAchievement
{
	private readonly IRelicBattleEnv _0024VU;

	protected readonly List<BattleAchievement> m_battleAchievements = new List<BattleAchievement>();

	private IBattleCompAssist _0024wU;

	private IBattleCompProcessQueue _0024WU;

	public BattleCompAchievement4Relic(IBattleCompOwner _1, List<int> _1, IRelicBattleEnv _1)
		: base(_1, _1)
	{
		_0024VU = _1;
	}

	public override bool _0024BDC()
	{
		if (!base._0024BDC())
		{
			return false;
		}
		_0024wU = m_owner._0024add();
		_0024WU = m_owner._0024qCd();
		foreach (ConfigDataBattleAchievementInfo item2 in _0024VU._0024AFd())
		{
			BattleAchievement item = new BattleAchievement
			{
				m_achievementId = item2.ID,
				m_confInfo = item2
			};
			m_battleAchievements.Add(item);
		}
		return true;
	}

	public override IEnumerable<int> _0024hcd()
	{
		foreach (BattleAchievement battleAchievement in m_battleAchievements)
		{
			if (battleAchievement._0024EwA())
			{
				yield return battleAchievement.m_achievementId;
			}
		}
	}

	public override void _0024KUC(BattleEvent _1)
	{
		base._0024KUC(_1);
		foreach (BattleAchievement battleAchievement in m_battleAchievements)
		{
			if (_0024XvA(battleAchievement, _1))
			{
				_0024zVA(battleAchievement.m_achievementId, battleAchievement.m_confInfo.BattleReward);
				m_owner._0024TCd()._0024XzC();
			}
		}
	}

	private void _0024zVA(int _1, List<BattleRewardInfo> _1)
	{
		_0024WU._0024HAb(1, _1);
		BattleActorChar battleActorChar = _0024VU._0024Yfd();
		if (battleActorChar == null)
		{
			return;
		}
		foreach (BattleRewardInfo item in _1)
		{
			if (item.RewardType == BattleAchievementRewardType.BattleAchievementRewardType_AddRelicBuf)
			{
				battleActorChar._0024EGC(item.P1, 1, -1, BufSrcType.RelicBattle, null, null, null, null);
			}
			else if (item.RewardType == BattleAchievementRewardType.BattleAchievementRewardType_AddBattleAssist)
			{
				BattleTeamBase battleTeamBase = battleActorChar._0024GFC();
				_0024wU._0024Ucd(battleTeamBase, item.P1);
			}
		}
	}
}
