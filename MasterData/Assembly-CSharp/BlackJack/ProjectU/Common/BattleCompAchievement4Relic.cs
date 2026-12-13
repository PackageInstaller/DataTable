using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleCompAchievement4Relic : BattleCompAchievement
{
	private readonly IRelicBattleEnv _0024sU;

	protected readonly List<BattleAchievement> m_battleAchievements = new List<BattleAchievement>();

	private IBattleCompAssist _0024SU;

	private IBattleCompProcessQueue _0024tU;

	public BattleCompAchievement4Relic(IBattleCompOwner _1, List<int> _1, IRelicBattleEnv _1)
		: base(_1, _1)
	{
		_0024sU = _1;
	}

	public override bool _0024Fzc()
	{
		if (!base._0024Fzc())
		{
			return false;
		}
		_0024SU = m_owner._0024yyC();
		_0024tU = m_owner._0024oyC();
		foreach (ConfigDataBattleAchievementInfo item2 in _0024sU._0024YAd())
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

	public override IEnumerable<int> _0024fXC()
	{
		foreach (BattleAchievement battleAchievement in m_battleAchievements)
		{
			if (battleAchievement._0024dwA())
			{
				yield return battleAchievement.m_achievementId;
			}
		}
	}

	public override void _0024iqC(BattleEvent _1)
	{
		base._0024iqC(_1);
		foreach (BattleAchievement battleAchievement in m_battleAchievements)
		{
			if (_0024wvA(battleAchievement, _1))
			{
				_0024XVA(battleAchievement.m_achievementId, battleAchievement.m_confInfo.BattleReward);
				m_owner._0024RyC()._0024VUC();
			}
		}
	}

	private void _0024XVA(int _1, List<BattleRewardInfo> _1)
	{
		_0024tU._0024gAb(1, _1);
		BattleActorChar battleActorChar = _0024sU._0024WAd();
		if (battleActorChar == null)
		{
			return;
		}
		foreach (BattleRewardInfo item in _1)
		{
			if (item.RewardType == BattleAchievementRewardType.BattleAchievementRewardType_AddRelicBuf)
			{
				battleActorChar._0024jcC(item.P1, 1, -1, BufSrcType.RelicBattle, null, null, null, null);
			}
			else if (item.RewardType == BattleAchievementRewardType.BattleAchievementRewardType_AddBattleAssist)
			{
				BattleTeamBase battleTeamBase = battleActorChar._0024KbC();
				_0024SU._0024SXC(battleTeamBase, item.P1);
			}
		}
	}
}
