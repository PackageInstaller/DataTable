using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompMotseTheory : GamePlayerCompMotseTheoryBase, IGamePlayerCompMotseTheory, IGamePlayerMotseTheory, IGamePlayerMotseTheoryBase, IGamePlayerCompMotseTheoryBase, IGamePlayerComp
{
	private IGamePlayerCompBattle _0024XBb;

	public GamePlayerCompMotseTheory(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024XBb = _0024kPB()._0024ikD<IGamePlayerCompBattle>("Battle");
		return true;
	}

	public void _0024Xtd(bool _1, int _1, BattleRecord _1)
	{
		BattleResultStatInfo battleResultStatInfo = _0024XBb._0024Kpd();
		List<int> value = null;
		if (_1 && battleResultStatInfo != null)
		{
			if (battleResultStatInfo.m_completedAchievementIds != null && battleResultStatInfo.m_completedAchievementIds.Count > 0)
			{
				foreach (int completedAchievementId in battleResultStatInfo.m_completedAchievementIds)
				{
					m_compBattleBase._0024Ufd(completedAchievementId);
				}
			}
			if (battleResultStatInfo.m_gainedTreasureBoxIds != null && battleResultStatInfo.m_gainedTreasureBoxIds.Count > 0)
			{
				foreach (int gainedTreasureBoxId in battleResultStatInfo.m_gainedTreasureBoxIds)
				{
					m_compBattleBase._0024xfd(gainedTreasureBoxId);
				}
			}
			string key = m_compBasicBase._0024PeD();
			if (!battleResultStatInfo.m_userId2FormationCharIds.TryGetValue(key, out value))
			{
				_0024mPB("MotseStoryBattleFinish Push Failed,levelId={0}", _1);
			}
			BattleStatisticsInfo battleStatisticsInfo = battleResultStatInfo._0024lEb();
			_0024XBb._0024aFd(BattleType.BattleType_MoziScenario, _1, battleStatisticsInfo);
			ConfigDataMoziBattleSectionInfo configDataMoziBattleSectionInfo = ConfigDataLoader.Instance.GetConfigDataMoziBattleSectionInfo(_1);
			if (configDataMoziBattleSectionInfo != null)
			{
				_0024wac(_1, battleStatisticsInfo, configDataMoziBattleSectionInfo.ContentId);
			}
		}
		_0024QuD(_1, _1, value);
	}

	public void _0024ytd(bool _1, int _1, BattleRecord _1, int _1)
	{
		BattleResultStatInfo battleResultStatInfo = _0024XBb._0024Kpd();
		_0024suD(_1, _1, battleResultStatInfo, _1);
		if (!_1)
		{
			return;
		}
		BattleStatisticsInfo battleStatisticsInfo = null;
		if (battleResultStatInfo == null)
		{
			return;
		}
		battleStatisticsInfo = battleResultStatInfo._0024lEb();
		if (battleResultStatInfo.m_completedAchievementIds != null && battleResultStatInfo.m_completedAchievementIds.Count > 0)
		{
			foreach (int completedAchievementId in battleResultStatInfo.m_completedAchievementIds)
			{
				m_compBattleBase._0024Ufd(completedAchievementId);
			}
		}
		if (battleResultStatInfo.m_gainedTreasureBoxIds != null && battleResultStatInfo.m_gainedTreasureBoxIds.Count > 0)
		{
			foreach (int gainedTreasureBoxId in battleResultStatInfo.m_gainedTreasureBoxIds)
			{
				m_compBattleBase._0024xfd(gainedTreasureBoxId);
			}
		}
		m_compBattleBase._0024aFd(BattleType.BattleType_MoziBoss, _1, battleStatisticsInfo);
		ConfigDataMoziBossInfo configDataMoziBossInfo = ConfigDataLoader.Instance.GetConfigDataMoziBossInfo(_1);
		if (configDataMoziBossInfo != null)
		{
			_0024wac(_1, battleStatisticsInfo, configDataMoziBossInfo.ContentId);
		}
	}
}
