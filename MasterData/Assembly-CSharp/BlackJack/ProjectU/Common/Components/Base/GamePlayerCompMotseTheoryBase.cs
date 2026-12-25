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

	public GamePlayerCompMotseTheoryBase(IGamePlayerCompOwner p1)
		: base(p1)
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
		m_dcBase = _0024NrB()._0024srd();
		m_compBasicBase = _0024NrB()._0024aQD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compBagBase = _0024NrB()._0024aQD<IGamePlayerCompBagBase>("Bag");
		m_compStatisticsBase = _0024NrB()._0024aQD<IGamePlayerCompDataStatisticsBase>("DataStatistics");
		m_compBattleBase = _0024NrB()._0024aQD<IGamePlayerCompBattleBase>("Battle");
		m_compCharacterBase = _0024NrB()._0024aQD<IGamePlayerCompCharacterBase>("Character");
		m_compOperationalActivityBase = _0024NrB()._0024aQD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compEventPipeBase = _0024NrB()._0024aQD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compBasicBase.EventOnDailyRefresh += () =>
		{
			foreach (KeyValuePair<int, MotseTheoryUnit> item in m_dcBase._0024NDE())
			{
				m_dcBase._0024kDE(item.Value.Id, 0);
			}
		};
		return true;
	}

	public override bool _0024XTd()
	{
		if (!base._0024XTd())
		{
			return false;
		}
		m_compBattleBase._0024Kld(this);
		return true;
	}

	public int _0024fAe(int p1)
	{
		return m_dcBase._0024IDE(p1);
	}

	public int _0024FAe(int p1)
	{
		return m_dcBase._0024JDE(p1);
	}

	public int _0024gAe(int p1)
	{
		return m_dcBase._0024HDE(p1);
	}

	public int _0024GAe(int p1)
	{
		return m_dcBase._0024ODE(p1);
	}

	public List<MoziBossUnitUnlockInfo> _0024hAe(int p1)
	{
		int num = m_dcBase._0024HDE(p1);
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

	public IEnumerable<int> _0024HAe(int p1)
	{
		return m_dcBase._0024KDE(p1);
	}

	public IEnumerable<int> _0024iAe(int p1)
	{
		return m_dcBase._0024mDE(p1);
	}

	public bool _0024jAe(int p1, out int p2)
	{
		ConfigDataMoziBattleSectionInfo configDataMoziBattleSectionInfo = ConfigDataLoader.Instance.GetConfigDataMoziBattleSectionInfo(p1);
		if (configDataMoziBattleSectionInfo == null)
		{
			p2 = 3101;
			return false;
		}
		if (!_0024IDc(configDataMoziBattleSectionInfo.ContentId, out p2))
		{
			return false;
		}
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024XZD(configDataMoziBattleSectionInfo.Belong.ActivityId);
		DateTime dateTime = m_compBasicBase._0024PUd();
		DateTime dateTime2 = iLBOperationalActivityBase._0024Gke();
		if (configDataMoziBattleSectionInfo.DaysSinceFuncOpen != 0)
		{
			DateTime p3 = dateTime2.AddDays(configDataMoziBattleSectionInfo.DaysSinceFuncOpen);
			DateTime dateTime3 = m_compBasicBase._0024FJD(p3);
			if (dateTime < dateTime3)
			{
				p2 = 7310;
				return false;
			}
		}
		if (configDataMoziBattleSectionInfo.PreSection != null && !_0024IAe(configDataMoziBattleSectionInfo.PreSection.ID))
		{
			p2 = 7601;
			return false;
		}
		if (!_0024IAe(p1))
		{
			if (!m_compBasicBase._0024BJD(configDataMoziBattleSectionInfo.FirstEnergySuccess))
			{
				p2 = 2005;
				return false;
			}
			if (m_compBagBase._0024TiD())
			{
				p2 = 3001;
				return false;
			}
		}
		IGamePlayerCompPeakArenaBase gamePlayerCompPeakArenaBase = _0024NrB()._0024aQD<IGamePlayerCompPeakArenaBase>("PeakArena");
		if (gamePlayerCompPeakArenaBase != null && gamePlayerCompPeakArenaBase._0024cbe())
		{
			p2 = 8946;
			return false;
		}
		p2 = 0;
		return true;
	}

	public bool _0024IAe(int p1)
	{
		ConfigDataMoziBattleSectionInfo configDataMoziBattleSectionInfo = ConfigDataLoader.Instance.GetConfigDataMoziBattleSectionInfo(p1);
		if (configDataMoziBattleSectionInfo == null || configDataMoziBattleSectionInfo.Belong == null)
		{
			return false;
		}
		int num = m_dcBase._0024HDE(configDataMoziBattleSectionInfo.Belong.ID);
		if (num == p1)
		{
			return true;
		}
		ConfigDataMoziBattleSectionInfo configDataMoziBattleSectionInfo2 = ConfigDataLoader.Instance.GetConfigDataMoziBattleSectionInfo(num);
		int num2 = 100;
		while (configDataMoziBattleSectionInfo2 != null && num2 > 0)
		{
			num2--;
			if (configDataMoziBattleSectionInfo2.ID == p1)
			{
				return true;
			}
			configDataMoziBattleSectionInfo2 = configDataMoziBattleSectionInfo2.PreSection;
		}
		return false;
	}

	public void _0024JAe(int p1)
	{
		ConfigDataMoziBattleSectionInfo configDataMoziBattleSectionInfo = ConfigDataLoader.Instance.GetConfigDataMoziBattleSectionInfo(p1);
		if (configDataMoziBattleSectionInfo.BattleSceneId > 0)
		{
			m_compBattleBase._0024LKd(BattleType.BattleType_MoziScenario, p1, configDataMoziBattleSectionInfo.BattleSceneId);
		}
		else if (!_0024IAe(p1))
		{
			m_dcBase._0024iDE(configDataMoziBattleSectionInfo.Belong.ID, p1);
			m_compBasicBase._0024dkD(configDataMoziBattleSectionInfo.FirstPlayerExp, GameFunctionType.GameFunctionType_MoziScenario);
			m_compBasicBase._0024DkD(-configDataMoziBattleSectionInfo.FirstEnergySuccess, GameFunctionType.GameFunctionType_MoziScenario, p3: true);
		}
	}

	public void _0024kAe(int p1, bool p2, List<int> p3)
	{
		if (p2)
		{
			bool flag = false;
			if (!_0024IAe(p1))
			{
				flag = true;
				ConfigDataMoziBattleSectionInfo configDataMoziBattleSectionInfo = ConfigDataLoader.Instance.GetConfigDataMoziBattleSectionInfo(p1);
				if (p3 != null && p3.Count > 0)
				{
					foreach (int item in p3)
					{
						m_compCharacterBase._0024unD(item, configDataMoziBattleSectionInfo.FirstCharExp, GameFunctionType.GameFunctionType_MoziScenario);
					}
				}
				m_dcBase._0024iDE(configDataMoziBattleSectionInfo.Belong.ID, p1);
				m_compBasicBase._0024dkD(configDataMoziBattleSectionInfo.FirstPlayerExp, GameFunctionType.GameFunctionType_MoziScenario);
				m_compBasicBase._0024DkD(-configDataMoziBattleSectionInfo.FirstEnergySuccess, GameFunctionType.GameFunctionType_MoziScenario, p3: true);
			}
			GameEventDefault p4 = new GameEventDefault(GameEventIdDefine.MoziStoryComplete, p1, flag ? 1 : 0);
			m_compEventPipeBase._0024StD(p4);
			_0024OrB("MoziStoryComplete LevelId:{0} isFirstComplete:{1} ", p1, flag);
		}
		m_compBattleBase._0024rKd();
	}

	public bool _0024KAe(int p1, out int p2)
	{
		ConfigDataMoziBossInfo configDataMoziBossInfo = ConfigDataLoader.Instance.GetConfigDataMoziBossInfo(p1);
		if (configDataMoziBossInfo == null)
		{
			p2 = 3101;
			return false;
		}
		if (!_0024IDc(configDataMoziBossInfo.ContentId, out p2))
		{
			return false;
		}
		ConfigDataMoziContent configDataMoziContent = ConfigDataLoader.Instance.GetConfigDataMoziContent(configDataMoziBossInfo.ContentId);
		if (configDataMoziContent.BossUnlock > 0 && !_0024IAe(configDataMoziContent.BossUnlock))
		{
			p2 = 7607;
			return false;
		}
		if ((long)m_dcBase._0024JDE(configDataMoziBossInfo.ContentId) >= (long)configDataMoziContent.DailyTimes)
		{
			p2 = 7604;
			return false;
		}
		if (!m_compBasicBase._0024BJD(configDataMoziBossInfo.EnergySuccess))
		{
			p2 = 2005;
			return false;
		}
		if (!_0024GDc(configDataMoziBossInfo.ContentId, MoziBossUnitType.MoziBossUnitType_Core, configDataMoziBossInfo.Core))
		{
			p2 = 7602;
			return false;
		}
		foreach (int unitId in configDataMoziBossInfo.UnitIds)
		{
			if (!_0024GDc(configDataMoziBossInfo.ContentId, MoziBossUnitType.MoziBossUnitType_Skill, unitId))
			{
				p2 = 7603;
				return false;
			}
		}
		IGamePlayerCompPeakArenaBase gamePlayerCompPeakArenaBase = _0024NrB()._0024aQD<IGamePlayerCompPeakArenaBase>("PeakArena");
		if (gamePlayerCompPeakArenaBase != null && gamePlayerCompPeakArenaBase._0024cbe())
		{
			p2 = 8946;
			return false;
		}
		p2 = 0;
		return true;
	}

	public void _0024lAe(int p1)
	{
		ConfigDataMoziBossInfo configDataMoziBossInfo = ConfigDataLoader.Instance.GetConfigDataMoziBossInfo(p1);
		m_compBattleBase._0024LKd(BattleType.BattleType_MoziBoss, p1, configDataMoziBossInfo.BattleSceneId);
	}

	protected int _0024gDc()
	{
		return m_compBattleBase._0024KKd(0);
	}

	public void _0024LAe(int p1, bool p2, BattleResultStatInfo p3, int p4)
	{
		if (p2)
		{
			ConfigDataMoziBossInfo battleData = ConfigDataLoader.Instance.GetConfigDataMoziBossInfo(p1);
			if (p3 != null && p3.m_userId2FormationCharIds.TryGetValue(m_compBasicBase._0024qkD(), out var value))
			{
				value.ForEach((int p7) =>
				{
					m_compCharacterBase._0024unD(p7, battleData.CharExp, GameFunctionType.GameFunctionType_MoziBoss);
				});
			}
			m_compBasicBase._0024dkD(battleData.PlayerExp, GameFunctionType.GameFunctionType_MoziBoss);
			int num = m_dcBase._0024JDE(battleData.ContentId);
			m_dcBase._0024kDE(battleData.ContentId, num + 1);
			m_compBasicBase._0024DkD(-battleData.EnergySuccess, GameFunctionType.GameFunctionType_MoziBoss, p3: true, p1.ToString());
			int num2 = m_dcBase._0024IDE(battleData.ContentId);
			if (p4 > num2)
			{
				m_dcBase._0024jDE(battleData.ContentId, p4);
				GameEventDefault p5 = new GameEventDefault(GameEventIdDefine.MoziTotalScoreChanged, battleData.ContentId, p4);
				m_compEventPipeBase._0024StD(p5);
			}
			GameEventDefault p6 = new GameEventDefault(GameEventIdDefine.MoziBossComplete, battleData.ContentId, p1, p4, num2);
			m_compEventPipeBase._0024StD(p6);
			_0024OrB("MoziBossComplete ContentId:{0} BattleId:{1} CurScore:{2} OldScore:{3}", battleData.ContentId, p1, p4, num2);
		}
		m_compBattleBase._0024rKd();
	}

	public bool _0024mAe(int p1, out int p2)
	{
		ConfigDataMoziScoreRewardInfo configDataMoziScoreRewardInfo = ConfigDataLoader.Instance.GetConfigDataMoziScoreRewardInfo(p1);
		if (configDataMoziScoreRewardInfo == null)
		{
			p2 = 3101;
			return false;
		}
		if (!_0024jDc(configDataMoziScoreRewardInfo.ContentId, out p2))
		{
			return false;
		}
		HashSet<int> hashSet = m_dcBase._0024KDE(configDataMoziScoreRewardInfo.ContentId);
		if (hashSet != null && hashSet.Contains(p1))
		{
			p2 = 7605;
			return false;
		}
		if (m_dcBase._0024IDE(configDataMoziScoreRewardInfo.ContentId) < configDataMoziScoreRewardInfo.Score)
		{
			p2 = 7606;
			return false;
		}
		p2 = 0;
		return true;
	}

	public bool _0024MAe(int p1, int p2)
	{
		return m_dcBase._0024KDE(p1)?.Contains(p2) ?? false;
	}

	public void _0024nAe(int p1)
	{
		ConfigDataMoziScoreRewardInfo configDataMoziScoreRewardInfo = ConfigDataLoader.Instance.GetConfigDataMoziScoreRewardInfo(p1);
		m_dcBase._0024lDE(configDataMoziScoreRewardInfo.ContentId, p1);
	}

	public bool _0024NAe(int p1, out int p2)
	{
		ConfigDataMoziTaskRewardInfo configDataMoziTaskRewardInfo = ConfigDataLoader.Instance.GetConfigDataMoziTaskRewardInfo(p1);
		if (configDataMoziTaskRewardInfo == null)
		{
			p2 = 3101;
			return false;
		}
		if (!_0024jDc(configDataMoziTaskRewardInfo.ContentId, out p2))
		{
			return false;
		}
		if (m_compBagBase._0024TiD())
		{
			p2 = 3001;
			return false;
		}
		if (m_dcBase._0024ODE(configDataMoziTaskRewardInfo.ContentId) < configDataMoziTaskRewardInfo.Score)
		{
			p2 = 7606;
			return false;
		}
		HashSet<int> hashSet = m_dcBase._0024mDE(configDataMoziTaskRewardInfo.ContentId);
		if (hashSet != null && hashSet.Contains(p1))
		{
			p2 = 7605;
			return false;
		}
		p2 = 0;
		return true;
	}

	public bool _0024oAe(int p1, int p2)
	{
		return m_dcBase._0024mDE(p1)?.Contains(p2) ?? false;
	}

	public void _0024OAe(int p1)
	{
		ConfigDataMoziTaskRewardInfo configDataMoziTaskRewardInfo = ConfigDataLoader.Instance.GetConfigDataMoziTaskRewardInfo(p1);
		m_dcBase._0024MDE(configDataMoziTaskRewardInfo.ContentId, p1);
	}

	public int _0024pAe(int p1)
	{
		ConfigDataMoziBossInfo configDataMoziBossInfo = ConfigDataLoader.Instance.GetConfigDataMoziBossInfo(p1);
		if (configDataMoziBossInfo == null)
		{
			_0024qrB("get MoziBossInfo failed! bossBattleId:{0}", p1);
			return 0;
		}
		ConfigDataMoziBossScore configDataMoziBossScore = ConfigDataLoader.Instance.GetConfigDataMoziBossScore(configDataMoziBossInfo.ScoreGroupID);
		if (configDataMoziBossScore == null)
		{
			return 0;
		}
		return _0024iDc(configDataMoziBossInfo, configDataMoziBossScore);
	}

	public bool _0024PAe(int p1)
	{
		ConfigDataMoziContent configDataMoziContent = ConfigDataLoader.Instance.GetConfigDataMoziContent(p1);
		if (configDataMoziContent == null)
		{
			return false;
		}
		return configDataMoziContent.RecommendChars.Count > 0;
	}

	public IEnumerable<ConfigDataMoziBossRecommendCharacterInfo> _0024qAe(int p1)
	{
		List<ConfigDataMoziBossRecommendCharacterInfo> list = new List<ConfigDataMoziBossRecommendCharacterInfo>();
		ConfigDataMoziContent configDataMoziContent = ConfigDataLoader.Instance.GetConfigDataMoziContent(p1);
		if (configDataMoziContent == null || configDataMoziContent.RecommendChars.Count == 0)
		{
			return list;
		}
		list.AddRange(configDataMoziContent.RecommendChars);
		list.Sort((ConfigDataMoziBossRecommendCharacterInfo configDataMoziBossRecommendCharacterInfo, ConfigDataMoziBossRecommendCharacterInfo configDataMoziBossRecommendCharacterInfo2) => configDataMoziBossRecommendCharacterInfo.Sort - configDataMoziBossRecommendCharacterInfo2.Sort);
		return list;
	}

	public void _0024nje(int p1, int p2)
	{
		if (ConfigDataLoader.Instance.GetConfigDataMoziContent(p1) != null)
		{
			int num = m_dcBase._0024JDE(p1);
			m_dcBase._0024kDE(p1, num - p2);
			return;
		}
		foreach (KeyValuePair<int, MotseTheoryUnit> item in m_dcBase._0024NDE())
		{
			m_dcBase._0024kDE(item.Value.Id, item.Value.DailyChallengeTimes - p2);
		}
	}

	public void _0024Nje(int p1, int p2)
	{
		ConfigDataMoziContent configDataMoziContent = ConfigDataLoader.Instance.GetConfigDataMoziContent(p1);
		if (configDataMoziContent == null)
		{
			return;
		}
		ConfigDataMoziBattleSectionInfo configDataMoziBattleSectionInfo = ConfigDataLoader.Instance.GetConfigDataMoziBattleSectionInfo(p2);
		if (configDataMoziBattleSectionInfo == null || configDataMoziBattleSectionInfo.Belong.ID != p1)
		{
			ConfigDataMoziBattleSectionInfo configDataMoziBattleSectionInfo2 = ConfigDataLoader.Instance.GetConfigDataMoziBattleSectionInfo(configDataMoziContent.LevelStartId);
			while (configDataMoziBattleSectionInfo2.Next != 0)
			{
				configDataMoziBattleSectionInfo2 = ConfigDataLoader.Instance.GetConfigDataMoziBattleSectionInfo(configDataMoziBattleSectionInfo2.Next);
			}
			m_dcBase._0024iDE(p1, configDataMoziBattleSectionInfo2.ID);
		}
		else
		{
			m_dcBase._0024iDE(p1, p2);
		}
	}

	public void _0024oje(int p1)
	{
		if (ConfigDataLoader.Instance.GetConfigDataMoziContent(p1) != null)
		{
			m_dcBase._0024iDE(p1, 0);
		}
	}

	public void _0024Oje(int p1, int p2)
	{
		if (ConfigDataLoader.Instance.GetConfigDataMoziContent(p1) != null)
		{
			m_dcBase._0024jDE(p1, p2);
		}
	}

	public void _0024pje(int p1)
	{
		m_dcBase._0024LDE(p1);
	}

	public void _0024Pje(int p1)
	{
		m_dcBase._0024nDE(p1);
	}

	public void _0024qje(int p1)
	{
		throw new NotImplementedException();
	}

	protected virtual void _0024Qje()
	{
		foreach (KeyValuePair<int, MotseTheoryUnit> item in m_dcBase._0024NDE())
		{
			m_dcBase._0024kDE(item.Value.Id, 0);
		}
	}

	protected bool _0024GDc(int p1, MoziBossUnitType p2, int p3)
	{
		List<MoziBossUnitUnlockInfo> list = _0024hAe(p1);
		if (list == null || list.Count == 0)
		{
			return false;
		}
		foreach (MoziBossUnitUnlockInfo item in list)
		{
			if (item.Equals(p2, p3))
			{
				return true;
			}
		}
		return false;
	}

	protected bool _0024hDc(int p1, MoziBossUnitUnlockInfo p2)
	{
		if (p2 == null)
		{
			return true;
		}
		return _0024GDc(p1, p2.UnitType, p2.Param1);
	}

	protected int _0024HDc(int p1, BattleResultStatInfo p2)
	{
		if (p2 == null || string.IsNullOrEmpty(m_compBasicBase._0024qkD()))
		{
			return 0;
		}
		ConfigDataMoziBossInfo configDataMoziBossInfo = ConfigDataLoader.Instance.GetConfigDataMoziBossInfo(p1);
		if (configDataMoziBossInfo == null)
		{
			_0024qrB("get MoziBossInfo failed! bossBattleId:{0}", p1);
			return 0;
		}
		ConfigDataMoziBossScore configDataMoziBossScore = ConfigDataLoader.Instance.GetConfigDataMoziBossScore(configDataMoziBossInfo.ScoreGroupID);
		if (configDataMoziBossScore == null)
		{
			return 0;
		}
		int battleTurnCount = p2.m_battleTurnCount;
		int actionCount = p2.m_actionCount;
		int num = p2._0024sfb(m_compBasicBase._0024qkD());
		if (num == 0)
		{
			return 0;
		}
		int count = p2.m_deadAttackerCharIds.Count;
		return _0024iDc(configDataMoziBossInfo, configDataMoziBossScore, battleTurnCount, actionCount, num, count);
	}

	private int _0024iDc(ConfigDataMoziBossInfo p1, ConfigDataMoziBossScore p2, int p3 = 1, int p4 = 1, int p5 = 1, int p6 = 0)
	{
		int killScore = p2.KillScore;
		int num = 0;
		foreach (SkillCountScore item in p2.SkillCountScore)
		{
			if (item.SkillCount == p1.UnitIds.Count)
			{
				num = item.Score;
				break;
			}
		}
		if (p3 + p2.RoundRatio == 0 || p2.TurnRatio == 0)
		{
			return 0;
		}
		double num2 = p2.RoundRatio;
		double num3 = p2.TurnRatio;
		double num4 = p2.TeamRatio;
		double num5 = p2.DeathRatio;
		return (int)((double)p2.EnlargeRatio / 100.0 * ((double)killScore + (double)num / ((double)p3 + num2) * (1.0 - (double)p4 / num3) * (1.0 - (double)p5 * num4 / 100.0) * (1.0 + (num5 - (double)(p6 * 10)) / 100.0)));
	}

	protected bool _0024IDc(int p1, out int p2)
	{
		ConfigDataMoziContent configDataMoziContent = ConfigDataLoader.Instance.GetConfigDataMoziContent(p1);
		if (configDataMoziContent == null)
		{
			p2 = 3101;
			return false;
		}
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024XZD(configDataMoziContent.ActivityId);
		DateTime p3 = m_compBasicBase._0024PUd();
		if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024ike(p3))
		{
			p2 = 6907;
			return false;
		}
		if (!iLBOperationalActivityBase._0024Mke())
		{
			p2 = 6955;
			return false;
		}
		p2 = 0;
		return true;
	}

	protected bool _0024jDc(int p1, out int p2)
	{
		ConfigDataMoziContent configDataMoziContent = ConfigDataLoader.Instance.GetConfigDataMoziContent(p1);
		if (configDataMoziContent == null)
		{
			p2 = 3101;
			return false;
		}
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024XZD(configDataMoziContent.ActivityId);
		if (iLBOperationalActivityBase == null)
		{
			p2 = 6907;
			return false;
		}
		DateTime p3 = m_compBasicBase._0024PUd();
		if (!iLBOperationalActivityBase._0024Kke(p3) || iLBOperationalActivityBase._0024Jke(p3))
		{
			p2 = 6916;
			return false;
		}
		if (!iLBOperationalActivityBase._0024Mke())
		{
			p2 = 6955;
			return false;
		}
		p2 = 0;
		return true;
	}

	protected void _0024JDc(BattleRecord p1, BattleStatisticsInfo p2, int p3)
	{
		ObjectGameEvent objectGameEvent = new ObjectGameEvent(GameEventIdDefine.Mozi, 3);
		objectGameEvent._0024iHb(0, p1);
		objectGameEvent._0024iHb(1, p2);
		objectGameEvent._0024iHb(2, p3);
		m_compEventPipeBase._0024StD(objectGameEvent);
	}

	private IEnumerable<BattleType> _0024rje()
	{
		return new List<BattleType> { BattleType.BattleType_MoziBoss };
	}

	IEnumerable<BattleType> ICustomizedProviderForBattle._0024Rld()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $rje
		return this._0024rje();
	}

	private bool _0024Rje(BattleType p1, out int p2)
	{
		p2 = 4181;
		return false;
	}

	bool ICustomizedProviderForBattle._0024sld(BattleType p1, out int p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Rje
		return this._0024Rje(p1, out p2);
	}

	private IEnumerable<int> _0024sje(BattleType p1)
	{
		return null;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024Sld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $sje
		return this._0024sje(p1);
	}

	private BattleBase _0024Sje(BattleType p1, IPropertiesCalculaterPool p2)
	{
		return new Battle4SinglePlayer(p2);
	}

	BattleBase ICustomizedProviderForBattle._0024tld(BattleType p1, IPropertiesCalculaterPool p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Sje
		return this._0024Sje(p1, p2);
	}

	private void _0024tje(BattleType p1)
	{
	}

	void ICustomizedProviderForBattle._0024Tld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $tje
		this._0024tje(p1);
	}

	private void _0024Tje(BattleType p1, out int p2)
	{
		p2 = 0;
	}

	void ICustomizedProviderForBattle._0024uld(BattleType p1, out int p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Tje
		this._0024Tje(p1, out p2);
	}

	private BattleCamp _0024uje(BattleType p1)
	{
		return BattleCamp.Attack;
	}

	BattleCamp ICustomizedProviderForBattle._0024Uld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $uje
		return this._0024uje(p1);
	}

	private bool _0024Uje(BattleType p1)
	{
		return false;
	}

	bool ICustomizedProviderForBattle._0024vld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Uje
		return this._0024Uje(p1);
	}

	private bool _0024vje(BattleType p1, List<PlayerTeamBattleFormationInfo.Item> p2, out int p3)
	{
		throw new NotImplementedException();
	}

	bool ICustomizedProviderForBattle._0024Vld(BattleType p1, List<PlayerTeamBattleFormationInfo.Item> p2, out int p3)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $vje
		return this._0024vje(p1, p2, out p3);
	}

	public bool _0024ykd(BattleType p1)
	{
		return false;
	}

	public bool _0024Ykd(BattleType p1, int p2, out int p3)
	{
		throw new NotImplementedException();
	}

	private void _0024Vje(BattleType p1, ref Dictionary<int, int> p2, ref Dictionary<int, int> p3, ref Dictionary<int, int> p4, ref Dictionary<int, int> p5)
	{
	}

	void ICustomizedProviderForBattle._0024wld(BattleType p1, ref Dictionary<int, int> p2, ref Dictionary<int, int> p3, ref Dictionary<int, int> p4, ref Dictionary<int, int> p5)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Vje
		this._0024Vje(p1, ref p2, ref p3, ref p4, ref p5);
	}

	private void _0024wje(BattleType p1, ref PlayerEnvironmentInfo p2, ref int p3, params int[] p4)
	{
	}

	void ICustomizedProviderForBattle._0024Wld(BattleType p1, ref PlayerEnvironmentInfo p2, ref int p3, params int[] p4)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $wje
		this._0024wje(p1, ref p2, ref p3, p4);
	}

	private void _0024Wje(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<ParticularBufInfo> p3, ref List<ParticularBufInfo> p4)
	{
		if (p3 == null || p1 != BattleType.BattleType_MoziBoss)
		{
			return;
		}
		int p5 = _0024gDc();
		ConfigDataMoziBossInfo configDataMoziBossInfo = ConfigDataLoader.Instance.GetConfigDataMoziBossInfo(p5);
		if (configDataMoziBossInfo == null)
		{
			return;
		}
		foreach (ConfigDataMoziBossRecommendCharacterInfo item2 in _0024qAe(configDataMoziBossInfo.ContentId))
		{
			foreach (int bufId in item2.BufIds)
			{
				ParticularBufInfo item = new ParticularBufInfo
				{
					BufId = bufId,
					BufSrcType = BufSrcType.MoziBossReCommChar,
					CharId = item2.CharId
				};
				p3.Add(item);
			}
		}
	}

	void ICustomizedProviderForBattle._0024xld(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<ParticularBufInfo> p3, ref List<ParticularBufInfo> p4)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Wje
		this._0024Wje(p1, p2, ref p3, ref p4);
	}

	private void _0024xje(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<int> p3, ref List<int> p4)
	{
	}

	void ICustomizedProviderForBattle._0024Xld(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<int> p3, ref List<int> p4)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $xje
		this._0024xje(p1, p2, ref p3, ref p4);
	}

	private IEnumerable<int> _0024Xje(BattleType p1)
	{
		return EnumerableEmptyRefs.EmptyInts;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024yld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Xje
		return this._0024Xje(p1);
	}
}
