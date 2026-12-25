using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompMotseTheory : GamePlayerCompMotseTheoryBase, IGamePlayerCompMotseTheory, IGamePlayerMotseTheory, IGamePlayerMotseTheoryBase, IGamePlayerCompMotseTheoryBase, IGamePlayerComp
{
	private IGamePlayerCompBattle _0024Reb;

	public GamePlayerCompMotseTheory(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024Reb = _0024NrB()._0024aQD<IGamePlayerCompBattle>("Battle");
		return true;
	}

	public void _0024Jzd(bool p1, int p2, BattleRecord p3)
	{
		BattleResultStatInfo battleResultStatInfo = _0024Reb._0024QUd();
		List<int> value = null;
		if (p1 && battleResultStatInfo != null)
		{
			if (battleResultStatInfo.m_completedAchievementIds != null && battleResultStatInfo.m_completedAchievementIds.Count > 0)
			{
				foreach (int completedAchievementId in battleResultStatInfo.m_completedAchievementIds)
				{
					m_compBattleBase._0024YKd(completedAchievementId);
				}
			}
			if (battleResultStatInfo.m_gainedTreasureBoxIds != null && battleResultStatInfo.m_gainedTreasureBoxIds.Count > 0)
			{
				foreach (int gainedTreasureBoxId in battleResultStatInfo.m_gainedTreasureBoxIds)
				{
					m_compBattleBase._0024bld(gainedTreasureBoxId);
				}
			}
			string key = m_compBasicBase._0024qkD();
			if (!battleResultStatInfo.m_userId2FormationCharIds.TryGetValue(key, out value))
			{
				_0024PrB("MotseStoryBattleFinish Push Failed,levelId={0}", p2);
			}
			BattleStatisticsInfo battleStatisticsInfo = battleResultStatInfo._0024Sfb();
			_0024Reb._0024Eld(BattleType.BattleType_MoziScenario, p3, battleStatisticsInfo);
			ConfigDataMoziBattleSectionInfo configDataMoziBattleSectionInfo = ConfigDataLoader.Instance.GetConfigDataMoziBattleSectionInfo(p2);
			if (configDataMoziBattleSectionInfo != null)
			{
				_0024JDc(p3, battleStatisticsInfo, configDataMoziBattleSectionInfo.ContentId);
			}
		}
		_0024kAe(p2, p1, value);
	}

	public void _0024kzd(bool p1, int p2, BattleRecord p3, int p4)
	{
		BattleResultStatInfo battleResultStatInfo = _0024Reb._0024QUd();
		_0024LAe(p2, p1, battleResultStatInfo, p4);
		if (!p1)
		{
			return;
		}
		BattleStatisticsInfo battleStatisticsInfo = null;
		if (battleResultStatInfo == null)
		{
			return;
		}
		battleStatisticsInfo = battleResultStatInfo._0024Sfb();
		if (battleResultStatInfo.m_completedAchievementIds != null && battleResultStatInfo.m_completedAchievementIds.Count > 0)
		{
			foreach (int completedAchievementId in battleResultStatInfo.m_completedAchievementIds)
			{
				m_compBattleBase._0024YKd(completedAchievementId);
			}
		}
		if (battleResultStatInfo.m_gainedTreasureBoxIds != null && battleResultStatInfo.m_gainedTreasureBoxIds.Count > 0)
		{
			foreach (int gainedTreasureBoxId in battleResultStatInfo.m_gainedTreasureBoxIds)
			{
				m_compBattleBase._0024bld(gainedTreasureBoxId);
			}
		}
		m_compBattleBase._0024Eld(BattleType.BattleType_MoziBoss, p3, battleStatisticsInfo);
		ConfigDataMoziBossInfo configDataMoziBossInfo = ConfigDataLoader.Instance.GetConfigDataMoziBossInfo(p2);
		if (configDataMoziBossInfo != null)
		{
			_0024JDc(p3, battleStatisticsInfo, configDataMoziBossInfo.ContentId);
		}
	}
}
