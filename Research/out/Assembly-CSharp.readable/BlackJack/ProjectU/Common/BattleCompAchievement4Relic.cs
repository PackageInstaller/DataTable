using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleCompAchievement4Relic : BattleCompAchievement
{
	private readonly IRelicBattleEnv _0024hv;

	protected readonly List<BattleAchievement> m_battleAchievements = new List<BattleAchievement>();

	private IBattleCompAssist _0024Hv;

	private IBattleCompProcessQueue _0024iv;

	public BattleCompAchievement4Relic(IBattleCompOwner p1, List<int> p2, IRelicBattleEnv p3)
		: base(p1, p2)
	{
		_0024hv = p3;
	}

	public override bool _0024WeC()
	{
		if (!base._0024WeC())
		{
			return false;
		}
		_0024Hv = m_owner._0024ced();
		_0024iv = m_owner._0024sDd();
		foreach (ConfigDataBattleAchievementInfo item2 in _0024hv._0024CGd())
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

	public override IEnumerable<int> _0024idd()
	{
		foreach (BattleAchievement battleAchievement in m_battleAchievements)
		{
			if (battleAchievement._0024YwA())
			{
				yield return battleAchievement.m_achievementId;
			}
		}
	}

	public override void _0024lVC(BattleEvent p1)
	{
		base._0024lVC(p1);
		foreach (BattleAchievement battleAchievement in m_battleAchievements)
		{
			if (_0024RVA(battleAchievement, p1))
			{
				_0024twA(battleAchievement.m_achievementId, battleAchievement.m_confInfo.BattleReward);
				m_owner._0024VDd()._0024Yad();
			}
		}
	}

	private void _0024twA(int p1, List<BattleRewardInfo> p2)
	{
		_0024iv._0024Mbb(1, p1);
		BattleActorChar battleActorChar = _0024hv._0024AGd();
		if (battleActorChar == null)
		{
			return;
		}
		foreach (BattleRewardInfo item in p2)
		{
			if (item.RewardType == BattleAchievementRewardType.BattleAchievementRewardType_AddRelicBuf)
			{
				battleActorChar._0024AHC(item.P1, 1, -1, BufSrcType.RelicBattle, null, null, null, null);
			}
			else if (item.RewardType == BattleAchievementRewardType.BattleAchievementRewardType_AddBattleAssist)
			{
				BattleTeamBase p3 = battleActorChar._0024cGC();
				_0024Hv._0024Wdd(p3, item.P1);
			}
		}
	}
}
