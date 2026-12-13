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
		m_dcBase = _0024fQB()._0024qqd();
		m_compBasicBase = _0024fQB()._0024ypD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compBagBase = _0024fQB()._0024ypD<IGamePlayerCompBagBase>("Bag");
		m_compStatisticsBase = _0024fQB()._0024ypD<IGamePlayerCompDataStatisticsBase>("DataStatistics");
		m_compBattleBase = _0024fQB()._0024ypD<IGamePlayerCompBattleBase>("Battle");
		m_compCharacterBase = _0024fQB()._0024ypD<IGamePlayerCompCharacterBase>("Character");
		m_compOperationalActivityBase = _0024fQB()._0024ypD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compEventPipeBase = _0024fQB()._0024ypD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compBasicBase.EventOnDailyRefresh += () =>
		{
			foreach (KeyValuePair<int, MotseTheoryUnit> item in m_dcBase._0024xcE())
			{
				m_dcBase._0024TcE(item.Value.Id, 0);
			}
		};
		return true;
	}

	public override bool _0024VSd()
	{
		if (!base._0024VSd())
		{
			return false;
		}
		m_compBattleBase._0024Ikd(this);
		return true;
	}

	public int _0024dZD(int _1)
	{
		return m_dcBase._0024scE(_1);
	}

	public int _0024DZD(int _1)
	{
		return m_dcBase._0024tcE(_1);
	}

	public int _0024eZD(int _1)
	{
		return m_dcBase._0024rcE(_1);
	}

	public int _0024EZD(int _1)
	{
		return m_dcBase._0024ycE(_1);
	}

	public List<MoziBossUnitUnlockInfo> _0024fZD(int _1)
	{
		int num = m_dcBase._0024rcE(_1);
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

	public IEnumerable<int> _0024FZD(int _1)
	{
		return m_dcBase._0024ucE(_1);
	}

	public IEnumerable<int> _0024gZD(int _1)
	{
		return m_dcBase._0024VcE(_1);
	}

	public bool _0024hZD(int _1, out int _1)
	{
		ConfigDataMoziBattleSectionInfo configDataMoziBattleSectionInfo = ConfigDataLoader.Instance.GetConfigDataMoziBattleSectionInfo(_1);
		if (configDataMoziBattleSectionInfo == null)
		{
			_1 = 3101;
			return false;
		}
		if (!_0024UCc(configDataMoziBattleSectionInfo.ContentId, out _1))
		{
			return false;
		}
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024VYD(configDataMoziBattleSectionInfo.Belong.ActivityId);
		DateTime dateTime = m_compBasicBase._0024NTd();
		DateTime dateTime2 = iLBOperationalActivityBase._0024RIe();
		if (configDataMoziBattleSectionInfo.DaysSinceFuncOpen != 0)
		{
			DateTime dateTime3 = dateTime2.AddDays(configDataMoziBattleSectionInfo.DaysSinceFuncOpen);
			DateTime dateTime4 = m_compBasicBase._0024DID(dateTime3);
			if (dateTime < dateTime4)
			{
				_1 = 7310;
				return false;
			}
		}
		if (configDataMoziBattleSectionInfo.PreSection != null && !_0024GZD(configDataMoziBattleSectionInfo.PreSection.ID))
		{
			_1 = 7601;
			return false;
		}
		if (!_0024GZD(_1))
		{
			if (!m_compBasicBase._0024ZiD(configDataMoziBattleSectionInfo.FirstEnergySuccess))
			{
				_1 = 2005;
				return false;
			}
			if (m_compBagBase._0024RhD())
			{
				_1 = 3001;
				return false;
			}
		}
		IGamePlayerCompPeakArenaBase gamePlayerCompPeakArenaBase = _0024fQB()._0024ypD<IGamePlayerCompPeakArenaBase>("PeakArena");
		if (gamePlayerCompPeakArenaBase != null && gamePlayerCompPeakArenaBase._0024aae())
		{
			_1 = 8946;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024GZD(int _1)
	{
		ConfigDataMoziBattleSectionInfo configDataMoziBattleSectionInfo = ConfigDataLoader.Instance.GetConfigDataMoziBattleSectionInfo(_1);
		if (configDataMoziBattleSectionInfo == null || configDataMoziBattleSectionInfo.Belong == null)
		{
			return false;
		}
		int num = m_dcBase._0024rcE(configDataMoziBattleSectionInfo.Belong.ID);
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

	public void _0024HZD(int _1)
	{
		ConfigDataMoziBattleSectionInfo configDataMoziBattleSectionInfo = ConfigDataLoader.Instance.GetConfigDataMoziBattleSectionInfo(_1);
		if (configDataMoziBattleSectionInfo.BattleSceneId > 0)
		{
			m_compBattleBase._0024JJd(BattleType.BattleType_MoziScenario, _1, configDataMoziBattleSectionInfo.BattleSceneId);
		}
		else if (!_0024GZD(_1))
		{
			m_dcBase._0024RcE(configDataMoziBattleSectionInfo.Belong.ID, _1);
			m_compBasicBase._0024bjD(configDataMoziBattleSectionInfo.FirstPlayerExp, GameFunctionType.GameFunctionType_MoziScenario);
			m_compBasicBase._0024BjD(-configDataMoziBattleSectionInfo.FirstEnergySuccess, GameFunctionType.GameFunctionType_MoziScenario, true);
		}
	}

	public void _0024iZD(int _1, bool _1, List<int> _1)
	{
		if (_1)
		{
			bool flag = false;
			if (!_0024GZD(_1))
			{
				flag = true;
				ConfigDataMoziBattleSectionInfo configDataMoziBattleSectionInfo = ConfigDataLoader.Instance.GetConfigDataMoziBattleSectionInfo(_1);
				if (_1 != null && _1.Count > 0)
				{
					foreach (int item in _1)
					{
						m_compCharacterBase._0024smD(item, configDataMoziBattleSectionInfo.FirstCharExp, GameFunctionType.GameFunctionType_MoziScenario);
					}
				}
				m_dcBase._0024RcE(configDataMoziBattleSectionInfo.Belong.ID, _1);
				m_compBasicBase._0024bjD(configDataMoziBattleSectionInfo.FirstPlayerExp, GameFunctionType.GameFunctionType_MoziScenario);
				m_compBasicBase._0024BjD(-configDataMoziBattleSectionInfo.FirstEnergySuccess, GameFunctionType.GameFunctionType_MoziScenario, true);
			}
			GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.MoziStoryComplete, _1, flag ? 1 : 0);
			m_compEventPipeBase._0024QsD(gameEventDefault);
			_0024gQB("MoziStoryComplete LevelId:{0} isFirstComplete:{1} ", _1, flag);
		}
		m_compBattleBase._0024pJd();
	}

	public bool _0024IZD(int _1, out int _1)
	{
		ConfigDataMoziBossInfo configDataMoziBossInfo = ConfigDataLoader.Instance.GetConfigDataMoziBossInfo(_1);
		if (configDataMoziBossInfo == null)
		{
			_1 = 3101;
			return false;
		}
		if (!_0024UCc(configDataMoziBossInfo.ContentId, out _1))
		{
			return false;
		}
		ConfigDataMoziContent configDataMoziContent = ConfigDataLoader.Instance.GetConfigDataMoziContent(configDataMoziBossInfo.ContentId);
		if (configDataMoziContent.BossUnlock > 0 && !_0024GZD(configDataMoziContent.BossUnlock))
		{
			_1 = 7607;
			return false;
		}
		if ((long)m_dcBase._0024tcE(configDataMoziBossInfo.ContentId) >= (long)configDataMoziContent.DailyTimes)
		{
			_1 = 7604;
			return false;
		}
		if (!m_compBasicBase._0024ZiD(configDataMoziBossInfo.EnergySuccess))
		{
			_1 = 2005;
			return false;
		}
		if (!_0024SCc(configDataMoziBossInfo.ContentId, MoziBossUnitType.MoziBossUnitType_Core, configDataMoziBossInfo.Core))
		{
			_1 = 7602;
			return false;
		}
		foreach (int unitId in configDataMoziBossInfo.UnitIds)
		{
			if (!_0024SCc(configDataMoziBossInfo.ContentId, MoziBossUnitType.MoziBossUnitType_Skill, unitId))
			{
				_1 = 7603;
				return false;
			}
		}
		IGamePlayerCompPeakArenaBase gamePlayerCompPeakArenaBase = _0024fQB()._0024ypD<IGamePlayerCompPeakArenaBase>("PeakArena");
		if (gamePlayerCompPeakArenaBase != null && gamePlayerCompPeakArenaBase._0024aae())
		{
			_1 = 8946;
			return false;
		}
		_1 = 0;
		return true;
	}

	public void _0024jZD(int _1)
	{
		ConfigDataMoziBossInfo configDataMoziBossInfo = ConfigDataLoader.Instance.GetConfigDataMoziBossInfo(_1);
		m_compBattleBase._0024JJd(BattleType.BattleType_MoziBoss, _1, configDataMoziBossInfo.BattleSceneId);
	}

	protected int _0024sCc()
	{
		return m_compBattleBase._0024IJd(0);
	}

	public void _0024JZD(int _1, bool _1, BattleResultStatInfo _1, int _1)
	{
		if (_1)
		{
			ConfigDataMoziBossInfo battleData = ConfigDataLoader.Instance.GetConfigDataMoziBossInfo(_1);
			if (_1 != null && _1.m_userId2FormationCharIds.TryGetValue(m_compBasicBase._0024ojD(), out var value))
			{
				value.ForEach((int num3) =>
				{
					m_compCharacterBase._0024smD(num3, battleData.CharExp, GameFunctionType.GameFunctionType_MoziBoss);
				});
			}
			m_compBasicBase._0024bjD(battleData.PlayerExp, GameFunctionType.GameFunctionType_MoziBoss);
			int num = m_dcBase._0024tcE(battleData.ContentId);
			m_dcBase._0024TcE(battleData.ContentId, num + 1);
			m_compBasicBase._0024BjD(-battleData.EnergySuccess, GameFunctionType.GameFunctionType_MoziBoss, _1: true, _1.ToString());
			int num2 = m_dcBase._0024scE(battleData.ContentId);
			if (_1 > num2)
			{
				m_dcBase._0024ScE(battleData.ContentId, _1);
				GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.MoziTotalScoreChanged, battleData.ContentId, _1);
				m_compEventPipeBase._0024QsD(gameEventDefault);
			}
			GameEventDefault gameEventDefault2 = new GameEventDefault(GameEventIdDefine.MoziBossComplete, battleData.ContentId, _1, _1, num2);
			m_compEventPipeBase._0024QsD(gameEventDefault2);
			_0024gQB("MoziBossComplete ContentId:{0} BattleId:{1} CurScore:{2} OldScore:{3}", battleData.ContentId, _1, _1, num2);
		}
		m_compBattleBase._0024pJd();
	}

	public bool _0024kZD(int _1, out int _1)
	{
		ConfigDataMoziScoreRewardInfo configDataMoziScoreRewardInfo = ConfigDataLoader.Instance.GetConfigDataMoziScoreRewardInfo(_1);
		if (configDataMoziScoreRewardInfo == null)
		{
			_1 = 3101;
			return false;
		}
		if (!_0024vCc(configDataMoziScoreRewardInfo.ContentId, out _1))
		{
			return false;
		}
		HashSet<int> hashSet = m_dcBase._0024ucE(configDataMoziScoreRewardInfo.ContentId);
		if (hashSet != null && hashSet.Contains(_1))
		{
			_1 = 7605;
			return false;
		}
		if (m_dcBase._0024scE(configDataMoziScoreRewardInfo.ContentId) < configDataMoziScoreRewardInfo.Score)
		{
			_1 = 7606;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024KZD(int _1, int _1)
	{
		return m_dcBase._0024ucE(_1)?.Contains(_1) ?? false;
	}

	public void _0024lZD(int _1)
	{
		ConfigDataMoziScoreRewardInfo configDataMoziScoreRewardInfo = ConfigDataLoader.Instance.GetConfigDataMoziScoreRewardInfo(_1);
		m_dcBase._0024UcE(configDataMoziScoreRewardInfo.ContentId, _1);
	}

	public bool _0024LZD(int _1, out int _1)
	{
		ConfigDataMoziTaskRewardInfo configDataMoziTaskRewardInfo = ConfigDataLoader.Instance.GetConfigDataMoziTaskRewardInfo(_1);
		if (configDataMoziTaskRewardInfo == null)
		{
			_1 = 3101;
			return false;
		}
		if (!_0024vCc(configDataMoziTaskRewardInfo.ContentId, out _1))
		{
			return false;
		}
		if (m_compBagBase._0024RhD())
		{
			_1 = 3001;
			return false;
		}
		if (m_dcBase._0024ycE(configDataMoziTaskRewardInfo.ContentId) < configDataMoziTaskRewardInfo.Score)
		{
			_1 = 7606;
			return false;
		}
		HashSet<int> hashSet = m_dcBase._0024VcE(configDataMoziTaskRewardInfo.ContentId);
		if (hashSet != null && hashSet.Contains(_1))
		{
			_1 = 7605;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024mZD(int _1, int _1)
	{
		return m_dcBase._0024VcE(_1)?.Contains(_1) ?? false;
	}

	public void _0024MZD(int _1)
	{
		ConfigDataMoziTaskRewardInfo configDataMoziTaskRewardInfo = ConfigDataLoader.Instance.GetConfigDataMoziTaskRewardInfo(_1);
		m_dcBase._0024wcE(configDataMoziTaskRewardInfo.ContentId, _1);
	}

	public int _0024nZD(int _1)
	{
		ConfigDataMoziBossInfo configDataMoziBossInfo = ConfigDataLoader.Instance.GetConfigDataMoziBossInfo(_1);
		if (configDataMoziBossInfo == null)
		{
			_0024HQB("get MoziBossInfo failed! bossBattleId:{0}", _1);
			return 0;
		}
		ConfigDataMoziBossScore configDataMoziBossScore = ConfigDataLoader.Instance.GetConfigDataMoziBossScore(configDataMoziBossInfo.ScoreGroupID);
		if (configDataMoziBossScore == null)
		{
			return 0;
		}
		return _0024uCc(configDataMoziBossInfo, configDataMoziBossScore);
	}

	public bool _0024NZD(int _1)
	{
		ConfigDataMoziContent configDataMoziContent = ConfigDataLoader.Instance.GetConfigDataMoziContent(_1);
		if (configDataMoziContent == null)
		{
			return false;
		}
		return configDataMoziContent.RecommendChars.Count > 0;
	}

	public IEnumerable<ConfigDataMoziBossRecommendCharacterInfo> _0024oZD(int _1)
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

	public void _0024yHe(int _1, int _1)
	{
		if (ConfigDataLoader.Instance.GetConfigDataMoziContent(_1) != null)
		{
			int num = m_dcBase._0024tcE(_1);
			m_dcBase._0024TcE(_1, num - _1);
			return;
		}
		foreach (KeyValuePair<int, MotseTheoryUnit> item in m_dcBase._0024xcE())
		{
			m_dcBase._0024TcE(item.Value.Id, item.Value.DailyChallengeTimes - _1);
		}
	}

	public void _0024YHe(int _1, int _1)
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
			m_dcBase._0024RcE(_1, configDataMoziBattleSectionInfo2.ID);
		}
		else
		{
			m_dcBase._0024RcE(_1, _1);
		}
	}

	public void _0024zHe(int _1)
	{
		if (ConfigDataLoader.Instance.GetConfigDataMoziContent(_1) != null)
		{
			m_dcBase._0024RcE(_1, 0);
		}
	}

	public void _0024ZHe(int _1, int _1)
	{
		if (ConfigDataLoader.Instance.GetConfigDataMoziContent(_1) != null)
		{
			m_dcBase._0024ScE(_1, _1);
		}
	}

	public void _0024aie(int _1)
	{
		m_dcBase._0024vcE(_1);
	}

	public void _0024Aie(int _1)
	{
		m_dcBase._0024WcE(_1);
	}

	public void _0024bie(int _1)
	{
		throw new NotImplementedException();
	}

	protected virtual void _0024Bie()
	{
		foreach (KeyValuePair<int, MotseTheoryUnit> item in m_dcBase._0024xcE())
		{
			m_dcBase._0024TcE(item.Value.Id, 0);
		}
	}

	protected bool _0024SCc(int _1, MoziBossUnitType _1, int _1)
	{
		List<MoziBossUnitUnlockInfo> list = _0024fZD(_1);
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

	protected bool _0024tCc(int _1, MoziBossUnitUnlockInfo _1)
	{
		if (_1 == null)
		{
			return true;
		}
		return _0024SCc(_1, _1.UnitType, _1.Param1);
	}

	protected int _0024TCc(int _1, BattleResultStatInfo _1)
	{
		if (_1 == null || string.IsNullOrEmpty(m_compBasicBase._0024ojD()))
		{
			return 0;
		}
		ConfigDataMoziBossInfo configDataMoziBossInfo = ConfigDataLoader.Instance.GetConfigDataMoziBossInfo(_1);
		if (configDataMoziBossInfo == null)
		{
			_0024HQB("get MoziBossInfo failed! bossBattleId:{0}", _1);
			return 0;
		}
		ConfigDataMoziBossScore configDataMoziBossScore = ConfigDataLoader.Instance.GetConfigDataMoziBossScore(configDataMoziBossInfo.ScoreGroupID);
		if (configDataMoziBossScore == null)
		{
			return 0;
		}
		int battleTurnCount = _1.m_battleTurnCount;
		int actionCount = _1.m_actionCount;
		int num = _1._0024mEb(m_compBasicBase._0024ojD());
		if (num == 0)
		{
			return 0;
		}
		int count = _1.m_deadAttackerCharIds.Count;
		return _0024uCc(configDataMoziBossInfo, configDataMoziBossScore, battleTurnCount, actionCount, num, count);
	}

	private int _0024uCc(ConfigDataMoziBossInfo _1, ConfigDataMoziBossScore _1, int _1 = 1, int _1 = 1, int _1 = 1, int _1 = 0)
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

	protected bool _0024UCc(int _1, out int _1)
	{
		ConfigDataMoziContent configDataMoziContent = ConfigDataLoader.Instance.GetConfigDataMoziContent(_1);
		if (configDataMoziContent == null)
		{
			_1 = 3101;
			return false;
		}
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024VYD(configDataMoziContent.ActivityId);
		DateTime dateTime = m_compBasicBase._0024NTd();
		if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024tIe(dateTime))
		{
			_1 = 6907;
			return false;
		}
		if (!iLBOperationalActivityBase._0024XIe())
		{
			_1 = 6955;
			return false;
		}
		_1 = 0;
		return true;
	}

	protected bool _0024vCc(int _1, out int _1)
	{
		ConfigDataMoziContent configDataMoziContent = ConfigDataLoader.Instance.GetConfigDataMoziContent(_1);
		if (configDataMoziContent == null)
		{
			_1 = 3101;
			return false;
		}
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024VYD(configDataMoziContent.ActivityId);
		if (iLBOperationalActivityBase == null)
		{
			_1 = 6907;
			return false;
		}
		DateTime dateTime = m_compBasicBase._0024NTd();
		if (!iLBOperationalActivityBase._0024VIe(dateTime) || iLBOperationalActivityBase._0024UIe(dateTime))
		{
			_1 = 6916;
			return false;
		}
		if (!iLBOperationalActivityBase._0024XIe())
		{
			_1 = 6955;
			return false;
		}
		_1 = 0;
		return true;
	}

	protected void _0024VCc(BattleRecord _1, BattleStatisticsInfo _1, int _1)
	{
		ObjectGameEvent objectGameEvent = new ObjectGameEvent(GameEventIdDefine.Mozi, 3);
		objectGameEvent._0024chb(0, _1);
		objectGameEvent._0024chb(1, _1);
		objectGameEvent._0024chb(2, _1);
		m_compEventPipeBase._0024QsD(objectGameEvent);
	}

	private IEnumerable<BattleType> _0024cie()
	{
		return new List<BattleType> { BattleType.BattleType_MoziBoss };
	}

	IEnumerable<BattleType> ICustomizedProviderForBattle._0024Pkd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $cie
		return this._0024cie();
	}

	private bool _0024Cie(BattleType _1, out int _1)
	{
		_1 = 4181;
		return false;
	}

	bool ICustomizedProviderForBattle._0024qkd(BattleType _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Cie
		return this._0024Cie(_1, out _1);
	}

	private IEnumerable<int> _0024die(BattleType _1)
	{
		return null;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024Qkd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $die
		return this._0024die(_1);
	}

	private BattleBase _0024Die(BattleType _1, IPropertiesCalculaterPool _1)
	{
		return new Battle4SinglePlayer(_1);
	}

	BattleBase ICustomizedProviderForBattle._0024rkd(BattleType _1, IPropertiesCalculaterPool _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Die
		return this._0024Die(_1, _1);
	}

	private void _0024eie(BattleType _1)
	{
	}

	void ICustomizedProviderForBattle._0024Rkd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $eie
		this._0024eie(_1);
	}

	private void _0024Eie(BattleType _1, out int _1)
	{
		_1 = 0;
	}

	void ICustomizedProviderForBattle._0024skd(BattleType _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Eie
		this._0024Eie(_1, out _1);
	}

	private BattleCamp _0024fie(BattleType _1)
	{
		return BattleCamp.Attack;
	}

	BattleCamp ICustomizedProviderForBattle._0024Skd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $fie
		return this._0024fie(_1);
	}

	private bool _0024Fie(BattleType _1)
	{
		return false;
	}

	bool ICustomizedProviderForBattle._0024tkd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Fie
		return this._0024Fie(_1);
	}

	private bool _0024gie(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		throw new NotImplementedException();
	}

	bool ICustomizedProviderForBattle._0024Tkd(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $gie
		return this._0024gie(_1, _1, out _1);
	}

	public bool _0024wjd(BattleType _1)
	{
		return false;
	}

	public bool _0024Wjd(BattleType _1, int _1, out int _1)
	{
		throw new NotImplementedException();
	}

	private void _0024Gie(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
	}

	void ICustomizedProviderForBattle._0024ukd(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Gie
		this._0024Gie(_1, ref _1, ref _1, ref _1, ref _1);
	}

	private void _0024hie(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
	}

	void ICustomizedProviderForBattle._0024Ukd(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $hie
		this._0024hie(_1, ref _1, ref _1, _1);
	}

	private void _0024Hie(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
		if (_1 == null || _1 != BattleType.BattleType_MoziBoss)
		{
			return;
		}
		int num = _0024sCc();
		ConfigDataMoziBossInfo configDataMoziBossInfo = ConfigDataLoader.Instance.GetConfigDataMoziBossInfo(num);
		if (configDataMoziBossInfo == null)
		{
			return;
		}
		foreach (ConfigDataMoziBossRecommendCharacterInfo item2 in _0024oZD(configDataMoziBossInfo.ContentId))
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

	void ICustomizedProviderForBattle._0024vkd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Hie
		this._0024Hie(_1, _1, ref _1, ref _1);
	}

	private void _0024iie(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
	}

	void ICustomizedProviderForBattle._0024Vkd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $iie
		this._0024iie(_1, _1, ref _1, ref _1);
	}

	private IEnumerable<int> _0024Iie(BattleType _1)
	{
		return EnumerableEmptyRefs.EmptyInts;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024wkd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Iie
		return this._0024Iie(_1);
	}
}
