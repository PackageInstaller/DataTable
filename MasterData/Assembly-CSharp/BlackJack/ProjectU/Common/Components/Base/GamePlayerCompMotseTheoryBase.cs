using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class GamePlayerCompMotseTheoryBase : GamePlayerCompBase, IGamePlayerCompMotseTheoryBase, IGamePlayerMotseTheoryBase, IGamePlayerComp, ICustomizedProviderForBattle
{
	protected IMotseTheoryDataContainerBase m_dcBase;

	protected IGamePlayerCompBasicCtxBase m_compBasicBase;

	protected IGamePlayerCompBagBase m_compBagBase;

	protected IGamePlayerCompDataStatisticsBase m_compStatisticsBase;

	protected IGamePlayerCompBattleBase m_compBattleBase;

	protected IGamePlayerCompCharacterBase m_compCharacterBase;

	protected IGamePlayerCompOperationalActivityBase m_compOperationalActivityBase;

	protected IGamePlayerCompEventPipeBase m_compEventPipeBase;

	public GamePlayerCompMotseTheoryBase(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override string GetName()
	{
		return "MotseTheory";
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		m_dcBase = _0024kPB()._0024nLd();
		m_compBasicBase = _0024kPB()._0024ikD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compBagBase = _0024kPB()._0024ikD<IGamePlayerCompBagBase>("Bag");
		m_compStatisticsBase = _0024kPB()._0024ikD<IGamePlayerCompDataStatisticsBase>("DataStatistics");
		m_compBattleBase = _0024kPB()._0024ikD<IGamePlayerCompBattleBase>("Battle");
		m_compCharacterBase = _0024kPB()._0024ikD<IGamePlayerCompCharacterBase>("Character");
		m_compOperationalActivityBase = _0024kPB()._0024ikD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compEventPipeBase = _0024kPB()._0024ikD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compBasicBase.EventOnDailyRefresh += () =>
		{
			foreach (KeyValuePair<int, MotseTheoryUnit> item in m_dcBase._0024OVe())
			{
				m_dcBase._0024lVe(item.Value.Id, 0);
			}
		};
		return true;
	}

	public override bool _0024Rod()
	{
		if (!base._0024Rod())
		{
			return false;
		}
		m_compBattleBase._0024gFd(this);
		return true;
	}

	public int _0024LuD(int _1)
	{
		return m_dcBase._0024JVe(_1);
	}

	public int _0024muD(int _1)
	{
		return m_dcBase._0024KVe(_1);
	}

	public int _0024MuD(int _1)
	{
		return m_dcBase._0024IVe(_1);
	}

	public int _0024nuD(int _1)
	{
		return m_dcBase._0024PVe(_1);
	}

	public List<MoziBossUnitUnlockInfo> _0024NuD(int _1)
	{
		int num = m_dcBase._0024IVe(_1);
		if (num == 0)
		{
			return null;
		}
		List<MoziBossUnitUnlockInfo> list = new List<MoziBossUnitUnlockInfo>();
		ConfigDataMoziBattleSectionInfo configDataMoziBattleSectionInfo = ConfigDataLoader.Instance.GetConfigDataMoziBattleSectionInfo(num);
		int num2 = 100;
		while (configDataMoziBattleSectionInfo != null && num2 > 0)
		{
			num2--;
			list.AddRange(configDataMoziBattleSectionInfo.UnlockUnits);
			configDataMoziBattleSectionInfo = configDataMoziBattleSectionInfo.PreSection;
		}
		return list;
	}

	public IEnumerable<int> _0024ouD(int _1)
	{
		return m_dcBase._0024LVe(_1);
	}

	public IEnumerable<int> _0024OuD(int _1)
	{
		return m_dcBase._0024nVe(_1);
	}

	public bool _0024PuD(int _1, out int _1)
	{
		ConfigDataMoziBattleSectionInfo configDataMoziBattleSectionInfo = ConfigDataLoader.Instance.GetConfigDataMoziBattleSectionInfo(_1);
		if (configDataMoziBattleSectionInfo == null)
		{
			_1 = 3101;
			return false;
		}
		if (!_0024vac(configDataMoziBattleSectionInfo.ContentId, out _1))
		{
			return false;
		}
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024eTD(configDataMoziBattleSectionInfo.Belong.ActivityId);
		DateTime dateTime = m_compBasicBase._0024Jpd();
		DateTime dateTime2 = iLBOperationalActivityBase._0024FCe();
		if (configDataMoziBattleSectionInfo.DaysSinceFuncOpen != 0)
		{
			DateTime dateTime3 = dateTime2.AddDays(configDataMoziBattleSectionInfo.DaysSinceFuncOpen);
			DateTime dateTime4 = m_compBasicBase._0024fDD(dateTime3);
			if (dateTime < dateTime4)
			{
				_1 = 7310;
				return false;
			}
		}
		if (configDataMoziBattleSectionInfo.PreSection != null && !_0024puD(configDataMoziBattleSectionInfo.PreSection.ID))
		{
			_1 = 7601;
			return false;
		}
		if (!_0024puD(_1))
		{
			if (!m_compBasicBase._0024bDD(configDataMoziBattleSectionInfo.FirstEnergySuccess))
			{
				_1 = 2005;
				return false;
			}
			if (m_compBagBase._0024tcD())
			{
				_1 = 3001;
				return false;
			}
		}
		IGamePlayerCompPeakArenaBase gamePlayerCompPeakArenaBase = _0024kPB()._0024ikD<IGamePlayerCompPeakArenaBase>("PeakArena");
		if (gamePlayerCompPeakArenaBase != null && gamePlayerCompPeakArenaBase._0024IUD())
		{
			_1 = 8946;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024puD(int _1)
	{
		ConfigDataMoziBattleSectionInfo configDataMoziBattleSectionInfo = ConfigDataLoader.Instance.GetConfigDataMoziBattleSectionInfo(_1);
		if (configDataMoziBattleSectionInfo == null || configDataMoziBattleSectionInfo.Belong == null)
		{
			return false;
		}
		int num = m_dcBase._0024IVe(configDataMoziBattleSectionInfo.Belong.ID);
		if (num == _1)
		{
			return true;
		}
		ConfigDataMoziBattleSectionInfo configDataMoziBattleSectionInfo2 = ConfigDataLoader.Instance.GetConfigDataMoziBattleSectionInfo(num);
		int num2 = 100;
		while (configDataMoziBattleSectionInfo2 != null && num2 > 0)
		{
			num2--;
			if (configDataMoziBattleSectionInfo2.ID == _1)
			{
				return true;
			}
			configDataMoziBattleSectionInfo2 = configDataMoziBattleSectionInfo2.PreSection;
		}
		return false;
	}

	public void _0024quD(int _1)
	{
		ConfigDataMoziBattleSectionInfo configDataMoziBattleSectionInfo = ConfigDataLoader.Instance.GetConfigDataMoziBattleSectionInfo(_1);
		if (configDataMoziBattleSectionInfo.BattleSceneId > 0)
		{
			m_compBattleBase._0024Hfd(BattleType.BattleType_MoziScenario, _1, configDataMoziBattleSectionInfo.BattleSceneId);
		}
		else if (!_0024puD(_1))
		{
			m_dcBase._0024jVe(configDataMoziBattleSectionInfo.Belong.ID, _1);
			m_compBasicBase._0024CeD(configDataMoziBattleSectionInfo.FirstPlayerExp, GameFunctionType.GameFunctionType_MoziScenario);
			m_compBasicBase._0024deD(-configDataMoziBattleSectionInfo.FirstEnergySuccess, GameFunctionType.GameFunctionType_MoziScenario, true);
		}
	}

	public void _0024QuD(int _1, bool _1, List<int> _1)
	{
		if (_1)
		{
			bool flag = false;
			if (!_0024puD(_1))
			{
				flag = true;
				ConfigDataMoziBattleSectionInfo configDataMoziBattleSectionInfo = ConfigDataLoader.Instance.GetConfigDataMoziBattleSectionInfo(_1);
				if (_1 != null && _1.Count > 0)
				{
					foreach (int item in _1)
					{
						m_compCharacterBase._0024chD(item, configDataMoziBattleSectionInfo.FirstCharExp, GameFunctionType.GameFunctionType_MoziScenario);
					}
				}
				m_dcBase._0024jVe(configDataMoziBattleSectionInfo.Belong.ID, _1);
				m_compBasicBase._0024CeD(configDataMoziBattleSectionInfo.FirstPlayerExp, GameFunctionType.GameFunctionType_MoziScenario);
				m_compBasicBase._0024deD(-configDataMoziBattleSectionInfo.FirstEnergySuccess, GameFunctionType.GameFunctionType_MoziScenario, true);
			}
			GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.MoziStoryComplete, _1, flag ? 1 : 0);
			m_compEventPipeBase._0024AnD(gameEventDefault);
			_0024lPB("MoziStoryComplete LevelId:{0} isFirstComplete:{1} ", _1, flag);
		}
		m_compBattleBase._0024nfd();
	}

	public bool _0024ruD(int _1, out int _1)
	{
		ConfigDataMoziBossInfo configDataMoziBossInfo = ConfigDataLoader.Instance.GetConfigDataMoziBossInfo(_1);
		if (configDataMoziBossInfo == null)
		{
			_1 = 3101;
			return false;
		}
		if (!_0024vac(configDataMoziBossInfo.ContentId, out _1))
		{
			return false;
		}
		ConfigDataMoziContent configDataMoziContent = ConfigDataLoader.Instance.GetConfigDataMoziContent(configDataMoziBossInfo.ContentId);
		if (configDataMoziContent.BossUnlock > 0 && !_0024puD(configDataMoziContent.BossUnlock))
		{
			_1 = 7607;
			return false;
		}
		if ((long)m_dcBase._0024KVe(configDataMoziBossInfo.ContentId) >= (long)configDataMoziContent.DailyTimes)
		{
			_1 = 7604;
			return false;
		}
		if (!m_compBasicBase._0024bDD(configDataMoziBossInfo.EnergySuccess))
		{
			_1 = 2005;
			return false;
		}
		if (!_0024tac(configDataMoziBossInfo.ContentId, MoziBossUnitType.MoziBossUnitType_Core, configDataMoziBossInfo.Core))
		{
			_1 = 7602;
			return false;
		}
		foreach (int unitId in configDataMoziBossInfo.UnitIds)
		{
			if (!_0024tac(configDataMoziBossInfo.ContentId, MoziBossUnitType.MoziBossUnitType_Skill, unitId))
			{
				_1 = 7603;
				return false;
			}
		}
		IGamePlayerCompPeakArenaBase gamePlayerCompPeakArenaBase = _0024kPB()._0024ikD<IGamePlayerCompPeakArenaBase>("PeakArena");
		if (gamePlayerCompPeakArenaBase != null && gamePlayerCompPeakArenaBase._0024IUD())
		{
			_1 = 8946;
			return false;
		}
		_1 = 0;
		return true;
	}

	public void _0024RuD(int _1)
	{
		ConfigDataMoziBossInfo configDataMoziBossInfo = ConfigDataLoader.Instance.GetConfigDataMoziBossInfo(_1);
		m_compBattleBase._0024Hfd(BattleType.BattleType_MoziBoss, _1, configDataMoziBossInfo.BattleSceneId);
	}

	protected int _0024Sac()
	{
		return m_compBattleBase._0024Gfd(0);
	}

	public void _0024suD(int _1, bool _1, BattleResultStatInfo _1, int _1)
	{
		if (_1)
		{
			ConfigDataMoziBossInfo battleData = ConfigDataLoader.Instance.GetConfigDataMoziBossInfo(_1);
			if (_1 != null && _1.m_userId2FormationCharIds.TryGetValue(m_compBasicBase._0024PeD(), out var value))
			{
				value.ForEach((int num3) =>
				{
					m_compCharacterBase._0024chD(num3, battleData.CharExp, GameFunctionType.GameFunctionType_MoziBoss);
				});
			}
			m_compBasicBase._0024CeD(battleData.PlayerExp, GameFunctionType.GameFunctionType_MoziBoss);
			int num = m_dcBase._0024KVe(battleData.ContentId);
			m_dcBase._0024lVe(battleData.ContentId, num + 1);
			m_compBasicBase._0024deD(-battleData.EnergySuccess, GameFunctionType.GameFunctionType_MoziBoss, _1: true, _1.ToString());
			int num2 = m_dcBase._0024JVe(battleData.ContentId);
			if (_1 > num2)
			{
				m_dcBase._0024kVe(battleData.ContentId, _1);
				GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.MoziTotalScoreChanged, battleData.ContentId, _1);
				m_compEventPipeBase._0024AnD(gameEventDefault);
			}
			GameEventDefault gameEventDefault2 = new GameEventDefault(GameEventIdDefine.MoziBossComplete, battleData.ContentId, _1, _1, num2);
			m_compEventPipeBase._0024AnD(gameEventDefault2);
			_0024lPB("MoziBossComplete ContentId:{0} BattleId:{1} CurScore:{2} OldScore:{3}", battleData.ContentId, _1, _1, num2);
		}
		m_compBattleBase._0024nfd();
	}

	public bool _0024SuD(int _1, out int _1)
	{
		ConfigDataMoziScoreRewardInfo configDataMoziScoreRewardInfo = ConfigDataLoader.Instance.GetConfigDataMoziScoreRewardInfo(_1);
		if (configDataMoziScoreRewardInfo == null)
		{
			_1 = 3101;
			return false;
		}
		if (!_0024Vac(configDataMoziScoreRewardInfo.ContentId, out _1))
		{
			return false;
		}
		HashSet<int> hashSet = m_dcBase._0024LVe(configDataMoziScoreRewardInfo.ContentId);
		if (hashSet != null && hashSet.Contains(_1))
		{
			_1 = 7605;
			return false;
		}
		if (m_dcBase._0024JVe(configDataMoziScoreRewardInfo.ContentId) < configDataMoziScoreRewardInfo.Score)
		{
			_1 = 7606;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024tuD(int _1, int _1)
	{
		return m_dcBase._0024LVe(_1)?.Contains(_1) ?? false;
	}

	public void _0024TuD(int _1)
	{
		ConfigDataMoziScoreRewardInfo configDataMoziScoreRewardInfo = ConfigDataLoader.Instance.GetConfigDataMoziScoreRewardInfo(_1);
		m_dcBase._0024mVe(configDataMoziScoreRewardInfo.ContentId, _1);
	}

	public bool _0024uuD(int _1, out int _1)
	{
		ConfigDataMoziTaskRewardInfo configDataMoziTaskRewardInfo = ConfigDataLoader.Instance.GetConfigDataMoziTaskRewardInfo(_1);
		if (configDataMoziTaskRewardInfo == null)
		{
			_1 = 3101;
			return false;
		}
		if (!_0024Vac(configDataMoziTaskRewardInfo.ContentId, out _1))
		{
			return false;
		}
		if (m_compBagBase._0024tcD())
		{
			_1 = 3001;
			return false;
		}
		if (m_dcBase._0024PVe(configDataMoziTaskRewardInfo.ContentId) < configDataMoziTaskRewardInfo.Score)
		{
			_1 = 7606;
			return false;
		}
		HashSet<int> hashSet = m_dcBase._0024nVe(configDataMoziTaskRewardInfo.ContentId);
		if (hashSet != null && hashSet.Contains(_1))
		{
			_1 = 7605;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024UuD(int _1, int _1)
	{
		return m_dcBase._0024nVe(_1)?.Contains(_1) ?? false;
	}

	public void _0024vuD(int _1)
	{
		ConfigDataMoziTaskRewardInfo configDataMoziTaskRewardInfo = ConfigDataLoader.Instance.GetConfigDataMoziTaskRewardInfo(_1);
		m_dcBase._0024NVe(configDataMoziTaskRewardInfo.ContentId, _1);
	}

	public int _0024VuD(int _1)
	{
		ConfigDataMoziBossInfo configDataMoziBossInfo = ConfigDataLoader.Instance.GetConfigDataMoziBossInfo(_1);
		if (configDataMoziBossInfo == null)
		{
			_0024MPB("get MoziBossInfo failed! bossBattleId:{0}", _1);
			return 0;
		}
		ConfigDataMoziBossScore configDataMoziBossScore = ConfigDataLoader.Instance.GetConfigDataMoziBossScore(configDataMoziBossInfo.ScoreGroupID);
		if (configDataMoziBossScore == null)
		{
			return 0;
		}
		return _0024Uac(configDataMoziBossInfo, configDataMoziBossScore);
	}

	public bool _0024wuD(int _1)
	{
		ConfigDataMoziContent configDataMoziContent = ConfigDataLoader.Instance.GetConfigDataMoziContent(_1);
		if (configDataMoziContent == null)
		{
			return false;
		}
		return configDataMoziContent.RecommendChars.Count > 0;
	}

	public IEnumerable<ConfigDataMoziBossRecommendCharacterInfo> _0024WuD(int _1)
	{
		List<ConfigDataMoziBossRecommendCharacterInfo> list = new List<ConfigDataMoziBossRecommendCharacterInfo>();
		ConfigDataMoziContent configDataMoziContent = ConfigDataLoader.Instance.GetConfigDataMoziContent(_1);
		if (configDataMoziContent == null || configDataMoziContent.RecommendChars.Count == 0)
		{
			return list;
		}
		list.AddRange(configDataMoziContent.RecommendChars);
		list.Sort((ConfigDataMoziBossRecommendCharacterInfo configDataMoziBossRecommendCharacterInfo, ConfigDataMoziBossRecommendCharacterInfo configDataMoziBossRecommendCharacterInfo2) => configDataMoziBossRecommendCharacterInfo.Sort - configDataMoziBossRecommendCharacterInfo2.Sort);
		return list;
	}

	public void _0024mBe(int _1, int _1)
	{
		if (ConfigDataLoader.Instance.GetConfigDataMoziContent(_1) != null)
		{
			int num = m_dcBase._0024KVe(_1);
			m_dcBase._0024lVe(_1, num - _1);
			return;
		}
		foreach (KeyValuePair<int, MotseTheoryUnit> item in m_dcBase._0024OVe())
		{
			m_dcBase._0024lVe(item.Value.Id, item.Value.DailyChallengeTimes - _1);
		}
	}

	public void _0024MBe(int _1, int _1)
	{
		ConfigDataMoziContent configDataMoziContent = ConfigDataLoader.Instance.GetConfigDataMoziContent(_1);
		if (configDataMoziContent == null)
		{
			return;
		}
		ConfigDataMoziBattleSectionInfo configDataMoziBattleSectionInfo = ConfigDataLoader.Instance.GetConfigDataMoziBattleSectionInfo(_1);
		if (configDataMoziBattleSectionInfo == null || configDataMoziBattleSectionInfo.Belong.ID != _1)
		{
			ConfigDataMoziBattleSectionInfo configDataMoziBattleSectionInfo2 = ConfigDataLoader.Instance.GetConfigDataMoziBattleSectionInfo(configDataMoziContent.LevelStartId);
			while (configDataMoziBattleSectionInfo2.Next != 0)
			{
				configDataMoziBattleSectionInfo2 = ConfigDataLoader.Instance.GetConfigDataMoziBattleSectionInfo(configDataMoziBattleSectionInfo2.Next);
			}
			m_dcBase._0024jVe(_1, configDataMoziBattleSectionInfo2.ID);
		}
		else
		{
			m_dcBase._0024jVe(_1, _1);
		}
	}

	public void _0024nBe(int _1)
	{
		if (ConfigDataLoader.Instance.GetConfigDataMoziContent(_1) != null)
		{
			m_dcBase._0024jVe(_1, 0);
		}
	}

	public void _0024NBe(int _1, int _1)
	{
		if (ConfigDataLoader.Instance.GetConfigDataMoziContent(_1) != null)
		{
			m_dcBase._0024kVe(_1, _1);
		}
	}

	public void _0024oBe(int _1)
	{
		m_dcBase._0024MVe(_1);
	}

	public void _0024OBe(int _1)
	{
		m_dcBase._0024oVe(_1);
	}

	public void _0024pBe(int _1)
	{
		throw new NotImplementedException();
	}

	protected virtual void _0024PBe()
	{
		foreach (KeyValuePair<int, MotseTheoryUnit> item in m_dcBase._0024OVe())
		{
			m_dcBase._0024lVe(item.Value.Id, 0);
		}
	}

	protected bool _0024tac(int _1, MoziBossUnitType _1, int _1)
	{
		List<MoziBossUnitUnlockInfo> list = _0024NuD(_1);
		if (list == null || list.Count == 0)
		{
			return false;
		}
		foreach (MoziBossUnitUnlockInfo item in list)
		{
			if (item.Equals(_1, _1))
			{
				return true;
			}
		}
		return false;
	}

	protected bool _0024Tac(int _1, MoziBossUnitUnlockInfo _1)
	{
		if (_1 == null)
		{
			return true;
		}
		return _0024tac(_1, _1.UnitType, _1.Param1);
	}

	protected int _0024uac(int _1, BattleResultStatInfo _1)
	{
		if (_1 == null || string.IsNullOrEmpty(m_compBasicBase._0024PeD()))
		{
			return 0;
		}
		ConfigDataMoziBossInfo configDataMoziBossInfo = ConfigDataLoader.Instance.GetConfigDataMoziBossInfo(_1);
		if (configDataMoziBossInfo == null)
		{
			_0024MPB("get MoziBossInfo failed! bossBattleId:{0}", _1);
			return 0;
		}
		ConfigDataMoziBossScore configDataMoziBossScore = ConfigDataLoader.Instance.GetConfigDataMoziBossScore(configDataMoziBossInfo.ScoreGroupID);
		if (configDataMoziBossScore == null)
		{
			return 0;
		}
		int battleTurnCount = _1.m_battleTurnCount;
		int actionCount = _1.m_actionCount;
		int num = _1._0024KEb(m_compBasicBase._0024PeD());
		if (num == 0)
		{
			return 0;
		}
		int count = _1.m_deadAttackerCharIds.Count;
		return _0024Uac(configDataMoziBossInfo, configDataMoziBossScore, battleTurnCount, actionCount, num, count);
	}

	private int _0024Uac(ConfigDataMoziBossInfo _1, ConfigDataMoziBossScore _1, int _1 = 1, int _1 = 1, int _1 = 1, int _1 = 0)
	{
		int killScore = _1.KillScore;
		int num = 0;
		foreach (SkillCountScore item in _1.SkillCountScore)
		{
			if (item.SkillCount == _1.UnitIds.Count)
			{
				num = item.Score;
				break;
			}
		}
		if (_1 + _1.RoundRatio == 0 || _1.TurnRatio == 0)
		{
			return 0;
		}
		double num2 = _1.RoundRatio;
		double num3 = _1.TurnRatio;
		double num4 = _1.TeamRatio;
		double num5 = _1.DeathRatio;
		return (int)((double)_1.EnlargeRatio / 100.0 * ((double)killScore + (double)num / ((double)_1 + num2) * (1.0 - (double)_1 / num3) * (1.0 - (double)_1 * num4 / 100.0) * (1.0 + (num5 - (double)(_1 * 10)) / 100.0)));
	}

	protected bool _0024vac(int _1, out int _1)
	{
		ConfigDataMoziContent configDataMoziContent = ConfigDataLoader.Instance.GetConfigDataMoziContent(_1);
		if (configDataMoziContent == null)
		{
			_1 = 3101;
			return false;
		}
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024eTD(configDataMoziContent.ActivityId);
		DateTime dateTime = m_compBasicBase._0024Jpd();
		if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024hCe(dateTime))
		{
			_1 = 6907;
			return false;
		}
		if (!iLBOperationalActivityBase._0024LCe())
		{
			_1 = 6955;
			return false;
		}
		_1 = 0;
		return true;
	}

	protected bool _0024Vac(int _1, out int _1)
	{
		ConfigDataMoziContent configDataMoziContent = ConfigDataLoader.Instance.GetConfigDataMoziContent(_1);
		if (configDataMoziContent == null)
		{
			_1 = 3101;
			return false;
		}
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024eTD(configDataMoziContent.ActivityId);
		if (iLBOperationalActivityBase == null)
		{
			_1 = 6907;
			return false;
		}
		DateTime dateTime = m_compBasicBase._0024Jpd();
		if (!iLBOperationalActivityBase._0024JCe(dateTime) || iLBOperationalActivityBase._0024ICe(dateTime))
		{
			_1 = 6916;
			return false;
		}
		if (!iLBOperationalActivityBase._0024LCe())
		{
			_1 = 6955;
			return false;
		}
		_1 = 0;
		return true;
	}

	protected void _0024wac(BattleRecord _1, BattleStatisticsInfo _1, int _1)
	{
		ObjectGameEvent objectGameEvent = new ObjectGameEvent(GameEventIdDefine.Mozi, 3);
		objectGameEvent._0024ZGb(0, _1);
		objectGameEvent._0024ZGb(1, _1);
		objectGameEvent._0024ZGb(2, _1);
		m_compEventPipeBase._0024AnD(objectGameEvent);
	}

	private IEnumerable<BattleType> _0024qBe()
	{
		return new List<BattleType> { BattleType.BattleType_MoziBoss };
	}

	IEnumerable<BattleType> ICustomizedProviderForBattle._0024nFd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $qBe
		return this._0024qBe();
	}

	private bool _0024QBe(BattleType _1, out int _1)
	{
		_1 = 4181;
		return false;
	}

	bool ICustomizedProviderForBattle._0024NFd(BattleType _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $QBe
		return this._0024QBe(_1, out _1);
	}

	private IEnumerable<int> _0024rBe(BattleType _1)
	{
		return null;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024oFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $rBe
		return this._0024rBe(_1);
	}

	private BattleBase _0024RBe(BattleType _1, IPropertiesCalculaterPool _1)
	{
		return new Battle4SinglePlayer(_1);
	}

	BattleBase ICustomizedProviderForBattle._0024OFd(BattleType _1, IPropertiesCalculaterPool _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $RBe
		return this._0024RBe(_1, _1);
	}

	private void _0024sBe(BattleType _1)
	{
	}

	void ICustomizedProviderForBattle._0024pFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $sBe
		this._0024sBe(_1);
	}

	private void _0024SBe(BattleType _1, out int _1)
	{
		_1 = 0;
	}

	void ICustomizedProviderForBattle._0024PFd(BattleType _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $SBe
		this._0024SBe(_1, out _1);
	}

	private BattleCamp _0024tBe(BattleType _1)
	{
		return BattleCamp.Attack;
	}

	BattleCamp ICustomizedProviderForBattle._0024qFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $tBe
		return this._0024tBe(_1);
	}

	private bool _0024TBe(BattleType _1)
	{
		return false;
	}

	bool ICustomizedProviderForBattle._0024QFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $TBe
		return this._0024TBe(_1);
	}

	private bool _0024uBe(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		throw new NotImplementedException();
	}

	bool ICustomizedProviderForBattle._0024rFd(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $uBe
		return this._0024uBe(_1, _1, out _1);
	}

	public bool _0024uEd(BattleType _1)
	{
		return false;
	}

	public bool _0024UEd(BattleType _1, int _1, out int _1)
	{
		throw new NotImplementedException();
	}

	private void _0024UBe(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
	}

	void ICustomizedProviderForBattle._0024RFd(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $UBe
		this._0024UBe(_1, ref _1, ref _1, ref _1, ref _1);
	}

	private void _0024vBe(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
	}

	void ICustomizedProviderForBattle._0024sFd(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $vBe
		this._0024vBe(_1, ref _1, ref _1, _1);
	}

	private void _0024VBe(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
		if (_1 == null || _1 != BattleType.BattleType_MoziBoss)
		{
			return;
		}
		int num = _0024Sac();
		ConfigDataMoziBossInfo configDataMoziBossInfo = ConfigDataLoader.Instance.GetConfigDataMoziBossInfo(num);
		if (configDataMoziBossInfo == null)
		{
			return;
		}
		foreach (ConfigDataMoziBossRecommendCharacterInfo item2 in _0024WuD(configDataMoziBossInfo.ContentId))
		{
			foreach (int bufId in item2.BufIds)
			{
				ParticularBufInfo item = new ParticularBufInfo
				{
					BufId = bufId,
					BufSrcType = BufSrcType.MoziBossReCommChar,
					CharId = item2.CharId
				};
				_1.Add(item);
			}
		}
	}

	void ICustomizedProviderForBattle._0024SFd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $VBe
		this._0024VBe(_1, _1, ref _1, ref _1);
	}

	private void _0024wBe(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
	}

	void ICustomizedProviderForBattle._0024tFd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $wBe
		this._0024wBe(_1, _1, ref _1, ref _1);
	}

	private IEnumerable<int> _0024WBe(BattleType _1)
	{
		return EnumerableEmptyRefs.EmptyInts;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024TFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $WBe
		return this._0024WBe(_1);
	}
}
